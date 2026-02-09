using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UploadProgressAPI.Models;

namespace UploadProgressAPI.Controllers
{
    public class MainController : ControllerBase
    {
        private readonly IGetTodayResult gitHub;
        public MainController(IGetTodayResult _gitHub)
        {
            gitHub = _gitHub;
        }

        [HttpGet("github/today")]
        public async Task<IActionResult> GetGitHubData([FromQuery] string userName, [FromQuery] string token)
        {
            await gitHub.GetTodayProcessResultAsync(userName, token);
            return Ok();
        }
    }
}
