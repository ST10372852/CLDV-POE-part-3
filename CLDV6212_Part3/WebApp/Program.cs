using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using CLDV6212POE.PART1.WebApp.Data;
using CLDV6212POE.PART1.WebApp.Services;
using CLDV6212POE.PART1.WebApp.Services.Infrastructure;
using Microsoft.Extensions.Configuration;
using CLDV6212POE.SharedStorage;
using CLDV6212POE.SharedStorage.Models;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add services to DI
builder.Services.AddControllers();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core SQL Server
builder.Services.AddDbContext<RetailContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("RetailDb")));

// Application services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<CLDV6212POE.PART1.WebApp.Services.IBlobService, CLDV6212POE.PART1.WebApp.Services.BlobService>();
builder.Services.AddSingleton<IServiceBusPublisher, ServiceBusPublisher>(); // singleton is fine for ServiceBusClient wrapper

// Legacy Azure Storage services (keeping for backward compatibility)
builder.Services.Configure<AzureStorageOptions>(builder.Configuration.GetSection("AzureStorage"));
builder.Services.AddSingleton<AzureStorageService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// API routes
app.MapControllers();

// MVC routes (for existing views)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
