using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryKeepApi.Data;
using InventoryKeepApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace InventoryKeepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public LocationsController(AppDbContext context) => _context = context;



        // GET: api/Locations/GetLocations
        [HttpGet("GetLocations")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetLocations()
        {
            var locations = await _context.Locations
                .Include(l => l.Company)
                .Select(l => new LocationDto
                {
                    LocationId = l.LocationId,
                    Name = l.Name,
                    CompanyId = l.CompanyId,
                    CompanyName = l.Company.Name
                })
                .ToListAsync();

            return locations;
        }

        // GET: api/Locations/GetLocation/5
        [HttpGet("GetLocation/{id}")]
        public async Task<ActionResult<LocationDto>> GetLocation(int id)
        {
            var location = await _context.Locations
                .Include(l => l.Company)
                .Where(l => l.LocationId == id)
                .Select(l => new LocationDto
                {
                    LocationId = l.LocationId,
                    Name = l.Name,
                    CompanyId = l.CompanyId,
                    CompanyName = l.Company.Name
                })
                .FirstOrDefaultAsync();

            if (location == null)
                return NotFound();

            return location;
        }

        // POST: api/Locations/CreateLocation
        [HttpPost("CreateLocation")]
        public async Task<ActionResult<LocationDto>> CreateLocation([FromBody] CreateLocationDto dto)
        {
            var location = new Location
            {
                Name = dto.Name,
                CompanyId = dto.CompanyId
            };

            _context.Locations.Add(location);
            await _context.SaveChangesAsync();

            // Return DTO for the created location
            var result = await _context.Locations
                .Include(l => l.Company)
                .Where(l => l.LocationId == location.LocationId)
                .Select(l => new LocationDto
                {
                    LocationId = l.LocationId,
                    Name = l.Name,
                    CompanyId = l.CompanyId,
                    CompanyName = l.Company.Name
                })
                .FirstOrDefaultAsync();

            return CreatedAtAction(nameof(GetLocation), new { id = location.LocationId }, result);
        }

        // PUT: api/Locations/UpdateLocation/5
        [HttpPut("UpdateLocation/{id}")]
        public async Task<IActionResult> UpdateLocation(int id, [FromBody] UpdateLocationDto dto)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
                return NotFound();

            location.Name = dto.Name;
            location.CompanyId = dto.CompanyId;

            _context.Entry(location).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Locations/DeleteLocation/5
        [HttpDelete("DeleteLocation/{id}")]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
                return NotFound();

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
    
      // DTOs
        public class LocationDto
        {
            public int LocationId { get; set; }
            public string Name { get; set; }
            public int CompanyId { get; set; }
            public string CompanyName { get; set; }
        }

        public class CreateLocationDto
        {
            public string Name { get; set; }
            public int CompanyId { get; set; }
        }

        public class UpdateLocationDto
        {
            public string Name { get; set; }
            public int CompanyId { get; set; }
        }
}
