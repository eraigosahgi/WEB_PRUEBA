using HGIDataMigraciones.Migrations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Migrations;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones.Modelo
{

    public partial class ModeloConexion : DbContext
    {
        /// <summary>
        /// Cierre de conexión a la base de datos
        /// </summary>
        private static int conex_time_out = 30;

        /// <summary>
        /// Constructor para la conexión con la base de datos
        /// </summary>
        /// <param name="conexion">conexión al modelo de datos EntityFramework</param>
        //public ModeloGestionDocumental(string conexion) : base(conexion)
        //{
        //}


        //public ModeloGestionDocumental(string conexion) 
        //{
        //}
        /// <summary>
        /// Constructor para la conexión con la base de datos
        /// </summary>
        /// <param name="servidor">nombre del servidor de base de datos</param>
        /// <param name="basedatos">nombre de la base de datos</param>
        /// <param name="usuario">nombre de usuario para el acceso</param>
        /// <param name="clave">clave del usuario para el acceso</param>
        public ModeloConexion(string servidor, string basedatos, string usuario = "", string clave = "", int motor = 0) : base(GetConnectionString(servidor, basedatos, usuario, clave, motor))
        {
        }

        /// <summary>
        /// Constructor para la conexión con la base de datos
        /// </summary>
        /// <param name="auth">datos de autenticación</param>
        public ModeloConexion(ModeloAutenticacion auth) : base(GetConnectionString(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, auth.BD_Motor))
        {
        }

        /// <summary>
        /// Obtiene la conexión con la base de datos de acuerdo con los datos ingresados
        /// </summary>
        /// <param name="servidor"></param>
        /// <param name="basedatos"></param>
        /// <param name="usuario"></param>
        /// <param name="clave"></param>
        /// <param name="motor"></param>
        /// <returns>datos de conexión con la base de datos</returns>
        public static string GetConnectionString(ModeloAutenticacion auth)
        {
            string conexion = GetConnectionString(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, auth.BD_Motor);

            return conexion;
        }


        /// <summary>
        /// Obtiene la conexión con la base de datos de acuerdo con los datos ingresados
        /// </summary>
        /// <param name="servidor"></param>
        /// <param name="basedatos"></param>
        /// <param name="usuario"></param>
        /// <param name="clave"></param>
        /// <param name="motor"></param>
        /// <returns>datos de conexión con la base de datos</returns>
        public static string GetConnectionString(string servidor, string basedatos, string usuario = "", string clave = "", int motor = 0)
        {
            string conexion = String.Empty;

            switch (motor)
            {
                case 0:
                    conexion = GetConnectionSql(servidor, basedatos, usuario, clave);
                    break;              

                default:
                    conexion = GetConnectionSql(servidor, basedatos, usuario, clave);
                    break;
            }

            return conexion;
        }


        /// <summary>
        /// Obtiene la conexión con la base de datos de acuerdo con los datos ingresados
        /// </summary>
        /// <param name="servidor"></param>
        /// <param name="basedatos"></param>
        /// <param name="usuario"></param>
        /// <param name="clave"></param>
        /// <returns>datos de conexión con la base de datos</returns>
        private static string GetConnectionSql(string servidor, string basedatos, string usuario = "", string clave = "")
        {
            // valida los datos de servidor y base de datos
            if (string.IsNullOrWhiteSpace(servidor) || string.IsNullOrWhiteSpace(basedatos))
                throw new ApplicationException("Error al obtener los datos de conexión con la base de datos.");

            // datos adicionales de la conexión
            //  string ss = @"connectionString="Data Source =.; Initial Catalog = MY_DB; Integrated Security = True; MultipleActiveResultSets = True"  providerName = "System.Data.SqlClient"";
            string metadataModel = "";//"/Modelo.ModeloDatos.csdl|res://*/Modelo.ModeloDatos.ssdl|res://*/Modelo.ModeloDatos.msl";

            // construye los datos básicos de conexión a SQL Server
            string conexion = string.Format("server={0};database={1};", servidor, basedatos);

            // valida si se ingresaron datos de autenticación
            if (!string.IsNullOrWhiteSpace(usuario) && !string.IsNullOrWhiteSpace(clave))
                conexion = string.Format("{0}uid={1};pwd={2};", conexion, usuario, clave);

            // construye el texto de conexión de SQL Server
            var sqlBuilder = new SqlConnectionStringBuilder(conexion);
            sqlBuilder.ConnectTimeout = conex_time_out;
            sqlBuilder.MultipleActiveResultSets = true;
            //sqlBuilder.PersistSecurityInfo = false;

            // valida si se ingresaron o no los datos de autenticación
            if (!string.IsNullOrWhiteSpace(usuario) && !string.IsNullOrWhiteSpace(clave))
                sqlBuilder.IntegratedSecurity = false;
            else
                sqlBuilder.IntegratedSecurity = true;

            // construye los datos de conexión necesarios para Entity Framework
            var efConnection = new EntityConnectionStringBuilder();

            // proveedor de base de datos
            efConnection.Provider = "System.Data.SqlClient";

            // asigna la conexión creada de SQL Server
            efConnection.ProviderConnectionString = sqlBuilder.ConnectionString;

            // asigna datos adicionales de Entity Framework
            // efConnection.Metadata = string.Format(@"res://*{0}", metadataModel);

            // devuelve la cadena de conexión de Entity Framework
            return sqlBuilder.ToString();
        }
        

        public class MigrateDbToLatestInitializerConnString<TContext, TMigrationsConfiguration> : IDatabaseInitializer<TContext>
      where TContext : DbContext
      where TMigrationsConfiguration : DbMigrationsConfiguration<TContext>, new()
        {
            private readonly DbMigrationsConfiguration config;

            /// <summary>
            ///     Initializes a new instance of the MigrateDatabaseToLatestVersion class.
            /// </summary>
            public MigrateDbToLatestInitializerConnString()
            {
                config = new TMigrationsConfiguration();
            }

            /// <summary>
            ///     Initializes a new instance of the MigrateDatabaseToLatestVersion class that will
            ///     use a specific connection string from the configuration file to connect to
            ///     the database to perform the migration.
            /// </summary>
            /// <param name="connectionString"> connection string to use for migration. </param>
            public MigrateDbToLatestInitializerConnString(string connectionString)
            {
                config = new TMigrationsConfiguration
                {
                    TargetDatabase = new DbConnectionInfo(connectionString, "System.Data.SqlClient")
                };
            }

            public void InitializeDatabase(TContext context)
            {
                if (context == null)
                {
                    throw new ArgumentException("Context passed to InitializeDatabase can not be null");
                }

                var migrator = new DbMigrator(config);

                migrator.Update();
            }
        }

        public static class MigradorGenerico
        {

            public static bool ValidarCambios(string serverName, string databaseName, string userName, string password)
            {
                bool integratedSecurity = !(!string.IsNullOrEmpty(userName) || !string.IsNullOrEmpty(password));

                var builder = new System.Data.SqlClient.SqlConnectionStringBuilder
                {
                    DataSource = serverName,
                    UserID = userName,
                    Password = password,
                    InitialCatalog = databaseName,
                    IntegratedSecurity = integratedSecurity,
                };
                var db = new ModeloConexion(serverName, databaseName, userName, password);

				
				var dbInitializer = new MigrateDbToLatestInitializerConnString<ModeloConexion, Configuration>(builder.ConnectionString);
				dbInitializer.InitializeDatabase(db);

				return true;

            }
        }


    }
}