using SportRadar.Domain.Enums;

namespace SportRadar.Domain.Entities
{
    public class Bet
    {
        public int Id { get; private set; }
        public double Amount { get; private set; }
        public double Odds { get; private set; }
        public string Client { get; private set; } = string.Empty;
        public string Event { get; private set; } = string.Empty;
        public string Market { get; private set; } = string.Empty;
        public string Selection { get; private set; } = string.Empty;
        public BetStatus Status { get; private set; }

        public Bet(int id, double amount, double odds, string client,
                   string @event, string market, string selection)
        {
            Id = id; Amount = amount; Odds = odds;
            Client = client; Event = @event; Market = market; Selection = selection;
            Status = BetStatus.Open;
        }

        public void UpdateStatus(BetStatus newStatus)
        {
            if (Status == BetStatus.Open &&
                (newStatus == BetStatus.Winner || newStatus == BetStatus.Loser || newStatus == BetStatus.Void))
                Status = newStatus;
            else Status = BetStatus.Review;
        }

        public double CalculateResult() => Status switch
        {
            BetStatus.Winner => (Odds - 1) * Amount,
            BetStatus.Loser => -Amount,
            BetStatus.Void => 0,
            _ => 0
        };
    }
}
