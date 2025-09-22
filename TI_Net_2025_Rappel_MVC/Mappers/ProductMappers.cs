using TI_Net_2025_Rappel_MVC.Models.Dtos.Product;
using TI_Net_2025_Rappel_MVC.Models.Entities;

namespace TI_Net_2025_Rappel_MVC.Mappers
{
    public static class ProductMappers
    {
        public static ProductIndexDto ToProductIndexDto(this Product p)
        {
            return new ProductIndexDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
            };
        }

        public static ProductDetailsDto ToProductDetailsDto(this Product p)
        {
            return new ProductDetailsDto()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
            };
        }

        public static Product ToProduct(this ProductFormDto p)
        {
            return new Product()
            {
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
            };
        }
    }
}
