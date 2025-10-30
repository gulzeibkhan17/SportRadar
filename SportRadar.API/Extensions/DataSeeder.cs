using SportRadar.Application.Interfaces;
using SportRadar.Application.Requests;

namespace SportRadar.API.Extensions
{
    public static class DataSeeder
    {
        public static async Task SeedInitialBetsAsync(this IServiceProvider provider)
        {
            var betService = provider.GetRequiredService<IBetProcessorService>();
            var random = new Random();

            var clients = new[] { "John", "Anna", "Luis", "Sara", "Omar", "Maria", "Ali", "Tom", "Lea", "Chen" };
            var markets = new[] { "MatchWinner", "TotalGoals", "Handicap", "FirstHalf" };
            var eventsList = new[] { "Game1", "Game2", "Game3", "Game4", "Game5" };

            for (int i = 1; i <= 100; i++)
            {
                var request = new AddBetRequest
                {
                    Id = i,
                    Amount = Math.Round(random.NextDouble() * 90 + 10, 2),
                    Odds = Math.Round(random.NextDouble() * 3 + 1.2, 2),
                    Client = clients[random.Next(clients.Length)],
                    Event = eventsList[random.Next(eventsList.Length)],
                    Market = markets[random.Next(markets.Length)],
                    Selection = random.Next(2) == 0 ? "Home" : "Away"
                };

                await betService.AddBetAsync(request);
            }
        }
    }

}
