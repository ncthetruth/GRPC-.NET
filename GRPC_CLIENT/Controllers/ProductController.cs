using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using GRPC_CLIENT.Data;
using GRPC_SERVER;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GRPC_CLIENT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService.ProductServiceClient _grpcClient;
        private readonly AppDbContext _db;

        public ProductController(AppDbContext db)
        {
            _db = db;

            // connect ke gRPC server
            var channel = GrpcChannel.ForAddress("https://localhost:7277");
            _grpcClient = new ProductService.ProductServiceClient(channel);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        { 
          var response = await _grpcClient.GetProductsAsync(new Empty());
          return Ok(response.Products); 
        }

        [HttpGet("api")]
        public async Task<IActionResult> GetAllAPI()
        {
            var products = await _db.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllApi()
        {
            var response = await _grpcClient.GetProductsAsync(new Empty());
            return Ok(response.Products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _grpcClient.GetProductByIdAsync(new ProductRequest { Id = id });
                return Ok(response);
            }
            catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
            {
                return NotFound(new { message = "Product not found" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product req)
        {
            _db.Products.Add(req);
            await _db.SaveChangesAsync();
            return Ok(req);
        }
    }
}
