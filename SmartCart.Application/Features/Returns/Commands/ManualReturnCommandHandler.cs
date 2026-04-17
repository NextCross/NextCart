using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Returns.Commands;

public class ManualReturnCommandHandler : IRequestHandler<ManualReturnCommand, ResponseModel<ManualReturnResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public ManualReturnCommandHandler(
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<Cart, string> cartRepository,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _transactionRepository = transactionRepository;
        _cartRepository = cartRepository;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<ResponseModel<ManualReturnResponse>> Handle(ManualReturnCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<ManualReturnResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;
            var adminId = _currentUserService.UserId!;

            var transaction = await _transactionRepository.GetByIdAsync(request.TransactionId, cancellationToken);
            if (transaction == null)
                return ResponseModel<ManualReturnResponse>.NotFound("Transaction not found");

            if (transaction.StoreId != storeId)
                return ResponseModel<ManualReturnResponse>.Forbidden("Unauthorized access to transaction");

            if (transaction.Status != TransactionStatus.Active)
                return ResponseModel<ManualReturnResponse>.Failure("Only active transactions can be returned", statusCode: 400);

            transaction.Status = TransactionStatus.Returned;
            transaction.ReturnedAt = DateTime.UtcNow;
            transaction.ReturnMethod = "manual";
            transaction.ClosedByStaffId = adminId;
            transaction.Notes = request.Notes ?? "Manual return by admin";
            transaction.UpdatedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction, cancellationToken);

            var cart = await _cartRepository.GetByIdAsync(transaction.CartId, cancellationToken);
            if (cart != null)
            {
                cart.Status = CartStatus.Available;
                cart.UpdatedAt = DateTime.UtcNow;
                await _cartRepository.UpdateAsync(cart, cancellationToken);
            }

            await _auditService.LogActionAsync(storeId, ActorType.Admin, adminId, "CART_MANUALLY_RETURNED", "CartTransaction", transaction.Id, cancellationToken: cancellationToken);

            return ResponseModel<ManualReturnResponse>.Success(new ManualReturnResponse
            {
                Success = true,
                TransactionId = transaction.Id,
                CartCode = cart?.CartCode ?? "Unknown",
                TransactionStatus = (int)transaction.Status,
                StatusName = transaction.Status.ToString(),
                ReturnedAt = transaction.ReturnedAt,
                Message = "Cart manually returned successfully"
            }, "Cart manually returned successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<ManualReturnResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<ManualReturnResponse>.ServerError(ex.Message);
        }
    }
}
