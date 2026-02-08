using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UploadProgressAPI.Models;

namespace UploadProgressAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MainController : ControllerBase
    {
        [HttpGet("getData")]
        public IActionResult GetData()
        {
            return Ok("Success Upload");
        }

        [HttpPost("upload")]
        public IActionResult Upload(IFormFile file)
        {
            return Ok("Success Upload");
        }
    }
}
