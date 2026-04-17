using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Transactions.Queries;

public class GetAdminTransactionsQueryHandler : IRequestHandler<GetAdminTransactionsQuery, ResponseModel<PaginatedAdminTransactionsResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAdminTransactionsQueryHandler(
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

    public async Task<ResponseModel<PaginatedAdminTransactionsResponse>> Handle(GetAdminTransactionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<PaginatedAdminTransactionsResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;

            var query = _transactionRepository.Query()
                .Where(t => t.StoreId == storeId);

            if (!string.IsNullOrEmpty(request.Status))
            {
                if (Enum.TryParse<TransactionStatus>(request.Status, ignoreCase: true, out var status))
                {
                    query = query.Where(t => t.Status == status);
                }
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(t => t.BorrowedAt >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                var endDateUTC = request.EndDate.Value.AddDays(1);
                query = query.Where(t => t.BorrowedAt < endDateUTC);
            }

            var totalCount = query.Count();

            var transactions = query
                .OrderByDescending(t => t.BorrowedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var transactionDtos = new List<AdminTransactionDto>();
            foreach (var transaction in transactions)
            {
                var cart = await _cartRepository.GetByIdAsync(transaction.CartId, cancellationToken);
                var user = await _userRepository.GetByIdAsync(transaction.UserId, cancellationToken);

                var daysOverdue = 0;
                if (transaction.Status == TransactionStatus.Active && transaction.ExpectedReturnAt.HasValue)
                {
                    var overdueDays = (DateTime.UtcNow - transaction.ExpectedReturnAt.Value).TotalDays;
                    if (overdueDays > 0)
                        daysOverdue = (int)Math.Ceiling(overdueDays);
                }

                var phoneFilter = request.PhoneNumber?.Replace(" ", "").Replace("-", "");
                var userPhoneNormalized = user?.PhoneNumber.Replace(" ", "").Replace("-", "");

                if (!string.IsNullOrEmpty(phoneFilter) && !userPhoneNormalized?.Contains(phoneFilter) == true)
                    continue;

                var cartCode = cart?.CartCode ?? "Unknown";
                if (!string.IsNullOrEmpty(request.CartCode) && !cartCode.Contains(request.CartCode, StringComparison.OrdinalIgnoreCase))
                    continue;

                transactionDtos.Add(new AdminTransactionDto
                {
                    Id = transaction.Id,
                    CartCode = cartCode,
                    UserPhoneNumber = user?.PhoneNumber ?? "Unknown",
                    Status = (int)transaction.Status,
                    StatusName = transaction.Status.ToString(),
                    BorrowedAt = transaction.BorrowedAt,
                    ExpectedReturnAt = transaction.ExpectedReturnAt,
                    ReturnedAt = transaction.ReturnedAt,
                    BorrowMethod = transaction.BorrowMethod,
                    ReturnMethod = transaction.ReturnMethod,
                    DaysOverdue = daysOverdue
                });
            }

            return ResponseModel<PaginatedAdminTransactionsResponse>.Success(new PaginatedAdminTransactionsResponse
            {
                Transactions = transactionDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            }, "Admin transactions retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<PaginatedAdminTransactionsResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedAdminTransactionsResponse>.ServerError(ex.Message);
        }
    }
}
