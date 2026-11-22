using System.Security.Claims;

namespace PedidoFacil.Extensions
{
    public static class ClaimsExtensions
    {
        public static Guid GetId(this ClaimsPrincipal user) =>
           Guid.Parse(user.FindFirst("id")!.Value);
    }
}
