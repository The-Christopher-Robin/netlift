using CatalogApi.Protos;
using Grpc.Core;

namespace CatalogApi.Services;

public class GrpcCatalogService : CatalogGrpc.CatalogGrpcBase
{
    private readonly ICatalogRepository _repository;

    public GrpcCatalogService(ICatalogRepository repository) => _repository = repository;

    public override Task<ProductReply> GetProduct(GetProductRequest request, ServerCallContext context)
    {
        var product = _repository.GetById(request.Id);
        if (product is null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Product {request.Id} not found"));

        return Task.FromResult(new ProductReply
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = (double)product.Price,
            Category = product.Category,
            StockQuantity = product.StockQuantity
        });
    }

    public override Task<ProductListReply> ListProducts(ListProductsRequest request, ServerCallContext context)
    {
        var products = _repository.GetAll();
        var reply = new ProductListReply();
        foreach (var p in products)
        {
            reply.Products.Add(new ProductReply
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = (double)p.Price,
                Category = p.Category,
                StockQuantity = p.StockQuantity
            });
        }
        return Task.FromResult(reply);
    }
}
