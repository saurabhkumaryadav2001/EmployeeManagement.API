using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var employees = new List<Employee>()
            {
                new Employee
                {
                    Id = 1,
                    Name = "Saurabh",
                    Department = "IT",
                    Salary = 50000
                }
            };

            return Ok(employees);
        }
    }
}