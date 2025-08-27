using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using InventoryKeep.Models;

namespace InventoryKeep.Controllers
{
    public class UsersController : Controller
    {
        private static readonly HttpClient httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5258/") // API base
        };

  
       
        public async Task<IActionResult> Index()
        {
            var users = await httpClient.GetFromJsonAsync<List<UserDto>>("api/Users/GetUsers");
            return View(users);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await httpClient.GetFromJsonAsync<UserDto>($"api/Users/GetUser/{id}");
            if (user == null) return NotFound();
            return View(user);
        }

       // GET: Users/Register
        public async Task<IActionResult> Register()
        {
            var companies = await httpClient.GetFromJsonAsync<List<Company>>("api/Companies/GetCompanies");
            ViewBag.Companies = new SelectList(companies, "CompanyId", "Name");
            ViewBag.Roles = new SelectList(new List<string> { "Admin", "User", "Manager" });
            return View();
        }

 
        [HttpPost]
        public async Task<IActionResult> Register(CreateUserDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var response = await httpClient.PostAsJsonAsync("api/Users/CreateUser", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Edit(int id)
        {
            var user = await httpClient.GetFromJsonAsync<UserDto>($"api/Users/GetUser/{id}");
            if (user == null) return NotFound();

            var dto = new UpdateUserDto { Email = user.Email, Role = user.Role };
            ViewBag.UserId = user.UserId;
            return View(dto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateUserDto dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/Users/UpdateUser/{id}", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(dto);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await httpClient.GetFromJsonAsync<UserDto>($"api/Users/GetUser/{id}");
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await httpClient.DeleteAsync($"api/Users/DeleteUser/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return RedirectToAction(nameof(Index));
        }

       
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest login)
        {
            if (!ModelState.IsValid) return View(login);

            var response = await httpClient.PostAsJsonAsync("api/Users/Login", login);

            if (response.IsSuccessStatusCode)
            {
                var userInfo = await response.Content.ReadFromJsonAsync<UserDto>();

                if (userInfo != null)
                {
                    // Create claims
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userInfo.Email),
                new Claim(ClaimTypes.NameIdentifier, userInfo.UserId.ToString()),
                new Claim(ClaimTypes.Role, userInfo.Role),
                new Claim("CompanyId", userInfo.CompanyId.ToString())
            };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true, // persists across sessions
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties
                    );

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(login);
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

    }

       public class UserDto
    {
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    public class CreateUserDto
    {
        public int CompanyId { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }
    }

    public class UpdateUserDto
    {
        public string Email { get; set; }
        public string Role { get; set; }
        public string? Password { get; set; } // optional update
    }

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}
}