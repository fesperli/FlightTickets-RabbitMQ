using FlightTickets.Models.Models;

namespace FlightTickets.ConsumerAPI.Services.Interfaces
{
    public interface IConsumerService
    {
        Task GetTicketsFromQueuesAsync();
        Task SaveAprovedTicketsToCollectionAsync(Ticket ticket);
        Task SaveDeniedTicketsToCollectionAsync(Ticket ticket);
    }
}
