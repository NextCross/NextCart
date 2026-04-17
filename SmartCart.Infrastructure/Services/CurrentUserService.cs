using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SmartCart.Application.Common.Interfaces;

namespace SmartCart.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    public string? PhoneNumber =>
        _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.MobilePhone)?.Value;

    public string? StoreId =>
        _httpContextAccessor.HttpContext?.User.FindFirst("storeId")?.Value;

    public string? AdminId =>
        _httpContextAccessor.HttpContext?.User.FindFirst("adminId")?.Value;

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public bool IsAdmin =>
        _httpContextAccessor.HttpContext?.User.IsInRole("Admin") ?? false;
}
