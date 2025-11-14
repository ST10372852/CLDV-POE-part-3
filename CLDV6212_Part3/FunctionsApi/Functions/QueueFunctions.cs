using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using CLDV6212POE.SharedStorage;

namespace CLDV6212POE.Functions;

public class QueueFunctions
{
    private readonly AzureStorageService _svc;
    private readonly ILogger _log;
    public QueueFunctions(AzureStorageService svc, ILoggerFactory loggerFactory)
    {
        _svc = svc;
        _log = loggerFactory.CreateLogger<QueueFunctions>();
    }

    [Function("PushMessage")]
    public async Task<HttpResponseData> PushMessage([HttpTrigger(AuthorizationLevel.Function, "post", Route = "queue/push")] HttpRequestData req)
    {
        var obj = await req.ReadFromJsonAsync<object>();
        if (obj == null) return req.CreateResponse(HttpStatusCode.BadRequest);
        string message = System.Text.Json.JsonSerializer.Serialize(obj);
        await _svc.SendQueueMessageAsync(message);
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(new { pushed = true });
        return res;
    }

    [Function("PeekMessages")]
    public async Task<HttpResponseData> PeekMessages([HttpTrigger(AuthorizationLevel.Function, "get", Route = "queue/peek")] HttpRequestData req)
    {
        var q = req.Url.Query;
        var max = 10;
        var msgs = await _svc.PeekQueueMessagesAsync(max);
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(msgs);
        return res;
    }
}
