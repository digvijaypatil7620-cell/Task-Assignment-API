using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;

using NHibernateSessionFactory = NHibernate.ISessionFactory;
using NHibernateSession = NHibernate.ISession;

namespace StudentManagementAPI.NHibernate
{
    public static class NHibernateHelper
    {
        private static readonly NHibernateSessionFactory sessionFactory;

        static NHibernateHelper()
        {
            sessionFactory = Fluently.Configure()

                .Database(
                    MsSqlConfiguration.MsSql2012
                        .ConnectionString(
                            "Server=.;Database=StudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
                        )
                        .ShowSql()
                )

                .Mappings(m =>
                    m.FluentMappings.Add<EmployeeMapping>()
                )

                .BuildSessionFactory();
        }

        public static NHibernateSession OpenSession()
        {
            return sessionFactory.OpenSession();
        }
    }
}