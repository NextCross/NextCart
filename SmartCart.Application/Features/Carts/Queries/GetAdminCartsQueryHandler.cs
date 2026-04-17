using MediatR;
using SmartCart.Application.Abstractions;
using SmartCart.Application.Common.Exceptions;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Application.ResponseModel;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Application.Features.Carts.Queries;

public class GetAdminCartsQueryHandler : IRequestHandler<GetAdminCartsQuery, ResponseModel<PaginatedCartsResponse>>
{
    private readonly IRepository<Cart, string> _cartRepository;
    private readonly IRepository<CartTransaction, string> _transactionRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAdminCartsQueryHandler(
        IRepository<Cart, string> cartRepository,
        IRepository<CartTransaction, string> transactionRepository,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _transactionRepository = transactionRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResponseModel<PaginatedCartsResponse>> Handle(GetAdminCartsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (!_currentUserService.IsAuthenticated)
                return ResponseModel<PaginatedCartsResponse>.Unauthorized("User not authenticated");

            var storeId = _currentUserService.StoreId!;

            var query = _cartRepository.Query()
                .Where(c => c.StoreId == storeId);

            if (!string.IsNullOrEmpty(request.Status))
            {
                if (Enum.TryParse<CartStatus>(request.Status, ignoreCase: true, out var status))
                {
                    query = query.Where(c => c.Status == status);
                }
            }

            if (!string.IsNullOrEmpty(request.CartCode))
            {
                query = query.Where(c => c.CartCode.Contains(request.CartCode));
            }

            if (!string.IsNullOrEmpty(request.Label))
            {
                query = query.Where(c => c.Label != null && c.Label.Contains(request.Label));
            }

            var totalCount = query.Count();

            var carts = query
                .OrderBy(c => c.CartCode)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var cartDtos = new List<AdminCartDto>();
            foreach (var cart in carts)
            {
                var transactions = _transactionRepository.Query()
                    .Where(t => t.CartId == cart.Id)
                    .ToList();

                cartDtos.Add(new AdminCartDto
                {
                    Id = cart.Id,
                    CartCode = cart.CartCode,
                    Label = cart.Label,
                    Status = (int)cart.Status,
                    StatusName = cart.Status.ToString(),
                    CreatedAt = cart.CreatedAt,
                    UpdatedAt = cart.UpdatedAt,
                    ActiveTransactionCount = transactions.Count(t => t.Status == TransactionStatus.Active),
                    TotalTransactionCount = transactions.Count
                });
            }

            return ResponseModel<PaginatedCartsResponse>.Success(new PaginatedCartsResponse
            {
                Carts = cartDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            }, "Carts retrieved successfully");
        }
        catch (BusinessException ex)
        {
            return ResponseModel<PaginatedCartsResponse>.Failure(ex.Message, statusCode: 400);
        }
        catch (Exception ex)
        {
            return ResponseModel<PaginatedCartsResponse>.ServerError(ex.Message);
        }
    }
}
