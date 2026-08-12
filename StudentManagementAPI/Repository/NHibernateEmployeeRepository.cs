using NHibernate;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repository
{
    public class NHibernateEmployeeRepository
    {
        private readonly ISessionFactory sessionFactory;

        public NHibernateEmployeeRepository(
            ISessionFactory sessionFactory)
        {
            this.sessionFactory = sessionFactory;
        }

        public async Task<List<Employee>>
            GetEmployeesAsync()
        {
            using var session =
                sessionFactory.OpenSession();

            var employees =
                await session
                    .CreateQuery(
                        "from Employee e order by e.Name"
                    )
                    .ListAsync<Employee>();

            return employees.ToList();
        }
    }
}