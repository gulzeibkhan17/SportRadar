using SportRadar.Application.Requests;
using SportRadar.Application.Services;
using SportRadar.Domain.Entities;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class BetProcessorServiceTests
    {
        [Fact]
        public async Task AddBet_ShouldAppearInSummary()
        {
            // Arrange
            var repo = new InMemoryRepository<Bet>();
            var service = new BetProcessorService(repo);

            // Act
            await service.AddBetAsync(new AddBetRequest
            {
                Id = 1,
                Amount = 50,
                Odds = 2,
                Client = "ClientA",
                Event = "E1",
                Market = "M1",
                Selection = "S1"
            });

            await Task.Delay(120); 
            var summary = await service.GetSummaryAsync();

            // Assert
            Assert.True(summary.TotalBets > 0);
            Assert.True(summary.TotalAmount >= 50);
        }

        [Fact]
        public async Task ShutdownAsync_ShouldCancelAndReturnSummary()
        {
            // Arrange
            var repo = new InMemoryRepository<Bet>();
            var service = new BetProcessorService(repo);

            // Act
            await service.AddBetAsync(new AddBetRequest
            {
                Id = 2,
                Amount = 10,
                Odds = 2,
                Client = "ClientB",
                Event = "E2",
                Market = "M2",
                Selection = "S2"
            });

            await Task.Delay(60);
            await service.ShutdownAsync();
            var summary = await service.GetSummaryAsync();

            // Assert
            Assert.NotNull(summary);
            Assert.True(summary.TotalBets >= 1);
        }

        [Fact]
        public async Task ProcessLoop_ShouldHandleEmptyQueueGracefully()
        {
            // Arrange
            var repo = new InMemoryRepository<Bet>();
            var service = new BetProcessorService(repo);

            // Act
            await Task.Delay(60); 
            var summary = await service.GetSummaryAsync();

            // Assert
            Assert.NotNull(summary);
            Assert.Equal(0, summary.TotalBets);
        }
    }

}
