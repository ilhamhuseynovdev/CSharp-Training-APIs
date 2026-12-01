using High_Performance_Redis_API.Data;
using High_Performance_Redis_API.DTOs;
using High_Performance_Redis_API.Models;
using High_Performance_Redis_API.Services.Interfaces;
using High_Performance_Redis_API.Utilities.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace High_Performance_Redis_API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly ICacheService _cacheService;

        public ProductService(AppDbContext context, IFileService fileService, ICacheService cacheService)
        {
            _context = context;
            _fileService = fileService;
            _cacheService = cacheService;
        }
        public async Task<ServiceResult<bool>> CreateProductAsync(CreateProductDto dto)
        {
            var isExists = await _context.Products.AnyAsync(p => p.Name.ToLower().Trim() == dto.Name.ToLower().Trim());
            if (isExists) return ServiceResult<bool>.Failure("Product is already exists", 400);

            if (dto.ImageUrl is null)
            {
                return ServiceResult<bool>.Failure("Image cant be null", 400);
            }


            var imageUrl = await _fileService.UploadFileAsync(dto.ImageUrl, "images");
            if (!imageUrl.IsSuccess)
            {
                return ServiceResult<bool>.Failure(imageUrl.Message, imageUrl.StatusCode);
            }


            var product = new Product()
            {
                Name = dto.Name,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = imageUrl.Data,
            };



            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            await _cacheService.RemoveByPrefixAsync("products_");

            return ServiceResult<bool>.Success(true, "Created successfully");
        }

        public async Task<ServiceResult<bool>> CreateUserAsync(CreateUserDto dto)
        {
            var isExists = await _context.Users.AnyAsync(u => u.Email.ToLower().Trim() == dto.Email.ToLower().Trim());
            if (isExists) return ServiceResult<bool>.Failure("User is already exists with that email", 400);

            var user = new User()
            {
                UserName = dto.UserName,
                Email = dto.Email,
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return ServiceResult<bool>.Success(true, "Created acc successfully");
        }

        public async Task<ServiceResult<List<Product>>> GetAllProductsAsync(int pageNumber, int pageSize)
        {
            int validPageNumber = pageNumber < 1 ? 1 : pageNumber;
            int validPageSize = pageSize < 1 ? 1 : pageSize;

            string cacheKey = $"products_page{validPageNumber}_size_{validPageSize}";

            var cachedProduct = await _cacheService.GetAsync<List<Product>>(cacheKey);
            if (cachedProduct != null) //if it already exists we return it 
            {
                return ServiceResult<List<Product>>.Success(cachedProduct);
            }

            // if it's not exists we search from DB
            var products = await _context.Products
                .Skip((validPageNumber - 1) * validPageSize)
                .Take(validPageSize)
                .ToListAsync();

            if (products.Count == 0) return ServiceResult<List<Product>>.Failure("Product not founded", 404);

            await _cacheService.SetAsync<List<Product>>(cacheKey, products, TimeSpan.FromMinutes(10));

            return ServiceResult<List<Product>>.Success(products);
        }

        public async Task<ServiceResult<bool>> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            if (dto is null) return ServiceResult<bool>.Failure("Data cant be null", 400);

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return ServiceResult<bool>.Failure("Product not found", 404);

            var isExistsName = await _context.Products.AnyAsync(p => p.Name == dto.Name && p.Id != id);
            if (isExistsName) return ServiceResult<bool>.Failure("Name already used", 400);

            if (dto.ImageUrl is not null)
            {
                var uploadResult = await _fileService.UploadFileAsync(dto.ImageUrl, "images");

                if (!uploadResult.IsSuccess)
                {
                    return ServiceResult<bool>.Failure(uploadResult.Message, uploadResult.StatusCode);
                }

                var existsImage = product.ImageUrl;

                if (!string.IsNullOrEmpty(product.ImageUrl))
                    _fileService.DeleteFile(product.ImageUrl);

                product.ImageUrl = uploadResult.Data;
            }

            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.Name = dto.Name;

            await _context.SaveChangesAsync();

            await _cacheService.RemoveByPrefixAsync("products_");

            return ServiceResult<bool>.Success(true);
        }
    }
}
