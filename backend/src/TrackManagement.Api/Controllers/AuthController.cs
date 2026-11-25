using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using TrackManagement.Api.Auth;
using TrackManagement.Api.Common;

namespace TrackManagement.Api.Controllers;

public sealed record LoginRequest
{
    [Required]
    public string Username { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

[Route("api/auth")]
public sealed class AuthController(JwtTokenService tokens, IOptions<DemoUserOptions> demoUser) : ApiControllerBase
{
    /// <summary>Exchanges the demo credentials for a JWT bearer token.</summary>
    [HttpPost("token")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public IActionResult CreateToken(LoginRequest request)
    {
        var user = demoUser.Value;

        // Evaluate both comparisons (no short-circuit) and compare in constant time
        // so response timing does not reveal which part was wrong.
        var validUsername = FixedTimeEquals(request.Username, user.Username);
        var validPassword = FixedTimeEquals(request.Password, user.Password);

        if (!(validUsername & validPassword))
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid username or password.");

        return Ok(tokens.CreateToken(user.Username));
    }

    private static bool FixedTimeEquals(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
