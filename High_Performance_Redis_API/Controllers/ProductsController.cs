using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using High_Performance_Redis_API.Data;
using High_Performance_Redis_API.DTOs;
using High_Performance_Redis_API.Models;
using System.Threading.Tasks;
using High_Performance_Redis_API.Services.Interfaces;

namespace High_Performance_Redis_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : CustomBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] int pageNumber, int pageSize)
        {
            var result = await _productService.GetAllProductsAsync(pageNumber, pageSize);
            return CreateActionResult(result);
        }

        [HttpPost("create-product")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductDto dto)
        {
            var result = await _productService.CreateProductAsync(dto);



            return CreateActionResult(result);
        }

        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var result = await _productService.CreateUserAsync(dto);
            return CreateActionResult(result);
        }


        [HttpPost("{id}")]

        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto dto)
        {
            var result = await _productService.UpdateProductAsync(id, dto);
            return CreateActionResult(result);
        }
    }
}
