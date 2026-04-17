using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Dashboard.Queries;

public class GetDashboardSummaryQuery : IRequest<ResponseModel<DashboardSummaryResponse>>
{
}

public class DashboardSummaryResponse
{
    public int TotalCarts { get; set; }
    public int AvailableCarts { get; set; }
    public int BorrowedCarts { get; set; }
    public int InactiveCarts { get; set; }
    public int MaintenanceCarts { get; set; }
    public int LostCarts { get; set; }
    public int TotalUsers { get; set; }
    public int VerifiedUsers { get; set; }
    public int TotalActiveTransactions { get; set; }
    public int TotalOverdueTransactions { get; set; }
    public int TotalReturnedTransactions { get; set; }
    public int TotalCancelledTransactions { get; set; }
    public int TodayBorrowCount { get; set; }
    public int TodayReturnCount { get; set; }
    public decimal UtilizationRate { get; set; }
}
