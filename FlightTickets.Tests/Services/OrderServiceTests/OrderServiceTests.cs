using Bogus;
using FlightTickets.Models.DTOs;
using FlightTickets.OrderAPI.Services;

namespace FlightTickets.Tests.Services.OrderServiceTests
{
    public class OrderServiceTests
    {
        private Faker _faker = new Faker("pt_BR");
        private readonly TicketService _ticketService;
        [Fact]

        public void CreateTicketAndTestValidation()
        {
            var request = new TicketRequestDTO
            {
                PassengerName = _faker.Name.FullName(),
                FlightNumber = _faker.Random.AlphaNumeric(6).ToUpper(),
                SeatNumber = $"{_faker.Random.Int(1, 30)}{_faker.Random.Char('A', 'F')}",
                Price = _faker.Finance.Amount(100, 5000)
            };

            var response = _ticketService.CreateTicketAsync(request);

            Assert.NotNull(response);

            Assert.Equal(request.PassengerName, response.pas);
            Assert.Equal(request.FlightNumber, response.FlightNumber);
            Assert.Equal(request.SeatNumber, response.SeatNumber);
            Assert.Equal(request.Price, response.Price);
        }
    }
}
