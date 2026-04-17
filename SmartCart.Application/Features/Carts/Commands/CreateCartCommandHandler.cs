using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Carts.Commands;

public class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, ResponseModel<CreateCartResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public CreateCartCommandHandler(
        IRepository<Cart, string> cartRepository,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _cartRepository = cartRepository;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<ResponseModel<CreateCartResponse>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<CreateCartResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;
            var adminId = _currentUserService.UserId!;

            var existingCart = _cartRepository.Query()
                .FirstOrDefault(c => c.CartCode == request.CartCode && c.StoreId == storeId);

            if (existingCart != null)
                return ResponseModel<CreateCartResponse>.Failure("Cart code already exists", statusCode: 400);

            var cart = new Cart
            {
                Id = Guid.NewGuid().ToString(),
                StoreId = storeId,
                CartCode = request.CartCode,
                Label = request.Label,
                QrPayloadVersion = request.QrPayloadVersion,
                Status = CartStatus.Available
            };

            await _cartRepository.CreateAsync(cart, cancellationToken);
            await _auditService.LogActionAsync(storeId, ActorType.Admin, adminId, "CART_CREATED", "Cart", cart.Id, cancellationToken: cancellationToken);

            return ResponseModel<CreateCartResponse>.Success(new CreateCartResponse
            {
                Success = true,
                CartId = cart.Id,
                CartCode = cart.CartCode,
                Label = cart.Label,
                Status = (int)cart.Status,
                CreatedAt = cart.CreatedAt,
                Message = "Cart created successfully"
            }, "Cart created successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<CreateCartResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<CreateCartResponse>.ServerError(ex.Message);
        }
    }
}
