using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Net.Http.Json;
using InventoryKeep.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryKeep.Controllers
{
    public class ProductsController : Controller
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5258/") // API base
        };

        // GET: Products
        public async Task<IActionResult> Index()
        {
            try
            {
                var products = await httpClient.GetFromJsonAsync<List<ProductDto>>("api/Products/GetProducts");
                return View(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return View(new List<ProductDto>()); // or show an error message
            }
        }


        // GET: Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await httpClient.GetFromJsonAsync<ProductDto>($"api/Products/GetProduct/{id}");
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            var companies = await httpClient.GetFromJsonAsync<List<Company>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companies, "CompanyId", "Name");

            return View();
        }

        // POST: Products/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductWithInventoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                // Reload companies for the dropdown
                var companies = await httpClient.GetFromJsonAsync<List<Company>>("api/Companies/GetCompanies");
                ViewBag.Companies = new SelectList(companies, "CompanyId", "Name");
                return View(dto);
            }

            // At this point, dto.ImageUrl should already contain the Cloudinary URL
            
            var response = await httpClient.PostAsJsonAsync("api/Products/AddProductWithInventory", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Product created successfully!";
                return RedirectToAction("Index");
            }

            // API returned error
            var errorContent = await response.Content.ReadAsStringAsync();
            ViewBag.Error = errorContent;

            // Reload companies in case of error
            var companiesList = await httpClient.GetFromJsonAsync<List<Company>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companiesList, "CompanyId", "Name");

            return View(dto);
        }


        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await httpClient.GetFromJsonAsync<ProductDto>($"api/Products/GetProduct/{id}");
            if (product == null) return NotFound();

            var dto = new UpdateProductDto
            {
                ProductNumber = product.ProductNumber,
                Name = product.Name,
                Make = product.Make,
                Description = product.Description,
                ImageUrl = product.ImageUrl
            };

            return View(dto);
        }

        // POST: Products/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateProductDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var response = await httpClient.PutAsJsonAsync($"api/Products/UpdateProduct/{id}", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction("Index");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            ViewBag.Error = errorContent;
            return View(dto);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await httpClient.GetFromJsonAsync<ProductDto>($"api/Products/GetProduct/{id}");
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Products/DeleteProduct/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Product deleted successfully!";
                return RedirectToAction("Index");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            TempData["Error"] = errorContent;
            return RedirectToAction("Index");
        }
    }
     // DTOs
    public class ProductDto
    {
        public int ProductId { get; set; }
        public int CompanyId { get; set; }
        public string ProductNumber { get; set; }
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CreateProductDto
    {
        public int CompanyId { get; set; }
        public string ProductNumber { get; set; }
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class UpdateProductDto
    {
        public string ProductNumber { get; set; }
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CreateProductWithInventoryDto
    {
        public string Name { get; set; }
        public string ProductNumber { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int CompanyId { get; set; }

        // Inventory info (now RackId instead of ShelfId)
        public int RackId { get; set; }
        public int Quantity { get; set; } = 0;
    }
}
