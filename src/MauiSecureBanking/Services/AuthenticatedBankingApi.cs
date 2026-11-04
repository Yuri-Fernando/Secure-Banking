using System.Net.Http.Headers;
using System.Net.Http.Json;
using MauiSecureBanking.Core.Models;

namespace MauiSecureBanking.Services;

/// <summary>Optional REST adapter, intentionally not wired into demo UI.</summary>
public sealed class AuthenticatedBankingApi(HttpClient client, ITokenVault vault)
{
    public async Task<AccountSnapshot> GetSnapshotAsync(CancellationToken ct = default)
    {
        string? accessToken = await vault.GetAccessTokenAsync();
        if (string.IsNullOrWhiteSpace(accessToken))
            throw new UnauthorizedAccessException("Authentication required.");
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/v1/account");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using HttpResponseMessage response = await client.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AccountSnapshot>(cancellationToken: ct)
            ?? throw new InvalidDataException("Empty account response.");
    }
}
