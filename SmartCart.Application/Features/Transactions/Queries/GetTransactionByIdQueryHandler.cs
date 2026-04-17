using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Transactions.Queries;

public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, ResponseModel<TransactionDetailResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetTransactionByIdQueryHandler(
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<Cart, string> cartRepository,
        IRepository<User, string> userRepository,
        ICurrentUserService currentUserService)
    {
        _transactionRepository = transactionRepository;
        _cartRepository = cartRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<TransactionDetailResponse>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<TransactionDetailResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;

            var transaction = await _transactionRepository.GetByIdAsync(request.TransactionId, cancellationToken);
            if (transaction == null)
                return ResponseModel<TransactionDetailResponse>.NotFound("Transaction not found");

            if (transaction.StoreId != storeId)
                return ResponseModel<TransactionDetailResponse>.Forbidden("Unauthorized access to transaction");

            var cart = await _cartRepository.GetByIdAsync(transaction.CartId, cancellationToken);
            var user = await _userRepository.GetByIdAsync(transaction.UserId, cancellationToken);

            var daysOverdue = 0;
            if (transaction.Status == TransactionStatus.Active && transaction.ExpectedReturnAt.HasValue)
            {
                var overdueDays = (DateTime.UtcNow - transaction.ExpectedReturnAt.Value).TotalDays;
                if (overdueDays > 0)
                    daysOverdue = (int)Math.Ceiling(overdueDays);
            }

            return ResponseModel<TransactionDetailResponse>.Success(new TransactionDetailResponse
            {
                Id = transaction.Id,
                CartCode = cart?.CartCode ?? "Unknown",
                UserPhoneNumber = user?.PhoneNumber ?? "Unknown",
                Status = (int)transaction.Status,
                StatusName = transaction.Status.ToString(),
                BorrowedAt = transaction.BorrowedAt,
                ExpectedReturnAt = transaction.ExpectedReturnAt,
                ReturnedAt = transaction.ReturnedAt,
                BorrowMethod = transaction.BorrowMethod,
                ReturnMethod = transaction.ReturnMethod,
                Notes = transaction.Notes,
                DaysOverdue = daysOverdue
            }, "Transaction details retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<TransactionDetailResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<TransactionDetailResponse>.ServerError(ex.Message);
        }
    }
}
