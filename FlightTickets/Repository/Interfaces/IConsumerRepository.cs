using FlightTickets.Models.Models;

namespace FlightTickets.ConsumerAPI.Repository.Interfaces
{
    public interface IConsumerRepository
    {
        public Task SaveApprovedTicketsAsync(Ticket ticket);
        public Task SaveDeniedTicketsAsync(Ticket ticket);
    }
}
