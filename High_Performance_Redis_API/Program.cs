
using FluentValidation;
using FluentValidation.AspNetCore;
using High_Performance_Redis_API.Data;
using High_Performance_Redis_API.Services;
using High_Performance_Redis_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Reflection;

namespace High_Performance_Redis_API
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();


            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            builder.Services.AddDbContext<AppDbContext>(opt=>
            opt.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
                );

            builder.Services.AddScoped<ICartService, CartService>();

            builder.Services.AddScoped<IProductService, ProductService>();

            builder.Services.AddHttpClient<ICurrencyService, CurrencyService>();

            builder.Services.AddScoped<IFileService, FileService>();


            builder.Services.AddScoped<ICacheService, RedisCacheService>();
            var redisConnection = builder.Configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Redis connection string tapılmadı!");

            builder.Services.AddStackExchangeRedisCache(opt =>
            {
                opt.Configuration = redisConnection;
                opt.InstanceName = "ECommerce_";
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection));

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
