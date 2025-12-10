using FlightTickets.Models.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FlightTickets.ConsumerAPI.Data
{
    public class ConnectionDB
    {
        public readonly IMongoCollection<Ticket> TicketAprovedCollection;
        public readonly IMongoCollection<Ticket> TicketDeniedCollection;

        public ConnectionDB(IOptions<MongoDBSettings> mongoDbSettings)
        {
            MongoClient client = new MongoClient(mongoDbSettings.Value.ConnectionURI);
            IMongoDatabase database = client.GetDatabase(mongoDbSettings.Value.DatabaseName);
            TicketAprovedCollection = database.GetCollection<Ticket>(mongoDbSettings.Value.TicketApprovedCollection);
            TicketDeniedCollection = database.GetCollection<Ticket>(mongoDbSettings.Value.TicketDeniedCollection);
        }

        public IMongoCollection<Ticket> GetMongoApprovedCollection()
        {
            return TicketAprovedCollection;
        }
        public IMongoCollection<Ticket> GetMongoDeniedCollection()
        {
            return TicketDeniedCollection;
        }
    }
}
