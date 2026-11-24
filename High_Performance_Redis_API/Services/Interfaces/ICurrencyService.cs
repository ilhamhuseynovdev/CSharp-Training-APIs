namespace High_Performance_Redis_API.Services.Interfaces
{
    public interface ICurrencyService
    {
        Task<decimal> GetUsdRateAsync();
    }
}
