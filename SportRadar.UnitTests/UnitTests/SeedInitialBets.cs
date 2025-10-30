using Microsoft.Extensions.DependencyInjection;
using SportRadar.API.Extensions;
using SportRadar.Application.Interfaces;
using SportRadar.Application.Responses;
using SportRadar.Application.Services;
using SportRadar.Domain.Entities;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class SeedInitialBets
    {
        [Fact]
        public async Task SeedInitialBets_ShouldAdd100Bets()
        {
            // Arrange
            var repo = new InMemoryRepository<Bet>();
            var service = new BetProcessorService(repo);

            var provider = new ServiceCollection()
                .AddSingleton<IBetProcessorService>(service)
                .BuildServiceProvider();

            // Act
            await provider.SeedInitialBetsAsync();

           
            BetSummaryResponse summary = new();

            for (int i = 0; i < 50; i++)
            {
                summary = await service.GetSummaryAsync();
                if (summary.TotalBets >= 100)
                    break;

                await Task.Delay(200); 
            }

            // Assert
            Assert.Equal(100, summary.TotalBets);
            Assert.True(summary.TotalAmount > 0);
        }

    }
}
