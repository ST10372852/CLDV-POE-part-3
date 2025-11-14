# Azure SQL EF Core Migration Instructions

This document provides step-by-step instructions to set up and deploy the Azure SQL-backed retail application.

## Prerequisites

1. .NET 8 SDK installed
2. Azure SQL Database created
3. Azure Service Bus namespace and queue created
4. Azure Storage Account (for blob storage)
5. Azure Function App (for order processing)

## Step 1: Install EF Core Tools

```bash
dotnet tool install --global dotnet-ef
```

If already installed, update it:
```bash
dotnet tool update --global dotnet-ef
```

## Step 2: Configure Connection Strings

Update `WebApp/appsettings.json` with your Azure resources:

```json
{
  "ConnectionStrings": {
    "RetailDb": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=RetailDb;Persist Security Info=False;User ID=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  },
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://YOUR_NAMESPACE.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=YOUR_KEY"
  },
  "BlobStorage": {
    "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=YOUR_ACCOUNT;AccountKey=YOUR_KEY;EndpointSuffix=core.windows.net",
    "Container": "product-images"
  }
}
```

## Step 3: Create EF Core Migration

Navigate to the WebApp directory:

```bash
cd WebApp
```

Create the initial migration:

```bash
dotnet ef migrations add InitialCreate --project . --startup-project .
```

This will create a `Migrations` folder with the migration files.

## Step 4: Apply Migration to Database

Apply the migration to create the database schema:

```bash
dotnet ef database update --project . --startup-project .
```

This will:
- Create the `Customers`, `Products`, `Orders`, and `OrderItems` tables
- Set up foreign key relationships
- Create indexes as needed

## Step 5: Verify Database Schema

You can verify the tables were created by connecting to your Azure SQL database and running:

```sql
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
```

You should see:
- Customers
- Products
- Orders
- OrderItems
- __EFMigrationsHistory

## Step 6: Configure Azure Function

Update `functions/OrderProcessorFunction/local.settings.json`:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "YOUR_BLOB_CONNECTION_STRING",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet",
    "ServiceBusConnection": "YOUR_SERVICE_BUS_CONNECTION_STRING",
    "ConnectionStrings__RetailDb": "YOUR_SQL_CONNECTION_STRING"
  }
}
```

## Step 7: Build and Run Locally

### Web API

```bash
cd WebApp
dotnet build
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`.

Swagger UI will be available at `https://localhost:5001/swagger` in development mode.

### Azure Function

```bash
cd functions/OrderProcessorFunction
dotnet build
func start
```

**Note:** Requires Azure Functions Core Tools:
```bash
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

## Step 8: Test the API Endpoints

### Create a Customer

```bash
POST https://localhost:5001/api/customers
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phone": "123-456-7890",
  "addressLine1": "123 Main St",
  "city": "Toronto",
  "province": "ON",
  "postalCode": "M5H 2N2",
  "country": "Canada"
}
```

### Create Products

```bash
POST https://localhost:5001/api/products
Content-Type: application/json

{
  "name": "Laptop",
  "description": "High-performance laptop",
  "price": 1299.99,
  "stockQty": 50
}
```

### Create an Order

```bash
POST https://localhost:5001/api/orders
Content-Type: application/json

{
  "customerId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```

This will:
1. Create the order in Azure SQL
2. Calculate the total amount
3. Publish a message to Service Bus queue `orders-queue`
4. The Azure Function will process the message and update order status

## Step 9: Verify Service Bus Integration

1. Check the Service Bus queue in Azure Portal - you should see messages
2. If the Azure Function is running, it will process messages and update order status
3. Query the database to verify order status changed from "Pending" to "Confirmed" or "Failed"

## Step 10: Deploy to Azure

### Deploy Web API to Azure App Service

1. Create an Azure App Service (Windows or Linux)
2. Configure Application Settings with connection strings:
   - `ConnectionStrings:RetailDb`
   - `ServiceBus:ConnectionString`
   - `BlobStorage:ConnectionString`
3. Deploy using Visual Studio, VS Code, or Azure CLI:

```bash
az webapp deployment source config-zip \
  --resource-group YOUR_RESOURCE_GROUP \
  --name YOUR_APP_NAME \
  --src ./WebApp/publish.zip
```

### Deploy Azure Function

1. Create an Azure Function App
2. Configure Application Settings:
   - `AzureWebJobsStorage`
   - `ServiceBusConnection`
   - `ConnectionStrings__RetailDb`
3. Deploy using Azure Functions Core Tools:

```bash
cd functions/OrderProcessorFunction
func azure functionapp publish YOUR_FUNCTION_APP_NAME
```

## Additional Notes

### Running Migrations in Production

For production deployments, you can run migrations as part of the deployment process or manually:

```bash
dotnet ef database update --project WebApp --startup-project WebApp --connection "YOUR_PRODUCTION_CONNECTION_STRING"
```

### Rollback Migration

If you need to rollback:

```bash
dotnet ef database update PreviousMigrationName --project WebApp --startup-project WebApp
```

### View Migration History

```bash
dotnet ef migrations list --project WebApp --startup-project WebApp
```

## Troubleshooting

### Connection String Issues

- Ensure your Azure SQL firewall allows your IP address
- Verify connection string format matches Azure SQL requirements
- Check that the database exists and is accessible

### Service Bus Issues

- Verify the queue name matches: `orders-queue`
- Check Service Bus connection string format
- Ensure the queue exists in your Service Bus namespace

### Function Not Triggering

- Verify `local.settings.json` has correct connection strings
- Check Function App logs in Azure Portal
- Ensure the Service Bus trigger binding is correctly configured

## GitHub Actions CI/CD

The repository includes a GitHub Actions workflow (`.github/workflows/dotnet-ci.yml`) that:
- Builds the solution on push/PR to main branch
- Runs tests (if any)
- Can be extended to deploy to Azure

To enable deployment, add Azure credentials as GitHub Secrets and extend the workflow.

