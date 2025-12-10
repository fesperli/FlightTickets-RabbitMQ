using FlightTickets.PaymentAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlightTickets.PaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly ILogger<PaymentController> _logger;
        private readonly IPaymentService _paymentService;

        public PaymentController(ILogger<PaymentController> logger, IPaymentService paymentService)
        {
            _logger = logger;
            _paymentService = paymentService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                _logger.LogInformation("Processing ticket request");
                await _paymentService.GetTicketsFromQueueAsync();
                return Ok("Ticket request processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing ticket request");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing the ticket request.");
            }
        }
    }
}
