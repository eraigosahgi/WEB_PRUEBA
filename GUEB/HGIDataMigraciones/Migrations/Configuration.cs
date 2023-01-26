namespace HGIDataMigraciones.Migrations
{
	using Modelo;
	using System;
	using System.Data.Entity;
	using System.Data.Entity.Infrastructure;
	using System.Data.Entity.Migrations;
	using System.Data.Entity.Migrations.Infrastructure;
	using System.Linq;

	internal sealed class Configuration : DbMigrationsConfiguration<HGIDataMigraciones.Modelo.ModeloConexion>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }


		public void InitializeDatabase(ModeloConexion context)
		{

			var configuration = new DbMigrationsConfiguration();
			var migrator = new DbMigrator(configuration);
			migrator.Configuration.TargetDatabase = new DbConnectionInfo(context.Database.Connection.ConnectionString, "System.Data.SqlClient");
			var migrations = migrator.GetPendingMigrations();
			if (migrations.Any())
			{
				var scriptor = new MigratorScriptingDecorator(migrator);
				var script = scriptor.ScriptUpdate(null, migrations.Last());

				if (!string.IsNullOrEmpty(script))
				{
					context.Database.ExecuteSqlCommand(script);
				}
			}

		}

		protected override void Seed(HGIDataMigraciones.Modelo.ModeloConexion context)
        {
			//  This method will be called after migrating to the latest version.

			//  You can use the DbSet<T>.AddOrUpdate() helper extension method
			//  to avoid creating duplicate seed data.

			

		}
    }
}
