using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;

namespace SmartCart.Application.Features.Transactions.Queries;

public class GetCartTransactionsQueryHandler : IRequestHandler<GetCartTransactionsQuery, ResponseModel<PaginatedCartTransactionsResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly IRepository<User, string> _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCartTransactionsQueryHandler(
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

    public async Task<ResponseModel<PaginatedCartTransactionsResponse>> Handle(GetCartTransactionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<PaginatedCartTransactionsResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;

            var cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
                return ResponseModel<PaginatedCartTransactionsResponse>.NotFound("Cart not found");

            if (cart.StoreId != storeId)
                return ResponseModel<PaginatedCartTransactionsResponse>.Forbidden("Unauthorized access to cart");

            var query = _transactionRepository.Query()
                .Where(t => t.CartId == cart.Id)
                .OrderByDescending(t => t.BorrowedAt);

            var totalCount = query.Count();

            var transactions = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var transactionDtos = new List<CartTransactionListDto>();
            foreach (var transaction in transactions)
            {
                var user = await _userRepository.GetByIdAsync(transaction.UserId, cancellationToken);
                transactionDtos.Add(new CartTransactionListDto
                {
                    Id = transaction.Id,
                    UserPhoneNumber = user?.PhoneNumber ?? "Unknown",
                    Status = (int)transaction.Status,
                    StatusName = transaction.Status.ToString(),
                    BorrowedAt = transaction.BorrowedAt,
                    ExpectedReturnAt = transaction.ExpectedReturnAt,
                    ReturnedAt = transaction.ReturnedAt,
                    BorrowMethod = transaction.BorrowMethod,
                    ReturnMethod = transaction.ReturnMethod
                });
            }

            return ResponseModel<PaginatedCartTransactionsResponse>.Success(new PaginatedCartTransactionsResponse
            {
                Transactions = transactionDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            }, "Cart transactions retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<PaginatedCartTransactionsResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedCartTransactionsResponse>.ServerError(ex.Message);
        }
    }
}
