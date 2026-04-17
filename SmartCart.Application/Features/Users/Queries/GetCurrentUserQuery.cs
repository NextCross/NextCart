using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Users.Queries;

public class GetCurrentUserQuery : IRequest<ResponseModel<CurrentUserResponse>>
{
}

public class CurrentUserResponse
{
    public string Id { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public bool IsVerified { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string StoreId { get; set; } = null!;
}
