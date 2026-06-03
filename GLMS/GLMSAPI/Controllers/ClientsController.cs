using AutoMapper;
using GLMS.Shared.DTOs.ClientDTOs;
using GLMSAPI.Data;
using GLMSAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GLMS.API.Services;

namespace GLMSAPI.Controllers
{

    [Route("api/clients")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IClientAuthorizationService _authService;

        public ClientsController(
        AppDbContext context, 
        IMapper mapper, 
        UserManager<ApplicationUser> userManager,
        IClientAuthorizationService authService)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _authService = authService;
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<ActionResult<ClientProfileDTO>> GetMyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var client = await _context.Clients
                .AsNoTracking()
                .Include(c => c.Contracts)
                .ThenInclude(co => co.ServiceRequests)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (client == null)
                return NotFound();

            return Ok(_mapper.Map<ClientProfileDTO>(client));
        }

        // GET: api/Clients
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
        {
            var clients = await _context.Clients
                .AsNoTracking()
                .ToListAsync();

            return Ok(_mapper.Map<List<ClientDTO>>(clients));
        }

        // GET: api/Clients/5
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDTO>> GetClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return NotFound();

            return Ok(_mapper.Map<ClientDTO>(client));
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterClient(RegisterClientDTO dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.Name,
                PhoneNumber = dto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, "Client");

            var client = new Client
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Region = dto.Region,
                UserId = user.Id
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // PUT: api/Clients/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, UpdateClientDTO dto)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var client = await _context.Clients.FindAsync(id);

            if (client == null)
                return NotFound();

            if (!_authService.CanAccessClient(User, client.UserId))
                return Forbid();

            _mapper.Map(dto, client);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Clients/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {

            if (id <= 0)
                return BadRequest("Invalid id");

            var hasContracts = await _context.Contracts.AnyAsync(c => c.ClientId == id);
            if (hasContracts)
                return BadRequest("Client has contracts.");

            var client = await _context.Clients
                .Where(c => c.Id == id)
                .Select(c => new { c.Id, c.UserId })
                .FirstOrDefaultAsync();

            if (client == null)
                return NotFound();

            if (!_authService.CanAccessClient(User, client.UserId))
                return Forbid();

            _context.Clients.Remove(new Client { Id = client.Id });
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}