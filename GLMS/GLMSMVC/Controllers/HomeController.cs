using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using GLMS.MVC.ViewModels;

namespace GLMSMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // LANDING PAGE
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var fullName = User.FindFirstValue("FullName");
                var email = User.FindFirstValue(ClaimTypes.Email);

                ViewBag.FullName = fullName;
                ViewBag.Email = email;
            }

            return View();
        }

        // DASHBOARD ROUTING
        [Authorize]
        public IActionResult Dashboard()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Clients", "Admin");

            if (User.IsInRole("Client"))
                return RedirectToAction("Index", "Contract");

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
        // PRIVACY
        public IActionResult Privacy()
        {
            return View();
        }
    }
}