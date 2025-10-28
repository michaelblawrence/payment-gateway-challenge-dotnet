using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests.Controllers;

public class PaymentsControllerTests
{
    private readonly Random _random = new();

    private const string CardNumberPrefix = "424242424242";

    private const string AuthorizedCardNumberLastFour = "4241";
    private const string AuthorizedCardNumber = CardNumberPrefix + AuthorizedCardNumberLastFour;

    private const string DeclinedCardNumberLastFour = "4242";
    private const string DeclinedCardNumber = CardNumberPrefix + DeclinedCardNumberLastFour;

    private const string ServiceErrorLastFour = "4240";
    private const string ServiceErrorCardNumber = CardNumberPrefix + ServiceErrorLastFour;

    [Fact]
    public async Task GetPayment_ValidRequest_ShouldRetrievesPayment()
    {
        // Arrange
        var payment = new PostPaymentResponse
        {
            Id = Guid.NewGuid(),
            ExpiryYear = _random.Next(2026, 2030),
            ExpiryMonth = _random.Next(1, 12),
            Amount = _random.Next(1, 10000),
            CardNumberLastFour = _random.Next(1111, 9999).ToString(),
            Currency = "GBP"
        };
        var client = CreateTestServer(paymentsRepository =>
            paymentsRepository.Add(payment));

        // Act
        var response = await client.GetAsync($"/api/payments/{payment.Id}");
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(paymentResponse);
    }


    [Fact]
    public async Task GetPayment_NotFound_ShouldReturn404()
    {
        // Arrange
        var client = CreateTestServer();

        // Act
        var response = await client.GetAsync($"/api/payments/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ProcessPayment_ValidAndAuthorized_ShouldReturn200OKAndAuthorizedStatus()
    {
        // Arrange
        var client = CreateTestServer();
        var request = GetValidPaymentRequest(AuthorizedCardNumber);

        // Act
        var response = await client.PostAsJsonAsync("/api/payments/process", request);
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(paymentResponse);
        Assert.Equal(PaymentStatus.Authorized, paymentResponse?.Status);
        Assert.Equal(AuthorizedCardNumberLastFour, paymentResponse?.CardNumberLastFour);
    }

    [Fact]
    public async Task ProcessPayment_InvalidCVV_ShouldReturn400BadRequest()
    {
        // Arrange
        var client = CreateTestServer();
        var invalidRequest = GetValidPaymentRequest();
        invalidRequest.Cvv = "0";

        // Act
        var response = await client.PostAsJsonAsync("/api/payments/process", invalidRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Invalid card CVV code", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ProcessPayment_ExpiredCard_ShouldReturn400BadRequest()
    {
        // Arrange
        var client = CreateTestServer();
        var expiredRequest = GetValidPaymentRequest();
        expiredRequest.ExpiryYear = DateTime.Today.Year - 1;

        // Act
        var response = await client.PostAsJsonAsync("/api/payments/process", expiredRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Expired card", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ProcessPayment_ValidButDeclined_ShouldReturn200OKAndDeclinedStatus()
    {
        // Arrange
        var request = GetValidPaymentRequest(DeclinedCardNumber);
        var client = CreateTestServer();

        // Act
        var response = await client.PostAsJsonAsync("/api/payments/process", request);
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(paymentResponse);
        Assert.Equal(PaymentStatus.Declined, paymentResponse?.Status);
        Assert.Equal(DeclinedCardNumberLastFour, paymentResponse?.CardNumberLastFour);
    }

    [Fact]
    public async Task ProcessPayment_AcquiringBankError_ShouldMapToDeclinedStatusOrInternalError()
    {
        // Arrange
        var request = GetValidPaymentRequest(ServiceErrorCardNumber);
        var client = CreateTestServer();

        // Act
        var response = await client.PostAsJsonAsync("/api/payments/process", request);
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(paymentResponse);
        Assert.Equal(PaymentStatus.Rejected, paymentResponse?.Status); // no explicit "Declined" response from the server, in this case we map to Rejected
        Assert.Equal(ServiceErrorLastFour, paymentResponse?.CardNumberLastFour);
    }

    private static PostPaymentRequest GetValidPaymentRequest(string? cardNumber = null)
    {
        return new()
        {
            CardNumber = cardNumber ?? AuthorizedCardNumber,
            ExpiryMonth = 1,
            ExpiryYear = 2099, // year should be in the future
            Currency = "GBP",
            Amount = 1000,
            Cvv = "123"
        };
    }

    private static HttpClient CreateTestServer(Action<PaymentsRepository>? configureRepoFn = null)
    {
        var paymentsRepository = new PaymentsRepository();
        if (configureRepoFn is not null) configureRepoFn(paymentsRepository);

        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var factory = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services
                .AddSingleton<PaymentsService>()
                .AddSingleton<AcquiringBankClient>() // we could mock this here, but these tests are more useful asserting against the bank simulator
                .AddSingleton(paymentsRepository)));

        return factory.CreateClient();
    }
}