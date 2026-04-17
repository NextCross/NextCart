using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;

namespace SmartCart.Application.Features.Carts.Queries;

public class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, ResponseModel<CartDetailResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCartByIdQueryHandler(
        IRepository<Cart, string> cartRepository,
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<User, string> userRepository,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _transactionRepository = transactionRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<CartDetailResponse>> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<CartDetailResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                return ResponseModel<CartDetailResponse>.NotFound("Cart not found");

            if (cart.StoreId != storeId)
                return ResponseModel<CartDetailResponse>.Forbidden("Unauthorized access to cart");

            var transactions = _transactionRepository.Query()
                .Where(t => t.CartId == cart.Id)
                .OrderByDescending(t => t.BorrowedAt)
                .ToList();

            var transactionDtos = new List<CartTransactionDetailDto>();
            foreach (var transaction in transactions)
            {
                var user = await _userRepository.GetByIdAsync(transaction.UserId, cancellationToken);
                transactionDtos.Add(new CartTransactionDetailDto
                {
                    Id = transaction.Id,
                    UserPhoneNumber = user?.PhoneNumber ?? "Unknown",
                    Status = (int)transaction.Status,
                    BorrowedAt = transaction.BorrowedAt,
                    ReturnedAt = transaction.ReturnedAt,
                    BorrowMethod = transaction.BorrowMethod,
                    ReturnMethod = transaction.ReturnMethod
                });
            }

            return ResponseModel<CartDetailResponse>.Success(new CartDetailResponse
            {
                Id = cart.Id,
                CartCode = cart.CartCode,
                Label = cart.Label,
                Status = (int)cart.Status,
                CreatedAt = cart.CreatedAt,
                UpdatedAt = cart.UpdatedAt,
                Transactions = transactionDtos
            }, "Cart details retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<CartDetailResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<CartDetailResponse>.ServerError(ex.Message);
        }
    }
}
