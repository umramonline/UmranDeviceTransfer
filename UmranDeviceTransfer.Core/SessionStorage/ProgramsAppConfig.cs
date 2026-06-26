using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Core.SessionStorage
{
    public static class ProgramsAppConfig
    {
        public static bool AppConfigControl()
        {
            var configFilePath = @"C:\UmranDeviceTransfer\App.config";
            var directoryPath = Path.GetDirectoryName(configFilePath);

            // Klasör mevcut değilse oluştur
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // Dosya mevcut değilse App.config dosyasını oluştur
            if (!File.Exists(configFilePath))
            {
               return false;
            }

            return true;
        }
        public static Configuration AddAppConfig(int Program,int SubeBelgeKodu,string AktestUrl)
        {
            var configFilePath = @"C:\UmranDeviceTransfer\App.config";
            var directoryPath = Path.GetDirectoryName(configFilePath);

            // Klasör mevcut değilse oluştur
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // Dosya mevcut değilse App.config dosyasını oluştur
            if (!File.Exists(configFilePath))
            {
                var configContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
                <configuration>
                    <appSettings>
                        <add key=""Kod"" value="""+SubeBelgeKodu+@""" />
                        <add key=""Program"" value="""+Program+@""" />
                        <add key=""AktestUrl"" value="""+ AktestUrl + @""" />
                    </appSettings>
                </configuration>";

                File.WriteAllText(configFilePath, configContent);
            }

            var configFileMap = new ExeConfigurationFileMap { ExeConfigFilename = configFilePath };
            System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
            return config;
        }
        public static Configuration AppConfig()
        {
            var configFilePath = @"C:\UmranDeviceTransfer\App.config";
            var configFileMap = new ExeConfigurationFileMap { ExeConfigFilename = configFilePath };
            System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
            return config;
        }
        public static void AddNhConfig(int Program,string DataSource,string Database,string KullaniciAdi,string Sifre)
        {
            var configFilePath = @"C:\UmranDeviceTransfer\Nh.config";
            var directoryPath = Path.GetDirectoryName(configFilePath);

            // Klasör mevcut değilse oluştur
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // Dosya mevcut değilse App.config dosyasını oluştur
            if (!File.Exists(configFilePath))
            {
                var configContent = string.Empty;
                if (Program==1)
                    configContent = @"<?xml version=""1.0""?>
<hibernate-configuration xmlns=""urn:nhibernate-configuration-2.2"">
	<session-factory>
		<property name=""connection.driver_class"">NHibernate.Driver.MySqlDataDriver</property>
		<property name=""connection.connection_string"">
			Data Source=" + DataSource + @";Database=" + Database + @";User Id=" + KullaniciAdi + @";Password=" + Sifre + @";Port=3306;Compress=false;Pooling=true;Min Pool Size=0;Max Pool Size=100;Connection Lifetime=0;Convert Zero Datetime=true; CharSet=latin5; FunctionsReturnString=true;
		</property>
		<property name=""dialect"">NHibernate.Dialect.MySQLDialect</property>
		<property name=""show_sql"">false</property>
		<property name=""format_sql"">false</property>
		<property name=""query.substitutions"">true 1, false 0, yes 'Y', no 'N'</property>
		<property name=""hbm2ddl.keywords"">none</property>
	</session-factory>
</hibernate-configuration>";

                if (Program==2)
                    configContent = @"<?xml version=""1.0""?>
<hibernate-configuration xmlns=""urn:nhibernate-configuration-2.2"">
	<session-factory>
		<property name=""connection.driver_class"">NHibernate.Driver.SqlClientDriver</property>
		<property name=""connection.connection_string"">
            Data Source=" + DataSource + @";Database=" + Database + @";User Id=" + KullaniciAdi + @";Password=" + Sifre + @";
		</property>
		<property name=""dialect"">NHibernate.Dialect.MsSql2012Dialect</property>
		<property name=""show_sql"">false</property>
		<property name=""format_sql"">false</property>
		<property name=""query.substitutions"">true 1, false 0, yes 'Y', no 'N'</property>
		<property name=""hbm2ddl.keywords"">none</property>
	</session-factory>
</hibernate-configuration>";
                File.WriteAllText(configFilePath, configContent);
            }

        }

    }
}
