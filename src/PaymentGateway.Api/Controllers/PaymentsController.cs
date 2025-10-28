using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : Controller
{
    private readonly PaymentsService _paymentsService;
    private readonly PaymentsRepository _paymentsRepository;

    public PaymentsController(PaymentsService paymentsService, PaymentsRepository paymentsRepository)
    {
        _paymentsService = paymentsService;
        _paymentsRepository = paymentsRepository;

    }

    [HttpGet("{id:guid}")]
    public ActionResult<PostPaymentResponse> GetPayment(Guid id)
    {
        var payment = _paymentsRepository.Get(id);
        if (payment is null) return new NotFoundObjectResult(null);

        return new OkObjectResult(payment);
    }

    [HttpPost("process")]
    public async Task<ActionResult<PostPaymentResponse>> ProcessPaymentAsync(PostPaymentRequest payload)
    {
        var expiry = new DateTime(payload.ExpiryYear, payload.ExpiryMonth, 1); // assumes card expires on 1st day of the month
        if (expiry < DateTime.Today) return new BadRequestObjectResult("Expired card"); // TODO: check error response

        var response = await _paymentsService.ProcessPaymentAsync(payload);
        return new OkObjectResult(response);
    }
}
