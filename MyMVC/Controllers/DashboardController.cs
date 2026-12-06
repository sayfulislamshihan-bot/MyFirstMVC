using Microsoft.AspNetCore.Mvc;
using MyMVC.Data;
using MyMVC.Dto;

namespace MyMVC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Home()
        {
            var productsList = _context.Products.Select(x=> new ProductDto {Id = x.Id, ProductName = x.ProductName, ProductDescription = x.ProductDescription, ProductPrice = x.ProductPrice}).ToList();//Projection of the data from the database to the DTO class
            return View(productsList);
        }

        public IActionResult CreateProductForm()
        {
            return View();
        }
        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if(dto == null || string.IsNullOrEmpty(dto.ProductName) || string.IsNullOrEmpty(dto.ProductDescription) || dto.ProductPrice <= 0)
            {
                ViewBag.ErrorMessage = "Invalid product data. Please provide valid values.";
                return View("CreateProductForm");
            }

            _context.Products.Add(new Models.Product { ProductName = dto.ProductName, ProductDescription = dto.ProductDescription, ProductPrice = dto.ProductPrice });
            await _context.SaveChangesAsync();

            return RedirectToAction("Home");
        }
    }
}
