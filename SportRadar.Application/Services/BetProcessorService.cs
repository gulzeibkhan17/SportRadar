using SportRadar.Application.Interfaces;
using SportRadar.Application.Requests;
using SportRadar.Application.Responses;
using SportRadar.Domain.Entities;
using SportRadar.Domain.Enums;
using System.Collections.Concurrent;

namespace SportRadar.Application.Services
{
    public class BetProcessorService : IBetProcessorService
    {
        private readonly IGenericRepository<Bet> _repository;
        private readonly ConcurrentQueue<Bet> _queue = new();
        private readonly CancellationTokenSource _cts = new();
        private readonly Random _random = new();

        public BetProcessorService(IGenericRepository<Bet> repository)
        {
            _repository = repository;
            Task.Run(ProcessLoopAsync);
        }

        public Task<AddBetResponse> AddBetAsync(AddBetRequest request)
        {
            // Map Request → Domain
            var bet = new Bet(
                request.Id,
                request.Amount,
                request.Odds,
                request.Client,
                request.Event,
                request.Market,
                request.Selection
            );

            _queue.Enqueue(bet);

            return Task.FromResult(new AddBetResponse
            {
                Id = bet.Id,
                Client = bet.Client,
                Status = bet.Status.ToString(),
                ProfitOrLoss = 0
            });
        }

        private async Task ProcessLoopAsync()
        {
            while (!_cts.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out var bet))
                {
                    await Task.Delay(50);
                    bet.UpdateStatus(RandomStatus());
                    await _repository.AddAsync(bet);
                }
                else
                {
                    await Task.Delay(10);
                }
            }
        }

        private BetStatus RandomStatus()
        {
            var statuses = new[] { BetStatus.Winner, BetStatus.Loser, BetStatus.Void };
            return statuses[_random.Next(statuses.Length)];
        }

        public async Task<BetSummaryResponse> GetSummaryAsync()
        {
            var bets = (await _repository.GetAllAsync()).ToList();
            var totalAmount = bets.Sum(b => b.Amount);
            var totalProfit = bets.Sum(b => b.CalculateResult());

            var topWinners = bets.GroupBy(b => b.Client)
                .Select(g => new { g.Key, Profit = g.Sum(x => x.CalculateResult()) })
                .OrderByDescending(x => x.Profit).Take(5)
                .Select(x => $"{x.Key}: {x.Profit:F2}").ToList();

            var topLosers = bets.GroupBy(b => b.Client)
                .Select(g => new { g.Key, Loss = g.Sum(x => x.CalculateResult()) })
                .OrderBy(x => x.Loss).Take(5)
                .Select(x => $"{x.Key}: {x.Loss:F2}").ToList();

            return new BetSummaryResponse
            {
                TotalBets = bets.Count,
                TotalAmount = totalAmount,
                TotalProfitOrLoss = totalProfit,
                TopWinners = topWinners,
                TopLosers = topLosers
            };
        }

        public async Task ShutdownAsync()
        {
            _cts.Cancel();
            await Task.Delay(100);
            var summary = await GetSummaryAsync();
            Console.WriteLine($"""
                Bets Processed: {summary.TotalBets}Total Amount: {summary.TotalAmount:F2}
                Profit/Loss: {summary.TotalProfitOrLoss:F2}
                """);
        }
    }
}
