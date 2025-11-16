using System.ComponentModel.DataAnnotations;

namespace SimpleInventory.Communication.Response;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string? PhotoPath { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

}
