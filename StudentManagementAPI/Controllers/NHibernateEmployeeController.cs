using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Repository;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NHibernateEmployeeController : ControllerBase
    {
        private readonly NHibernateEmployeeRepository repository;

        public NHibernateEmployeeController(
            NHibernateEmployeeRepository repository)
        {
            this.repository = repository;
        }

        // GET:
        // api/NHibernateEmployee
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees =
                await repository.GetEmployeesAsync();

            return Ok(employees);
        }
    }
}