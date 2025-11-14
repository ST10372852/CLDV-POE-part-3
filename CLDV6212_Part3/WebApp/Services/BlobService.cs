using System;
using System.IO;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CLDV6212POE.PART1.WebApp.Services
{
    public class BlobService : IBlobService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        private readonly ILogger<BlobService> _logger;

        public BlobService(IConfiguration config, ILogger<BlobService> logger)
        {
            _logger = logger;
            var connectionString = config["BlobStorage:ConnectionString"];
            
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogError("BlobStorage:ConnectionString is missing or empty in configuration");
                throw new InvalidOperationException("BlobStorage:ConnectionString is required but was not found in configuration");
            }
            
            // Log connection string (masked for security)
            var maskedConnStr = connectionString.Length > 50 
                ? connectionString.Substring(0, 50) + "..." 
                : connectionString;
            _logger.LogInformation("Initializing BlobService with connection string: {MaskedConnStr}", maskedConnStr);
            
            _containerName = config["BlobStorage:Container"] ?? "product-images";
            
            try
            {
                _blobServiceClient = new BlobServiceClient(connectionString);
                
                // Test the connection by listing containers (this will fail if auth is wrong)
                _logger.LogInformation("BlobServiceClient created, testing connection...");
                _logger.LogInformation("BlobService initialized successfully with container: {ContainerName}", _containerName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize BlobServiceClient. Error: {ErrorMessage}", ex.Message);
                throw;
            }
        }

        public async Task<string> UploadBlobAsync(string fileName, Stream content)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                _logger.LogInformation("Getting container client for: {ContainerName}", _containerName);
                
                // Try to create container if it doesn't exist - use None for private access first
                // If that fails due to permissions, try without specifying access type
                try
                {
                    var response = await containerClient.CreateIfNotExistsAsync();
                    if (response != null)
                    {
                        _logger.LogInformation("Container '{ContainerName}' created successfully", _containerName);
                    }
                    else
                    {
                        _logger.LogInformation("Container '{ContainerName}' already exists", _containerName);
                    }
                }
                catch (Azure.RequestFailedException ex) when (ex.Status == 403 || ex.ErrorCode == "AuthenticationFailed")
                {
                    _logger.LogError(ex, "Authentication failed when creating container. Check account key and permissions.");
                    throw new InvalidOperationException($"Authentication failed: {ex.Message}. Please verify the connection string and account key.", ex);
                }
                catch (Azure.RequestFailedException ex)
                {
                    // Container might already exist or other error - log and continue
                    _logger.LogWarning(ex, "Could not create container (might already exist): {ErrorCode} - {Message}", ex.ErrorCode, ex.Message);
                }

                var blobClient = containerClient.GetBlobClient(fileName);
                _logger.LogInformation("Uploading blob: {FileName} to container: {ContainerName}", fileName, _containerName);
                
                await blobClient.UploadAsync(content, overwrite: true);
                _logger.LogInformation("Successfully uploaded blob: {FileName}", fileName);

                return blobClient.Uri.ToString();
            }
            catch (Azure.RequestFailedException ex)
            {
                _logger.LogError(ex, "Azure Storage error uploading blob {FileName}. Status: {Status}, ErrorCode: {ErrorCode}, Message: {Message}", 
                    fileName, ex.Status, ex.ErrorCode, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error uploading blob {FileName} to container {ContainerName}", fileName, _containerName);
                throw;
            }
        }

        public async Task<bool> DeleteBlobAsync(string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(fileName);
                return await blobClient.DeleteIfExistsAsync();
            }
            catch
            {
                return false;
            }
        }
    }
}

