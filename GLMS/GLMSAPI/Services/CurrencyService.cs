using GLMS.MVC.Services.Interfaces;

namespace GLMS.MVC.Services.Http
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> ConvertUsdToZar(decimal usdAmount)
        {
            var response = await _httpClient.GetFromJsonAsync<ExchangeRateResponse>("latest/USD");

            if (response == null || response.Rates == null || !response.Rates.ContainsKey("ZAR"))
                throw new Exception("Currency API failed or missing ZAR rate");

            return usdAmount * response.Rates["ZAR"];
        }

        private class ExchangeRateResponse
        {
            public Dictionary<string, decimal> Rates { get; set; } = new();
        }
    }
}