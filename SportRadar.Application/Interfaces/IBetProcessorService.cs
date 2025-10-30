using SportRadar.Application.Requests;
using SportRadar.Application.Responses;

namespace SportRadar.Application.Interfaces
{
    public interface IBetProcessorService
    {
        Task<AddBetResponse> AddBetAsync(AddBetRequest request);
        Task<BetSummaryResponse> GetSummaryAsync();
        Task ShutdownAsync();
    }
}
