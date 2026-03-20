namespace CrudDotNet.Data.Models;

public class ProductModel
{
    public int Id { get; set; }
    public required string Name { get; set; } = string.Empty;
    public int QuantityStock { get; set; }
    public string CodeBar { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
}