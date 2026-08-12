using Dapper;
using Microsoft.Data.SqlClient;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Repository
{
    public class DapperEmployeeRepository
    {
        private readonly IConfiguration configuration;

        public DapperEmployeeRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async  Task<List<DapperEmployeeDto>> GetEmployeeAsync()
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);
            var sql = @"
                SELECT
                   e.ID,
                   e.Name,
                   e.Email,
                   e.DepartmentId,
                   d.Name AS DepartmentName,
                   e.Subject,
                   e.Qualification,
                   e.Experience,
                   e.Phone,
                   e.City,
                   e.Address
                  FORM Employees e INNER JOIN Department d ON e.DepartmentID = d.Id
                  ORDER BY e.Name;
                  ";
            var employees = await connection.QueryAsync<DapperEmployeeDto>(
                sql);
            return employees.ToList();
        }
    }
}
