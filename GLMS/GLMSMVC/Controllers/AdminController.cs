using AutoMapper;
using GLMS.MVC.Services.Http;
using GLMS.MVC.ViewModels;
using GLMS.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMSMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ContractApiService _contractApi;
        private readonly IMapper _mapper;

        public AdminController(
            ContractApiService contractApi,
            IMapper mapper)
        {
            _contractApi = contractApi;
            _mapper = mapper;
        }

        // CLIENTS
        public async Task<IActionResult> Clients(string? search)
        {
            var clients = await _contractApi.GetClientsAsync();
            var contracts = await _contractApi.GetAllAsync(null, null, null);

            var vm = _mapper.Map<List<ClientViewModel>>(clients);

            foreach (var client in vm)
            {
                client.ContractsCount = contracts?
                    .Count(c => c.ClientId == client.Id) ?? 0;
            }

            if (!string.IsNullOrEmpty(search))
            {
                vm = vm
                    .Where(c =>
                        c.Name!.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        c.Email!.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(vm);
        }

        // CONTRACTS
        public async Task<IActionResult> Contracts(DateTime? fromDate, DateTime? toDate, string? status)
        {
            var contracts = await _contractApi.GetAllAsync(fromDate, toDate, status);

            var vm = _mapper.Map<List<ContractViewModel>>(contracts);

            return View(vm);
        }

        public async Task<IActionResult> ClientContracts(int clientId)
        {
            var contracts = await _contractApi.GetByClientIdAsync(clientId);

            var vm = _mapper.Map<List<ContractViewModel>>(contracts);

            return View(vm);
        }

        // CONTRACT ACTIONS
        [HttpPost]
        public async Task<IActionResult> ApproveContract(int id)
        {
 
            await _contractApi.UpdateStatusAsync(id, ContractStatus.Active);

            return RedirectToAction(nameof(Contracts));
        }

        [HttpPost]
        public async Task<IActionResult> OnHoldContract(int id)
        {
            await _contractApi.UpdateStatusAsync(id, ContractStatus.OnHold);

            return RedirectToAction(nameof(Contracts));
        }

        [HttpPost]
        public async Task<IActionResult> RejectContract(int id)
        {
            await _contractApi.UpdateStatusAsync(id, ContractStatus.Expired);

            return RedirectToAction(nameof(Contracts));

        }


        // SERVICE REQUESTS
        [HttpPost]
        public async Task<IActionResult> ActiveServiceRequest(int id)
        {
            await _contractApi.UpdateServiceRequestStatusAsync(id, RequestStatus.Active);
            return RedirectToAction(nameof(Contracts));
        }

        [HttpPost]
        public async Task<IActionResult> CompletedServiceRequest(int id)
        {
            await _contractApi.UpdateServiceRequestStatusAsync(id, RequestStatus.Completed);
            return RedirectToAction(nameof(Contracts));
        }

        // FILE UPLOAD
        [HttpPost]
        public async Task<IActionResult> UploadAgreement(int contractId, IFormFile file)
        {
            await _contractApi.UploadAgreementAsync(contractId, file);

            return RedirectToAction(nameof(Contracts));
        }


        // DELETE CLIENT
        public async Task<IActionResult> DeleteClient(int id)
        {
            var clientDto = await _contractApi.GetClientByIdAsync(id);

            if (clientDto == null)
                return NotFound();

            var vm = _mapper.Map<ClientViewModel>(clientDto);

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteClientConfirmed(int id)
        {
            var result = await _contractApi.DeleteClientAsync(id);

            if (!result)
            {
                TempData["Error"] = "Failed to delete client";
                return RedirectToAction(nameof(Clients));
            }

            TempData["Success"] = "Client deleted successfully";
            return RedirectToAction(nameof(Clients));
        }
    }
}