using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using CLDV6212POE.SharedStorage;

namespace CLDV6212POE.Functions;

public class FileFunctions
{
    private readonly AzureStorageService _svc;
    private readonly ILogger _log;
    public FileFunctions(AzureStorageService svc, ILoggerFactory loggerFactory)
    {
        _svc = svc;
        _log = loggerFactory.CreateLogger<FileFunctions>();
    }

    [Function("UploadFile")]
    public async Task<HttpResponseData> UploadFile([HttpTrigger(AuthorizationLevel.Function, "post", Route = "files/upload")] HttpRequestData req)
    {
        var form = await req.ReadFormAsync();
        var file = form.Files.FirstOrDefault();
        if (file == null) return req.CreateResponse(HttpStatusCode.BadRequest);
        using var s = file.OpenReadStream();
        await _svc.UploadFileToShareAsync(file.FileName, s);
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(new { uploaded = true, filename = file.FileName });
        return res;
    }

    [Function("ListFiles")]
    public async Task<HttpResponseData> ListFiles([HttpTrigger(AuthorizationLevel.Function, "get", Route = "files/list")] HttpRequestData req)
    {
        var files = await _svc.ListFilesInShareAsync();
        var res = req.CreateResponse(HttpStatusCode.OK);
        await res.WriteAsJsonAsync(files);
        return res;
    }
}
