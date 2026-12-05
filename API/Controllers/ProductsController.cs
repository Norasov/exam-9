using Application.DTOs;
using Application.Filters;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService service) : ControllerBase
{
    private readonly IProductService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] ProductFilter filter)
    {
        var getProducts = await _service.GetProductsAsync(filter);
        return StatusCode(getProducts.StatusCode, getProducts);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductAsync(int id)
    {
        var getProduct = await _service.GetProductAsync(id);
        return StatusCode(getProduct.StatusCode, getProduct);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateProductAsync(CreateProductDto dto)
    {
        var create = await _service.CreateProductAsync(dto);
        return StatusCode(create.StatusCode, create);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")] 
    public async Task<IActionResult> UpdateProductAsync(UpdateProductDto dto, int id)
    {
        var update = await _service.UpdateProductAsync(dto, id);
        return StatusCode(update.StatusCode, update);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProductAsync(int id)
    {
        var delete = await _service.DeleteProductAsync(id);
        return StatusCode(delete.StatusCode, delete);
    }
}