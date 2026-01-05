using assignment_4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace assignment_4.Controllers
{
    public class UpdateRequestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UpdateRequestController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/UpdateRequest
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UpdateRequestDTO>>> GetUpdateRequests()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            IQueryable<CitizenUpdateRequest> query = _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .Include(r => r.Department);

            // Filter by department for DepartmentOfficers
            if (userRole == "DepartmentOfficer")
            {
                var departmentId = int.Parse(User.FindFirst("DepartmentId")?.Value ?? "0");
                query = query.Where(r => r.RequestedByDepartmentId == departmentId);
            }

            var requests = await query
                .Select(r => new UpdateRequestDTO
                {
                    RequestId = r.RequestId,
                    CitizenId = r.CitizenId,
                    CitizenName = r.Citizen.FullName,
                    CNIC = r.Citizen.CNIC,
                    DepartmentName = r.Department.DepartmentName,
                    RequestedField = r.RequestedField,
                    OldValue = r.OldValue,
                    NewValue = r.NewValue,
                    Status = r.Status,
                    RequestedDate = r.RequestedDate
                })
                .ToListAsync();

            return Ok(requests);
        }

        // POST: api/UpdateRequest
        [HttpPost]
        [Authorize(Roles = "DepartmentOfficer")]
        public async Task<ActionResult<UpdateRequestDTO>> CreateUpdateRequest([FromBody] CreateUpdateRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var citizen = await _context.Citizens.FirstOrDefaultAsync(c => c.CNIC == dto.CNIC);
            if (citizen == null)
                return NotFound(new { message = "Citizen not found" });

            var departmentId = int.Parse(User.FindFirst("DepartmentId")?.Value ?? "0");

            // Validate restricted fields
            var restrictedFields = new[] { "CNIC", "DateOfBirth" };
            if (restrictedFields.Contains(dto.RequestedField))
                return BadRequest(new { message = $"{dto.RequestedField} cannot be modified" });

            // Get old value using reflection
            var property = typeof(Citizen).GetProperty(dto.RequestedField);
            if (property == null)
                return BadRequest(new { message = "Invalid field name" });

            var oldValue = property.GetValue(citizen)?.ToString();

            var updateRequest = new CitizenUpdateRequest
            {
                CitizenId = citizen.CitizenId,
                RequestedByDepartmentId = departmentId,
                RequestedField = dto.RequestedField,
                OldValue = oldValue,
                NewValue = dto.NewValue,
                Status = "Pending",
                RequestedDate = DateTime.UtcNow
            };

            _context.CitizenUpdateRequests.Add(updateRequest);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Update request submitted successfully", requestId = updateRequest.RequestId });
        }

        // PUT: api/UpdateRequest/process
        [HttpPut("process")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessUpdateRequest([FromBody] ProcessUpdateRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var request = await _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .FirstOrDefaultAsync(r => r.RequestId == dto.RequestId);

            if (request == null)
                return NotFound();

            if (request.Status != "Pending")
                return BadRequest(new { message = "Request has already been processed" });

            if (dto.Action == "Approve")
            {
                // Apply the update to citizen record
                var property = typeof(Citizen).GetProperty(request.RequestedField);
                if (property != null && property.CanWrite)
                {
                    var convertedValue = Convert.ChangeType(request.NewValue, property.PropertyType);
                    property.SetValue(request.Citizen, convertedValue);
                }

                request.Status = "Approved";
            }
            else if (dto.Action == "Reject")
            {
                request.Status = "Rejected";
            }
            else
            {
                return BadRequest(new { message = "Invalid action. Use 'Approve' or 'Reject'" });
            }

            request.ProcessedDate = DateTime.UtcNow;
            request.AdminComments = dto.AdminComments;

            await _context.SaveChangesAsync();

            return Ok(new { message = $"Request {request.Status.ToLower()} successfully" });
        }

        // GET: api/UpdateRequest/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UpdateRequestDTO>> GetUpdateRequest(int id)
        {
            var request = await _context.CitizenUpdateRequests
                .Include(r => r.Citizen)
                .Include(r => r.Department)
                .FirstOrDefaultAsync(r => r.RequestId == id);

            if (request == null)
                return NotFound();

            // Check authorization for DepartmentOfficers
            if (User.IsInRole("DepartmentOfficer"))
            {
                var departmentId = int.Parse(User.FindFirst("DepartmentId")?.Value ?? "0");
                if (request.RequestedByDepartmentId != departmentId)
                    return Forbid();
            }

            return Ok(new UpdateRequestDTO
            {
                RequestId = request.RequestId,
                CitizenId = request.CitizenId,
                CitizenName = request.Citizen.FullName,
                CNIC = request.Citizen.CNIC,
                DepartmentName = request.Department.DepartmentName,
                RequestedField = request.RequestedField,
                OldValue = request.OldValue,
                NewValue = request.NewValue,
                Status = request.Status,
                RequestedDate = request.RequestedDate
            });
        }
    }
}