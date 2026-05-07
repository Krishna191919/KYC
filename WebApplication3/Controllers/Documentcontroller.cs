using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Dbcontext;
using WebApplication3.Dto;
using WebApplication3.Model.Entity;

namespace WebApplication3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Documentcontroller : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;

        public Documentcontroller(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpPost("add/{personalInfoId}")]
        public async Task<IActionResult> AddDocument(int personalInfoId, [FromBody] DocumentDto dto)
        {
            var person = await _dbcontext.Personalinfo.FirstOrDefaultAsync(p => p.Id == personalInfoId);
            if (person == null)
                return NotFound(new { Message = "Personal info not found" });

            if (person.DocumentId != null)
                return BadRequest(new { Message = "Document already exists for this person" });

            var document = new Document
            {
                CitizenshipNumber = dto.CitizenshipNumber,
                IssuedDate = dto.IssuedDate
            };

            _dbcontext.Document.Add(document);
            await _dbcontext.SaveChangesAsync();

            person.DocumentId = document.Id;
            await _dbcontext.SaveChangesAsync();

            return Ok(new { Message = "Document added and linked successfully", DocumentId = document.Id });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllDocuments()
        {
            var data = await _dbcontext.Document
                .Include(d => d.Personalinfo)
                .Select(d => new
                {
                    d.Id,
                    d.CitizenshipNumber,
                    d.IssuedDate,
                    LinkedPerson = d.Personalinfo == null ? null : new
                    {
                        d.Personalinfo.Id,
                        d.Personalinfo.FirstName,
                        d.Personalinfo.LastName
                    }
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var data = await _dbcontext.Document
                .Include(d => d.Personalinfo)
                .Where(d => d.Id == id)
                .Select(d => new
                {
                    d.Id,
                    d.CitizenshipNumber,
                    d.IssuedDate,
                    LinkedPerson = d.Personalinfo == null ? null : new
                    {
                        d.Personalinfo.Id,
                        d.Personalinfo.FirstName,
                        d.Personalinfo.LastName
                    }
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound(new { Message = "Document not found" });

            return Ok(data);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateDocument(int id, [FromBody] DocumentDto dto)
        {
            var document = await _dbcontext.Document.FirstOrDefaultAsync(d => d.Id == id);
            if (document == null)
                return NotFound(new { Message = "Document not found" });

            document.CitizenshipNumber = dto.CitizenshipNumber;
            document.IssuedDate = dto.IssuedDate;

            await _dbcontext.SaveChangesAsync();
            return Ok(new { Message = "Document updated successfully" });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _dbcontext.Document.FirstOrDefaultAsync(d => d.Id == id);
            if (document == null)
                return NotFound(new { Message = "Document not found" });

            _dbcontext.Document.Remove(document);
            await _dbcontext.SaveChangesAsync();
            return Ok(new { Message = "Document deleted successfully" });
        }
    }
}