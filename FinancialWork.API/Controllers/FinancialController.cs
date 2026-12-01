using Microsoft.AspNetCore.Mvc;

namespace FinancialWork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialController : ControllerBase
    {

        [HttpGet]
        [Route("GetEmployeeDetails")]
        public IActionResult GetData()
        {
            return Ok("From 2026 200k dollars");
        }
    }
}
