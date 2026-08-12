namespace StudentManagementAPI.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        // Used when Angular sends employee data
        public int DepartmentId { get; set; }

        // Used when API sends employee data
        public string DepartmentName { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Qualification { get; set; } = string.Empty;

        public int Experience { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
    }
}