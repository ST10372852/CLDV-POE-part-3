using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using CLDV6212POE.SharedStorage.Models;

namespace CLDV6212POE.SharedStorage;

public class AzureStorageService
{
    private readonly AzureStorageOptions _opts;
    private readonly TableClient _customersTable;
    private readonly TableClient _productsTable;
    private readonly TableClient _ordersTable;
    private readonly BlobContainerClient _blobContainer;
    private readonly QueueClient _queueClient;
    private readonly ShareClient _shareClient;

    public AzureStorageService(Microsoft.Extensions.Options.IOptions<AzureStorageOptions> opts)
    {
        _opts = opts.Value;
        var conn = _opts.ConnectionString;

        var tableService = new TableServiceClient(conn);
        _customersTable = tableService.GetTableClient(_opts.TableName_Customers);
        _productsTable = tableService.GetTableClient(_opts.TableName_Products);
        _ordersTable = tableService.GetTableClient(_opts.TableName_Orders ?? "orders");
        _customersTable.CreateIfNotExists();
        _productsTable.CreateIfNotExists();
        _ordersTable.CreateIfNotExists();

        var blobService = new BlobServiceClient(conn);
        _blobContainer = blobService.GetBlobContainerClient(_opts.BlobContainerName);
        _blobContainer.CreateIfNotExists();

        _queueClient = new QueueClient(conn, _opts.QueueName);
        _queueClient.CreateIfNotExists();

        _shareClient = new ShareClient(conn, _opts.FileShareName);
        _shareClient.CreateIfNotExists();
    }

    // Customers
    public async Task AddCustomerAsync(Customer c)
    {
        var entity = new TableEntity("CUSTOMER", c.Id)
        {
            {"Name", c.Name},
            {"Email", c.Email},
            {"Phone", c.Phone ?? string.Empty},
            {"CreatedAt", c.CreatedAt}
        };
        await _customersTable.AddEntityAsync(entity);
    }

