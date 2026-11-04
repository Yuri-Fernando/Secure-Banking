using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using MauiSecureBanking.Core.Models;
using MauiSecureBanking.Core.Security;

namespace MauiSecureBanking.Core.Tests;

public sealed class BankingTests
{
    [Theory]
    [InlineData("-1", "O valor precisa ser positivo.")]
    [InlineData("0", "O valor precisa ser positivo.")]
    [InlineData("101", "Saldo insuficiente.")]
    [InlineData("10.001", "Use no máximo duas casas decimais.")]
    public void Pix_Rejects_Invalid_Amounts(string amount, string expected)
    {
        decimal parsed = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(expected, PixRules.Validate(new PixRequest("Fornecedor", parsed), 100m));
    }

    [Fact]
    public void Pix_Accepts_Valid_Amount()
    {
        Assert.Null(PixRules.Validate(new PixRequest("Fornecedor", 25.50m), 100m));
    }

    [Fact]
    public void SpkiPin_Is_Stable_For_One_Key_And_Different_For_Another()
    {
        using RSA rsa1 = RSA.Create(2048);
        using RSA rsa2 = RSA.Create(2048);
        using var cert1 = NewCertificate(rsa1);
        using var cert2 = NewCertificate(rsa2);
        string expectedPin = SpkiPinValidator.ComputePin(cert1);

        Assert.True(SpkiPinValidator.Matches(cert1, new[] { expectedPin }));
        Assert.False(SpkiPinValidator.Matches(cert2, new[] { expectedPin }));
        Assert.False(SpkiPinValidator.Matches(cert1, new[] { "malformed-pin" }));
    }

    private static X509Certificate2 NewCertificate(RSA rsa)
    {
        var req = new CertificateRequest("CN=example.test", rsa,
            HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return req.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1),
            DateTimeOffset.UtcNow.AddDays(1));
    }
}
