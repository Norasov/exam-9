using Application.Filters;
using Application.Interfaces.Repositories;
using Application.PagedResult;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    private readonly AppDbContext _context = context;
    public async Task<bool> CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        return await _context.SaveChangesAsync()>0;
    }

    public async Task<bool> DeleteProductAsync(Product product)
    {
        _context.Products.Remove(product);
        return await _context.SaveChangesAsync()>0;
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<PagedResponse<List<Product>>> GetProductsAsync(ProductFilter filter)
    {
        var query = _context.Products.AsNoTracking();

        if(!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(p => p.Name.ToLower().Contains(filter.Name.ToLower()));

        if(filter.Price is not null)
            query = query.Where(p => p.Price >= filter.Price);

        var totalCount = await query.CountAsync();

        var products = await query
            .OrderBy(p => p.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        
        return new PagedResponse<List<Product>>
        {
            Success = true,
            Message = "Success",
            Data = products,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalCount
        };
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        _context.Products.Update(product);
        return await _context.SaveChangesAsync()>0;
    }
}