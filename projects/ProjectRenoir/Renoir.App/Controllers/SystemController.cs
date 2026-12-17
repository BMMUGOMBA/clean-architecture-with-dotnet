using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;

namespace Renoir.App.Controllers;

[ApiController]
[Route("api/demo/system")]
public class SystemController : ControllerBase
{
    [HttpGet]
    public IActionResult GetSystemInformation()
    {
        return Ok(new
        {
            Application = "Project Renoir",
            Architecture = "Modular Monolith",
            Framework = ".NET"
        });
    }
}