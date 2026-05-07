using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Dbcontext;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Kyccontroller : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;

        public Kyccontroller(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet("full-profile/{personalInfoId}")]
        public async Task<IActionResult> GetFullKycProfile(int personalInfoId)
        {
            var person = await _dbcontext.Personalinfo
                .Include(p => p.Guardian)
                .Include(p => p.Document)
                .FirstOrDefaultAsync(p => p.Id == personalInfoId);

            if (person == null)
                return NotFound(new { Message = "Person not found" });

            return Ok(new
            {
                PersonalInfo = new
                {
                    person.Id,
                    person.FirstName,
                    person.LastName,
                    person.Age,
                    person.DateOfBirth,
                    person.PhoneNumber,
                    person.Email,
                    person.Status
                },
                Guardian = person.Guardian == null ? null : new
                {
                    person.Guardian.Id,
                    person.Guardian.FatherName,
                    person.Guardian.MotherName
                },
                Document = person.Document == null ? null : new
                {
                    person.Document.Id,
                    person.Document.CitizenshipNumber,
                    person.Document.IssuedDate
                },
                KycComplete = person.Guardian != null && person.Document != null
            });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllKycStatus()
        {
            var data = await _dbcontext.Personalinfo
                .Include(p => p.Guardian)
                .Include(p => p.Document)
                .Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName,
                    p.Email,
                    p.PhoneNumber,
                    p.Status,
                    HasGuardian = p.Guardian != null,
                    HasDocument = p.Document != null,
                    KycComplete = p.Guardian != null && p.Document != null
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpPatch("approve/{personalInfoId}")]
        public async Task<IActionResult> ApproveKyc(int personalInfoId)
        {
            var person = await _dbcontext.Personalinfo
                .Include(p => p.Guardian)
                .Include(p => p.Document)
                .FirstOrDefaultAsync(p => p.Id == personalInfoId);

            if (person == null)
                return NotFound(new { Message = "Person not found" });

            if (person.Guardian == null || person.Document == null)
                return BadRequest(new { Message = "KYC is incomplete. Please add Guardian and Document first." });

            person.Status = "Approved";
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Message = $"KYC for {person.FirstName} {person.LastName} has been approved." });
        }

        [HttpPatch("reject/{personalInfoId}")]
        public async Task<IActionResult> RejectKyc(int personalInfoId)
        {
            var person = await _dbcontext.Personalinfo.FirstOrDefaultAsync(p => p.Id == personalInfoId);
            if (person == null)
                return NotFound(new { Message = "Person not found" });

            person.Status = "Rejected";
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Message = $"KYC for {person.FirstName} {person.LastName} has been rejected." });
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingKyc()
        {
            var data = await _dbcontext.Personalinfo
                .Include(p => p.Guardian)
                .Include(p => p.Document)
                .Where(p => p.Status == "Pending")
                .Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName,
                    p.Email,
                    p.PhoneNumber,
                    HasGuardian = p.Guardian != null,
                    HasDocument = p.Document != null
                })
                .ToListAsync();

            return Ok(data);
        }
    }
}