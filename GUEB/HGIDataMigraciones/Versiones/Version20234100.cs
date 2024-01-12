using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version20234100
	{
		/// <summary>
		/// Script versión 2023.4
		/// Código Versión: 20234100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20234100()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.4 ****************************************/

				/********** CASO 710404 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntGestionPagos' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntGestionPagos smallint NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntGestion' AND TABLE_NAME = 'TblDocPagos')
				BEGIN
					ALTER TABLE TblDocPagos
					ADD IntGestion smallint NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrUsuarioEjecuta' AND TABLE_NAME = 'TblRecaudos')
				BEGIN
					ALTER TABLE TblRecaudos
					ADD StrUsuarioEjecuta varchar(50) NULL
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrUsuarioEjecuta' AND TABLE_NAME = 'TblProgramacionPagos')
				BEGIN
					ALTER TABLE TblProgramacionPagos
					ADD StrUsuarioEjecuta varchar(50) NULL
				END


				/********** CASO 712733 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntIncluyeIvaF12' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntIncluyeIvaF12 bit NOT NULL default(0);
				END


				/********** CASO 714058 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTempxUsuario' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntTempxUsuario bit NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblUsuariosTemporales')
				BEGIN
					CREATE TABLE TblUsuariosTemporales(
						IntEmpresa smallint NOT NULL,
						StrUsuario varchar(50) NOT NULL,
						StrTemporal varchar(50) NOT NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					PRIMARY KEY CLUSTERED 
					(
						IntEmpresa ASC,
						StrUsuario ASC,
						StrTemporal ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblUsuariosTemporales ADD  DEFAULT ((1)) FOR IntEmpresa
					ALTER TABLE TblUsuariosTemporales ADD  DEFAULT (newid()) FOR IdSeguridad
					ALTER TABLE TblUsuariosTemporales  WITH CHECK ADD  CONSTRAINT FK_TblUsuariosTemporales_TblUsuarios FOREIGN KEY(StrUsuario)
					REFERENCES TblUsuarios (StrIdUsuario)
					ALTER TABLE TblUsuariosTemporales CHECK CONSTRAINT FK_TblUsuariosTemporales_TblUsuarios
				END
				
				
				/********** CASO 718266 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDiasPorTransaccion' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntDiasPorTransaccion bit NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntControlDiasCartera' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntControlDiasCartera smallint NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDiasBloqueoCartera' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntDiasBloqueoCartera smallint NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDiasXDependencia' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntDiasXDependencia smallint NOT NULL default(0);
				END


				/********** CASO 713242 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstado' AND TABLE_NAME = 'TblFisicoFecha')
				BEGIN
					ALTER TABLE TblFisicoFecha
					ADD IntEstado smallint NOT NULL default(0);
				END


				/********** CASO 714120 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrObservaciones' AND TABLE_NAME = 'TblConDocumentos')
				BEGIN
					ALTER TABLE TblConDocumentos
					ADD StrObservaciones varchar(1000) NULL;
				END


				/********** CASO 717204 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntLotexVencimiento' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntLotexVencimiento smallint NOT NULL default(0);
				END


				/********** CASO 717717 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'InrNoPermite0' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD InrNoPermite0 smallint NOT NULL default(0);
				END


				/********** CASO 714058 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntAsignado' AND TABLE_NAME = 'TblPendientes')
				BEGIN
					ALTER TABLE TblPendientes
					ADD IntAsignado smallint NOT NULL default(0);
				END


				/********** CASO 736388 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpuesto2' AND TABLE_NAME = 'TblProductos')
				BEGIN
					ALTER TABLE TblProductos
					ADD IntImpuesto2 Varchar(50) NOT NULL default('0');
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntManImpuesto2' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntManImpuesto2 smallint NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVrImpuesto2' AND TABLE_NAME = 'TblDetalleDocumentos')
				BEGIN
					ALTER TABLE TblDetalleDocumentos
					ADD IntVrImpuesto2 numeric(17,5) NOT NULL default(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrImpuesto2' AND TABLE_NAME = 'TblParametrosContabilidadAdm')
				BEGIN
					ALTER TABLE TblParametrosContabilidadAdm
					ADD StrImpuesto2 varchar(50) NOT NULL default((N'*'));
				END


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;
				
				UPDATE Tblopciones
				SET Descripcion = 'Tarifas de Impuesto'
				WHERE IdOpcion IN ('101491', '401491', '23101491')

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				";

			return sql;
		}


		/// <summary>
		/// Script versión 2023.4 Rev3
		/// Código Versión: 20234103
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20234103()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.4 Rev3 ****************************************/

				/********** CASO 740274 Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipoCalculo' AND TABLE_NAME = 'TblReportesCampos')
				BEGIN
					ALTER TABLE TblReportesCampos
					ADD IntTipoCalculo int NOT NULL default(0);
				END
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.4 Rev4
		/// Código Versión: 20234104
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20234104()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.4 Rev4 ****************************************/

				/********** CASO 717717 Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntNoPermite0' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntNoPermite0 smallint NOT NULL default(0);
				END


				/********** CASO 727568 - Nuevo Permiso ERP **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '102117')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (1,	'102117', 'Detalle Produccion', 'DetalleProduccion', 3, 'DetalleProduccion', '10211', 1, 0,	1, 0, NULL,	NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "102117") + ProcesosGenerales.PermisosXPerfil(1, "102117") + ProcesosGenerales.PermisosXUsuario(1, "102117");

			return sql;
		}

		/// <summary>
		/// Script versión 2023.4 Rev6
		/// Código Versión: 20234106
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20234106()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.4 Rev6 ****************************************/

				/********** CASO 710413 Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDedVacacionesIBC' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntDedVacacionesIBC smallint NOT NULL default(0);
				END";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.4 Rev8
		/// Código Versión: 20234108
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20234108(int app_codigo)
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.4 Rev8 ****************************************/

				/********** CASO 731363 Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'bitEliminaAuditoria' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
				ALTER TABLE TblEmpresas
					ADD bitEliminaAuditoria bit NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntMesesEliminacionAu' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
				ALTER TABLE TblEmpresas
					ADD IntMesesEliminacionAu smallint NOT NULL default(1);
				END

				/********** Nueva Tabla **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblAuditoriaEliminacion')
				BEGIN
					CREATE TABLE TblAuditoriaEliminacion(
						StrUsuario varchar(50) NULL,
						DatFechaInicio date NULL,
						DatFechaFinal date NULL
					) ON  [PRIMARY]
				END

				/********** Nuevo Permiso ERP **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '402144')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (4,	'402144', 'DIAN', 'DIAN', 3, 'BtnDIAN', '40214', 1, 0, 1, 0, NULL,	NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(4, "402144") + ProcesosGenerales.PermisosXPerfil(4, "402144") + ProcesosGenerales.PermisosXUsuario(4, "402144")
				+ @"
				/********** CASO 739568 Nuevos Permisos **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '402211')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (4,	'402211', 'Toma Física', 'Ppal', 3, 'MTomaFisica', '40221', 1, 0, 1, 1, NULL,	NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(4, "402211") + ProcesosGenerales.PermisosXPerfil(4, "402211") + ProcesosGenerales.PermisosXUsuario(4, "402211")

				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '402212')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (4,	'402212', 'Toma Física por fecha', 'Ppal', 3, 'MTomaFisicaFecha', '40221', 1, 0, 1, 1, NULL,	NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(4, "402212") + ProcesosGenerales.PermisosXPerfil(4, "402212") + ProcesosGenerales.PermisosXUsuario(4, "402212");

			return sql;
		}


		/// <summary>
		/// Script versión 2023.4 Rev9
		/// Código Versión: 20234109
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20234109(int app_codigo)
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.4 Rev9 ****************************************/

				/********** CASO 744740 Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipoFiltro' AND TABLE_NAME = 'TblReportes')
				BEGIN
				ALTER TABLE TblReportes
					ADD IntTipoFiltro int NOT NULL default(0);
				END

				/********** CASO 744740 Actualización Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdSeguridad' AND TABLE_NAME = 'TblReportesCampos')
				BEGIN
				ALTER TABLE TblReportesCampos
					ADD IdSeguridad uniqueidentifier NOT NULL default(newid());
				END

				BEGIN TRY  
					ALTER TABLE TblReportesCampos 
					DROP CONSTRAINT PK_TblReportesCampos;
				END TRY  
				BEGIN CATCH  
				END CATCH	

				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrColumna' AND TABLE_NAME = 'TblReportesCampos')
				BEGIN TRY 
                    DROP STATISTICS TblReportesCampos.StrColumna					
				END TRY  
				BEGIN CATCH  
				END CATCH

				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrColumna' AND TABLE_NAME = 'TblReportesCampos')
				BEGIN                    
					ALTER TABLE TblReportesCampos
					ALTER COLUMN StrColumna nvarchar(MAX) NOT NULL;
				END

				ALTER TABLE TblReportesCampos
				ADD CONSTRAINT PK_TblReportesCampos PRIMARY KEY (IdSeguridad);";

			return sql;
		}

        /// <summary>
        /// Script versión 2023.4 Rev10
        /// Código Versión: 20234110
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20234110(int app_codigo)
        {
            string sql = @"
				UPDATE TblRegistro SET IntVersionBd = '20234110'				
				";

            return sql;
        }
    }
}
