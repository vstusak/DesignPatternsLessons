//using Aspire.Hosting.SqlServer;
//using Redis = Aspire.Hosting.Redis;

var builder = DistributedApplication.CreateBuilder(args);

//var sql = builder.AddSqlServer("sql")
//  .WithDataVolume()
//.AddDatabase("sqldb");
var sqlPassword = builder.AddParameter("sql-password", "Sup€rS€cret2499");
var sqlserver = builder.AddSqlServer("sqlserver", password:sqlPassword)
    .WithImageTag("2025-latest")
    .WithDataVolume()
    //.WithEndpoint(port: 12345, targetPort: 1433, name: "SSMS")
    .WithHostPort(45678)
    .WithContainerName(name: "ProductStoreDBServer")
    .WithLifetime(ContainerLifetime.Persistent);

var sqlDb = sqlserver.AddDatabase("StoreDb");

// if we want to seed database and data during deployment:
//sqlDb.WithCreationScript(File.ReadAllText("path/to/your/creation/script.sql"));

//DONE: Finalize implementing Aspire on this project ->
//DONE: move data to database in docker, create docker initialization, setup docker to use local volume
//TODO: Create entity framework migrations

//TODO: use cache
//var cache = builder.AddRedis("cache");

//var loader = builder.AddProject<Projects.ProductStore_Loader>("loader"); //Testing to try waiting for completion 2 rows bellow
var apiService = builder.AddProject<Projects.ProductStore_WebApi>("apiservice")
       //.WaitForCompletion(loader);
       .WithReference(sqlDb)
       .WaitFor(sqlDb);

var webFrontend = builder.AddProject<Projects.ProductStore_WebApp>("webfrontend")
    .WithExternalHttpEndpoints()
    //.WithReference(cache)
    //.WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

//TODO : make it work. Console client should use connection string from web frontend to connect to signalR hub.
//var signalRConsoleClient = builder.AddProject<Projects.ProductStore_SignalRConsoleClient>("signalRConsoleClient")
//    .WithReference(webFrontend)
//    .WaitFor(webFrontend);
// //   .WithTerminal();

builder.AddProject<Projects.ProductStore_WebAssemblySignalRClient>("productstore-webassemblysignalrclient");

builder.Build().Run();