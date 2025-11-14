# CLDV6212 POE - Full Solution with Azure Functions

This solution contains three projects:
- `WebApp` - ASP.NET Core MVC web application (net8.0) 
- `SharedStorage` - class library with AzureStorageService and models (used by both WebApp and Functions).
- `FunctionsApi` - Azure Functions (isolated worker) exposing HTTP-triggered functions for Table/Blob/Queue/File operations.


### Web app
1. Open `CLDV6212POE.sln` in Visual Studio or VS Code.
2. Build and run `WebApp` (F5 or `dotnet run --project WebApp`).
3. Use the UI as before.


