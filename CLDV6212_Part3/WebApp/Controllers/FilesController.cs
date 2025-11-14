using CLDV6212POE.SharedStorage;
using Microsoft.AspNetCore.Mvc;

namespace CLDV6212POE.PART1.WebApp.Controllers;

public class FilesController : Controller
{
    private readonly AzureStorageService _svc;
    public FilesController(AzureStorageService svc) => _svc = svc;

    public async Task<IActionResult> Index()
    {
        var files = await _svc.ListFilesInShareAsync();
        return View(files);
    }

    public IActionResult Upload() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file==null || file.Length==0) 
        {
            ModelState.AddModelError("", "Please select a file.");
            return View();
        }
        using var s = file.OpenReadStream();
        await _svc.UploadFileToShareAsync(file.FileName, s);
        return RedirectToAction(nameof(Index));
    }
}
