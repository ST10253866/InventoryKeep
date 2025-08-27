using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Net.Http.Json;
using InventoryKeep.Models; // DTOs for WebApp

namespace InventoryKeep.Controllers
{
    public class CompaniesController : Controller
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5258/") // API base
        };

        // GET: Companies
        public async Task<IActionResult> Index()
        {
            var companies = await httpClient.GetFromJsonAsync<List<CompanyDto>>("api/Companies/GetCompanies");
            return View(companies);
        }

        // GET: Companies/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var company = await httpClient.GetFromJsonAsync<CompanyDto>($"api/Companies/GetCompany/{id}");
            if (company == null) return NotFound();
            return View(company);
        }

        // GET: Companies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Companies/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateCompanyDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var response = await httpClient.PostAsJsonAsync("api/Companies/CreateCompany", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Companies/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var company = await httpClient.GetFromJsonAsync<CompanyDto>($"api/Companies/GetCompany/{id}");
            if (company == null) return NotFound();

            var dto = new CreateCompanyDto { Name = company.Name };
            ViewBag.CompanyId = company.CompanyId;
            return View(dto);
        }

        // POST: Companies/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CreateCompanyDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CompanyId = id;
                return View(dto);
            }

            var response = await httpClient.PutAsJsonAsync($"api/Companies/UpdateCompany/{id}", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            ViewBag.CompanyId = id;
            return View(dto);
        }

        // GET: Companies/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var company = await httpClient.GetFromJsonAsync<CompanyDto>($"api/Companies/GetCompany/{id}");
            if (company == null) return NotFound();
            return View(company);
        }

        // POST: Companies/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Companies/DeleteCompany/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            var company = await httpClient.GetFromJsonAsync<CompanyDto>($"api/Companies/GetCompany/{id}");
            return View(company);
        }
    }
    public class CompanyDto
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
    }


    public class CreateCompanyDto
    {
        public string Name { get; set; }
    }

}
