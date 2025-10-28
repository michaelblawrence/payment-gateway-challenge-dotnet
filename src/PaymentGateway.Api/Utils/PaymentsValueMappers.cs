using PaymentGateway.Api.Models;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Utils;

public static class PaymentsValueMappers
{
    public static string ToExpiryDateString(int expiryMonth, int expiryYear)
    {
        return $"{expiryMonth:00}/{expiryYear}";
    }

    public static string ExtractCardNumberLastFour(string cardNumber)
    {
        if (cardNumber.Length < 14 || cardNumber.Length > 19)
            throw new ArgumentException("Unexpected card number format, expected full card number (14-19 digits)", nameof(cardNumber));

        var lastFour = cardNumber.AsSpan(^4..);
        return lastFour.ToString();
    }

    public static PaymentStatus ExtractPaymentStatus(AcquiringBankClient.ProcessPaymentSuccessResponse? response)
    {
        if (response is null)
            return PaymentStatus.Rejected;

        return response.IsAuthorized ? PaymentStatus.Authorized : PaymentStatus.Declined;
    }

    public static string FormatCurrency(int amount, string currency)
    {
        return currency switch
        {
            "GBP" or "USD" or "EUR" => $"{(decimal)amount / 100:F2} {currency}",
            _ => throw new ArgumentException("Unexpected currency code", nameof(currency)),
        };
    }
}