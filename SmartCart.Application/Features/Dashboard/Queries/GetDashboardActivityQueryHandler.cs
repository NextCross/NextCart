using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;

namespace SmartCart.Application.Features.Dashboard.Queries;

public class GetDashboardActivityQueryHandler : IRequestHandler<GetDashboardActivityQuery, ResponseModel<DashboardActivityResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly IRepository<AuditLog, string> _auditLogRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardActivityQueryHandler(
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<Cart, string> cartRepository,
        IRepository<User, string> userRepository,
        IRepository<AuditLog, string> auditLogRepository,
        ICurrentUserService currentUserService)
    {
        _transactionRepository = transactionRepository;
        _cartRepository = cartRepository;
        _userRepository = userRepository;
        _auditLogRepository = auditLogRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<DashboardActivityResponse>> Handle(GetDashboardActivityQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<DashboardActivityResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;
            var startDate = DateTime.UtcNow.AddDays(-request.DaysBack);

            var transactions = _transactionRepository.Query()
                .Where(t => t.StoreId == storeId && t.BorrowedAt >= startDate)
                .ToList();

            var auditLogs = _auditLogRepository.Query()
                .Where(a => a.StoreId == storeId && a.CreatedAt >= startDate)
                .OrderByDescending(a => a.CreatedAt)
                .Take(50)
                .ToList();

            var dailyActivities = new Dictionary<DateTime, (int borrows, int returns)>();

            for (var d = startDate.Date; d <= DateTime.UtcNow.Date; d = d.AddDays(1))
            {
                dailyActivities[d] = (0, 0);
            }

            foreach (var transaction in transactions)
            {
                var borrowDate = transaction.BorrowedAt.Date;
                if (dailyActivities.ContainsKey(borrowDate))
                {
                    var (borrows, returns) = dailyActivities[borrowDate];
                    dailyActivities[borrowDate] = (borrows + 1, returns);
                }

                if (transaction.ReturnedAt.HasValue)
                {
                    var returnDate = transaction.ReturnedAt.Value.Date;
                    if (dailyActivities.ContainsKey(returnDate))
                    {
                        var (borrows, returns) = dailyActivities[returnDate];
                        dailyActivities[returnDate] = (borrows, returns + 1);
                    }
                }
            }

            var dailyActivityDtos = dailyActivities
                .OrderBy(x => x.Key)
                .Select(x => new DailyActivityDto
                {
                    Date = x.Key,
                    BorrowCount = x.Value.borrows,
                    ReturnCount = x.Value.returns
                })
                .ToList();

            var recentActivityDtos = new List<RecentActivityDto>();
            foreach (var log in auditLogs)
            {
                if (log.Action == "CART_BORROWED" || log.Action == "CART_MANUALLY_RETURNED")
                {
                    var transaction = transactions.FirstOrDefault(t => t.Id == log.EntityId);
                    if (transaction != null)
                    {
                        var cart = await _cartRepository.GetByIdAsync(transaction.CartId, cancellationToken);
                        var user = await _userRepository.GetByIdAsync(transaction.UserId, cancellationToken);

                        recentActivityDtos.Add(new RecentActivityDto
                        {
                            Id = log.Id,
                            ActivityType = log.Action,
                            CartCode = cart?.CartCode ?? "Unknown",
                            UserPhoneNumber = user?.PhoneNumber ?? "Unknown",
                            Timestamp = log.CreatedAt,
                            Details = $"{log.Action}: {cart?.CartCode} by {user?.PhoneNumber}"
                        });
                    }
                }
            }

            return ResponseModel<DashboardActivityResponse>.Success(new DashboardActivityResponse
            {
                DailyActivities = dailyActivityDtos,
                RecentActivities = recentActivityDtos.Take(20).ToList()
            }, "Dashboard activity retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<DashboardActivityResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<DashboardActivityResponse>.ServerError(ex.Message);
        }
    }
}
