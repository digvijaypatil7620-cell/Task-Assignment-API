using FluentNHibernate.Mapping;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.NHibernate
{
    public class EmployeeMapping : ClassMap<Employee>
    {
        public EmployeeMapping()
        {
            Table("Employees");

            Id(x => x.Id)
                .Column("Id")
                .GeneratedBy.Identity();

            Map(x => x.Name)
                .Column("Name");

            Map(x => x.Email)
                .Column("Email");

            Map(x => x.Password)
                .Column("Password");

            Map(x => x.DepartmentId)
                .Column("DepartmentId");

            Map(x => x.Subject)
                .Column("Subject");

            Map(x => x.Qualification)
                .Column("Qualification");

            Map(x => x.Experience)
                .Column("Experience");

            Map(x => x.Phone)
                .Column("Phone");

            Map(x => x.City)
                .Column("City");

            Map(x => x.Address)
                .Column("Address");
        }
    }
}