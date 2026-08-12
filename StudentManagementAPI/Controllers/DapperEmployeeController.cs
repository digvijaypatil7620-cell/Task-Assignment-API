using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Repository;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DapperEmployeeController : ControllerBase
    {
        private readonly DapperEmployeeRepository repository;

        public DapperEmployeeController(DapperEmployeeRepository repository)
        {
            this.repository = repository;
        }
        //GET:
        // api/DapperEmployee
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await repository.GetEmployeeAsync();
            return Ok(employees);
        }
    }
}
