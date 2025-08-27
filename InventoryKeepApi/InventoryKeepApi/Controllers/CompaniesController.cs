using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryKeepApi.Data;
using InventoryKeepApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryKeepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CompaniesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Companies/GetCompanies
        [HttpGet("GetCompanies")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies()
        {
            var companies = await _context.Companies
                .Select(c => new CompanyDto
                {
                    CompanyId = c.CompanyId,
                    Name = c.Name
                })
                .ToListAsync();

            return Ok(companies);
        }

        // GET: api/Companies/GetCompany/5
        [HttpGet("GetCompany/{id}")]
        public async Task<ActionResult<CompanyDto>> GetCompany(int id)
        {
            var company = await _context.Companies
                .Where(c => c.CompanyId == id)
                .Select(c => new CompanyDto
                {
                    CompanyId = c.CompanyId,
                    Name = c.Name
                })
                .FirstOrDefaultAsync();

            if (company == null) return NotFound();

            return Ok(company);
        }

        // POST: api/Companies/CreateCompany
        [HttpPost("CreateCompany")]
        public async Task<ActionResult<CompanyDto>> CreateCompany([FromBody] CreateCompanyDto dto)
        {
            var company = new Company
            {
                Name = dto.Name
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var result = new CompanyDto
            {
                CompanyId = company.CompanyId,
                Name = company.Name
            };

            return CreatedAtAction(nameof(GetCompany), new { id = company.CompanyId }, result);
        }

        // PUT: api/Companies/UpdateCompany/5
        [HttpPut("UpdateCompany/{id}")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] CreateCompanyDto dto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return NotFound();

            company.Name = dto.Name;
            _context.Entry(company).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Companies/DeleteCompany/5
        [HttpDelete("DeleteCompany/{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return NotFound();

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // DTOs
    public class CreateCompanyDto
    {
        public string Name { get; set; }
    }

    public class CompanyDto
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
    }
}
