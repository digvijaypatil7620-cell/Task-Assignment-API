using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;

using NHibernateSessionFactory = global::NHibernate.ISessionFactory;
using NHibernateSession = global::NHibernate.ISession;

namespace StudentManagementAPI.Data
{
    public static class NHibernateConfig
    {
        public static NHibernateSessionFactory CreateSessionFactory(
            string connectionString)
        {
            return Fluently.Configure()

                .Database(
                    MsSqlConfiguration.MsSql2012

                        .ConnectionString(connectionString)

                        .Driver<
                            global::NHibernate.Driver.MicrosoftDataSqlClientDriver
                        >()

                        .ShowSql()
                )

                .Mappings(m =>
                {
                    m.FluentMappings.AddFromAssemblyOf<
                        global::StudentManagementAPI.NHibernate.EmployeeMapping
                    >();
                })

                .BuildSessionFactory();
        }

        public static NHibernateSession OpenSession(
            NHibernateSessionFactory sessionFactory)
        {
            return sessionFactory.OpenSession();
        }
    }
}