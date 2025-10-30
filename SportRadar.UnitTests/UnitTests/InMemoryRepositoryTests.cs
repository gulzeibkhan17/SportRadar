using SportRadar.Application.Services;
using SportRadar.Domain.Entities;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class InMemoryRepositoryTests
    {
        [Fact]
        public async Task ClearAsync_ShouldRemoveAllItems()
        {
            var repo = new InMemoryRepository<Bet>();
            await repo.AddAsync(new Bet(1, 10, 2, "C", "E", "M", "S"));
            await repo.ClearAsync();
            var all = await repo.GetAllAsync();
            Assert.Empty(all);
        }
    }
}
