using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            string[] studenNames = new string[] {
                "Juan",
                "Mary",
                "David",
                "Carmen"
            };
            return Ok(studenNames);
        }
    }
}
