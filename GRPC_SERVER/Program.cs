using GRPC_SERVER.Data;
using GRPC_SERVER.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapGrpcService<ProductServiceImpl>();

app.MapGet("/", () => "gRPC server running...");

app.Run();
