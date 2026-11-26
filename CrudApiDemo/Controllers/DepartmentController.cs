using CrudApiDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private static List<Department> departmnents = new()
        {
            new Department
            {
                Id = 1,
                Name = "IT"
            },

            new Department
            {
                Id = 2,
                Name = "HR"
            },

            new Department
            {
                Id = 3,
                Name = "Admin"
            }
        };

        [HttpGet]
        IActionResult GetAll()
        {
            return Ok(departmnents);
        }
    }
}
