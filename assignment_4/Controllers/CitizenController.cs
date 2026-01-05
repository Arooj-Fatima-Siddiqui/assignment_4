using assignment_4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assignment_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CitizenController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CitizenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Citizen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CitizenDTO>>> GetCitizens()
        {
            var citizens = await _context.Citizens
                .Select(c => new CitizenDTO
                {
                    CitizenId = c.CitizenId,
                    FullName = c.FullName,
                    CNIC = c.CNIC,
                    FatherName = c.FatherName,
                    DateOfBirth = c.DateOfBirth,
                    Gender = c.Gender,
                    Address = c.Address,
                    MaritalStatus = c.MaritalStatus,
                    Nationality = c.Nationality,
                    IsAlive = c.IsAlive,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();

            return Ok(citizens);
        }

        // GET: api/Citizen/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CitizenDTO>> GetCitizen(int id)
        {
            var citizen = await _context.Citizens.FindAsync(id);

            if (citizen == null)
                return NotFound();

            return Ok(new CitizenDTO
            {
                CitizenId = citizen.CitizenId,
                FullName = citizen.FullName,
                CNIC = citizen.CNIC,
                FatherName = citizen.FatherName,
                DateOfBirth = citizen.DateOfBirth,
                Gender = citizen.Gender,
                Address = citizen.Address,
                MaritalStatus = citizen.MaritalStatus,
                Nationality = citizen.Nationality,
                IsAlive = citizen.IsAlive,
                CreatedDate = citizen.CreatedDate
            });
        }

        // POST: api/Citizen
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CitizenDTO>> CreateCitizen(CreateCitizenDTO createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check for duplicate CNIC
            var existingCitizen = await _context.Citizens
                .FirstOrDefaultAsync(c => c.CNIC == createDto.CNIC);

            if (existingCitizen != null)
                return BadRequest(new { message = "Citizen with this CNIC already exists" });

            var citizen = new Citizen
            {
                FullName = createDto.FullName,
                CNIC = createDto.CNIC,
                FatherName = createDto.FatherName,
                DateOfBirth = createDto.DateOfBirth,
                Gender = createDto.Gender,
                Address = createDto.Address,
                MaritalStatus = createDto.MaritalStatus,
                Nationality = "Pakistani",
                IsAlive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.Citizens.Add(citizen);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCitizen), new { id = citizen.CitizenId }, new CitizenDTO
            {
                CitizenId = citizen.CitizenId,
                FullName = citizen.FullName,
                CNIC = citizen.CNIC,
                FatherName = citizen.FatherName,
                DateOfBirth = citizen.DateOfBirth,
                Gender = citizen.Gender,
                Address = citizen.Address,
                MaritalStatus = citizen.MaritalStatus,
                Nationality = citizen.Nationality,
                IsAlive = citizen.IsAlive,
                CreatedDate = citizen.CreatedDate
            });
        }

        // GET: api/Citizen/search/{cnic}
        [HttpGet("search/{cnic}")]
        public async Task<ActionResult<CitizenDTO>> SearchByCNIC(string cnic)
        {
            var citizen = await _context.Citizens
                .FirstOrDefaultAsync(c => c.CNIC == cnic);

            if (citizen == null)
                return NotFound();

            return Ok(new CitizenDTO
            {
                CitizenId = citizen.CitizenId,
                FullName = citizen.FullName,
                CNIC = citizen.CNIC,
                FatherName = citizen.FatherName,
                DateOfBirth = citizen.DateOfBirth,
                Gender = citizen.Gender,
                Address = citizen.Address,
                MaritalStatus = citizen.MaritalStatus,
                Nationality = citizen.Nationality,
                IsAlive = citizen.IsAlive,
                CreatedDate = citizen.CreatedDate
            });
        }
    }
}