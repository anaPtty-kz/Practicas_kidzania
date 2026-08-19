using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Kidzania.Day2.Api.Security;

public sealed class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private const string ApiKeyHeader = "X-Api-Key";

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyHeader, out var providedApiKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("API key ausente."));
        }

        var expectedApiKey = Context.RequestServices
            .GetRequiredService<IConfiguration>()
            .GetValue<string>("WorkshopSecurity:ApiKey") ?? "workshop-day2-key";

        if (!string.Equals(providedApiKey, expectedApiKey, StringComparison.Ordinal))
        {
            return Task.FromResult(AuthenticateResult.Fail("API key invalida."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "workshop-user"),
            new Claim(ClaimTypes.Name, "Workshop User")
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
