using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests.Controllers;

public class PaymentsControllerTests
{
    private readonly Random _random = new();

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

    private static HttpClient CreateTestServer(Action<PaymentsRepository>? configureRepoFn = null)
    {
        var paymentsRepository = new PaymentsRepository();
        if (configureRepoFn is not null) configureRepoFn(paymentsRepository);

        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var factory = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services
                .AddSingleton(paymentsRepository)));

        return factory.CreateClient();
    }
}