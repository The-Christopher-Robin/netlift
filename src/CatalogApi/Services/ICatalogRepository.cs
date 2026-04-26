using CatalogApi.Models;

namespace CatalogApi.Services;

public interface ICatalogRepository
{
    IEnumerable<Product> GetAll();
    Product? GetById(string id);
    Product Create(Product product);
    Product? Update(string id, Product product);
    bool Delete(string id);
}

public class InMemoryCatalogRepository : ICatalogRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = "prod-001", Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 29.99m, Category = "Electronics", StockQuantity = 150 },
        new Product { Id = "prod-002", Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard", Price = 89.99m, Category = "Electronics", StockQuantity = 75 },
        new Product { Id = "prod-003", Name = "USB-C Hub", Description = "7-port USB-C hub", Price = 49.99m, Category = "Accessories", StockQuantity = 200 }
    };

    public IEnumerable<Product> GetAll() => _products.AsReadOnly();

    public Product? GetById(string id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Create(Product product)
    {
        _products.Add(product);
        return product;
    }

    public Product? Update(string id, Product product)
    {
        var existing = GetById(id);
        if (existing == null) return null;
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.Category = product.Category;
        existing.StockQuantity = product.StockQuantity;
        return existing;
    }

    public bool Delete(string id)
    {
        var product = GetById(id);
        if (product == null) return false;
        _products.Remove(product);
        return true;
    }
}
