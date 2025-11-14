using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using CLDV6212POE.SharedStorage;
using CLDV6212POE.SharedStorage.Models;

namespace CLDV6212POE.Functions;

public class TableFunctions
{
    private readonly AzureStorageService _svc;
    private readonly ILogger _log;
    public TableFunctions(AzureStorageService svc, ILoggerFactory loggerFactory)
    {
        _svc = svc;
        _log = loggerFactory.CreateLogger<TableFunctions>();
    }

    [Function("StoreCustomer")]
    public async Task<HttpResponseData> StoreCustomer([HttpTrigger(AuthorizationLevel.Function, "post", Route = "table/customer")] HttpRequestData req)
    {
        var payload = await req.ReadFromJsonAsync<Customer>();
        if (payload == null) return req.CreateResponse(HttpStatusCode.BadRequest);
        await _svc.AddCustomerAsync(payload);
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(new { success = true, id = payload.Id });
        return res;
    }

    [Function("GetCustomers")]
    public async Task<HttpResponseData> GetCustomers([HttpTrigger(AuthorizationLevel.Function, "get", Route = "table/customers")] HttpRequestData req)
    {
        var list = await _svc.GetCustomersAsync();
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(list);
        return res;
    }
}
