using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using SportRadar.API.Middlewares;
using System.Text;

using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class ExceptionMiddlewareTests
    {
        [Fact]
        public async Task Middleware_ShouldHandleException()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream(); 

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

           
            RequestDelegate next = (HttpContext ctx) =>
            {
                throw new InvalidOperationException("fail");
            };

            var middleware = new ExceptionMiddleware(next, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            
            context.Response.Body.Seek(0, SeekOrigin.Begin);

           
            var body = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
            Assert.Equal("application/json", context.Response.ContentType);
            Assert.Contains("fail", body); 
        }
    }
}
