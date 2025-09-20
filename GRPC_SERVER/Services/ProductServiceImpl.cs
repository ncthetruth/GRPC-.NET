using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using GRPC_SERVER.Data;
using Microsoft.EntityFrameworkCore;

namespace GRPC_SERVER.Services;

public class ProductServiceImpl : ProductService.ProductServiceBase
{
    private readonly AppDbContext _db;

    public ProductServiceImpl(AppDbContext db)
    {
        _db = db;
    }

    public override async Task<ProductList> GetProducts(Empty request, ServerCallContext context)
    {
        var products = await _db.Products.ToListAsync();

        var response = new ProductList();
        response.Products.AddRange(products.Select(p => new ProductReply
        {
            Id = p.Id,
            Name = p.Name,
            Price = (double)p.Price
        }));

        return response;
    }

    public override async Task<ProductReply> GetProductById(ProductRequest request, ServerCallContext context)
    {
        var product = await _db.Products.FindAsync(request.Id);

        if (product == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Product not found"));
        }

        return new ProductReply
        {
            Id = product.Id,
            Name = product.Name,
            Price = (double)product.Price
        };
    }
}
