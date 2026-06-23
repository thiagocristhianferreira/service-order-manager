using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ServiceOrderManager.Application.Common.Interfaces.Security;

namespace ServiceOrderManager.Api.Common;

/// <summary>
/// Lê o id do usuário autenticado a partir das claims do JWT presente
/// no HttpContext da requisição atual.
/// </summary>
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    public Guid Id
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var sub = user?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                      ?? user?.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(sub, out var id)
                ? id
                : throw new InvalidOperationException("Não há usuário autenticado na requisição.");
        }
    }
}
