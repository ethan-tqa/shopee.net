using Microsoft.Extensions.Options;
using Shopee.NET;
using Shopee.NET.Authentication;
using Xunit;

namespace Shopee.NET.Tests.Unit;

public class SignatureGeneratorTests
{
    private SignatureGenerator CreateSigner(long partnerId = 123456, string partnerKey = "test-key")
    {
        var options = Options.Create(new ShopeeClientOptions
        {
            PartnerId = partnerId,
            PartnerKey = partnerKey
        });
        return new SignatureGenerator(options);
    }

    [Fact]
    public void GenerateSignature_WithAllParameters_ReturnsExpectedFormat()
    {
        // Arrange
        var signer = CreateSigner();

        // Act
        var signature = signer.GenerateSignature(
            "/api/v2/product/get_item_list",
            1640000000,
            "access-token",
            789012);

        // Assert
        Assert.NotEmpty(signature);
        Assert.Matches("^[a-f0-9]{64}$", signature); // SHA256 = 64 hex chars
    }

    [Fact]
    public void GenerateSignature_WithoutOptionalParams_ReturnsValidHash()
    {
        // Arrange
        var signer = CreateSigner();

        // Act
        var signature = signer.GenerateSignature(
            "/api/v2/shop/auth_partner",
            1640000000);

        // Assert
        Assert.NotEmpty(signature);
        Assert.Matches("^[a-f0-9]{64}$", signature);
    }

    [Fact]
    public void GenerateSignature_SameInputs_ReturnsSameOutput()
    {
        // Arrange
        var signer = CreateSigner();

        // Act
        var sig1 = signer.GenerateSignature("/test", 100);
        var sig2 = signer.GenerateSignature("/test", 100);

        // Assert
        Assert.Equal(sig1, sig2);
    }

    [Fact]
    public void GenerateSignature_DifferentTimestamp_ReturnsDifferentOutput()
    {
        // Arrange
        var signer = CreateSigner();

        // Act
        var sig1 = signer.GenerateSignature("/test", 100);
        var sig2 = signer.GenerateSignature("/test", 101);

        // Assert
        Assert.NotEqual(sig1, sig2);
    }

    [Fact]
    public void GenerateWebhookSignature_ReturnsValidHash()
    {
        // Arrange
        var signer = CreateSigner();

        // Act
        var signature = signer.GenerateWebhookSignature(
            "https://example.com/webhook",
            "{\"code\":3,\"shop_id\":123}");

        // Assert
        Assert.NotEmpty(signature);
        Assert.Matches("^[a-f0-9]{64}$", signature);
    }

    [Fact]
    public void GeneratePayloadSignature_ReturnsValidHash()
    {
        // Arrange
        var signer = CreateSigner();

        // Act
        var signature = signer.GeneratePayloadSignature("{\"code\":3,\"shop_id\":123}");

        // Assert
        Assert.NotEmpty(signature);
        Assert.Matches("^[a-f0-9]{64}$", signature);
    }

    [Fact]
    public void GenerateSignature_ThrowsOnNullPath()
    {
        // Arrange
        var signer = CreateSigner();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => signer.GenerateSignature(null!, 100));
    }

    [Fact]
    public void GenerateSignature_ThrowsOnEmptyPath()
    {
        // Arrange
        var signer = CreateSigner();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => signer.GenerateSignature("", 100));
    }
}
