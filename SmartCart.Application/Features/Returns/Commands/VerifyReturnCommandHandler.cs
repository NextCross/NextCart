using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Returns.Commands;

public class VerifyReturnCommandHandler : IRequestHandler<VerifyReturnCommand, ResponseModel<VerifyReturnResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<ReturnToken, string> _returnTokenRepository;
    private readonly IAuditService _auditService;

    public VerifyReturnCommandHandler(
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<Cart, string> cartRepository,
        IRepository<ReturnToken, string> returnTokenRepository,
        IAuditService auditService)
    {
        _transactionRepository = transactionRepository;
        _cartRepository = cartRepository;
        _returnTokenRepository = returnTokenRepository;
        _auditService = auditService;
    }

    public async Task<ResponseModel<VerifyReturnResponse>> Handle(VerifyReturnCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var jti = ExtractJtiFromPayload(request.ReturnQrPayload);

            var returnToken = _returnTokenRepository.Query()
                .FirstOrDefault(rt => rt.Jti == jti && rt.Status == ReturnTokenStatus.Active);

            if (returnToken == null)
                return ResponseModel<VerifyReturnResponse>.Failure("Invalid or expired return token", statusCode: 400);

            if (returnToken.ExpiresAt < DateTime.UtcNow)
            {
                returnToken.Status = ReturnTokenStatus.Expired;
                await _returnTokenRepository.UpdateAsync(returnToken, cancellationToken);
                return ResponseModel<VerifyReturnResponse>.Failure("Return token has expired", statusCode: 400);
            }

            var transaction = await _transactionRepository.GetByIdAsync(returnToken.TransactionId, cancellationToken);
            if (transaction == null || transaction.Status != TransactionStatus.Active)
                return ResponseModel<VerifyReturnResponse>.Failure("Transaction not found or already completed", statusCode: 400);

            returnToken.Status = ReturnTokenStatus.Used;
            returnToken.UsedAt = DateTime.UtcNow;
            await _returnTokenRepository.UpdateAsync(returnToken, cancellationToken);

            transaction.Status = TransactionStatus.Returned;
            transaction.ReturnedAt = DateTime.UtcNow;
            transaction.ReturnMethod = "tablet_qr";
            await _transactionRepository.UpdateAsync(transaction, cancellationToken);

            var cart = await _cartRepository.GetByIdAsync(transaction.CartId, cancellationToken);
            if (cart != null)
            {
                cart.Status = CartStatus.Available;
                cart.UpdatedAt = DateTime.UtcNow;
                await _cartRepository.UpdateAsync(cart, cancellationToken);
            }

            await _auditService.LogActionAsync(
                transaction.StoreId,
                ActorType.Tablet,
                request.DeviceId,
                "CART_RETURNED",
                "CartTransaction",
                transaction.Id,
                cancellationToken: cancellationToken);

            return ResponseModel<VerifyReturnResponse>.Success(new VerifyReturnResponse
            {
                Success = true,
                Cart = cart != null ? new CartDto
                {
                    Id = cart.Id,
                    CartCode = cart.CartCode,
                    Label = cart.Label
                } : null,
                ReturnedAt = transaction.ReturnedAt ?? DateTime.UtcNow,
                Message = "Cart return verified successfully"
            }, "Cart return verified successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<VerifyReturnResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<VerifyReturnResponse>.ServerError(ex.Message);
        }
    }

    private string ExtractJtiFromPayload(string payload)
    {
        if (payload.StartsWith("RETURN:"))
            return payload["RETURN:".Length..];
        return payload;
    }
}
