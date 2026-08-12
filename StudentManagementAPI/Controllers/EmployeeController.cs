using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Interfaces;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeeController(
            IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        // =====================================================
        // GET ALL EMPLOYEES
        // GET: api/Employee
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees =
                await employeeRepository.GetAllAsync();

            var result = employees.Select(e => MapToDto(e)).ToList();

            return Ok(result);
        }


        // =====================================================
        // GET EMPLOYEE BY ID
        // GET: api/Employee/1
        // =====================================================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee =
                await employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return Ok(MapToDto(employee));
        }


        // =====================================================
        // ADD EMPLOYEE
        // POST: api/Employee
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> AddEmployee(
            EmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,

                // Foreign Key
                DepartmentId = dto.DepartmentId,

                Subject = dto.Subject,
                Qualification = dto.Qualification,
                Experience = dto.Experience,
                Phone = dto.Phone,
                City = dto.City,
                Address = dto.Address
            };

            var createdEmployee =
                await employeeRepository.AddAsync(employee);

            // Get Department navigation property
            // so DepartmentName is available
            var result =
                await employeeRepository.GetByIdAsync(
                    createdEmployee.Id);

            if (result == null)
            {
                return NotFound();
            }

            return CreatedAtAction(
                nameof(GetEmployee),
                new
                {
                    id = result.Id
                },
                MapToDto(result)
            );
        }


        // =====================================================
        // UPDATE EMPLOYEE
        // PUT: api/Employee/1
        // =====================================================

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(
            int id,
            EmployeeDto dto)
        {
            var employee =
                await employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Password = dto.Password;

            // Foreign Key
            employee.DepartmentId =
                dto.DepartmentId;

            employee.Subject = dto.Subject;
            employee.Qualification = dto.Qualification;
            employee.Experience = dto.Experience;
            employee.Phone = dto.Phone;
            employee.City = dto.City;
            employee.Address = dto.Address;

            var updatedEmployee =
                await employeeRepository.UpadateAsync(employee);

            if (updatedEmployee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return Ok(MapToDto(updatedEmployee));
        }


        // =====================================================
        // DELETE EMPLOYEE
        // DELETE: api/Employee/1
        // =====================================================

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted =
                await employeeRepository.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Employee not found"
                });
            }

            return NoContent();
        }


        // =====================================================
        // SEARCH
        // GET: api/Employee/search/pratik
        // =====================================================

        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> Search(
            string keyword)
        {
            var employees =
                await employeeRepository.SearchAsync(keyword);

            var result =
                employees
                    .Select(e => MapToDto(e))
                    .ToList();

            return Ok(result);
        }


        // =====================================================
        // FILTER BY DEPARTMENT
        // GET: api/Employee/department/Civil
        // =====================================================

        [HttpGet("department/{department}")]
        public async Task<IActionResult> Department(
            string department)
        {
            var employees =
                await employeeRepository
                    .GetByDepartmentAsync(department);

            var result =
                employees
                    .Select(e => MapToDto(e))
                    .ToList();

            return Ok(result);
        }


        // =====================================================
        // SORT BY NAME
        // GET: api/Employee/sort/name
        // =====================================================

        [HttpGet("sort/name")]
        public async Task<IActionResult> SortName()
        {
            var employees =
                await employeeRepository
                    .SortByNameAsync();

            var result =
                employees
                    .Select(e => MapToDto(e))
                    .ToList();

            return Ok(result);
        }


        // =====================================================
        // SORT BY EXPERIENCE
        // GET: api/Employee/sort/experience
        // =====================================================

        [HttpGet("sort/experience")]
        public async Task<IActionResult> SortExperience()
        {
            var employees =
                await employeeRepository
                    .SortByExperienceAsync();

            var result =
                employees
                    .Select(e => MapToDto(e))
                    .ToList();

            return Ok(result);
        }


        // =====================================================
        // TOTAL EMPLOYEES
        // GET: api/Employee/count
        // =====================================================

        [HttpGet("count")]
        public async Task<IActionResult> Count()
        {
            var count =
                await employeeRepository.TotalTeachersAsync();

            return Ok(count);
        }


        // =====================================================
        // GET DEPARTMENTS
        // GET: api/Employee/departments
        // =====================================================

        [HttpGet("departments")]
        public async Task<IActionResult> Departments()
        {
            var departments =
                await employeeRepository.GetDepartmentsAsync();

            var result =
                departments
                    .Select(d => new DepartmentDto
                    {
                        Id = d.Id,
                        Name = d.Name
                    })
                    .ToList();

            return Ok(result);
        }


        // =====================================================
        // GET SUBJECTS
        // GET: api/Employee/subjects
        // =====================================================

        [HttpGet("subjects")]
        public async Task<IActionResult> Subjects()
        {
            var subjects =
                await employeeRepository.GetSubjectsAsync();

            return Ok(subjects);
        }


        // =====================================================
        // EMPLOYEE -> DTO MAPPING
        // =====================================================

        private EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,

                Name = employee.Name,

                Email = employee.Email,

                Password = employee.Password,

                DepartmentId =
                    employee.DepartmentId,

                DepartmentName =
                    employee.Department?.Name
                    ?? string.Empty,

                Subject = employee.Subject,

                Qualification =
                    employee.Qualification,

                Experience =
                    employee.Experience,

                Phone =
                    employee.Phone,

                City =
                    employee.City,

                Address =
                    employee.Address
            };
        }
    }
}