using AutoMapper;
using GLMS.API.Services;
using GLMS.MVC.Services.Interfaces;
using GLMS.Shared.DTOs.ContractDTOs;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMS.Shared.Enums;
using GLMSAPI.Data;
using GLMSAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace GLMSAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/contracts")]
    public class ContractsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IClientAuthorizationService _authService;
        private readonly IFileValidationService _fileValidationService;
        private readonly ICurrencyService _currencyService;
        private readonly IWebHostEnvironment _env;

        public ContractsController(
            AppDbContext context,
            IMapper mapper,
            IClientAuthorizationService authService,
            IFileValidationService fileValidationService,
            ICurrencyService currencyService,
            IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _authService = authService;
            _fileValidationService = fileValidationService;
            _currencyService = currencyService;
            _env = env;
        }

        // CONTRACTS
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<ContractDTO>>> GetMyContracts()
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contracts = await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .Where(c => c.Client.UserId == userId)
                .ToListAsync();

            return Ok(_mapper.Map<List<ContractDTO>>(contracts));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<ContractDTO>>> GetContracts(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] ContractStatus? status)
        {
            var query = _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            var contracts = await query.ToListAsync();

            return Ok(_mapper.Map<List<ContractDTO>>(contracts));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("client/{clientId}")]
        public async Task<ActionResult<IEnumerable<ContractDTO>>> GetByClientId(int clientId)
        {
            var contracts = await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .Where(c => c.ClientId == clientId)
                .ToListAsync();

            return Ok(_mapper.Map<List<ContractDTO>>(contracts));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContractDTO>> GetContract(int id)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contract = await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.Id == id && c.Client.UserId == userId);

            if (contract == null)
                return NotFound();

            return Ok(_mapper.Map<ContractDTO>(contract));
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract(
           [FromForm] CreateContractDTO dto,
           IFormFile? AgreementFile)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (client == null)
                return BadRequest("Client not found");

            var contract = _mapper.Map<Contract>(dto);

            contract.ClientId = client.Id;
            contract.DateCreated = DateTime.UtcNow;
            contract.StartDate = DateTime.UtcNow;

            // AGREEMENT FILE UPLOAD
            if (AgreementFile != null && AgreementFile.Length > 0)
            {
                var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

                contract.AgreementFilePath =
                    await _fileValidationService.ValidateAndSaveFileAsync(
                        AgreementFile,
                        uploadPath);
            }

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            // SERVICE REQUESTS
            if (dto.ServiceRequests != null && dto.ServiceRequests.Count > 0)
            {
                foreach (var srDto in dto.ServiceRequests)
                {
                    // skip empty rows (important for JS dynamic forms)
                    if (string.IsNullOrWhiteSpace(srDto.Name) &&
                        string.IsNullOrWhiteSpace(srDto.Description) &&
                        srDto.UsdAmount <= 0)
                        continue;

                    var entity = _mapper.Map<ServiceRequest>(srDto);

                    entity.ContractId = contract.Id;
                    entity.Status = RequestStatus.Draft;
                    entity.UploadedAt = DateTime.UtcNow;

                    entity.ZarAmount =
                        await _currencyService.ConvertUsdToZar(srDto.UsdAmount);

                    // FILE UPLOAD
                    if (srDto.File != null && srDto.File.Length > 0)
                    {
                        var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

                        entity.FilePath =
                            await _fileValidationService.ValidateAndSaveFileAsync(
                                srDto.File,
                                uploadPath);
                    }

                    _context.ServiceRequests.Add(entity);
                }

                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                contractId = contract.Id,
                message = "Contract created successfully"
            });
        }

        [HttpPut("{id}")]
        [Consumes("application/json")]
        public async Task<IActionResult> UpdateContract(int id, [FromBody] UpdateContractDTO dto)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == id && c.Client.UserId == userId);

            if (contract == null)
                return NotFound();

            _mapper.Map(dto, contract);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContract(int id)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == id && c.Client.UserId == userId);

            if (contract == null)
                return NotFound();


            var hasRequests = await _context.ServiceRequests
                .AnyAsync(sr => sr.ContractId == id);

            if (hasRequests)
                return BadRequest(new
                {
                    message = "Cannot delete contract",
                    reason = "HasServiceRequests"
                });

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            if (!string.IsNullOrEmpty(contract.AgreementFilePath))
            {
                var filePath = Path.Combine(uploadPath, contract.AgreementFilePath);
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // CONTRACT FILES
        [HttpPost("{id}/file")]
        public async Task<IActionResult> ReplaceContractFile(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File is required." });

            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.Client.UserId == userId);

            if (contract == null)
                return NotFound();

            if (contract.Status == ContractStatus.Expired ||
                contract.Status == ContractStatus.OnHold ||
                contract.EndDate < DateTime.UtcNow)
            {
                return BadRequest(new
                {
                    message = "Contract is not active. File cannot be modified."
                });
            }

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            // SAFELY DELETE OLD FILE
            if (!string.IsNullOrWhiteSpace(contract.AgreementFilePath))
            {
                _fileValidationService.DeleteFile(contract.AgreementFilePath, uploadPath);
            }

            // UPLOAD NEW FILE
            contract.AgreementFilePath =
                await _fileValidationService.ValidateAndSaveFileAsync(file, uploadPath);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                contractId = contract.Id,
                filePath = contract.AgreementFilePath,
                message = "Contract file replaced successfully"
            });
        }

        [HttpDelete("{id}/file")]
        public async Task<IActionResult> DeleteContractFile(int id)
        {

            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.Client.UserId == userId);
                    
                    if (contract == null)
                return NotFound();

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            if (!string.IsNullOrEmpty(contract.AgreementFilePath))
                _fileValidationService.DeleteFile(contract.AgreementFilePath, uploadPath);

            contract.AgreementFilePath = null;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("{contractId}/service-requests")]
        public async Task<IActionResult> AddServiceRequest(
            int contractId,
            [FromForm] CreateServiceRequestDTO dto,
            IFormFile? file)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c =>
                    c.Id == contractId &&
                    c.Client.UserId == userId);

            if (contract == null)
                return NotFound();

            // BUSINESS RULE
            if (!CanCreateServiceRequest(contract))
            {
                return BadRequest(new { message = "Contract is not active." });
            }

            var entity = await CreateServiceRequestEntity(dto, file, contract.Id);

            _context.ServiceRequests.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                entity.Id,
                message = "Service request created successfully"
            });
        }


        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ContractStatus status)
        {

            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null)
                return NotFound();

            if (!_authService.CanAccessContract(contract, User))
                return Forbid();

            contract.Status = status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("service-requests/{id}")]
        public async Task<IActionResult> UpdateServiceRequest(int id, [FromBody] CreateServiceRequestDTO dto)
        {
            var entity = await _context.ServiceRequests.FindAsync(id);

            if (entity == null)
                return NotFound();

            _mapper.Map(dto, entity);

            entity.ZarAmount = await _currencyService.ConvertUsdToZar(dto.UsdAmount);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("service-requests/{id}")]
        public async Task<IActionResult> DeleteServiceRequest(int id)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var request = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(sr =>
                    sr.Id == id &&
                    sr.Contract.Client.UserId == userId);

            if (request == null)
                return NotFound();

            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("service-requests/contract/{contractId}")]
        public async Task<IActionResult> DeleteAllForContract(int contractId)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var requests = _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .Where(sr =>
                    sr.ContractId == contractId &&
                    sr.Contract.Client.UserId == userId);

            if (!requests.Any())
                return Ok();

            _context.ServiceRequests.RemoveRange(requests);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
        // SERVICE REQUEST FILES
        [HttpPost("service-requests/{id}/file")]
        public async Task<IActionResult> ReplaceServiceRequestFile(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest();

            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var sr = await _context.ServiceRequests
                .Include(x => x.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Contract.Client.UserId == userId);

            if (sr == null)
                return NotFound();

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            if (!string.IsNullOrEmpty(sr.FilePath))
                _fileValidationService.DeleteFile(sr.FilePath, uploadPath);

            sr.FilePath =
                await _fileValidationService.ValidateAndSaveFileAsync(file, uploadPath);

            await _context.SaveChangesAsync();

            return Ok(sr.FilePath);
        }

        [HttpDelete("service-requests/{id}/file")]
        public async Task<IActionResult> DeleteServiceRequestFile(int id)
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var sr = await _context.ServiceRequests
                .Include(x => x.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Contract.Client.UserId == userId);

            if (sr == null)
                return NotFound();

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

            if (!string.IsNullOrEmpty(sr.FilePath))
                _fileValidationService.DeleteFile(sr.FilePath, uploadPath);

            sr.FilePath = null;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("currency/convert")]
        public async Task<IActionResult> Convert(decimal usd)
        {
            var zar = await _currencyService.ConvertUsdToZar(usd);
            return Ok(new { zarAmount = zar });
        }

        private async Task<ServiceRequest> CreateServiceRequestEntity(
            CreateServiceRequestDTO dto, IFormFile? file, int contractId)
        {
            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new Exception("Invalid service request");

            var entity = _mapper.Map<ServiceRequest>(dto);

            entity.ContractId = contractId;
            entity.Status = RequestStatus.Draft;
            entity.UploadedAt = DateTime.UtcNow;
            entity.ZarAmount = await _currencyService.ConvertUsdToZar(dto.UsdAmount);

            if (file != null && file.Length > 0)
            {
                var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads");

                entity.FilePath =
                    await _fileValidationService.ValidateAndSaveFileAsync(file, uploadPath);
            }

            return entity;
        }

        private bool CanCreateServiceRequest(Contract contract)
        {
            return contract.Status != ContractStatus.Expired
                && contract.Status != ContractStatus.OnHold
                && contract.EndDate >= DateTime.UtcNow;
        }
    }
}