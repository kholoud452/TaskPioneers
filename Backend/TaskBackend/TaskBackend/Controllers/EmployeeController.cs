using Microsoft.AspNetCore.Mvc;
using TaskBackend.DTO;
using TaskBackend.Services;

namespace TaskBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _empService;

        public EmployeeController(IEmployeeService empService)
        {
            _empService = empService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _empService.GetAllEmployyesAsync());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee([FromRoute] string id)
        {
            return Ok(await _empService.GetByIdAsync(id));
        }
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmpDto empFromRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _empService.AddEmployeeAsync(empFromRequest);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
