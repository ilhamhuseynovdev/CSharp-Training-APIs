using High_Performance_Redis_API.Models.Response;
using High_Performance_Redis_API.Services.Interfaces;

namespace High_Performance_Redis_API.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ICacheService _cacheService;
        private const string CacheKey = "currency_usd_rate";


        public CurrencyService(HttpClient httpClient,ICacheService cacheService)
        {
            _httpClient = httpClient;
            _cacheService = cacheService;
        }

        public async Task<decimal> GetUsdRateAsync()
        {   
            var cachedRate = await _cacheService.GetAsync<decimal>(CacheKey);
            if (cachedRate > 0)
            {
                return cachedRate;
            }

            try
            {
                var response = await _httpClient.GetFromJsonAsync<CurrencyApiResponse>("https://open.er-api.com/v6/latest/AZN");
                if (response is not null && response.Rates is not null && response.Rates.ContainsKey("USD"))
                {
                    decimal rate = response.Rates["USD"];
                    if (rate > 0)  await _cacheService.SetAsync<decimal>(CacheKey, rate,TimeSpan.FromHours(1));

                    return rate;
                }

                return 0;

            }
            catch (Exception ex)
            {

                return 0.58m;
            }
        }
    }
}
