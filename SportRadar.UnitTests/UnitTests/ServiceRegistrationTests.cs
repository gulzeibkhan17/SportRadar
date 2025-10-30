using Microsoft.Extensions.DependencyInjection;
using SportRadar.API.DependencyInjection;
using Xunit;

namespace SportRadar.UnitTests.UnitTests
{
    public class ServiceRegistrationTests
    {
        [Fact]
        public void AddSportradarDependencies_ShouldRegisterServices()
        {
            var services = new ServiceCollection();
            services.AddSportradarDependencies();

            var provider = services.BuildServiceProvider();

            Assert.NotNull(provider.GetService(typeof(SportRadar.Application.Interfaces.IBetProcessorService)));
        }
    }
}
