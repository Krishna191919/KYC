using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Dbcontext;
using WebApplication3.Dto;
using WebApplication3.Model.Entity;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Guardiancontroller : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;

        public Guardiancontroller(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpPost("add/{personalInfoId}")]
        public async Task<IActionResult> AddGuardian(int personalInfoId, [FromBody] GuardianDto dto)
        {
            var person = await _dbcontext.Personalinfo.FirstOrDefaultAsync(p => p.Id == personalInfoId);
            if (person == null)
                return NotFound(new { Message = "Personal info not found" });

            if (person.GuardianId != null)
                return BadRequest(new { Message = "Guardian already exists for this person" });

            var guardian = new Guardian
            {
                FatherName = dto.FatherName,
                MotherName = dto.MotherName
            };

            _dbcontext.Guardian.Add(guardian);
            await _dbcontext.SaveChangesAsync();

            person.GuardianId = guardian.Id;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Message = "Guardian added and linked successfully", GuardianId = guardian.Id });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllGuardians()
        {
            var data = await _dbcontext.Guardian
                .Include(g => g.Personalinfo)
                .Select(g => new
                {
                    g.Id,
                    g.FatherName,
                    g.MotherName,
                    LinkedPerson = g.Personalinfo == null ? null : new
                    {
                        g.Personalinfo.Id,
                        g.Personalinfo.FirstName,
                        g.Personalinfo.LastName
                    }
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetGuardianById(int id)
        {
            var data = await _dbcontext.Guardian
                .Include(g => g.Personalinfo)
                .Where(g => g.Id == id)
                .Select(g => new
                {
                    g.Id,
                    g.FatherName,
                    g.MotherName,
                    LinkedPerson = g.Personalinfo == null ? null : new
                    {
                        g.Personalinfo.Id,
                        g.Personalinfo.FirstName,
                        g.Personalinfo.LastName
                    }
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound(new { Message = "Guardian not found" });

            return Ok(data);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateGuardian(int id, [FromBody] GuardianDto dto)
        {
            var guardian = await _dbcontext.Guardian.FirstOrDefaultAsync(g => g.Id == id);
            if (guardian == null)
                return NotFound(new { Message = "Guardian not found" });

            guardian.FatherName = dto.FatherName;
            guardian.MotherName = dto.MotherName;

            await _dbcontext.SaveChangesAsync();
            return Ok(new { Message = "Guardian updated successfully" });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteGuardian(int id)
        {
            var guardian = await _dbcontext.Guardian.FirstOrDefaultAsync(g => g.Id == id);
            if (guardian == null)
                return NotFound(new { Message = "Guardian not found" });

            _dbcontext.Guardian.Remove(guardian);
            await _dbcontext.SaveChangesAsync();
            return Ok(new { Message = "Guardian deleted successfully" });
        }
    }
}