using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyMVC.Data;
using MyMVC.Dto;
using MyMVC.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if(existingUser == null)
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

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if(existingUser == null)
            {
                ViewBag.FaildLoginMessage = "Invalid email or password. Please try again.";
                return View("Login");
            }
            else
            {
                var token = GenarateJwtToken(dto);//Jwt token is generated and stored in the cookie. The cookie is sent to the client and the client sends it back with every request. The server verifies the token and grants access to protected resources.

                Response.Cookies.Append("jwt_key", token, new CookieOptions //CookieOptions is used to set the properties of the cookie. It is used to set the expiration time, secure flag, httpOnly flag, etc. "jwt_key" -> Name of the cookie, token -> Value of the cookie
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddMinutes(30)
                });

                return RedirectToAction("Home", "Dashboard");
            }
        }

        public IActionResult LogoutUser()
        {
            Response.Cookies.Delete("jwt_key");
            return RedirectToAction("Login");
        }


        public string GenarateJwtToken(UserDto dto)
        {
            var jwtHandler = new JwtSecurityTokenHandler();//Validate the jwt token
            var key = Encoding.UTF8.GetBytes("EeZGgp1w9aTNdhzm7vMngrkj86pr0xkH2BSZa9NaCR3");//Used the key to generate JWT and later matched to verify the token

            var tokenDescriptor = new SecurityTokenDescriptor//Blueprint of JWT
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, dto.Email),
                }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = jwtHandler.CreateToken(tokenDescriptor);//Creation of JWT

            return jwtHandler.WriteToken(token);

        }
    }
}
