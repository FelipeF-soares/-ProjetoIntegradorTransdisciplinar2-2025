using System.ComponentModel.DataAnnotations;

namespace SimpleInventory.Domain.Entities;

public class Product
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public int Quantity { get; set; }
    [Required]
    public decimal Price { get; set; }
    [Required]
    public string Description { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }
}
