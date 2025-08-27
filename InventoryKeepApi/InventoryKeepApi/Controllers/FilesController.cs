using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace InventoryKeepApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly Cloudinary _cloudinary;
        private readonly string _apiKey;

        public FilesController(IConfiguration config)
        {
            var cloudName = config["Cloudinary:CloudName"];
            var apiKey = config["Cloudinary:ApiKey"];
            var apiSecret = config["Cloudinary:ApiSecret"];

            _apiKey = apiKey;

            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account);
        }

        [HttpPost("GenerateSignature")]
        public IActionResult GenerateSignature([FromBody] SignatureRequest request)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 300; // valid 5 min
            var parameters = new SortedDictionary<string, object>
            {
                { "timestamp", timestamp },
                { "folder", request.Folder ?? "products" }
            };

            var signature = _cloudinary.Api.SignParameters(parameters);

            return Ok(new
            {
                signature,
                apiKey = _apiKey,
                timestamp,
                folder = parameters["folder"]
            });
        }
    }

    public class SignatureRequest
    {
        public string? Folder { get; set; }
    }
}
