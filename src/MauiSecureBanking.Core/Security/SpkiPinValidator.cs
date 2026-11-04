using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace MauiSecureBanking.Core.Security;

/// <summary>Public-key SHA-256 pin; a match is NOT a substitute for normal TLS validation.</summary>
public static class SpkiPinValidator
{
    public static string ComputePin(X509Certificate2 certificate)
    {
        using RSA? rsa = certificate.GetRSAPublicKey();
        if (rsa is not null)
            return Convert.ToBase64String(SHA256.HashData(rsa.ExportSubjectPublicKeyInfo()));

        using ECDsa? ecdsa = certificate.GetECDsaPublicKey();
        if (ecdsa is not null)
            return Convert.ToBase64String(SHA256.HashData(ecdsa.ExportSubjectPublicKeyInfo()));

        throw new NotSupportedException("Certificate public-key algorithm not supported for pinning.");
    }

    public static bool Matches(X509Certificate2 certificate, IEnumerable<string> expectedPins)
    {
        byte[] observed = Convert.FromBase64String(ComputePin(certificate));
        foreach (string candidate in expectedPins)
        {
            byte[] expected;
            try { expected = Convert.FromBase64String(candidate); }
            catch (FormatException) { continue; }
            if (expected.Length == observed.Length && CryptographicOperations.FixedTimeEquals(observed, expected))
                return true;
        }
        return false;
    }
}
