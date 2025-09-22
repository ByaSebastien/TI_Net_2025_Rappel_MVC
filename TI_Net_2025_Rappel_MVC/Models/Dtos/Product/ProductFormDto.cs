using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TI_Net_2025_Rappel_MVC.Models.Dtos.Product
{
    public class ProductFormDto
    {
        [Required]
        [MaxLength(50)]
        [DisplayName("Nom")]
        public string Name { get; set; } = null!;

        [MaxLength(255)]
        [DisplayName("Description")]
        public string? Description { get; set; }

        [Required]
        [Range(0,double.MaxValue)]
        [DisplayName("Prix")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
    }
}
