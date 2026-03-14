using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace EnterprisePOS.API.Helpers
{
    public static class JWTHeplers
    {
        public static string? GetDomainFromHeader(this HttpContext httpContext)
        {
            return httpContext.Request?.Headers["HostName"].FirstOrDefault();
        }

        public static string? GetClaimsByType(this HttpContext httpContext, string type)
        {
            var bearerToken = httpContext.Request?.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(bearerToken)) throw new NullReferenceException("Token not found!");

            var handler = new JwtSecurityTokenHandler();

            var jsonToken = handler.ReadToken(bearerToken.Split(" ")[1]);

            var jwtSecToken = jsonToken as JwtSecurityToken;
            if (jwtSecToken is null) throw new NullReferenceException("JWT Security Token not found!");

            return jwtSecToken.Claims.FirstOrDefault(c => c.Type == type)!.Value;
        }
    }
}
