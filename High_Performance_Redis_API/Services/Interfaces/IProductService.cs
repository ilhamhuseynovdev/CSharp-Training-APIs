using High_Performance_Redis_API.DTOs;
using High_Performance_Redis_API.Models;
using High_Performance_Redis_API.Utilities.Results;
using Microsoft.AspNetCore.Mvc;

namespace High_Performance_Redis_API.Services.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResult<List<Product>>> GetAllProductsAsync(int pageNumber,int pageSize);
        Task<ServiceResult<bool>> CreateProductAsync(CreateProductDto dto);
        Task<ServiceResult<bool>> UpdateProductAsync(int id ,UpdateProductDto dto);
        Task<ServiceResult<bool>> CreateUserAsync(CreateUserDto dto);

    }
}
