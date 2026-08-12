using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Interfaces;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // ================================
        // ADD EMPLOYEE
        // ================================
        public async Task<Employee> AddAsync(Employee employee)
        {
            dbContext.Employees.Add(employee);

            await dbContext.SaveChangesAsync();
            // Load Department after insert
            await dbContext.Entry(employee).Reference(x => x.Department).LoadAsync();

            return employee;
        }

        // ================================
        // DELETE EMPLOYEE
        // ================================
        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await dbContext.Employees
                .FindAsync(id);

            if (employee == null)
            {
                return false;
            }

            dbContext.Employees.Remove(employee);

            await dbContext.SaveChangesAsync();

            return true;
        }

        // ================================
        // GET ALL EMPLOYEES
        // ================================
        public async Task<List<Employee>> GetAllAsync()
        {
            return await dbContext.Employees

                .Include(x => x.Department)
                .AsNoTracking()

                .ToListAsync();
        }

        // ================================
        // GET EMPLOYEES BY DEPARTMENT
        // ================================
        public async Task<List<Employee>> GetByDepartmentAsync(
            string department)
        {
            return await dbContext.Employees

                .Include(x => x.Department)

                  .Where(x =>
                    x.Department != null &&
                    x.Department.Name == department
                )

                .AsNoTracking()
                .ToListAsync();
        }

        // ================================
        // GET EMPLOYEE BY ID
        // ================================
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await dbContext.Employees

                .Include(x => x.Department)
                  .AsNoTracking()

                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // ================================
        // GET DEPARTMENTS
        // ================================
        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await dbContext.Departments
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<Department>> GetDepartmentsWithIdAsync()
        {
            return await dbContext.Departments.OrderBy(x => x.Name).ToListAsync();
        }

        // ================================
        // GET SUBJECTS
        // ================================
        public async Task<List<string>> GetSubjectsAsync()
        {
            return await dbContext.Employees

                .Select(x => x.Subject)

                .Distinct()

                .OrderBy(x => x)

                .ToListAsync();
        }

        // ================================
        // SEARCH EMPLOYEE
        // ================================
        public async Task<List<Employee>> SearchAsync(
            string keyword)
        {
            keyword = keyword.Trim();
            return await dbContext.Employees

                .Include(x => x.Department)

                .Where(x =>

                    x.Name.Contains(keyword) ||

                    x.Email.Contains(keyword) ||

                   (
                        x.Department != null &&
                        x.Department.Name.Contains(keyword)
                    ) ||

                    x.Subject.Contains(keyword) ||

                    x.City.Contains(keyword)

                )
                 .AsNoTracking()
                .ToListAsync();
        }

        // ================================
        // SORT BY EXPERIENCE
        // ================================
        public async Task<List<Employee>> SortByExperienceAsync()
        {
            return await dbContext.Employees

                .Include(x => x.Department)

                .OrderByDescending(x => x.Experience)
                 .AsNoTracking()
                .ToListAsync();
        }

        // ================================
        // SORT BY NAME
        // ================================
        public async Task<List<Employee>> SortByNameAsync()
        {
            return await dbContext.Employees

                .Include(x => x.Department)

                .OrderBy(x => x.Name)
                 .AsNoTracking()
                .ToListAsync();
        }

        // ================================
        // TOTAL TEACHERS
        // ================================
        public async Task<int> TotalTeachersAsync()
        {
            return await dbContext.Employees.CountAsync();
        }

        // ================================
        // UPDATE EMPLOYEE
        // ================================
        public async Task<Employee?> UpadateAsync(
            Employee employee)
        {
            var existing = await dbContext.Employees

                .FirstOrDefaultAsync(x =>
                    x.Id == employee.Id);

            if (existing == null)
            {
                return null;
            }

            existing.Name = employee.Name;

            existing.Email = employee.Email;

            existing.Password = employee.Password;

            // IMPORTANT:
            // Department is now a relationship.
            existing.DepartmentId = employee.DepartmentId;

            existing.Subject = employee.Subject;

            existing.Qualification =
                employee.Qualification;

            existing.Experience =
                employee.Experience;

            existing.Phone =
                employee.Phone;

            existing.City =
                employee.City;

            existing.Address =
                employee.Address;

            await dbContext.SaveChangesAsync();

            return await dbContext.Employees

                .Include(x => x.Department)
                 .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == employee.Id);
        }
    }
}