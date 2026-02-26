using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IProduct
{
    void AddProduct(Product product);
    List<Product> GetAllProducts();
    Product GetProductById(int id);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
}
