var builder = DistributedApplication.CreateBuilder(args);

// SQL Server: Order.API ve SagaStateMachineWorkerService için.
// Stock.API InMemory, Payment.API ise veritabanı kullanmıyor.
var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume();

var orderDb = sqlServer.AddDatabase("orderdb", "HaftaiciOrderDb");
var sagaDb = sqlServer.AddDatabase("sagadb", "HaftaiciSagaDb");

builder.AddProject<Projects.Stock_API>("stock-api");

// Servisler connection string'i "SqlCon" adıyla okuyor.
builder.AddProject<Projects.SagaStateMachineWorkerService>("sagastatemachineworkerservice")
    .WithReference(sagaDb, "SqlCon")
    .WaitFor(sagaDb);

builder.AddProject<Projects.Payment_API>("payment-api");

builder.AddProject<Projects.Order_API>("order-api")
    .WithReference(orderDb, "SqlCon")
    .WaitFor(orderDb);

builder.Build().Run();
