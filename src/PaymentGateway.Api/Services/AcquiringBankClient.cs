using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Services;

public class AcquiringBankClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AcquiringBankClient> _logger;

    private static readonly string BaseUrl = "http://localhost:8080"; // Note: this would be DI injected config

    public AcquiringBankClient(IHttpClientFactory httpClientFactory, ILogger<AcquiringBankClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("AcquiringBankClient");
        _logger = logger;
    }

    public async Task<BankProcessPaymentSuccessResponse?> ProcessAsync(BankProcessPaymentRequest validatedPayload, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/payments", validatedPayload, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var errorResponse = await ExtractErrorResponse(response, cancellationToken);
            _logger.LogError("Failed to process payment with acquiring bank, error message = {}", errorResponse?.ErrorMessage);
            return null;
        }

        return await ExtractSuccessResponse(response, cancellationToken);
    }

    private async Task<BankProcessPaymentSuccessResponse?> ExtractSuccessResponse(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<BankProcessPaymentSuccessResponse>(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract payment processing success response from acquiring bank");
            return null;
        }
    }
    private async Task<BankProcessPaymentErrorResponse?> ExtractErrorResponse(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<BankProcessPaymentErrorResponse>(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract payment processing error response from acquiring bank");
            return null;
        }
    }

}

// TODO: extract api model classes?
public class BankProcessPaymentRequest
{
    [JsonPropertyName("card_number")]
    public required string CardNumber { get; set; }

    [JsonPropertyName("expiry_date")]
    public required string ExpiryDate { get; set; }

    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("cvv")]
    public required string Cvv { get; set; }
}

public class BankProcessPaymentSuccessResponse
{
    [JsonPropertyName("authorized")]
    public bool IsAuthorized { get; set; }

    [JsonPropertyName("authorization_code")]
    public required string AuthorizationCode { get; set; }
}

public class BankProcessPaymentErrorResponse
{
    [JsonPropertyName("error_message")]
    public required string ErrorMessage { get; set; }
}
