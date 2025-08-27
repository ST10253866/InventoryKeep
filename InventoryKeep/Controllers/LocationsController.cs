using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using InventoryKeep.Models;

namespace InventoryKeep.Controllers
{
    public class LocationsController : Controller
    {
        private static readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5258/") // API base address
        };

        // GET: Locations
        public async Task<IActionResult> Index()
        {
            var locations = await httpClient.GetFromJsonAsync<List<LocationDto>>("api/Locations/GetLocations");
            return View(locations);
        }

        // GET: Locations/Create
        public async Task<IActionResult> Create()
        {
            var companies = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companies, "CompanyId", "Name");
            return View();
        }

        // POST: Locations/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateLocationDto dto)
        {
            if (!ModelState.IsValid)
            {
                var companies = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
                ViewBag.Companies = new SelectList(companies, "CompanyId", "Name");
                return View(dto);
            }

            var response = await httpClient.PostAsJsonAsync("api/Locations/CreateLocation", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            var companyList = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companyList, "CompanyId", "Name");
            return View(dto);
        }

        // GET: Locations/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var location = await httpClient.GetFromJsonAsync<LocationDto>($"api/Locations/GetLocation/{id}");
            if (location == null) return NotFound();

            var companies = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companies, "CompanyId", "Name", location.CompanyId);

            var dto = new UpdateLocationDto
            {
                Name = location.Name,
                CompanyId = location.CompanyId
            };

            ViewBag.LocationId = location.LocationId;
            return View(dto);
        }

        // POST: Locations/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateLocationDto dto)
        {
            if (!ModelState.IsValid)
            {
                var companies = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
                ViewBag.Companies = new SelectList(companies, "CompanyId", "Name", dto.CompanyId);
                ViewBag.LocationId = id;
                return View(dto);
            }

            var response = await httpClient.PutAsJsonAsync($"api/Locations/UpdateLocation/{id}", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            var companyList = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companyList, "CompanyId", "Name", dto.CompanyId);
            ViewBag.LocationId = id;
            return View(dto);
        }

        // GET: Locations/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var location = await httpClient.GetFromJsonAsync<LocationDto>($"api/Locations/GetLocation/{id}");
            if (location == null) return NotFound();
            return View(location);
        }

        // POST: Locations/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Locations/DeleteLocation/{id}");
            return RedirectToAction("Index");
        }
    }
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
