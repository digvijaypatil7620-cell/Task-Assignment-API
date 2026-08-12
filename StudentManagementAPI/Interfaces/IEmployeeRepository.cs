using StudentManagementAPI.Models;

namespace StudentManagementAPI.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> AddAsync(Employee employee);
        Task<Employee?> UpadateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        Task<List<Department>> GetDepartmentsAsync();
        // LINQ methods
        Task<List<Employee>> SearchAsync(string keyword);
        Task<List<Employee>> GetByDepartmentAsync(string department);
        Task<List<Employee>> SortByNameAsync();
        Task<List<Employee>> SortByExperienceAsync();
        Task<int> TotalTeachersAsync();
      
        Task<List<string>> GetSubjectsAsync();
    }
}
