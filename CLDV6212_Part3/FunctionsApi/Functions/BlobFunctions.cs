using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using CLDV6212POE.SharedStorage;

namespace CLDV6212POE.Functions;

public class BlobFunctions
{
    private readonly AzureStorageService _svc;
    private readonly ILogger _log;
    public BlobFunctions(AzureStorageService svc, ILoggerFactory loggerFactory)
    {
        _svc = svc;
        _log = loggerFactory.CreateLogger<BlobFunctions>();
    }

    [Function("UploadBlob")]
    public async Task<HttpResponseData> UploadBlob([HttpTrigger(AuthorizationLevel.Function, "post", Route = "blob/upload")] HttpRequestData req)
    {
        var form = await req.ReadFormAsync();
        var file = form.Files.FirstOrDefault();
        if (file == null) return req.CreateResponse(HttpStatusCode.BadRequest);
        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        using var s = file.OpenReadStream();
        var url = await _svc.UploadBlobAsync(fileName, s);
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(new { url });
        return res;
    }

    [Function("ListBlobs")]
    public async Task<HttpResponseData> ListBlobs([HttpTrigger(AuthorizationLevel.Function, "get", Route = "blob/list")] HttpRequestData req)
    {
        var list = await _svc.ListBlobsAsync();
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(list);
        return res;
    }
}
