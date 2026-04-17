using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Carts.Commands;

public class UpdateCartCommandHandler : IRequestHandler<UpdateCartCommand, ResponseModel<UpdateCartResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public UpdateCartCommandHandler(
        IRepository<Cart, string> cartRepository,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _cartRepository = cartRepository;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<ResponseModel<UpdateCartResponse>> Handle(UpdateCartCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<UpdateCartResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;
            var adminId = _currentUserService.UserId!;

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                return ResponseModel<UpdateCartResponse>.NotFound("Cart not found");

            if (cart.StoreId != storeId)
                return ResponseModel<UpdateCartResponse>.Forbidden("Unauthorized access to cart");

            var hasChanges = false;

            if (!string.IsNullOrEmpty(request.Label))
            {
                cart.Label = request.Label;
                hasChanges = true;
            }

            if (!string.IsNullOrEmpty(request.Status))
            {
                if (Enum.TryParse<CartStatus>(request.Status, ignoreCase: true, out var newStatus))
                {
                    cart.Status = newStatus;
                    hasChanges = true;
                }
                else
                {
                    return ResponseModel<UpdateCartResponse>.Failure("Invalid cart status", statusCode: 400);
                }
            }

            if (hasChanges)
            {
                cart.UpdatedAt = DateTime.UtcNow;
                await _cartRepository.UpdateAsync(cart, cancellationToken);
                await _auditService.LogActionAsync(storeId, ActorType.Admin, adminId, "CART_UPDATED", "Cart", cart.Id, cancellationToken: cancellationToken);
            }

            return ResponseModel<UpdateCartResponse>.Success(new UpdateCartResponse
            {
                Success = true,
                CartId = cart.Id,
                CartCode = cart.CartCode,
                Label = cart.Label,
                Status = (int)cart.Status,
                UpdatedAt = cart.UpdatedAt,
                Message = "Cart updated successfully"
            }, "Cart updated successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<UpdateCartResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<UpdateCartResponse>.ServerError(ex.Message);
        }
    }
}
