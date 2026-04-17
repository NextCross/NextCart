using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Carts.Queries;

public class GetActiveCartQueryHandler : IRequestHandler<GetActiveCartQuery, ResponseModel<ActiveCartResponse?>>
{
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetActiveCartQueryHandler(
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<Cart, string> cartRepository,
        ICurrentUserService currentUserService)
    {
        _transactionRepository = transactionRepository;
        _cartRepository = cartRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<ActiveCartResponse?>> Handle(GetActiveCartQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<ActiveCartResponse?>.Unauthorized("User not authenticated");

            var userId = _currentUserService.UserId!;

            var activeTransaction = _transactionRepository.Query()
                .FirstOrDefault(t => t.UserId == userId && t.Status == TransactionStatus.Active);

            if (activeTransaction == null)
                return ResponseModel<ActiveCartResponse?>.Success(null, "No active cart found");

            var cart = await _cartRepository.GetByIdAsync(activeTransaction.CartId, cancellationToken);
            if (cart == null)
                return ResponseModel<ActiveCartResponse?>.Success(null, "No active cart found");

            return ResponseModel<ActiveCartResponse?>.Success(new ActiveCartResponse
            {
                TransactionId = activeTransaction.Id,
                CartId = cart.Id,
                CartCode = cart.CartCode,
                CartLabel = cart.Label,
                CartStatus = (int)cart.Status,
                BorrowedAt = activeTransaction.BorrowedAt,
                ExpectedReturnAt = activeTransaction.ExpectedReturnAt,
                TransactionStatus = (int)activeTransaction.Status
            }, "Active cart retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<ActiveCartResponse?>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<ActiveCartResponse?>.ServerError(ex.Message);
        }
    }
}
