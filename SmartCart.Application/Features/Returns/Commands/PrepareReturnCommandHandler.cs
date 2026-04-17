using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Returns.Commands;

public class PrepareReturnCommandHandler : IRequestHandler<PrepareReturnCommand, ResponseModel<PrepareReturnResponse>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<ReturnToken, string> _returnTokenRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IReturnTokenService _returnTokenService;

    public PrepareReturnCommandHandler(
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<ReturnToken, string> returnTokenRepository,
        ICurrentUserService currentUserService,
        IReturnTokenService returnTokenService)
    {
        _transactionRepository = transactionRepository;
        _returnTokenRepository = returnTokenRepository;
        _currentUserService = currentUserService;
        _returnTokenService = returnTokenService;
    }

    public async Task<ResponseModel<PrepareReturnResponse>> Handle(PrepareReturnCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<PrepareReturnResponse>.Unauthorized("User not authenticated");

            var userId = _currentUserService.UserId!;

            var transaction = _transactionRepository.Query()
                .FirstOrDefault(t => t.UserId == userId && t.Status == TransactionStatus.Active);

            if (transaction == null)
                return ResponseModel<PrepareReturnResponse>.Failure("No active cart transaction found", statusCode: 400);

            var expirySeconds = 60;
            var token = _returnTokenService.GenerateReturnToken(transaction.Id, userId, expirySeconds);
            var jti = Guid.NewGuid().ToString();

            var returnToken = new ReturnToken
            {
                Id = Guid.NewGuid().ToString(),
                TransactionId = transaction.Id,
                UserId = userId,
                TokenHash = BCrypt.Net.BCrypt.HashPassword(token),
                Jti = jti,
                Status = ReturnTokenStatus.Active,
                ExpiresAt = DateTime.UtcNow.AddSeconds(expirySeconds)
            };

            await _returnTokenRepository.CreateAsync(returnToken, cancellationToken);

            return ResponseModel<PrepareReturnResponse>.Success(new PrepareReturnResponse
            {
                Success = true,
                ReturnToken = token,
                ReturnQrPayload = $"RETURN:{jti}",
                ExpiresAt = returnToken.ExpiresAt,
                ExpiresInSeconds = expirySeconds,
                Message = "Return token generated successfully"
            }, "Return token generated successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<PrepareReturnResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<PrepareReturnResponse>.ServerError(ex.Message);
        }
    }
}
