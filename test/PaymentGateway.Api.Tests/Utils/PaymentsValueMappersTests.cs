using PaymentGateway.Api.Models;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Utils;

namespace PaymentGateway.Api.Tests.Utils;

public class PaymentsValueMappersTests
{
    [Theory]
    [InlineData(1, 2025, "01/2025")]
    [InlineData(12, 2099, "12/2099")]
    public void ToExpiryDateString_HappyCase_ShouldFormatCorrectly(int month, int year, string expected)
    {
        // Act
        var result = PaymentsValueMappers.ToExpiryDateString(month, year);

        // Assert
        Assert.Equal(expected, result);
    }


    [Theory]
    [InlineData("4242424242424241", "4241")] // 16-digit card
    [InlineData("12345678901234", "1234")] // Minimum length (14 digits)
    [InlineData("1234567890123456789", "6789")] // Maximum length (19 digits)
    public void ExtractCardNumberLastFour_HappyAndEdgeCases_ShouldReturnLastFour(string cardNumber, string expected)
    {
        // Act
        var result = PaymentsValueMappers.ExtractCardNumberLastFour(cardNumber);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1234567890123")] // Too short (13 digits)
    [InlineData("12345678901234567890")] // Too long (20 digits)
    public void ExtractCardNumberLastFour_InvalidLength_ShouldThrowArgumentException(string cardNumber)
    {
        // Act
        var exception = Record.Exception(() => PaymentsValueMappers.ExtractCardNumberLastFour(cardNumber));

        // Assert
        Assert.NotNull(exception);
        Assert.IsType<ArgumentException>(exception);
        Assert.Contains("card number", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ExtractPaymentStatus_AuthorizedResponse_ShouldReturnAuthorized()
    {
        // Arrange
        var bankResponse = new AcquiringBankClient.ProcessPaymentSuccessResponse { IsAuthorized = true };

        // Act
        var result = PaymentsValueMappers.ExtractPaymentStatus(bankResponse);

        // Assert
        Assert.Equal(PaymentStatus.Authorized, result);
    }

    [Fact]
    public void ExtractPaymentStatus_DeclinedResponse_ShouldReturnDeclined()
    {
        // Arrange
        var bankResponse = new AcquiringBankClient.ProcessPaymentSuccessResponse { IsAuthorized = false };

        // Act
        var result = PaymentsValueMappers.ExtractPaymentStatus(bankResponse);

        // Assert
        Assert.Equal(PaymentStatus.Declined, result);
    }

    [Fact]
    public void ExtractPaymentStatus_NullResponse_ShouldReturnRejected()
    {
        // Arrange
        AcquiringBankClient.ProcessPaymentSuccessResponse? bankResponse = null;

        // Act
        var result = PaymentsValueMappers.ExtractPaymentStatus(bankResponse);

        // Assert
        Assert.Equal(PaymentStatus.Rejected, result);
    }

    [Theory]
    [InlineData(1000, "GBP", "10.00 GBP")] // GBP integer amount
    [InlineData(1050, "USD", "10.50 USD")] // USD non-integer amount
    [InlineData(99, "GBP", "0.99 GBP")] // Amount with leading zero
    public void FormatCurrency_SupportedCurrencies_ShouldFormatCorrectly(int amount, string currency, string expected)
    {
        // Act
        var result = PaymentsValueMappers.FormatCurrency(amount, currency);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void FormatCurrency_UnsupportedCurrency_ShouldThrowArgumentException()
    {
        // Arrange
        var amount = 1000;
        var currency = "JPY";

        // Act
        var exception = Record.Exception(() => PaymentsValueMappers.FormatCurrency(amount, currency));

        // Assert
        Assert.NotNull(exception);
        Assert.IsType<ArgumentException>(exception);
        Assert.Contains("currency code", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}