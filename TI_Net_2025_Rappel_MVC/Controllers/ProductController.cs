using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TI_Net_2025_Rappel_MVC.Mappers;
using TI_Net_2025_Rappel_MVC.Models.Dtos.Product;
using TI_Net_2025_Rappel_MVC.Models.Entities;
using TI_Net_2025_Rappel_MVC.Repositories;

namespace TI_Net_2025_Rappel_MVC.Controllers
{
    public class ProductController : Controller
    {

        private readonly ProductRepository _productRepository;

        public ProductController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            List<Product> products = _productRepository.GetAll();

            List<ProductIndexDto> dtos = products
                .Select(p => p.ToProductIndexDto())
                .ToList();

            return View(dtos);
        }

        public IActionResult Details([FromRoute] int id)
        {
            Product? product = _productRepository.GetById(id);

            if(product == null)
            {
                return RedirectToAction("Index","Product");
            }

            ProductDetailsDto dto = product.ToProductDetailsDto();

            return View(dto);
        }

        public IActionResult Create()
        {
            return View(new ProductFormDto());
        }

        [HttpPost]
        public IActionResult Create([FromForm] ProductFormDto form)
        {
            if(!ModelState.IsValid)
            {
                return View(form);
            }
            if(_productRepository.ExistByName(form.Name))
            {
                ModelState.AddModelError<ProductFormDto>(m => m.Name, "Le nom du produit est déjà pris");
                return View(form);
            }
            Product product = form.ToProduct();

            _productRepository.Insert(product);

            return RedirectToAction("Index", "Product");
        }
    }
}
