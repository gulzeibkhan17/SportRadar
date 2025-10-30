namespace SportRadar.Application.Responses
{
    public class BetSummaryResponse
    {
        public int TotalBets { get; set; }
        public double TotalAmount { get; set; }
        public double TotalProfitOrLoss { get; set; }
        public List<string> TopWinners { get; set; } = new();
        public List<string> TopLosers { get; set; } = new();
    }
}
