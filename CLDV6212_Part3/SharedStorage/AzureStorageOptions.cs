namespace CLDV6212POE.SharedStorage;

public class AzureStorageOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string TableName_Customers { get; set; } = "customers";
    public string TableName_Products { get; set; } = "products";
    public string TableName_Orders { get; set; } = "orders";
    public string BlobContainerName { get; set; } = "productimages";
    public string QueueName { get; set; } = "orders";
    public string FileShareName { get; set; } = "contracts";
}
