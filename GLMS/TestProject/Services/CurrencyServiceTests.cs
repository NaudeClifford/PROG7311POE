using GLMS.MVC.Services.Http;

namespace GLMS.Tests.Services
{
    public class CurrencyServiceTests
    {
        [Fact]
        public async Task ConvertUsdToZar_CalculatesCorrectly()
        {
            var handler = new FakeHttpMessageHandler();
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://fakeapi.com/")
            };

            var service = new CurrencyService(httpClient);

            decimal usd = 10;

            var result = await service.ConvertUsdToZar(usd);

            Assert.True(result > 0);
        }
    }
}
