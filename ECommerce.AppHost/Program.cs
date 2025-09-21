var builder = DistributedApplication.CreateBuilder(args);

var productApi = builder.AddProject<Projects.ECommerce_ProductService>("apiservice-product");
var orderApi = builder.AddProject<Projects.ECommerce_OrderService>("apiservice-order");

builder.Build().Run();
