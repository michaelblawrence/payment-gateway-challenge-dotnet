using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Tests.Models.Requests;

public class PostPaymentRequestTests
{
    [Fact]
    public void ValidRequest_ShouldPassValidation()
    {
        // Arrange
        var request = GetValidRequest();

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.True(isValid, "Valid request");
        Assert.Empty(validationResults);
    }

    [Theory]
    [InlineData("1234567890123", "Too short (13 chars)")]
    [InlineData("12345678901234567890", "Too long (20 chars)")]
    [InlineData("123A456789012345", "Contains non-numeric chars")]
    [InlineData(null, "Required field test")]
    [InlineData("", "Empty string")]
    public void CardNumber_InvalidFormatOrLength_ShouldFailValidation(string cardNumber, string reason)
    {
        // Arrange
        var request = GetValidRequest();
        request.CardNumber = cardNumber;

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.False(isValid, reason);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PostPaymentRequest.CardNumber)));
    }

    [Theory]
    [InlineData(0, "Below valid month range")]
    [InlineData(13, "Above valid month range")]
    public void ExpiryMonth_OutOfRange_ShouldFailValidation(int month, string reason)
    {
        // Arrange
        var request = GetValidRequest();
        request.ExpiryMonth = month;

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.False(isValid, reason);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PostPaymentRequest.ExpiryMonth)));
    }

    [Theory]
    [InlineData(1969, "Below expected card expiry year range (sane defaults)")]
    [InlineData(2101, "Above expected card expiry year range (sane defaults)")]
    public void ExpiryYear_OutOfRange_ShouldFailValidation(int year, string reason)
    {
        // Arrange
        var request = GetValidRequest();
        request.ExpiryYear = year;

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.False(isValid, reason);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PostPaymentRequest.ExpiryYear)));
    }


    [Theory]
    [InlineData("ABC", "Unknown variant")]
    [InlineData("gbp", "Case sensitive match")]
    [InlineData(null, "Required field")]
    public void Currency_InvalidCode_ShouldFailValidation(string currency, string reason)
    {
        // Arrange
        var request = GetValidRequest();
        request.Currency = currency;

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.False(isValid, reason);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PostPaymentRequest.Currency)));
    }

    [Theory]
    [InlineData(0, "Zero amount")]
    [InlineData(0, "Negative amount")]
    [InlineData(100_000 * 100 + 1, "Above maximum range")]
    public void Amount_OutOfRange_ShouldFailValidation(int amount, string reason)
    {
        // Arrange
        var request = GetValidRequest();
        request.Amount = amount;

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.False(isValid, reason);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PostPaymentRequest.Amount)));
    }

    [Theory]
    [InlineData("12", "Too short (2 chars)")]
    [InlineData("12345", "Too long (5 chars)")]
    [InlineData("12A", "Contains non-numeric")]
    [InlineData(null, "Required field")]
    public void Cvv_InvalidFormatOrLength_ShouldFailValidation(string cvv, string reason)
    {
        // Arrange
        var request = GetValidRequest();
        request.Cvv = cvv;

        // Act
        var isValid = TryValidateModel(request, out var validationResults);

        // Assert
        Assert.False(isValid, reason);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PostPaymentRequest.Cvv)));
    }

    private static PostPaymentRequest GetValidRequest()
    {
        return new()
        {
            CardNumber = "4242424242424242",
            ExpiryMonth = 12,
            ExpiryYear = 2030,
            Currency = "GBP",
            Amount = 1000, // £10.00
            Cvv = "123"
        };
    }

    private static bool TryValidateModel(object model, out List<ValidationResult> validationResults)
    {
        validationResults = [];
        var ctx = new ValidationContext(model, null, null);
        return Validator.TryValidateObject(model, ctx, validationResults, validateAllProperties: true);
    }
}