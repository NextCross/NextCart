using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;

namespace SmartCart.Application.Features.Users.Queries;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, ResponseModel<CurrentUserResponse>>
{
    private readonly IRepository<User, string> _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentUserQueryHandler(
        IRepository<User, string> userRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<CurrentUserResponse>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<CurrentUserResponse>.Unauthorized("User not authenticated");

            var userId = _currentUserService.UserId!;

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return ResponseModel<CurrentUserResponse>.NotFound("User not found");

            return ResponseModel<CurrentUserResponse>.Success(new CurrentUserResponse
            {
                Id = user.Id,
                PhoneNumber = user.PhoneNumber,
                IsVerified = user.IsVerified,
                LastLoginAt = user.LastLoginAt,
                StoreId = user.StoreId
            }, "Current user retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<CurrentUserResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<CurrentUserResponse>.ServerError(ex.Message);
        }
    }
}
