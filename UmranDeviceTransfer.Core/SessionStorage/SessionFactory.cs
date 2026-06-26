using FluentNHibernate;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Event;
using NHibernate.Tool.hbm2ddl;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using ISession = NHibernate.ISession;
using ISessionFactory = NHibernate.ISessionFactory;
namespace UmranDeviceTransfer.Core.SessionStorage
{

    public static class SessionFactory
    {
        private static ISessionFactory _sessionFactory;
        public static string GetMainConfigurationFilePath()
        {
            string configDirectory = @"C:\UmranDeviceTransfer"; // Klasör yolu

                var configFile = Path.Combine(configDirectory, "Nh.config");
                if (File.Exists(configFile))
                {
                    return configFile;
                }


            throw new FileNotFoundException("Kurulum dizinlerinde 'Nh.config' dosyası bulunamadı!");
        }
        private static void Init(params string[] assemblies)
        {

            var config = ProgramsAppConfig.AppConfig();
            if (assemblies == null || assemblies.Length == 0)
            {
                assemblies = new[]
                {
                    "UmranDeviceTransfer.Core",
                    "UmranDeviceTransfer.Model",
                    "UmranDeviceTransfer.Repository",
                };
            }
            var persistence = new PersistenceModel();
            foreach (var assembly in assemblies)
            {
                persistence.AddMappingsFromAssembly(Assembly.Load(assembly));
            }

            var configurationFilePath = GetMainConfigurationFilePath();
            var cfg = (new NHibernate.Cfg.Configuration()).Configure(configurationFilePath);

            if (config.AppSettings.Settings["Program"]?.Value=="1") // mysql
            {
                var fluently = Fluently.Configure(cfg)
             .Mappings(m => m.UsePersistenceModel(persistence))
             .Database(MySQLConfiguration.Standard.Dialect<MySQLDialect>)


             .BuildConfiguration();

                _sessionFactory = fluently.BuildSessionFactory();
            }
            if (config.AppSettings.Settings["Program"]?.Value == "2") // mssql
            {
                var fluently = Fluently.Configure(cfg)
             .Mappings(m => m.UsePersistenceModel(persistence))
             .Database(MsSqlConfiguration.MsSql2008.Dialect<MsSql2008Dialect>)


             .BuildConfiguration();

                _sessionFactory = fluently.BuildSessionFactory();
            }

        }
        private static ISessionFactory GetSessionFactory(params string[] assemblies)
        {
            if (_sessionFactory == null)
                Init(assemblies);

            return _sessionFactory;
        }
        private static ISession GetNewSession(params string[] assemblies)
        {
            return GetSessionFactory(assemblies).OpenSession();
        }
        public static ISession GetCurrentSession(params string[] assemblies)
        {

            var sessionStorageContainer = SessionStorageFactory.GetStorageContainer();

            var currentSession = sessionStorageContainer.GetCurrentSession();

            if (currentSession == null)
            {
                currentSession = GetNewSession(assemblies);
                sessionStorageContainer.Store(currentSession);
            }

            return currentSession;
        }
    }
}
