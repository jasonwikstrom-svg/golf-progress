using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace GolfProgress.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? throw new InvalidOperationException("Token is missing the 'sub' claim.");
        return int.Parse(value);
    }
}