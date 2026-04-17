using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Dashboard.Queries;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, ResponseModel<DashboardSummaryResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardSummaryQueryHandler(
        IRepository<Cart, string> cartRepository,
        IRepository<User, string> userRepository,
        IRepository<CartTransaction, string> transactionRepository,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _userRepository = userRepository;
        _transactionRepository = transactionRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<DashboardSummaryResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;

            var carts = _cartRepository.Query().Where(c => c.StoreId == storeId).ToList();
            var users = _userRepository.Query().Where(u => u.StoreId == storeId).ToList();
            var transactions = _transactionRepository.Query().Where(t => t.StoreId == storeId).ToList();

            var today = DateTime.UtcNow.Date;
            var todayTransactions = transactions
                .Where(t => t.BorrowedAt.Date == today)
                .ToList();

            var overdueTransactions = transactions
                .Where(t => t.Status == TransactionStatus.Active && t.ExpectedReturnAt.HasValue && t.ExpectedReturnAt < DateTime.UtcNow)
                .ToList();

            var utilizationRate = carts.Count > 0
                ? (decimal)carts.Count(c => c.Status == CartStatus.Borrowed) / carts.Count * 100
                : 0m;

            return ResponseModel<DashboardSummaryResponse>.Success(new DashboardSummaryResponse
            {
                TotalCarts = carts.Count,
                AvailableCarts = carts.Count(c => c.Status == CartStatus.Available),
                BorrowedCarts = carts.Count(c => c.Status == CartStatus.Borrowed),
                InactiveCarts = carts.Count(c => c.Status == CartStatus.Inactive),
                MaintenanceCarts = carts.Count(c => c.Status == CartStatus.Maintenance),
                LostCarts = carts.Count(c => c.Status == CartStatus.Lost),
                TotalUsers = users.Count,
                VerifiedUsers = users.Count(u => u.IsVerified),
                TotalActiveTransactions = transactions.Count(t => t.Status == TransactionStatus.Active),
                TotalOverdueTransactions = overdueTransactions.Count,
                TotalReturnedTransactions = transactions.Count(t => t.Status == TransactionStatus.Returned),
                TotalCancelledTransactions = transactions.Count(t => t.Status == TransactionStatus.Cancelled),
                TodayBorrowCount = todayTransactions.Count(t => t.Status == TransactionStatus.Active || t.ReturnedAt?.Date == today),
                TodayReturnCount = todayTransactions.Count(t => t.ReturnedAt?.Date == today),
                UtilizationRate = Math.Round(utilizationRate, 2)
            }, "Dashboard summary retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<DashboardSummaryResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<DashboardSummaryResponse>.ServerError(ex.Message);
        }
    }
}
