using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DepartmentController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        //GET : api/Department
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
        {
            var departments = await dbContext.Departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name
            })
            .ToListAsync();
            return Ok(departments);
        }
        // GET: api/Department/1
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
        {
            var department = await dbContext.Departments
                .Where(d => d.Id == id)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .FirstOrDefaultAsync();
            if(department == null)
            {
                return NotFound(new
                {
                    message = "Department not found"
                });
            }
            return Ok(department);
        }
        // POST:api/Department
        [HttpPost]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment(DepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name
            };
            dbContext.Departments.Add(department);

            await dbContext.SaveChangesAsync();

            var result = new DepartmentDto
            {
                Id = dto.Id,
                Name = dto.Name
            };
            return CreatedAtAction(
                nameof(GetDepartment),
                new { id = result.Id },
                result
                );
        }
        // PUT: api/Department/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int  id, DepartmentDto dto)
        {
            if(id != dto.Id)
            {
                return BadRequest(new
                {
                    message = "Department ID mismatch"
                });
            }
            var department = await dbContext.Departments.FindAsync(id); 
            if(department == null)
            {
                return NotFound(new
                {
                    message = "Department Not Found"
                });
            }
            department.Name = dto.Name;
            await dbContext.SaveChangesAsync();
            return Ok(new
            {
                message = "Department updated successfully"
            });

        }
        // DELETE: api/Department/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await dbContext.Departments
                .FindAsync(id);

            if (department == null)
            {
                return NotFound(new
                {
                    message = "Department not found"
                });
            }

            var hasEmployees = await dbContext.Employees
                .AnyAsync(e => e.DepartmentId == id);

            if (hasEmployees)
            {
                return BadRequest(new
                {
                    message = "Cannot delete department because employees are assigned to it."
                });
            }

            dbContext.Departments.Remove(department);

            await dbContext.SaveChangesAsync();

            return Ok(new
            {
                message = "Department deleted successfully"
            });
        }
    }
}
