namespace Application.Filters;

public class ProductFilter
{
    public string? Name {get;set;}
    public decimal? Price {get;set;}

    public int Page{get;set;}=1;
    public int PageSize {get;set;}=10;
}
