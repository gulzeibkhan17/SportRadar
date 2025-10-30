using Microsoft.AspNetCore.Mvc;
using SportRadar.API.Filters;
using SportRadar.Application.Interfaces;
using SportRadar.Application.Requests;
using SportRadar.Application.Responses;


namespace SportRadar.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ServiceFilter(typeof(ValidateModelAttribute))]
    public class BetsController : ControllerBase
    {
        private readonly IBetProcessorService _service;
        private readonly ILogger<BetsController> _logger;

        public BetsController(IBetProcessorService service, ILogger<BetsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> AddBet([FromBody] AddBetRequest request)
        {
            var response = await _service.AddBetAsync(request);
            _logger.LogInformation("Bet added for {Client}", response.Client);
            return Ok(response);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
            => Ok(await _service.GetSummaryAsync());

        [HttpPost("shutdown")]
        public async Task<IActionResult> Shutdown()
        {
            await _service.ShutdownAsync();
            return Ok(new ShutdownResponse { Message = "System shutting down gracefully." });
        }
    }
}
