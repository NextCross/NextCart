using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Transactions.Commands;

public class ForceCloseTransactionCommandHandler : IRequestHandler<ForceCloseTransactionCommand, ResponseModel<ForceCloseTransactionResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public ForceCloseTransactionCommandHandler(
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

    public async Task<ResponseModel<ForceCloseTransactionResponse>> Handle(ForceCloseTransactionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<ForceCloseTransactionResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;
            var adminId = _currentUserService.UserId!;

            var transaction = await _transactionRepository.GetByIdAsync(request.TransactionId, cancellationToken);
            if (transaction == null)
                return ResponseModel<ForceCloseTransactionResponse>.NotFound("Transaction not found");

            if (transaction.StoreId != storeId)
                return ResponseModel<ForceCloseTransactionResponse>.Forbidden("Unauthorized access to transaction");

            if (transaction.Status != TransactionStatus.Active)
                return ResponseModel<ForceCloseTransactionResponse>.Failure("Only active transactions can be force closed", statusCode: 400);

            transaction.Status = TransactionStatus.Cancelled;
            transaction.ReturnedAt = DateTime.UtcNow;
            transaction.ReturnMethod = "force_closed";
            transaction.ClosedByStaffId = adminId;
            transaction.Notes = request.Notes ?? "Force closed by admin";
            transaction.UpdatedAt = DateTime.UtcNow;

            await _transactionRepository.UpdateAsync(transaction, cancellationToken);

            var cart = await _cartRepository.GetByIdAsync(transaction.CartId, cancellationToken);
            if (cart != null)
            {
                cart.Status = CartStatus.Available;
                cart.UpdatedAt = DateTime.UtcNow;
                await _cartRepository.UpdateAsync(cart, cancellationToken);
            }

            await _auditService.LogActionAsync(storeId, ActorType.Admin, adminId, "TRANSACTION_FORCE_CLOSED", "CartTransaction", transaction.Id, cancellationToken: cancellationToken);

            return ResponseModel<ForceCloseTransactionResponse>.Success(new ForceCloseTransactionResponse
            {
                Success = true,
                TransactionId = transaction.Id,
                Status = (int)transaction.Status,
                StatusName = transaction.Status.ToString(),
                ClosedAt = transaction.ReturnedAt,
                Message = "Transaction force closed successfully"
            }, "Transaction force closed successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<ForceCloseTransactionResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<ForceCloseTransactionResponse>.ServerError(ex.Message);
        }
    }
}
