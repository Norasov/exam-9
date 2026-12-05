using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateProductDto
{
    [Required, Length(2, 100)] public string Name { get; set; } = null!;
    [Range(0.01, 999999.99)] public decimal Price { get; set; }
}
