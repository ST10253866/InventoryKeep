using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Net.Http.Json;
using InventoryKeep.Models;
using System.Collections.Generic;
using ClosedXML.Excel;
using System.IO;
using System.Threading.Tasks;

namespace InventoryKeep.Controllers
{
    public class InventoryController : Controller
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5258/"),// API base
            Timeout = TimeSpan.FromMinutes(10) // Increase timeout
        };

        // GET: Inventory
        public async Task<IActionResult> Index()
        {
            var inventory = await httpClient.GetFromJsonAsync<List<InventoryDto>>("api/Inventory/GetInventory");
            return View(inventory);
        }

        // GET: Inventory/Create
        public async Task<IActionResult> Create()
        {
            var products = await httpClient.GetFromJsonAsync<List<ProductDto>>("api/Products/GetProducts");
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");

            ViewBag.Products = new SelectList(products, "ProductId", "Name");
            ViewBag.Racks = new SelectList(new List<RackDto>(), "RackId", "Name"); // filled via JS when warehouse selected
            ViewBag.Warehouses = new SelectList(warehouses, "WarehouseId", "Name");

            return View();
        }

        // POST: Inventory/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateInventoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid data submitted.";
                return View(dto);
            }

            var response = await httpClient.PostAsJsonAsync("api/Inventory/CreateInventory", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Inventory/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await httpClient.GetFromJsonAsync<InventoryDto>($"api/Inventory/GetInventoryItem/{id}");
            if (item == null) return NotFound();

            var products = await httpClient.GetFromJsonAsync<List<ProductDto>>("api/Products/GetProducts");
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");

            ViewBag.Products = new SelectList(products, "ProductId", "Name", item.ProductId);
            ViewBag.Racks = new SelectList(new List<RackDto>(), "RackId", "Name", item.RackId);
            ViewBag.Warehouses = new SelectList(warehouses, "WarehouseId", "Name", item.WarehouseId);

            return View(item);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateInventoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid data submitted.";
                return View(dto);
            }

            var response = await httpClient.PutAsJsonAsync($"api/Inventory/UpdateInventory/{id}", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Inventory/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await httpClient.GetFromJsonAsync<InventoryDto>($"api/Inventory/GetInventoryItem/{id}");
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: Inventory/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Inventory/DeleteInventory/{id}");
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> ExportInventoryExcel()
        {
            var inventory = await httpClient.GetFromJsonAsync<List<InventoryDto>>("api/Inventory/GetInventory");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Inventory");
            worksheet.Cell(1, 1).Value = "InventoryId";
            worksheet.Cell(1, 2).Value = "ProductName";
            worksheet.Cell(1, 3).Value = "Quantity";
            worksheet.Cell(1, 4).Value = "RackName";
            worksheet.Cell(1, 5).Value = "ShelfName";
            worksheet.Cell(1, 6).Value = "WarehouseName";

            for (int i = 0; i < inventory.Count; i++)
            {
                var item = inventory[i];
                worksheet.Cell(i + 2, 1).Value = item.InventoryId;
                worksheet.Cell(i + 2, 2).Value = item.ProductName;
                worksheet.Cell(i + 2, 3).Value = item.Quantity;
                worksheet.Cell(i + 2, 4).Value = item.RackName;
                worksheet.Cell(i + 2, 5).Value = item.ShelfName;
                worksheet.Cell(i + 2, 6).Value = item.WarehouseName;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Inventory.xlsx");
        }
        public async Task<IActionResult> ExportToExcel()
        {
            var response = await httpClient.GetAsync("api/Inventory/ExportToExcel");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to export Excel file.";
                return RedirectToAction(nameof(Index));
            }

            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Inventory.xlsx");
        }


    }
    public class InventoryDto
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int RackId { get; set; }
        public string RackName { get; set; }
        public string? ShelfName { get; set; }       // optional, stored in Rack
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
    }

    public class CreateInventoryDto
    {
        public int Quantity { get; set; } = 0;
        public int ProductId { get; set; }
        public int RackId { get; set; }  // changed from ShelfId
    }

    public class UpdateInventoryDto
    {
        public int Quantity { get; set; } = 0;
        public int ProductId { get; set; }
        public int RackId { get; set; }  // changed from ShelfId
    }
}
