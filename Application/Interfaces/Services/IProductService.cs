using Application.DTOs;
using Application.Filters;
using Application.PagedResult;
using Application.Response;

namespace Application.Interfaces.Services;

public interface IProductService
{
    Task<PagedResponse<List<ProductDto>>>GetProductsAsync(ProductFilter filter);
    Task<GenericResponse<ProductDto>> GetProductAsync(int id);
    Task<GenericResponse<bool>> CreateProductAsync(CreateProductDto product);
    Task<GenericResponse<bool>> DeleteProductAsync(int id);
    Task<GenericResponse<bool>> UpdateProductAsync(UpdateProductDto product, int id);
}
