using System.IO;
using System.Threading.Tasks;

namespace CLDV6212POE.PART1.WebApp.Services
{
    public interface IBlobService
    {
        Task<string> UploadBlobAsync(string fileName, Stream content);
        Task<bool> DeleteBlobAsync(string fileName);
    }
}

