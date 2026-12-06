using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMVC.Data;
using MyMVC.Dto;

namespace MyMVC.Controllers
{
    [Authorize]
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


        public IActionResult CreateProductForm() => View();

        public IActionResult EditProductForm(int id)
        {
            var product = _context.Products.Select(x => new ProductDto
            {
                Id = x.Id,
                ProductName = x.ProductName,
                ProductDescription = x.ProductDescription,
                ProductPrice = x.ProductPrice
            }).FirstOrDefault(x => x.Id == id);
            return View(product);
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


        public async Task<IActionResult> EditProduct(ProductDto dto)
        {
            if(dto == null)
            {
                ViewBag.ErrorMessage = "Please fill all the details";
                return View("EditProductForm");
            }
            var data = _context.Products.FirstOrDefault(x => x.Id == dto.Id);

            data?.ProductName = dto.ProductName;
            data?.ProductDescription = dto.ProductDescription;
            data?.ProductPrice = dto.ProductPrice;

            _context.Products.Update(data);
            await _context.SaveChangesAsync();

            return RedirectToAction("Home");
        }


        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Home");
        }
    }
}
