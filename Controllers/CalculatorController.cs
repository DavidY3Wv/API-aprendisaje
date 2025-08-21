using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CalculatorAPI.Controllers
{
    [Route(template:"api/[controller]")]
    [ApiController]
    
    public class CalculatorController : ControllerBase
    {
        [HttpGet("sum")]
        public IActionResult GetSum([FromQuery] int a, [FromQuery] int b)
        {
            var result = a + b;
            return Ok(new { a, b, result });
        }
        [HttpGet("sub")]
        public IActionResult GetSub([FromQuery] int a, [FromQuery] int b)
        {
            var result = a - b;
            return Ok(new { a, b, result });
        }
        [HttpGet("multiply")]
        public IActionResult Getmultiply([FromQuery] int a, [FromQuery] int b)
        {
            var result = a * b;
            return Ok(new { a, b, result });
        }
        [HttpGet("divide")]
        public IActionResult GetDivide([FromQuery] int a, [FromQuery] int b)
        {
            if (b == 0)
            {
                return BadRequest("No se puede dividir entre cero.");
            }

            var result = (double)a / b; 
            return Ok(new { a, b, result });
        }
    }
}