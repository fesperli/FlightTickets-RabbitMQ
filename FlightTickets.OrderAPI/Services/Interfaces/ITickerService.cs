using FlightTickets.Models.DTOs;

namespace FlightTickets.OrderAPI.Services.Interfaces
{
    public interface ITickerService
    {
        Task<TicketResponseDTO> CreateTicketAsync(TicketRequestDTO ticketRequest);
    }
}
