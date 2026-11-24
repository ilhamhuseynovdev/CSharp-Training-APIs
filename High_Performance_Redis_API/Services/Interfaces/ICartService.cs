using High_Performance_Redis_API.DTOs.Response_DTO;
using High_Performance_Redis_API.Utilities.Results;
using Microsoft.AspNetCore.Mvc;

namespace High_Performance_Redis_API.Services.Interfaces
{
    public interface ICartService
    {
        Task<ServiceResult<bool>> AddToCartAsync(int userId, int productId, int quantity);
        Task<ServiceResult<CartResponseDto>> GetActiveCartAsync(int userId);
        Task<ServiceResult<bool>> CheckoutAsync(int userId);
    }
}
