using Application.DTOs;
using Application.Filters;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.PagedResult;
using Application.Response;
using Domain.Entities;

namespace Application.Services;

public class ProductService(IProductRepository repository) : IProductService
{
    private readonly IProductRepository _repository = repository;
    public async Task<GenericResponse<bool>> CreateProductAsync(CreateProductDto product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            return GenericResponse<bool>.Fail("Вам необходимо заполнить название продукта", 400);

        if (product.Price <= 0)
            return GenericResponse<bool>.Fail("Цена продукта должна быть больше 0", 400);

        Product product1 = new()
        {
            Name = product.Name.Trim(),
            Price = product.Price
        };

        var create = await _repository.CreateProductAsync(product1);
        if(!create)
            return GenericResponse<bool>.Fail("Не удалось добавить продукт.", 500);
        return GenericResponse<bool>.Ok(true, "Успешно добавлено.", 201);
    }

    public async Task<GenericResponse<bool>> DeleteProductAsync(int id)
    {
        var product = await _repository.GetProductAsync(id);
        if (product is null)
            return GenericResponse<bool>.Fail("Нет продукта с таким идентификатором.", 404);

        var delete = await _repository.DeleteProductAsync(product);
        if (!delete)
            return GenericResponse<bool>.Fail("Не удалось удалить.", 500);

        return GenericResponse<bool>.Ok(true, "Успешно удалено.");
    }

    public async Task<GenericResponse<ProductDto>> GetProductAsync(int id)
    {
        var product = await _repository.GetProductAsync(id);
        if (product is null)
            return GenericResponse<ProductDto>.Fail("Нет такого продукта.", 404);

        ProductDto productDto = new()
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };

        return GenericResponse<ProductDto>.Ok(productDto);
    }

    public async Task<PagedResponse<List<ProductDto>>> GetProductsAsync(ProductFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        if (filter.PageSize > 10) filter.PageSize = 10; 
        filter.Name = string.IsNullOrWhiteSpace(filter.Name) ? null : filter.Name.Trim();

        if(filter.Price < 0)
            return PagedResponse<List<ProductDto>>.Fail("Минимальная цена не может быть меньше 0.");

        var products = await _repository.GetProductsAsync(filter);

        var dtos = products.Data!.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        }).ToList();

        return PagedResponse<List<ProductDto>>.Ok(dtos, products.Page, products.PageSize, products.TotalRecords);
    }

    public async Task<GenericResponse<bool>> UpdateProductAsync(UpdateProductDto product, int id)
    {
        if(string.IsNullOrWhiteSpace(product.Name))
            return GenericResponse<bool>.Fail("Вам необходимо заполнить название продукта", 400);

        if(product.Price <= 0)
            return GenericResponse<bool>.Fail("Цена продукта должна быть больше 0", 400);

        var product1 = await _repository.GetProductAsync(id);
        if(product1 is null)
            return GenericResponse<bool>.Fail("Нет такого продукта.", 404);

        product1.Name = product.Name.Trim();
        product1.Price = product.Price;

        var update = await _repository.UpdateProductAsync(product1);
        if(!update)
            return GenericResponse<bool>.Fail("Не удалось обновить.", 500);
        
        return GenericResponse<bool>.Ok(true,"Успешно обновлено.");
    }
}