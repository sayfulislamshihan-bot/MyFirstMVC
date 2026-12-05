using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMVC.Data;
using MyMVC.Dto;
using MyMVC.Models;

namespace MyMVC.Controllers
{
    public class AuthController(AppDbContext _context) : Controller
    {
        //private readonly AppDbContext _context;
        //public AuthController(AppDbContext context)
        //{
        //    _context = context;
        //}
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDto dto)//Element coming from the form
        {
            if(dto == null || string.IsNullOrEmpty(dto.Name) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly fill out all the fields.";
                return View("Register");
            }
            var exiastingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if(exiastingUser == null)
            {
                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = dto.Password
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exist";//Controller -> View
                return View("Register");
            }

            TempData["SuccessMessage"] = "User created Successfully. Please log in...";  //action -> action or action -> action(another controller)
            return RedirectToAction("Login");
            
        }


        public async Task<IActionResult> VerifyUser(UserDto dto)
        {
            if(dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly fill out all the fields.";
                return View("Login");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);
            if(existingUser == null)
            {
                ViewBag.FaildLoginMessage = "Invalid email or password. Please try again.";
                return View("Login");
            }
            else
            {
                return RedirectToAction("Home", "Dashboard");
            }
        }
    }
}
