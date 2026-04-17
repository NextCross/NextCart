using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Auth.Commands;

public class RequestOtpCommandHandler : IRequestHandler<RequestOtpCommand, ResponseModel<RequestOtpResponse>>
{
    private readonly IRepository<Store, string> _storeRepository;
    private readonly IRepository<OtpRequest, string> _otpRepository;
    private readonly IOtpService _otpService;
    private readonly ISmsSender _smsSender;

    public RequestOtpCommandHandler(
        IRepository<Store, string> storeRepository,
        IRepository<OtpRequest, string> otpRepository,
        IOtpService otpService,
        ISmsSender smsSender)
    {
        _storeRepository = storeRepository;
        _otpRepository = otpRepository;
        _otpService = otpService;
        _smsSender = smsSender;
    }

    public async Task<ResponseModel<RequestOtpResponse>> Handle(RequestOtpCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var store = _storeRepository.Query()
                .FirstOrDefault(s => s.Code == request.StoreCode && s.IsActive);

            if (store == null)
                return ResponseModel<RequestOtpResponse>.NotFound("Store not found");

            var phonenormalized = request.PhoneNumber.Replace(" ", "").Replace("-", "");

            var existingOtp = _otpRepository.Query()
                .Where(o => o.PhoneNumberNormalized == phonenormalized && o.Status == OtpStatus.Pending && o.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            if (existingOtp != null && (DateTime.UtcNow - existingOtp.CreatedAt).TotalSeconds < 30)
                return ResponseModel<RequestOtpResponse>.Failure("OTP request rate limited. Please wait before requesting again.", statusCode: 429);

            var otpCode = await _otpService.GenerateAndSendOtpAsync(request.PhoneNumber, cancellationToken);

            var codeHash = BCrypt.Net.BCrypt.HashPassword(otpCode);
            var otpRequest = new OtpRequest
            {
                Id = Guid.NewGuid().ToString(),
                PhoneNumberNormalized = phonenormalized,
                CodeHash = codeHash,
                Status = OtpStatus.Pending,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                Purpose = "login",
                AttemptsCount = 0
            };

            await _otpRepository.CreateAsync(otpRequest, cancellationToken);
            await _smsSender.SendSmsAsync(request.PhoneNumber, $"Your verification code is: {otpCode}", cancellationToken);

            return ResponseModel<RequestOtpResponse>.Success(new RequestOtpResponse
            {
                Success = true,
                RequestId = otpRequest.Id,
                ExpiresInSeconds = 600,
                Message = "OTP sent successfully"
            }, "OTP sent successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<RequestOtpResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<RequestOtpResponse>.ServerError(ex.Message);
        }
    }
}
