using Microsoft.AspNetCore.Http;
using SimpleInventory.Communication.Request;
using System.ComponentModel.DataAnnotations;

namespace SimpleInventory.Communication.Response;

public class ProductUpdate
{
    public int Id { get; set; }
    [Display(Name = "Nome do Produto")]
    [Required(ErrorMessage = "The product name is required.")]
    [StringLength(100, ErrorMessage = "The product name must be less than 100 characters.")]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "Quantidade")]
    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
    public int Quantity { get; set; }
    [Display(Name = "Preço")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
    [Display(Name = "Foto")]
    public IFormFile? Photo { get; set; }
    [Display(Name = "Foto")]
    public string PhotoPath { get; set; } = string.Empty;
    [Display(Name = "Descrição")]
    [Required(ErrorMessage = "Descrição é obrigatório")]
    public string Description { get; set; } = string.Empty;

}
