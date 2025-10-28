using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Utils;

namespace PaymentGateway.Api.Services;

public class PaymentsService
{
    private readonly PaymentsRepository _paymentsRepository;
    private readonly AcquiringBankClient _acquiringBankClient;
    private readonly ILogger _logger;

    public PaymentsService(PaymentsRepository paymentsRepository, AcquiringBankClient acquiringBankClient, ILogger<PaymentsService> logger)
    {
        _paymentsRepository = paymentsRepository;
        _acquiringBankClient = acquiringBankClient;
        _logger = logger;

    }

    public async Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest validatedPayload)
    {
        var requestId = Guid.NewGuid();
        var bankRequest = new AcquiringBankClient.ProcessPaymentRequest()
        {
            CardNumber = validatedPayload.CardNumber,
            ExpiryDate = PaymentsValueMappers.ToExpiryDateString(validatedPayload.ExpiryMonth, validatedPayload.ExpiryYear),
            Currency = validatedPayload.Currency,
            Amount = validatedPayload.Amount,
            Cvv = validatedPayload.Cvv,
        };

        _logger.LogInformation("Requesting payment processing (ID={}, Amount={})",
            requestId, PaymentsValueMappers.FormatCurrency(validatedPayload.Amount, validatedPayload.Currency));

        var bankResponse = await _acquiringBankClient.ProcessAsync(bankRequest);

        var response = new PostPaymentResponse()
        {
            Id = requestId,
            Status = PaymentsValueMappers.ExtractPaymentStatus(bankResponse),
            CardNumberLastFour = PaymentsValueMappers.ExtractCardNumberLastFour(validatedPayload.CardNumber),
            ExpiryMonth = validatedPayload.ExpiryMonth,
            ExpiryYear = validatedPayload.ExpiryYear,
            Currency = validatedPayload.Currency,
            Amount = validatedPayload.Amount,
        };

        _paymentsRepository.Add(response);

        _logger.LogInformation("Processed payment request with status={} (ID={}, Amount={})",
            response.Status, requestId, PaymentsValueMappers.FormatCurrency(response.Amount, response.Currency));

        return response;
    }
}
