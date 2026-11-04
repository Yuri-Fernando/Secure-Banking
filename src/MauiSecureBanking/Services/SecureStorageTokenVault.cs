using Microsoft.Maui.Storage;

namespace MauiSecureBanking.Services;

public interface ITokenVault
{
    Task SaveAccessTokenAsync(string accessToken);
    Task<string?> GetAccessTokenAsync();
    bool ClearAccessToken();
}

/// <summary>Storage adapter. Demo screen never requires or invents an auth token.</summary>
public sealed class SecureStorageTokenVault(ISecureStorage store) : ITokenVault
{
    private const string TokenKey = "banking_access_token";

    public Task SaveAccessTokenAsync(string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            throw new ArgumentException("Empty token cannot be stored.", nameof(accessToken));
        return store.SetAsync(TokenKey, accessToken);
    }

    // Surface storage failures to the caller; do not silently fall back to Preferences.
    public Task<string?> GetAccessTokenAsync() => store.GetAsync(TokenKey);
    public bool ClearAccessToken() => store.Remove(TokenKey);
}
