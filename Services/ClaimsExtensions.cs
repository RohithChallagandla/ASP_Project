using System.Security.Claims;

namespace RohithsFoodHub.Services;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal) =>
        int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier));
}
