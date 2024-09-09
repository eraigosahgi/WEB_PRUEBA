using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20243100
	{
		/// <summary>
		/// Script versión 2024.3
		/// Código Versión: 20243100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20243100(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 ****************************************/

				/********** CASO 753615 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntReteIcaDetalle' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntReteIcaDetalle smallint NOT NULL Default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVrRIca' AND TABLE_NAME = 'TblDetalleDocumentosGastos')
				BEGIN
					ALTER TABLE TblDetalleDocumentosGastos
					ADD IntVrRIca numeric(17, 5) NOT NULL Default(0);
				END



				/********** CASO 759156 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerceroAuxDef' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrTerceroAuxDef varchar(50) NOT NULL Default('0');
				END



				/********** CASO 758509 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntListaPrecio' AND TABLE_NAME = 'TblReferenciasTercero')
				BEGIN
					ALTER TABLE TblReferenciasTercero
					ADD IntListaPrecio int NOT NULL Default(1);
				END



				/********** CASO 762496 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpuestoSaludable' AND TABLE_NAME = 'TblTerceros')
				BEGIN
					ALTER TABLE TblTerceros
					ADD IntImpuestoSaludable smallint NOT NULL Default(0);
				END



				/********** Nuevos Campo **********/
				ALTER TABLE TblCorreosEnviados
				ALTER COLUMN StrAsunto varchar(200);



				/********** CASO 769574 Nuevo Campo **********/
				ALTER TABLE TblMovimientosCaja
				ALTER COLUMN StrIdUsuarioA varchar(50);

				ALTER TABLE TblMovimientosCaja
				ALTER COLUMN StrIdUsuarioC varchar(50);


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;

				/********** CASO 767951 Actualización Permiso **********/
				UPDATE Tblopciones
				SET Descripcion = 'Consulta Producto'
				Where IdOpcion = '10214' or IdOpcion = '40216'


				/********** CASO 774409 Actualización Permiso **********/
				UPDATE TblOpciones
				SET Descripcion = 'Liquidación de Costos'
				Where IdOpcion = '10215'

				"
				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiContable(auth)
				+ GestionPermisos.PermisosHappgiNomina(auth)
				+ GestionPermisos.PermisosHappgiPos(auth)
				+ GestionPermisos.PermisosHappgiCRM(auth)
				+ GestionPermisos.PermisosHappgiWMS(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL; ";

			return sql;
		}

		/// <summary>
		/// Script versión 2024.3 Rev1
		/// Código Versión: 20243101
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20243101(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 Rev1 ****************************************/

				/********** CASO 765141 Nuevo Campo **********/
				ALTER TABLE TblOportunidades
				ALTER COLUMN Nombre varchar(150);


				/********** Nuevo Campo - Cdr (INTERNO HGI) **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'minutos' AND TABLE_NAME = 'Cdr')
				BEGIN
					ALTER TABLE Cdr
					ADD minutos int NOT NULL Default('0');
				END


				/********** Nuevo Campo - TblReportes **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdProceso' AND TABLE_NAME = 'TblReportes')
				BEGIN
					ALTER TABLE TblReportes
					ADD IdProceso int NOT NULL Default('0');
				END


				/********** Nueva Tabla - TblReportesAplicacion **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblReportesAplicacion')
				BEGIN
					CREATE TABLE TblReportesAplicacion(
						StrIdReporte nvarchar(3) NOT NULL,
						Aplicacion int NOT NULL,
						StrGrupo varchar(50) NOT NULL,
						StrSubGrupo varchar(50) NOT NULL,
						IntEdicion int NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblReportesAplicacion PRIMARY KEY CLUSTERED 
					(
						StrIdReporte ASC,
						Aplicacion ASC,
						StrGrupo ASC,
						StrSubGrupo ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY])
					ON [PRIMARY]

					ALTER TABLE TblReportesAplicacion ADD  CONSTRAINT DF_TblReportesAplicacion_Aplicacion  DEFAULT ((23)) FOR Aplicacion
					ALTER TABLE TblReportesAplicacion ADD  CONSTRAINT DF_TblReportesAplicacion_StrGrupo  DEFAULT ('0') FOR StrGrupo
					ALTER TABLE TblReportesAplicacion ADD  CONSTRAINT DF_TblReportesAplicacion_StrSubGrupo  DEFAULT ('0') FOR StrSubGrupo
					ALTER TABLE TblReportesAplicacion ADD  CONSTRAINT DF_TblReportesAplicacion_IdSeguridad  DEFAULT (newid()) FOR IdSeguridad
					ALTER TABLE TblReportesAplicacion  WITH CHECK ADD  CONSTRAINT FK_TblReportesAplicacion_TblReportes FOREIGN KEY(StrIdReporte)
					REFERENCES TblReportes (StrIdReporte)
					ALTER TABLE TblReportesAplicacion CHECK CONSTRAINT FK_TblReportesAplicacion_TblReportes
				END


				/********** Ajuste Permisos WMS WEB **********/
				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
				DELETE FROM TblOpcXPerfil WHERE Aplicacion = 28
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Aplicacion = 28
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE TblOpciones DISABLE TRIGGER ALL
				DELETE FROM TblOpciones WHERE Aplicacion = 28
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosHappgiWMS(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL; ";

			return sql;
		}

		/// <summary>
		/// Script versión 2024.3 Rev3
		/// Código Versión: 20243103
		/// </summary>
		/// <param name="auth"></param>
		/// <returns></returns>
		public static string GetScript_20243103(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 Rev3 ****************************************/

				/********** Nuevo Campo - TblPlantillasReportes **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipo' AND TABLE_NAME = 'TblPlantillasReportes')
				BEGIN
					ALTER TABLE TblPlantillasReportes
					ADD IntTipo smallint NOT NULL Default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVisible' AND TABLE_NAME = 'TblPlantillasReportes')
				BEGIN
					ALTER TABLE TblPlantillasReportes
					ADD IntVisible bit NOT NULL Default(1);
				END


				/********** Nuevo Campo - TblReportesCampos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVisible' AND TABLE_NAME = 'TblReportesCampos')
				BEGIN
					ALTER TABLE TblReportesCampos
					ADD IntVisible bit NOT NULL Default(1);
				END


				/********** Ajuste Permisos CRM WEB **********/
				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
				DELETE FROM TblOpcXPerfil WHERE Aplicacion = 27 or Aplicacion = 28
				DELETE FROM TblOpcXPerfil WHERE Opcion like'23500%'
				DELETE FROM TblOpcXPerfil WHERE Opcion like'24500%'
				DELETE FROM TblOpcXPerfil WHERE Opcion like'25500%'
				DELETE FROM TblOpcXPerfil WHERE Opcion like'26500%'
				DELETE FROM TblOpcXPerfil WHERE Opcion like'23108%'
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Aplicacion = 27 or Aplicacion = 28
				DELETE FROM TblOpcXUsuario WHERE Opcion like'23500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'24500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'25500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'26500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'23108%'
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE TblOpciones DISABLE TRIGGER ALL
				DELETE FROM TblOpciones WHERE Aplicacion = 27 or Aplicacion = 28
				DELETE FROM TblOpciones WHERE IdOpcion like'23500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'24500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'25500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'26500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'23108%'
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiContable(auth)
				+ GestionPermisos.PermisosHappgiNomina(auth)
				+ GestionPermisos.PermisosHappgiPos(auth)
				+ GestionPermisos.PermisosHappgiCRM(auth)
				+ GestionPermisos.PermisosHappgiWMS(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL; ";

			return sql;
		}


		public static string GetScript_20243104(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 Rev4 ****************************************/

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiNomina(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL; ";

			return sql;
		}

	}
}
