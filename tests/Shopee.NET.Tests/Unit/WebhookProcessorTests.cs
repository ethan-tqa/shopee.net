using Microsoft.Extensions.Options;
using Shopee.NET;
using Shopee.NET.Authentication;
using Shopee.NET.Exceptions;
using Shopee.NET.Webhooks;
using Xunit;

namespace Shopee.NET.Tests.Unit;

public class WebhookProcessorTests
{
    private WebhookProcessor CreateProcessor(string partnerKey = "secret")
    {
        var options = Options.Create(new ShopeeClientOptions
        {
            PartnerId = 1,
            PartnerKey = partnerKey
        });
        var signer = new SignatureGenerator(options);
        return new WebhookProcessor(signer);
    }

    [Fact]
    public void VerifySignature_ValidSignature_ReturnsTrue()
    {
        // Arrange
        var options = Options.Create(new ShopeeClientOptions
        {
            PartnerId = 1,
            PartnerKey = "secret"
        });
        var signer = new SignatureGenerator(options);
        var processor = new WebhookProcessor(signer);

        var payload = "{\"code\":3,\"shop_id\":123}";
        var webhookUrl = "https://example.com/webhook";
        var validSignature = signer.GenerateWebhookSignature(webhookUrl, payload);

        // Act
        var result = processor.VerifySignature(webhookUrl, payload, validSignature);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifySignature_InvalidSignature_ReturnsFalse()
    {
        // Arrange
        var processor = CreateProcessor();
        var payload = "{\"code\":3,\"shop_id\":123}";
        var webhookUrl = "https://example.com/webhook";

        // Act
        var result = processor.VerifySignature(webhookUrl, payload, "invalid-signature");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifySignature_NullPayload_ReturnsFalse()
    {
        // Arrange
        var processor = CreateProcessor();

        // Act
        var result = processor.VerifySignature("https://example.com/webhook", null!, "some-sig");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifySignature_NullSignature_ReturnsFalse()
    {
        // Arrange
        var processor = CreateProcessor();

        // Act
        var result = processor.VerifySignature("https://example.com/webhook", "{}", null!);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Parse_ValidPayload_ReturnsWebhookPayload()
    {
        // Arrange
        var processor = CreateProcessor();
        var payload = "{\"code\":3,\"shop_id\":123,\"timestamp\":1640000000}";

        // Act
        var result = processor.Parse(payload);

        // Assert
        Assert.Equal(3, result.Code);
        Assert.Equal(123, result.ShopId);
        Assert.Equal(1640000000, result.Timestamp);
        Assert.Equal(WebhookEventType.OrderStatusUpdate, result.EventType);
    }

    [Fact]
    public void Parse_InvalidJson_ThrowsShopeeException()
    {
        // Arrange
        var processor = CreateProcessor();

        // Act & Assert
        Assert.Throws<ShopeeException>(() => processor.Parse("not-json"));
    }

    [Fact]
    public void Parse_ThrowsOnNullPayload()
    {
        // Arrange
        var processor = CreateProcessor();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => processor.Parse(null!));
    }

    [Fact]
    public void ParseAndVerify_ValidSignature_ReturnsPayload()
    {
        // Arrange
        var options = Options.Create(new ShopeeClientOptions
        {
            PartnerId = 1,
            PartnerKey = "secret"
        });
        var signer = new SignatureGenerator(options);
        var processor = new WebhookProcessor(signer);

        var payload = "{\"code\":3,\"shop_id\":123,\"timestamp\":1640000000}";
        var webhookUrl = "https://example.com/webhook";
        var validSignature = signer.GenerateWebhookSignature(webhookUrl, payload);

        // Act
        var result = processor.ParseAndVerify(webhookUrl, payload, validSignature);

        // Assert
        Assert.Equal(3, result.Code);
        Assert.Equal(123, result.ShopId);
    }

    [Fact]
    public void ParseAndVerify_InvalidSignature_ThrowsShopeeAuthException()
    {
        // Arrange
        var processor = CreateProcessor();
        var payload = "{\"code\":3,\"shop_id\":123}";
        var webhookUrl = "https://example.com/webhook";

        // Act & Assert
        Assert.Throws<ShopeeAuthException>(() => processor.ParseAndVerify(webhookUrl, payload, "invalid"));
    }

    [Fact]
    public void GetData_WithValidData_ReturnsDeserializedData()
    {
        // Arrange
        var processor = CreateProcessor();
        var payload = processor.Parse("{\"code\":3,\"shop_id\":123,\"data\":{\"ordersn\":\"ABC123\",\"status\":\"SHIPPED\"}}");

        // Act
        var data = processor.GetData<OrderStatusUpdateData>(payload);

        // Assert
        Assert.NotNull(data);
        Assert.Equal("ABC123", data.OrderSn);
        Assert.Equal("SHIPPED", data.Status);
    }

    [Fact]
    public void GetData_WithNullData_ReturnsNull()
    {
        // Arrange
        var processor = CreateProcessor();
        var payload = processor.Parse("{\"code\":3,\"shop_id\":123}");

        // Act
        var data = processor.GetData<OrderStatusUpdateData>(payload);

        // Assert
        Assert.Null(data);
    }

    [Fact]
    public void WebhookPayload_EventType_ReturnsCorrectType()
    {
        // Arrange
        var processor = CreateProcessor();

        // Act & Assert
        Assert.Equal(WebhookEventType.ShopAuthorization, processor.Parse("{\"code\":1}").EventType);
        Assert.Equal(WebhookEventType.ShopDeauthorization, processor.Parse("{\"code\":2}").EventType);
        Assert.Equal(WebhookEventType.OrderStatusUpdate, processor.Parse("{\"code\":3}").EventType);
        Assert.Equal(WebhookEventType.OrderTrackingUpdate, processor.Parse("{\"code\":4}").EventType);
        Assert.Equal(WebhookEventType.Unknown, processor.Parse("{\"code\":999}").EventType);
    }
}
