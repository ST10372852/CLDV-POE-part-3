using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using CLDV6212POE.PART1.WebApp.Data;

var host = new HostBuilder()
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) =>
    {
        // Register RetailContext
        var connectionString = context.Configuration["ConnectionStrings:RetailDb"] 
            ?? context.Configuration["ConnectionStrings__RetailDb"];
        
        services.AddDbContext<RetailContext>(options =>
            options.UseSqlServer(connectionString));
    })
    .Build();

host.Run();

