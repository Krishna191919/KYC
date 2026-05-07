using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Dbcontext;
using WebApplication3.Dto;
using WebApplication3.Model.Entity;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Personalinfocontroller : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;

        public Personalinfocontroller(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpPost("add")]
        public async Task<IActionResult> CreatePersonalInfo([FromBody] PersonalInfoDto dto)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - dto.DateOfBirth.Year;
            if (dto.DateOfBirth > today.AddYears(-age)) age--;

            var personalinfo = new Personalinfo
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Age = age,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Status = dto.Status ?? "Pending"
            };

            _dbcontext.Personalinfo.Add(personalinfo);
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Message = "Personal info added successfully", PersonalInfoId = personalinfo.Id });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllPersonalInfo()
        {
            var data = await _dbcontext.Personalinfo
                .Include(p => p.Guardian)
                .Include(p => p.Document)
                .Select(p => new
                {
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.Age,
                    p.DateOfBirth,
                    p.PhoneNumber,
                    p.Email,
                    p.Status,
                    Guardian = p.Guardian == null ? null : new
                    {
                        p.Guardian.FatherName,
                        p.Guardian.MotherName
                    },
                    Document = p.Document == null ? null : new
                    {
                        p.Document.CitizenshipNumber,
                        p.Document.IssuedDate
                    }
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetPersonalInfoById(int id)
        {
            var data = await _dbcontext.Personalinfo
                .Include(p => p.Guardian)
                .Include(p => p.Document)
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.Age,
                    p.DateOfBirth,
                    p.PhoneNumber,
                    p.Email,
                    p.Status,
                    Guardian = p.Guardian == null ? null : new
                    {
                        p.Guardian.FatherName,
                        p.Guardian.MotherName
                    },
                    Document = p.Document == null ? null : new
                    {
                        p.Document.CitizenshipNumber,
                        p.Document.IssuedDate
                    }
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound(new { Message = "Personal info not found" });

            return Ok(data);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdatePersonalInfo(int id, [FromBody] PersonalInfoDto dto)
        {
            var existing = await _dbcontext.Personalinfo.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null)
                return NotFound(new { Message = "Personal info not found" });

            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - dto.DateOfBirth.Year;
            if (dto.DateOfBirth > today.AddYears(-age)) age--;

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.DateOfBirth = dto.DateOfBirth;
            existing.Age = age;
            existing.PhoneNumber = dto.PhoneNumber;
            existing.Email = dto.Email;
            existing.Status = dto.Status ?? existing.Status;

            await _dbcontext.SaveChangesAsync();
            return Ok(new { Message = "Personal info updated successfully" });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePersonalInfo(int id)
        {
            var data = await _dbcontext.Personalinfo.FirstOrDefaultAsync(x => x.Id == id);
            if (data == null)
                return NotFound(new { Message = "Personal info not found" });

            _dbcontext.Personalinfo.Remove(data);
            await _dbcontext.SaveChangesAsync();
            return Ok(new { Message = "Personal info deleted successfully" });
        }
    }
}