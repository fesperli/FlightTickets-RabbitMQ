using FlightTickets.ConsumerAPI.Repository.Interfaces;
using FlightTickets.ConsumerAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlightTickets.ConsumerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsumerController : ControllerBase
    {
        private readonly ILogger<ConsumerController> _logger;
        private readonly IConsumerService _consumerService;

        public ConsumerController(ILogger<ConsumerController> logger,
                                  IConsumerService consumerService)

        {
            _logger = logger;
            _consumerService = consumerService;
        }

        [HttpPost]
        public async Task<IActionResult> TicketSaveDatabase()
        {
            try
            {
                _logger.LogInformation("Reading tickets from queues! process started.");
                await _consumerService.GetTicketsFromQueuesAsync();
                _logger.LogInformation("TicketSaveDatabase process completed successfully.");
                return Ok("Ticket saved to database successfully.");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while saving ticket to database.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }


        }
    }
}
