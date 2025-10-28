using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PaymentGateway.Api.Models.Requests;

public class PostPaymentRequest
{
    [Required]
    [RegularExpression("^\\d{14,19}$", ErrorMessage = "Invalid card number")]
    [DefaultValue("4242424242424242")]
    public required string CardNumber { get; set; }

    [Required]
    [Range(1, 12, ErrorMessage = "Invalid card expiry date (month should be from 1 (Jan) to 12 (Dec))")]
    public int ExpiryMonth { get; set; }

    [Required]
    [Range(1970, 2100, ErrorMessage = "Invalid card expiry year (year should be in YYYY form, e.g. 2025)")]
    [DefaultValue("2025")]
    public int ExpiryYear { get; set; }

    [Required]
    [AllowedValues("GBP", "USD", "EUR", ErrorMessage = "Invalid currency code (allowed values: GBP, USD, EUR)")]
    [DefaultValue("GBP")]
    public required string Currency { get; set; }

    [Required]
    [Range(1, 100 * 100_000, ErrorMessage = "Invalid currency amount (should be an integer representing the minor units, e.g. 1000¢ (=$10))")]
    public int Amount { get; set; }

    [Required]
    [RegularExpression("^\\d{3,4}$", ErrorMessage = "Invalid card CVV code (should be three digits)")]
    public required string Cvv { get; set; }
}