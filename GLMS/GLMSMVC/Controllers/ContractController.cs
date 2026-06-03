using AutoMapper;
using GLMS.MVC.Services.Http;
using GLMS.MVC.ViewModels;
using GLMS.Shared.DTOs.ContractDTOs;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMSMVC.Controllers
{
    [Authorize(Roles = "Client")]
    public class ContractController : Controller
    {
        private readonly ContractApiService _contractApi;
        private readonly IMapper _mapper;

        public ContractController(ContractApiService contractApi, IMapper mapper)
        {
            _contractApi = contractApi;
            _mapper = mapper;
        }

        // INDEX
        public async Task<IActionResult> Index()
        {
            var contractsDto = await _contractApi.GetMyContractsAsync();
            var vm = _mapper.Map<List<ContractViewModel>>(contractsDto ?? new());
            return View(vm);
        }

        // CREATE CONTRACT
        public IActionResult CreateContract()
        {
            return View(new ContractViewModel
            {
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(30)
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContract(ContractViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = _mapper.Map<CreateContractDTO>(model);

            var success = await _contractApi.CreateAsync(dto, model.AgreementFile);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create contract.");
                return View(model);
            }

            TempData["Success"] = "Contract created successfully";
            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid contract id");

            var contract = await _contractApi.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            var vm = _mapper.Map<ContractViewModel>(contract);

            return View(vm);
        }

        // ADD SERVICE REQUEST
        [HttpGet]
        public IActionResult AddServiceRequest(int contractId)
        {
            if (contractId <= 0)
                return BadRequest("Invalid contract id");

            return View(new ServiceRequestViewModel
            {
                ContractId = contractId
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddServiceRequest(ServiceRequestViewModel model)
        {
            if (model.ContractId <= 0)
            {
                TempData["Error"] = "Invalid contract ID";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            var dto = new CreateServiceRequestDTO
            {
                Description = model.Description,
                UsdAmount = model.UsdAmount,
                DeliveryDays = model.DeliveryDays
            };

            var success = await _contractApi.AddServiceRequestAsync(
                model.ContractId,
                dto,
                model.File
            );

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create service request.");
                return View(model);
            }

            TempData["Success"] = "Service request created";

            return RedirectToAction(nameof(Details), new { id = model.ContractId });
        }

        // EDIT SERVICE REQUEST
        [HttpGet]
        public async Task<IActionResult> EditServiceRequest(int id, int contractId)
        {
            if (id <= 0 || contractId <= 0)
                return BadRequest("Invalid request");

            var contract = await _contractApi.GetByIdAsync(contractId);

            var request = contract?.ServiceRequests?
                .FirstOrDefault(x => x.Id == id);

            if (request == null)
                return NotFound();

            var vm = _mapper.Map<ServiceRequestViewModel>(request);
            vm.ContractId = contractId;

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditServiceRequest(ServiceRequestViewModel model)
        {
            if (model.Id <= 0 || model.ContractId <= 0)
            {
                TempData["Error"] = "Invalid service request or contract ID";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            var dto = new CreateServiceRequestDTO
            {
                Description = model.Description,
                UsdAmount = model.UsdAmount,
                DeliveryDays = model.DeliveryDays
            };

            var success = await _contractApi.UpdateServiceRequestAsync(model.Id, dto);

            if (!success)
            {
                TempData["Error"] = "Failed to update service request.";
                return View(model);
            }

            TempData["Success"] = "Service request updated.";

            return RedirectToAction(nameof(Details), new { id = model.ContractId });
        }

        // EDIT CONTRACT
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid contract id");

            var contract = await _contractApi.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            var vm = _mapper.Map<ContractViewModel>(contract);

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ContractViewModel model, IFormFile? file)
        {
            if (model.Id <= 0)
            {
                TempData["Error"] = "Invalid contract ID";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(model);

            var dto = _mapper.Map<UpdateContractDTO>(model);

            var success = await _contractApi.UpdateAsync(model.Id, dto);

            if (!success)
            {
                TempData["Error"] = "Failed to update contract.";
                return View(model);
            }

            if (file != null && file.Length > 0)
            {
                var fileResult = await _contractApi.ReplaceContractFileAsync(model.Id, file);

                if (!fileResult)
                {
                    TempData["Error"] = "Contract updated but file upload failed.";
                }
            }

            TempData["Success"] = "Contract updated successfully.";

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        // DELETE CONTRACT
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid contract id");

            var contract = await _contractApi.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            var vm = _mapper.Map<ContractViewModel>(contract);

            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid contract id");

            var contract = await _contractApi.GetByIdAsync(id);

            if (contract == null)
            {
                TempData["Error"] = "Contract not found.";
                return RedirectToAction(nameof(Index));
            }

            if (contract.ServiceRequests != null && contract.ServiceRequests.Any())
            {
                TempData["Error"] = "Delete service requests first.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var success = await _contractApi.DeleteAsync(id);

            TempData[success ? "Success" : "Error"] =
                success ? "Contract deleted." : "Delete failed.";

            return RedirectToAction(nameof(Index));
        }

        // FILE ACTIONS
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplaceContractFile(int id, IFormFile file)
        {
            if (id <= 0)
                return BadRequest("Invalid contract id");

            var success = await _contractApi.ReplaceContractFileAsync(id, file);

            TempData[success ? "Success" : "Error"] =
                success ? "File updated." : "File update failed.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContractFile(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid contract id");

            var success = await _contractApi.DeleteContractFileAsync(id);

            TempData[success ? "Success" : "Error"] =
                success ? "File deleted." : "File delete failed.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteServiceRequestFile(int requestId, int contractId)
        {
            if (requestId <= 0 || contractId <= 0)
                return BadRequest("Invalid request");

            var success = await _contractApi.DeleteServiceRequestFileAsync(requestId);

            TempData[success ? "Success" : "Error"] =
                success ? "File deleted." : "Failed.";

            return RedirectToAction(nameof(Details), new { id = contractId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplaceServiceRequestFile(int requestId, int contractId, IFormFile file)
        {
            if (requestId <= 0 || contractId <= 0)
                return BadRequest("Invalid request");

            var success = await _contractApi.ReplaceServiceRequestFileAsync(requestId, file);

            TempData[success ? "Success" : "Error"] =
                success ? "File updated." : "Failed.";

            return RedirectToAction(nameof(Details), new { id = contractId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteServiceRequest(int requestId, int contractId)
        {
            if (requestId <= 0 || contractId <= 0)
                return BadRequest("Invalid request");

            var success = await _contractApi.DeleteServiceRequestAsync(requestId);

            TempData[success ? "Success" : "Error"] =
                success ? "Deleted." : "Failed.";

            return RedirectToAction(nameof(Details), new { id = contractId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAllServiceRequests(int contractId)
        {
            if (contractId <= 0)
                return BadRequest("Invalid contract id");

            var success = await _contractApi.DeleteAllServiceRequestsAsync(contractId);

            TempData[success ? "Success" : "Error"] =
                success ? "All deleted." : "Failed.";

            return RedirectToAction(nameof(Details), new { id = contractId });
        }
    }
}