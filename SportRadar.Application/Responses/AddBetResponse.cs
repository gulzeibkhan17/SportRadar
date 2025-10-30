namespace SportRadar.Application.Responses
{
    public class AddBetResponse
    {
        public int Id { get; set; }
        public string Client { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double ProfitOrLoss { get; set; }
    }
}