    public async Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        var q = _customersTable.QueryAsync<TableEntity>();
        var list = new List<Customer>();
        await foreach(var e in q)
        {
            list.Add(new Customer {
                Id = e.RowKey,
                Name = e.GetString("Name") ?? "",
                Email = e.GetString("Email") ?? "",
                Phone = e.GetString("Phone") ?? "",
                CreatedAt = e.GetDateTime("CreatedAt") ?? DateTime.UtcNow
            });
        }
        return list.OrderByDescending(x=>x.CreatedAt);
    }

    public async Task<Customer?> GetCustomerByIdAsync(string id)
    {
        try
        {
            var resp = await _customersTable.GetEntityAsync<TableEntity>("CUSTOMER", id);
            var e = resp.Value;
            return new Customer {
                Id = e.RowKey,
                Name = e.GetString("Name") ?? "",
                Email = e.GetString("Email") ?? "",
                Phone = e.GetString("Phone") ?? "",
                CreatedAt = e.GetDateTime("CreatedAt") ?? DateTime.UtcNow
            };
        }
        catch(RequestFailedException) { return null; }
    }

    public async Task UpdateCustomerAsync(Customer c)
    {
        var entity = new TableEntity("CUSTOMER", c.Id)
        {
            {"Name", c.Name},
            {"Email", c.Email},
            {"Phone", c.Phone ?? string.Empty},
            {"CreatedAt", c.CreatedAt}
        };
        await _customersTable.UpsertEntityAsync(entity, TableUpdateMode.Replace);
    }

    public async Task DeleteCustomerAsync(string id)
    {
        await _customersTable.DeleteEntityAsync("CUSTOMER", id);
    }

    // Products
    public async Task AddProductAsync(Product p)
    {
        var entity = new TableEntity("PRODUCT", p.Id)
        {
            {"Name", p.Name},
            {"Description", p.Description},
            {"Price", (double)p.Price},
            {"ImageUrl", p.ImageUrl ?? string.Empty},
            {"CreatedAt", p.CreatedAt}
        };
        await _productsTable.AddEntityAsync(entity);
    }

    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        var q = _productsTable.QueryAsync<TableEntity>();
        var list = new List<Product>();
        await foreach(var e in q)
        {
            list.Add(new Product {
                Id = e.RowKey,
                Name = e.GetString("Name") ?? "",
                Description = e.GetString("Description") ?? "",
                Price = e.GetDouble("Price") != null ? Convert.ToDecimal(e.GetDouble("Price")) : 0M,
                ImageUrl = e.GetString("ImageUrl") ?? "",
                CreatedAt = e.GetDateTime("CreatedAt") ?? DateTime.UtcNow
            });
        }
        return list.OrderByDescending(x=>x.CreatedAt);
    }

    public async Task<Product?> GetProductByIdAsync(string id)
    {
        try
        {
            var resp = await _productsTable.GetEntityAsync<TableEntity>("PRODUCT", id);
            var e = resp.Value;
            return new Product {
                Id = e.RowKey,
                Name = e.GetString("Name") ?? "",
                Description = e.GetString("Description") ?? "",
                Price = e.GetDouble("Price") != null ? Convert.ToDecimal(e.GetDouble("Price")) : 0M,
                ImageUrl = e.GetString("ImageUrl") ?? "",
                CreatedAt = e.GetDateTime("CreatedAt") ?? DateTime.UtcNow
            };
        }
        catch(RequestFailedException) { return null; }
    }

    public async Task UpdateProductAsync(Product p)
    {
        var entity = new TableEntity("PRODUCT", p.Id)
        {
            {"Name", p.Name},
            {"Description", p.Description},
            {"Price", (double)p.Price},
            {"ImageUrl", p.ImageUrl ?? string.Empty},
            {"CreatedAt", p.CreatedAt}
        };
        await _productsTable.UpsertEntityAsync(entity, TableUpdateMode.Replace);
    }

    public async Task DeleteProductAsync(string id)
    {
        await _productsTable.DeleteEntityAsync("PRODUCT", id);
    }

    // Orders
    public async Task AddOrderAsync(Order o)
    {
        var entity = new TableEntity("ORDER", o.Id)
        {
            {"CustomerId", o.CustomerId},
            {"ProductId", o.ProductId},
            {"Quantity", o.Quantity},
            {"OrderDate", o.OrderDate},
            {"Status", o.Status}
        };
        await _ordersTable.AddEntityAsync(entity);
    }

    public async Task<IEnumerable<Order>> GetOrdersAsync()
    {
        var q = _ordersTable.QueryAsync<TableEntity>();
        var list = new List<Order>();
        await foreach(var e in q)
        {
            list.Add(new Order {
                Id = e.RowKey,
                CustomerId = e.GetString("CustomerId") ?? "",
                ProductId = e.GetString("ProductId") ?? "",
                Quantity = e.GetInt32("Quantity") ?? 1,
                OrderDate = e.GetDateTime("OrderDate") ?? DateTime.UtcNow,
                Status = e.GetString("Status") ?? "Pending"
            });
        }
        return list.OrderByDescending(x=>x.OrderDate);
    }

    public async Task<Order?> GetOrderByIdAsync(string id)
    {
        try
        {
            var resp = await _ordersTable.GetEntityAsync<TableEntity>("ORDER", id);
            var e = resp.Value;
            return new Order {
                Id = e.RowKey,
                CustomerId = e.GetString("CustomerId") ?? "",
                ProductId = e.GetString("ProductId") ?? "",
                Quantity = e.GetInt32("Quantity") ?? 1,
                OrderDate = e.GetDateTime("OrderDate") ?? DateTime.UtcNow,
                Status = e.GetString("Status") ?? "Pending"
            };
        }
        catch(RequestFailedException) { return null; }
    }

    public async Task UpdateOrderAsync(Order o)
    {
        var entity = new TableEntity("ORDER", o.Id)
        {
            {"CustomerId", o.CustomerId},
            {"ProductId", o.ProductId},
            {"Quantity", o.Quantity},
            {"OrderDate", o.OrderDate},
            {"Status", o.Status}
        };
        await _orders_table_check();
        await _ordersTable.UpsertEntityAsync(entity, TableUpdateMode.Replace);
    }

    private Task _orders_table_check() { return Task.CompletedTask; }

    public async Task DeleteOrderAsync(string id)
    {
        await _ordersTable.DeleteEntityAsync("ORDER", id);
    }

    // Blobs
    public async Task<string> UploadBlobAsync(string fileName, Stream content)
    {
        var blob = _blobContainer.GetBlobClient(fileName);
        await blob.UploadAsync(content, overwrite:true);
        return blob.Uri.ToString();
    }

    public async Task<IEnumerable<string>> ListBlobsAsync()
    {
        var list = new List<string>();
        await foreach(var b in _blobContainer.GetBlobsAsync())
            list.Add(b.Name);
        return list;
    }

    // Queue
    public async Task SendQueueMessageAsync(string message)
    {
        await _queueClient.SendMessageAsync(message);
    }

    public async Task<IEnumerable<string>> PeekQueueMessagesAsync(int maxMessages = 10)
    {
        var msgs = await _queueClient.ReceiveMessagesAsync(maxMessages);
        var list = new List<string>();
        foreach(var m in msgs.Value)
            list.Add(m.MessageText);
        return list;
    }

    // File Shares
    public async Task UploadFileToShareAsync(string fileName, Stream content)
    {
        var dir = _shareClient.GetRootDirectoryClient();
        var file = dir.GetFileClient(fileName);
        await file.CreateAsync(content.Length);
        content.Position = 0;
        await file.UploadRangeAsync(new Azure.HttpRange(0, content.Length), content);
    }

    public async Task<IEnumerable<string>> ListFilesInShareAsync()
    {
        var root = _shareClient.GetRootDirectoryClient();
        var items = new List<string>();
        await foreach(var f in root.GetFilesAndDirectoriesAsync())
        {
            items.Add(f.Name ?? "(null)");
        }
        return items;
    }
}
