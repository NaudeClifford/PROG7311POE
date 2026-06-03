using AutoMapper;
using GLMS.MVC.Services.Http;
using GLMS.MVC.ViewModels;
using GLMS.Shared.DTOs.ClientDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GLMSMVC.Controllers
{
    [Authorize]
    public class ClientController : Controller
    {
        private readonly ClientApiService _clientApi;
        private readonly IMapper _mapper;

        public ClientController(ClientApiService clientApi, IMapper mapper)
        {
            _clientApi = clientApi;
            _mapper = mapper;
        }

        // CLIENT PROFILE
        public async Task<IActionResult> Index()
        {

            var clientDto = await GetClientAsync();

            if (clientDto == null)
                return NotFound();
            var token = User.FindFirst("JWT")?.Value;
            Console.WriteLine(token);
            var vm = _mapper.Map<ClientViewModel>(clientDto);

            return View(vm);
        }

        // EDIT CLIENT (GET)
        public async Task<IActionResult> Edit()
        {

            var client = await GetClientAsync();

            var vm = new EditClientViewModel
            {
                Name = client.Name,
                Email = client.Email,
                PhoneNumber = client.PhoneNumber,
                Region = client.Region
            };

            return View(vm);
        }

        // EDIT CLIENT (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditClientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = await GetClientAsync();

            var dto = new UpdateClientDTO
            {
                Name = model.Name,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Region = model.Region
            };

            try
            {
                await _clientApi.UpdateClientAsync(client.Id, dto);

                TempData["Success"] = "Account updated";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["Error"] = "Failed to update account.";

                return View(model);
            }
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete()
        {
 
            var client = await GetClientAsync();

            var vm = new ClientViewModel
            {
                Id = client.Id,
                Name = client.Name,
                Email = client.Email
            };

            return View(vm);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed()
        {

            var client = await GetClientAsync();

            try
            {
                await _clientApi.DeleteClientAsync(client.Id);
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            catch
            {
                TempData["Error"] = "Failed to delete account.";
                return RedirectToAction(nameof(Delete));
            }
        }

        private Task<ClientProfileDTO?> GetClientAsync()
        {
            return _clientApi.GetMyProfileAsync();
        }
    }
}