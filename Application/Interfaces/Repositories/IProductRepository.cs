using Application.Filters;
using Domain.Entities;
using Application.PagedResult;

namespace Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<PagedResponse<List<Product>>> GetProductsAsync(ProductFilter filter);
    Task<Product?> GetProductAsync(int id);
    Task<bool> CreateProductAsync(Product product);
    Task<bool> DeleteProductAsync(Product product);
    Task<bool> UpdateProductAsync(Product product);
}