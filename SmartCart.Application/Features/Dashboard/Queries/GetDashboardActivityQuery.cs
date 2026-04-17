using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Dashboard.Queries;

public class GetDashboardActivityQuery : IRequest<ResponseModel<DashboardActivityResponse>>
{
    public int DaysBack { get; set; } = 7;
}

public class DashboardActivityResponse
{
    public List<DailyActivityDto> DailyActivities { get; set; } = new();
    public List<RecentActivityDto> RecentActivities { get; set; } = new();
}

public class DailyActivityDto
{
    public DateTime Date { get; set; }
    public int BorrowCount { get; set; }
    public int ReturnCount { get; set; }
}

public class RecentActivityDto
{
    public string Id { get; set; } = null!;
    public string ActivityType { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string UserPhoneNumber { get; set; } = null!;
    public DateTime Timestamp { get; set; }
    public string Details { get; set; } = null!;
}
