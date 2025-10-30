using SportRadar.Domain.Entities;
using SportRadar.Domain.Enums;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class BetTests
    {
        [Fact]
        public void ValidTransition_ShouldUpdateStatus()
        {
            var bet = new Bet(1, 100, 2, "C1", "E1", "M1", "S1");
            bet.UpdateStatus(BetStatus.Winner);
            Assert.Equal(BetStatus.Winner, bet.Status);
        }

        [Fact]
        public void InvalidTransition_ShouldMarkReview()
        {
            var bet = new Bet(1, 100, 2, "C1", "E1", "M1", "S1");
            bet.UpdateStatus(BetStatus.Winner);
            bet.UpdateStatus(BetStatus.Loser);
            Assert.Equal(BetStatus.Review, bet.Status);
        }
        [Fact]
        public void OpenToVoid_ShouldStayVoid()
        {
            var bet = new Bet(1, 100, 2, "ClientX", "Event", "Market", "Sel");
            bet.UpdateStatus(BetStatus.Void);
            Assert.Equal(BetStatus.Void, bet.Status);
        }

        [Fact]
        public void CalculateResult_ShouldReturnZero_ForReview()
        {
            var bet = new Bet(1, 100, 2, "ClientX", "Event", "Market", "Sel");
            bet.UpdateStatus(BetStatus.Review); 
            Assert.Equal(0, bet.CalculateResult());
        }

    }
}
