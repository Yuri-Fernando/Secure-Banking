using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using MauiSecureBanking.Core.Security;

namespace MauiSecureBanking.Security;

/// <summary>
/// Example hardened API transport. Must be configured with REAL, rotated SPKI pins
/// and a production HTTPS endpoint; never bypasses platform TLS validation.
/// Not used by synthetic demo screens.
/// </summary>
public static class PinnedApiClientFactory
{
    public static HttpClient Create(Uri endpoint, IReadOnlyCollection<string> allowedSpkiPins)
    {
        if (endpoint.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(endpoint.UserInfo))
            throw new ArgumentException("Production API requires HTTPS without user-info.", nameof(endpoint));
        if (allowedSpkiPins.Count < 2)
            throw new ArgumentException("Configure active and backup SPKI pins before enabling the API.", nameof(allowedSpkiPins));

        var handler = new HttpClientHandler
        {
            AllowAutoRedirect = false,
            ServerCertificateCustomValidationCallback = (request, cert, _, errors) =>
            {
                if (errors != SslPolicyErrors.None || cert is null || request?.RequestUri is null)
                    return false;
                Uri requested = request.RequestUri;
                if (requested.Scheme != Uri.UriSchemeHttps ||
                    !string.Equals(requested.IdnHost, endpoint.IdnHost, StringComparison.OrdinalIgnoreCase) ||
                    requested.Port != endpoint.Port)
                    return false;
                try { return SpkiPinValidator.Matches(cert, allowedSpkiPins); }
                catch (NotSupportedException) { return false; }
            }
        };
        return new HttpClient(handler) { BaseAddress = endpoint, Timeout = TimeSpan.FromSeconds(15) };
    }
}
