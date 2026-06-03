using GLMS.MVC.Services.Http;
using GLMS.MVC.ViewModels;
using GLMS.Shared.DTOs.ClientDTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GLMSMVC.Controllers
{
    public class ClientAccountController : Controller
    {
        private readonly AuthApiService _authApi;

        public ClientAccountController(AuthApiService authApi)
        {
            _authApi = authApi;
        }

        // REGISTER (GET)
        [HttpGet]
        public IActionResult Register() => View();
        

        // REGISTER (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(ClientRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new CreateClientDTO
            {
                Name = model.Name,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Region = model.Region
            };

            var success = await _authApi.RegisterClientAsync(dto, model.Password);

            if (!success)
            {
                ModelState.AddModelError("", "Registration failed.");
                return View(model);
            }

            return RedirectToAction("Login");
        }

        // LOGIN (GET)
        [HttpGet]
        public IActionResult Login() => View();


        // LOGIN (POST)
        // API HANDLES AUTH
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var result = await _authApi.LoginAsync(email, password);

            if (result == null || string.IsNullOrEmpty(result.Token))
            {
                ModelState.AddModelError("", "Invalid login");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email),
                new Claim("JWT", result.Token),
                new Claim(ClaimTypes.Role, result.Role ?? ""),
                new Claim(ClaimTypes.NameIdentifier, result.UserId ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home");
        }

        // LOGOUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogoutAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
        }
    }
}