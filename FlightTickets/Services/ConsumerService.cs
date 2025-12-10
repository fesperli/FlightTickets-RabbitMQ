using FlightTickets.ConsumerAPI.Repository.Interfaces;
using FlightTickets.ConsumerAPI.Services.Interfaces;
using FlightTickets.Models.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace FlightTickets.ConsumerAPI.Services
{
    public class ConsumerService : IConsumerService
    {
        private readonly ILogger<ConsumerService> _logger;
        private readonly IConsumerRepository _consumerRepository;

        public ConsumerService(ILogger<ConsumerService> logger,
                               IConsumerRepository consumerRepository)
        {
            _logger = logger;
            _consumerRepository = consumerRepository;
        }


        public async Task GetTicketsFromQueuesAsync()
        {
            try
            {
                var factory = new ConnectionFactory() { HostName = "localhost" };

                using var connection = await factory.CreateConnectionAsync();

                using var channel = await connection.CreateChannelAsync();

                await channel.QueueDeclareAsync(queue: "TicketsApproved",
                                             durable: false,
                                             exclusive: false,
                                             autoDelete: false,
                                             arguments: null);

                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var ticket = JsonSerializer.Deserialize<Ticket>(message);

                    await SaveAprovedTicketsToCollectionAsync(ticket);
                };

                await channel.BasicConsumeAsync(queue: "TicketsApproved",
                                             autoAck: true,
                                             consumer: consumer);

                await channel.QueueDeclareAsync(queue: "TicketsDenied",
                                            durable: false,
                                            exclusive: false,
                                            autoDelete: false,
                                            arguments: null);

                consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var ticket = JsonSerializer.Deserialize<Ticket>(message);

                    await SaveDeniedTicketsToCollectionAsync(ticket);
                };
                await channel.BasicConsumeAsync(queue: "TicketsDenied",
                                             autoAck: true,
                                             consumer: consumer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while processing tickets from queues.");
            }
        }

        public async Task SaveAprovedTicketsToCollectionAsync(Ticket ticket)
        {
            try
            {
                await _consumerRepository.SaveApprovedTicketsAsync(ticket);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while saving approved ticket to collection.");
            }
        }

        public async Task SaveDeniedTicketsToCollectionAsync(Ticket ticket)
        {
            try
            {
                await _consumerRepository.SaveDeniedTicketsAsync(ticket);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while saving denied ticket to collection.");
            }
        }
    }
}
