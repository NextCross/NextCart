using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Auth.Commands;

public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, ResponseModel<VerifyOtpResponse>>
{
    private readonly IRepository<Store, string> _storeRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly IRepository<OtpRequest, string> _otpRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public VerifyOtpCommandHandler(
        IRepository<Store, string> storeRepository,
        IRepository<User, string> userRepository,
        IRepository<OtpRequest, string> otpRepository,
        IJwtTokenService jwtTokenService)
    {
        _storeRepository = storeRepository;
        _userRepository = userRepository;
        _otpRepository = otpRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<ResponseModel<VerifyOtpResponse>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var store = _storeRepository.Query()
                .FirstOrDefault(s => s.Code == request.StoreCode && s.IsActive);

            if (store == null)
                return ResponseModel<VerifyOtpResponse>.NotFound("Store not found");

            var phoneNormalized = request.PhoneNumber.Replace(" ", "").Replace("-", "");

            var otpRequest = _otpRepository.Query()
                .Where(o => o.PhoneNumberNormalized == phoneNormalized && o.Status == OtpStatus.Pending)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            if (otpRequest == null || otpRequest.ExpiresAt < DateTime.UtcNow)
                return ResponseModel<VerifyOtpResponse>.Failure("OTP expired or not found", statusCode: 400);

            if (!BCrypt.Net.BCrypt.Verify(request.OtpCode, otpRequest.CodeHash))
            {
                otpRequest.AttemptsCount++;
                if (otpRequest.AttemptsCount >= 5)
                {
                    otpRequest.Status = OtpStatus.Failed;
                }
                await _otpRepository.UpdateAsync(otpRequest, cancellationToken);
                return ResponseModel<VerifyOtpResponse>.Failure("Invalid OTP code", statusCode: 400);
            }

            otpRequest.Status = OtpStatus.Verified;
            otpRequest.VerifiedAt = DateTime.UtcNow;
            await _otpRepository.UpdateAsync(otpRequest, cancellationToken);

            var user = _userRepository.Query()
                .FirstOrDefault(u => u.StoreId == store.Id && u.PhoneNumberNormalized == phoneNormalized);

            if (user == null)
            {
                user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    StoreId = store.Id,
                    PhoneNumber = request.PhoneNumber,
                    PhoneNumberNormalized = phoneNormalized,
                    IsVerified = true,
                    IsActive = true,
                    LastLoginAt = DateTime.UtcNow
                };
                await _userRepository.CreateAsync(user, cancellationToken);
            }
            else
            {
                user.IsVerified = true;
                user.LastLoginAt = DateTime.UtcNow;
                await _userRepository.UpdateAsync(user, cancellationToken);
            }

            var (accessToken, refreshToken) = _jwtTokenService.GenerateTokens(user.Id, user.PhoneNumber, store.Id);

            return ResponseModel<VerifyOtpResponse>.Success(new VerifyOtpResponse
            {
                Success = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserDto
                {
                    Id = user.Id,
                    PhoneNumber = user.PhoneNumber,
                    IsVerified = user.IsVerified
                },
                Message = "OTP verified successfully"
            }, "OTP verified successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<VerifyOtpResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<VerifyOtpResponse>.ServerError(ex.Message);
        }
    }
}
