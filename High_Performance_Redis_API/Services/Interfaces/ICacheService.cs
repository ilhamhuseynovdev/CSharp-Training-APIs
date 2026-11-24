namespace High_Performance_Redis_API.Services.Interfaces
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);
        Task RemoveAsync(string key);
        Task SetAsync<T>(string key, T value, TimeSpan expiration);
        Task RemoveByPrefixAsync(string prefix);
    }
}
