using Microsoft.AspNetCore.Mvc;
using TaskBackend.Services;

namespace TaskBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdditionalPropertiesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public AdditionalPropertiesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAditionalProperties()
        {
            return Ok(await _employeeService.GetAllAdditionalPropertiesAsync());
        }
    }
}
