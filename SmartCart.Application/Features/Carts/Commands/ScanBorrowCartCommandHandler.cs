using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Carts.Commands;

public class ScanBorrowCartCommandHandler : IRequestHandler<ScanBorrowCartCommand, ResponseModel<ScanBorrowCartResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public ScanBorrowCartCommandHandler(
        IRepository<Cart, string> cartRepository,
        IRepository<CartTransaction, string> transactionRepository,
        IRepository<User, string> userRepository,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _cartRepository = cartRepository;
        _transactionRepository = transactionRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<ResponseModel<ScanBorrowCartResponse>> Handle(ScanBorrowCartCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<ScanBorrowCartResponse>.Unauthorized("User not authenticated");

            var userId = _currentUserService.UserId!;
            var storeId = _currentUserService.StoreId!;

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null || !user.IsVerified)
                return ResponseModel<ScanBorrowCartResponse>.Failure("User not verified", statusCode: 400);

            var cartCode = ExtractCartCodeFromQr(request.QrData);
            var cart = _cartRepository.Query()
                .FirstOrDefault(c => c.CartCode == cartCode && c.StoreId == storeId);

            if (cart == null)
                return ResponseModel<ScanBorrowCartResponse>.NotFound("Cart not found");

            if (cart.Status != CartStatus.Available)
                return ResponseModel<ScanBorrowCartResponse>.Failure("Cart is not available for borrowing", statusCode: 400);

            var userActiveTransaction = _transactionRepository.Query()
                .FirstOrDefault(t => t.UserId == userId && t.Status == TransactionStatus.Active);

            if (userActiveTransaction != null)
                return ResponseModel<ScanBorrowCartResponse>.Failure("User already has an active cart", statusCode: 400);

            var transaction = new CartTransaction
            {
                Id = Guid.NewGuid().ToString(),
                StoreId = storeId,
                CartId = cart.Id,
                UserId = userId,
                Status = TransactionStatus.Active,
                BorrowedAt = DateTime.UtcNow,
                BorrowMethod = "scan"
            };

            await _transactionRepository.CreateAsync(transaction, cancellationToken);

            cart.Status = CartStatus.Borrowed;
            cart.LastKnownTransactionId = transaction.Id;
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.UpdateAsync(cart, cancellationToken);

            await _auditService.LogActionAsync(storeId, ActorType.Customer, userId, "CART_BORROWED", "CartTransaction", transaction.Id, cancellationToken: cancellationToken);

            return ResponseModel<ScanBorrowCartResponse>.Success(new ScanBorrowCartResponse
            {
                Success = true,
                TransactionId = transaction.Id,
                Cart = new CartDto
                {
                    Id = cart.Id,
                    CartCode = cart.CartCode,
                    Label = cart.Label,
                    Status = (int)cart.Status
                },
                BorrowedAt = transaction.BorrowedAt,
                Message = "Cart borrowed successfully"
            }, "Cart borrowed successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<ScanBorrowCartResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<ScanBorrowCartResponse>.ServerError(ex.Message);
        }
    }

    private string ExtractCartCodeFromQr(string qrData)
    {
        if (Uri.TryCreate(qrData, UriKind.Absolute, out var uri))
        {
            var pathSegments = uri.AbsolutePath.Split('/');
            if (pathSegments.Length > 0)
                return pathSegments[^1];
        }

        return qrData.Replace("CART-", "").Trim();
    }
}
