using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SimpleInventory.Communication.Request;

public class ProductRequest
{
    [Display(Name = "Nome do Produto")]
    [Required(ErrorMessage ="Nome do Produto é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome do Produto deve ser menor que 100 caracteres.")]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "Quantidade")]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    public int Quantity { get; set; }
    [Display(Name = "Preço")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Price { get; set; }
    [Display(Name = "Foto")]
    public IFormFile? Photo { get; set; }
    [Display(Name = "Descrição")]
    [Required(ErrorMessage = "Descrição é obrigatório")]
    public string Description { get; set; } = string.Empty;
}
