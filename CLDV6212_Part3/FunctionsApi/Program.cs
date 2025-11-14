using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CLDV6212POE.SharedStorage;

var host = new HostBuilder()
    .ConfigureAppConfiguration((context, config) => {
        config.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) => {
        services.Configure<AzureStorageOptions>(context.Configuration.GetSection("AzureStorage"));
        services.AddSingleton<AzureStorageService>();
    })
    .Build();

host.Run();
