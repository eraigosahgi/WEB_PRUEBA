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
			string codigos_opciones_eliminar = "'231011501','231011502','231011503','231011504','2310116','23101112','23101113','23101114','231012201','231012202','231012203','231012204','2310128','23101311','23101391','2310146','23101492','23102111','23102112','23102113','23102115','2310222','2310223','2310224','2310225','2310226','231024','2310244','2310314','231032','2310321','2310322','231040','2310401','23104011','23104012','2310421','23104211','23104212','23104213','2310423','231043','2310431','23104311','23104312','23104313','23104314','23104315','23104316','23104317','23104318','2310432','23104321','23104322','2310433','23104331','23104332','231044','2310441','23104411','23104412','23104413','23104414','23104415','23104416','231045','2310451','23104511','231046','2310461','231049','2310491','23104911','23104912','23104913','23104914','23104915','23104916','23104919','2310513','2310524','2310535','2310536','2310537','2310538','2310539','23105391','2310542','231061','2310611','2310612','2310622','2310623','2310632','2310633','2310635','2310636','2310637','2310638','2310639','231064','2310641','2310642','2310643','231065','2310651','2310652','2310653','2310654','23108','231081','2310811','2310812','2310813','2310814','2310815','231082','2310821','2310822','2310823','2420116','2420411','24204111','24204112','24204113','24204123','24204124','24204125','24204126','24204127','2420535','27101012','27101013','27101014','27101015'";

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

				/*Se eliminan opciones que aún no tienen uso dentro del aplicativo*/
				DELETE FROM TblOpcXPerfil
				WHERE Opcion IN (" + codigos_opciones_eliminar + ")" +

				@"ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Aplicacion = 27 or Aplicacion = 28
				DELETE FROM TblOpcXUsuario WHERE Opcion like'23500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'24500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'25500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'26500%'
				DELETE FROM TblOpcXUsuario WHERE Opcion like'23108%'

				/*Se eliminan opciones que aún no tienen uso dentro del aplicativo*/
				DELETE FROM TblOpcXUsuario
				WHERE Opcion IN (" + codigos_opciones_eliminar + ")" +

				@"ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;
				DELETE FROM TblOpciones WHERE Aplicacion = 27 or Aplicacion = 28
				DELETE FROM TblOpciones WHERE IdOpcion like'23500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'24500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'25500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'26500%'
				DELETE FROM TblOpciones WHERE IdOpcion like'23108%'

				/*Se eliminan opciones que aún no tienen uso dentro del aplicativo*/
				DELETE FROM TblOpciones
				WHERE IdOpcion IN (" + codigos_opciones_eliminar + ")" +

				@"UPDATE TblOpciones
				SET Edicion = 1 
				WHERE IdOpcion IN ('231062','2310621','25306','253061','2530612')

				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;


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

		/// <summary>
		/// Script versión 2024.3 Rev5
		/// Código Versión: 20243105
		/// </summary>
		/// <param name="auth"></param>
		/// <returns></returns>
		public static string GetScript_20243105()
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 Rev5 ****************************************/

				/********** CASO 780802 Actualización Campo **********/
				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntId') and sys.objects.name='TblConDetalleDocumentos')
				BEGIN
					Drop statistics TblConDetalleDocumentos.IntId
				END;

				/*Se elimina clave primaria*/
				ALTER TABLE TblConDetalleDocumentos
				DROP CONSTRAINT PK_TblConDetalleDocumentos;

				/*Se actualiza campo IntId*/				
				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntId' AND TABLE_NAME = 'TblConDetalleDocumentos')
				BEGIN
					ALTER TABLE TblConDetalleDocumentos
					ALTER COLUMN IntId bigint;
				END	
				/*Se añade clave primaria en tabla*/
				ALTER TABLE TblConDetalleDocumentos
				ADD CONSTRAINT PK_TblConDetalleDocumentos PRIMARY KEY (IntEmpresa,StrComprobante,IntDocumento,IntId);


				/********** CASO 781322 Nuevo Campo - TblTransacciones **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrCodPrestadorSalud' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrCodPrestadorSalud varchar(50) NULL;
				END
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2024.3 Rev6
		/// Código Versión: 20243106
		/// </summary>
		/// <param name="auth"></param>
		/// <returns></returns>
		public static string GetScript_20243106(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.3 Rev6 ****************************************/

				/********** CASO 781322 Nuevo Campo - TblTransacciones CAMBIO REPLICADO DE REV5 **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrCodPrestadorSalud' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrCodPrestadorSalud varchar(50) NULL;
				END


				/********** CASO 780802 **********/	
				DECLARE @IntVersionBd INT;
				SELECT @IntVersionBd = IntVersionBd FROM TblRegistro;
				IF @IntVersionBd = 20243105
				BEGIN							
					/********** Actualización Campo **********/
					IF EXISTS(SELECT sys.objects.name,*
					FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
					WHERE sys.stats.name = ('IntId') and sys.objects.name='TblConDetalleDocumentos')
					BEGIN
						Drop statistics TblConDetalleDocumentos.IntId;
					END;

					/*Se elimina clave primaria*/
					 BEGIN TRY
						ALTER TABLE TblConDetalleDocumentos
						DROP CONSTRAINT PK_TblConDetalleDocumentos;
					END TRY
					BEGIN CATCH
					END CATCH				

					/*Se actualiza campo IntId*/				
					IF exists
					(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
					WHERE COLUMN_NAME = 'IntId' AND TABLE_NAME = 'TblConDetalleDocumentos')
					BEGIN
						ALTER TABLE TblConDetalleDocumentos
						ALTER COLUMN IntId int;
					END

					/*Se añade clave primaria en tabla*/
					ALTER TABLE TblConDetalleDocumentos
					ADD CONSTRAINT PK_TblConDetalleDocumentos PRIMARY KEY (IntEmpresa,StrComprobante,IntDocumento,IntId);

				END;


				/********** Nuevo Campo - TblReportesAplicacion **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdSeguridadPlantilla' AND TABLE_NAME = 'TblReportesAplicacion')
				BEGIN
					ALTER TABLE TblReportesAplicacion
					ADD IdSeguridadPlantilla uniqueidentifier NOT NULL default(newid())
				END

				/********** Cambio Clave Primaria - TblReportesAplicacion **********/
				/*Se elimina clave primaria*/
				ALTER TABLE TblReportesAplicacion
				DROP CONSTRAINT PK_TblReportesAplicacion;

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TblReportesAplicacion
				ADD CONSTRAINT PK_TblReportesAplicacion PRIMARY KEY (IdSeguridad);


				/*Se elimina permiso de maestros en contable web, para independizar la opción*/
				/*se eliminan opciones de CRM de Admin Web*/
				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
				DELETE FROM TblOpcXPerfil WHERE Opcion = '2450010'
				DELETE FROM TblOpcXPerfil WHERE Opcion LIKE '23107%'
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Opcion = '2450010'
				DELETE FROM TblOpcXUsuario WHERE Opcion LIKE '23107%'
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE Tblopciones DISABLE TRIGGER ALL
				DELETE FROM Tblopciones WHERE IdOpcion = '2450010'
				DELETE FROM Tblopciones WHERE IdOpcion LIKE' 23107%'
				ALTER TABLE Tblopciones ENABLE TRIGGER ALL


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiContable(auth)
				+ GestionPermisos.PermisosHappgiNomina(auth)
				+ GestionPermisos.PermisosHappgiPos(auth)
				+ GestionPermisos.PermisosHappgiCRM(auth)
				+ GestionPermisos.PermisosHappgiWMS(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}
	}
}
