using AutoMapper;
using GLMS.API.Services;
using GLMS.MVC.Services.Interfaces;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMS.Shared.Enums;
using GLMSAPI.Data;
using GLMSAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMSAPI.Controllers
{
    [Authorize]
    [Route("api/service-requests")]
    [ApiController]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IClientAuthorizationService _authService;
        private readonly IFileValidationService _fileValidationService;
        private readonly ICurrencyService _currencyService;
        private readonly IWebHostEnvironment _env;


        public ServiceRequestsController(
        AppDbContext context, 
        IMapper mapper,
        IClientAuthorizationService authService,
        IFileValidationService fileValidationService,
        IWebHostEnvironment env,
        ICurrencyService currencyService)
        {
            _context = context;
            _mapper = mapper;
            _authService = authService;
            _fileValidationService = fileValidationService;
            _currencyService = currencyService;
            _env = env;
        }

        // GET: api/service-requests
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<ServiceRequestDTO>>> GetMyServiceRequests()
        {
            var userId = _authService.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var requests = await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .Where(sr => sr.Contract.Client.UserId == userId)
                .ToListAsync();

            return Ok(_mapper.Map<List<ServiceRequestDTO>>(requests));
        }

        // GET: api/service-requests/5
        [Authorize(Roles = "Admin")]
        [HttpGet("contract/{contractId}")]
        public async Task<ActionResult<IEnumerable<ServiceRequestDTO>>> GetByContract(int contractId)
        {
            var exists = await _context.Contracts.AnyAsync(c => c.Id == contractId);

            if (!exists)
                return NotFound("Contract not found");

            var requests = await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Contract)
                .Where(sr => sr.ContractId == contractId)
                .ToListAsync();

            return Ok(_mapper.Map<List<ServiceRequestDTO>>(requests));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceRequestDTO>> GetServiceRequest(int id)
        {
            var entity = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (entity == null)
                return NotFound();

            var userId = _authService.GetUserId(User);

            if (!_authService.CanAccessServiceRequest(entity, User))
                return Forbid();

            return Ok(_mapper.Map<ServiceRequestDTO>(entity));
        }

        // POST: api/servicerequests
        [HttpPost]
        public async Task<IActionResult> CreateServiceRequest(
    int contractId,
    [FromForm] CreateServiceRequestDTO dto,
    IFormFile? file)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null)
                return NotFound("Parent contract not found.");

            if (!_authService.CanAccessContract(contract, User))
                return Forbid();

            if (contract.Status == ContractStatus.Expired ||
                contract.Status == ContractStatus.OnHold)
            {
                return BadRequest(
                    "Cannot create service request for an inactive contract.");
            }

            var entity = _mapper.Map<ServiceRequest>(dto);

            entity.ContractId = contractId;

            // Calculate ZAR
            entity.ZarAmount =
                await _currencyService.ConvertUsdToZar(dto.UsdAmount);

            if (file != null)
            {
                entity.FileName =
                    await _fileValidationService.ValidateAndSaveFileAsync(
                        file,
                        Path.Combine(_env.ContentRootPath, "Uploads"));
            }

            _context.ServiceRequests.Add(entity);

            await _context.SaveChangesAsync();

            var result = _mapper.Map<ServiceRequestDTO>(entity);

            return CreatedAtAction(
                nameof(GetServiceRequest),
                new { id = entity.Id },
                result);
        }

        // PUT: api/servicerequests/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateServiceRequest(
    int id,
    [FromForm] CreateServiceRequestDTO dto,
    IFormFile? file)
        {
            var entity = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (entity == null)
                return NotFound();

            if (!_authService.CanAccessServiceRequest(entity, User))
                return Forbid();

            if (entity.Contract.Status == ContractStatus.Expired ||
                entity.Contract.Status == ContractStatus.OnHold)
            {
                return BadRequest(
                    "Cannot link service request to an inactive contract.");
            }

            _mapper.Map(dto, entity);

            if (entity.ContractId == 0)
                entity.ContractId = entity.Contract.Id;

            entity.ZarAmount =
                await _currencyService.ConvertUsdToZar(dto.UsdAmount);

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            if (file != null)
            {
                _fileValidationService.DeleteFile(
                    entity.FileName,
                    uploadPath);

                entity.FileName =
                    await _fileValidationService.ValidateAndSaveFileAsync(
                        file,
                        uploadPath);
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] RequestStatus status)
        {
            var entity = await _context.ServiceRequests.FindAsync(id);

            if (entity == null)
                return NotFound();

            if (!_authService.CanAccessServiceRequest(entity, User))
                return Forbid();

            entity.Status = status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/servicerequests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteServiceRequest(int id)
        {

            var entity = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (entity == null)
                return NotFound();
                
            if (!_authService.CanAccessServiceRequest(entity, User))
                return Forbid();

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            if (!string.IsNullOrEmpty(entity.FileName))
            {
                var filePath = Path.Combine(uploadPath, entity.FileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.ServiceRequests.Remove(entity);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}