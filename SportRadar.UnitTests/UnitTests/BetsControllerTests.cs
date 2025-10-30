using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SportRadar.API.Controllers;
using SportRadar.Application.Interfaces;
using SportRadar.Application.Requests;
using SportRadar.Application.Responses;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class BetsControllerTests
    {
        [Fact]
        public async Task AddBet_ShouldReturnOk_WithResponse()
        {
            // Arrange
            var serviceMock = new Mock<IBetProcessorService>();
            var loggerMock = new Mock<ILogger<BetsController>>();

            var request = new AddBetRequest
            {
                Id = 1,
                Amount = 10,
                Odds = 2,
                Client = "Client",
                Event = "E",
                Market = "M",
                Selection = "S"
            };

            var expectedResponse = new AddBetResponse
            {
                Id = 1,
                Client = "Client",
                Status = "Open",
                ProfitOrLoss = 0
            };

            serviceMock.Setup(s => s.AddBetAsync(It.IsAny<AddBetRequest>()))
                       .ReturnsAsync(expectedResponse);

            var controller = new BetsController(serviceMock.Object, loggerMock.Object);

            // Act
            var result = await controller.AddBet(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AddBetResponse>(okResult.Value);
            Assert.Equal(expectedResponse.Id, response.Id);
            Assert.Equal(expectedResponse.Client, response.Client);
            Assert.Equal(expectedResponse.Status, response.Status);
        }

        [Fact]
        public async Task Summary_ShouldReturn_BetSummaryResponse()
        {
            // Arrange
            var summaryResponse = new BetSummaryResponse
            {
                TotalBets = 10,
                TotalAmount = 1000,
                TotalProfitOrLoss = 200
            };

            var serviceMock = new Mock<IBetProcessorService>();
            serviceMock.Setup(s => s.GetSummaryAsync()).ReturnsAsync(summaryResponse);

            var controller = new BetsController(serviceMock.Object,
                Mock.Of<ILogger<BetsController>>());

            // Act
            var result = await controller.Summary();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<BetSummaryResponse>(ok.Value);
            Assert.Equal(10, response.TotalBets);
            Assert.Equal(1000, response.TotalAmount);
        }

        [Fact]
        public async Task Shutdown_ShouldReturnOk_WithMessage()
        {
            // Arrange
            var serviceMock = new Mock<IBetProcessorService>();
            var controller = new BetsController(serviceMock.Object,
                Mock.Of<ILogger<BetsController>>());

            // Act
            var result = await controller.Shutdown();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<ShutdownResponse>(ok.Value);
            Assert.Equal("System shutting down gracefully.", response.Message);

        }
    }
}
