using System.ComponentModel;

namespace TI_Net_2025_Rappel_MVC.Models.Dtos.Product
{
    public class ProductDetailsDto
    {
        public int Id { get; set; }

        [DisplayName("Nom")]
        public string Name { get; set; } = null!;

        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Prix")]
        public decimal Price { get; set; }
    }
}
