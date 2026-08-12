using FluentNHibernate.Mapping;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.NHibernate
{
    public class DepartmentMap
        : ClassMap<Department>
    {
        public DepartmentMap()
        {
            Table("Departments");

            Id(x => x.Id)
                .Column("Id")
                .GeneratedBy.Identity();

            Map(x => x.Name)
                .Column("Name");

            HasMany(x => x.Employees)
                .KeyColumn("DepartmentId")
                .Inverse()
                .Cascade.None();
        }
    }
}