using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Net.Http.Json;
using InventoryKeep.Models;

namespace InventoryKeep.Controllers
{
    public class WarehouseController : Controller
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5258/") // API base URL
        };

        // ================== WAREHOUSE ==================

        // GET: Warehouse
        public async Task<IActionResult> Index()
        {
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");
            return View(warehouses);
        }

        // GET: Warehouse/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");
            var warehouse = warehouses.FirstOrDefault(w => w.WarehouseId == id);
            if (warehouse == null) return NotFound();
            return View(warehouse);
        }

        // GET: Warehouse/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Warehouse/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateWarehouseDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var response = await httpClient.PostAsJsonAsync("api/Warehouse/AddWarehouse", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Warehouse/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");
            var warehouse = warehouses.FirstOrDefault(w => w.WarehouseId == id);
            if (warehouse == null) return NotFound();

            var dto = new UpdateWarehouseDto { Name = warehouse.Name };
            ViewBag.WarehouseId = warehouse.WarehouseId;
            return View(dto);
        }

        // POST: Warehouse/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateWarehouseDto dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/Warehouse/UpdateWarehouse/{id}", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Warehouse/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");
            var warehouse = warehouses.FirstOrDefault(w => w.WarehouseId == id);
            if (warehouse == null) return NotFound();
            return View(warehouse);
        }

        // POST: Warehouse/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Warehouse/RemoveWarehouse/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return RedirectToAction(nameof(Index));
        }

        // ================== RACK ==================

        // GET: Warehouse/AddRack/5
        public IActionResult AddRack(int warehouseId)
        {
            var dto = new CreateRackDto { WarehouseId = warehouseId };
            return View(dto);
        }

        // POST: Warehouse/AddRack
        [HttpPost]
        public async Task<IActionResult> AddRack(CreateRackDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var response = await httpClient.PostAsJsonAsync("api/Warehouse/AddRack", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Warehouse/EditRack/5
        public async Task<IActionResult> EditRack(int rackId, int warehouseId)
        {
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");
            var warehouse = warehouses.FirstOrDefault(w => w.WarehouseId == warehouseId);
            var rack = warehouse?.Racks.FirstOrDefault(r => r.RackId == rackId);
            if (rack == null) return NotFound();

            var dto = new UpdateRackDto { Name = rack.Name, ShelfName = rack.ShelfName };
            ViewBag.RackId = rack.RackId;
            ViewBag.WarehouseId = warehouseId;
            return View(dto);
        }

        // POST: Warehouse/EditRack
        [HttpPost]
        public async Task<IActionResult> EditRack(int rackId, UpdateRackDto dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/Warehouse/UpdateRack/{rackId}", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        // GET: Warehouse/DeleteRack/5
        public async Task<IActionResult> DeleteRack(int rackId, int warehouseId)
        {
            var warehouses = await httpClient.GetFromJsonAsync<List<WarehouseDto>>("api/Warehouse/GetWarehouses");
            var warehouse = warehouses.FirstOrDefault(w => w.WarehouseId == warehouseId);
            var rack = warehouse?.Racks.FirstOrDefault(r => r.RackId == rackId);
            if (rack == null) return NotFound();

            return View(rack);
        }

        // POST: Warehouse/DeleteRack/5
        [HttpPost, ActionName("DeleteRack")]
        public async Task<IActionResult> DeleteRackConfirmed(int rackId)
        {
            var response = await httpClient.DeleteAsync($"api/Warehouse/RemoveRack/{rackId}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return RedirectToAction(nameof(Index));
        }
    }

    
    public class WarehouseDto
    {
        public int WarehouseId { get; set; }
        public string Name { get; set; }
        public int LocationId { get; set; }
        public List<RackDto> Racks { get; set; } = new();
    }

    public class CreateWarehouseDto
    {
        public string Name { get; set; }
        public int LocationId { get; set; }
    }

    public class UpdateWarehouseDto
    {
        public string Name { get; set; }
    }

    public class RackDto
    {
        public int RackId { get; set; }
        public string Name { get; set; }
        public int WarehouseId { get; set; }
        public string? ShelfName { get; set; } // optional, replaced Shelf entity
    }

    public class CreateRackDto
    {
        public string Name { get; set; }
        public int WarehouseId { get; set; }
        public string? ShelfName { get; set; } // optional
    }

    public class UpdateRackDto
    {
        public string Name { get; set; }
        public string? ShelfName { get; set; } // optional
    }
}
