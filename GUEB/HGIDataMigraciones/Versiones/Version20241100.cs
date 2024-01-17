using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version20241100
	{
		/// <summary>
		/// Script versión 2024.1
		/// Código Versión: 20241100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20241100(int app_codigo)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.1 ****************************************/

				/********** CASO 747588 Elimina Campo **********/
				BEGIN TRY  
					ALTER TABLE TblOpcionesAyuda 
					DROP CONSTRAINT DF_TblOpcionesAyuda_IntNuevo;
				END TRY  
				BEGIN CATCH  
				END CATCH	

				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntNuevo' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN TRY 
					DROP STATISTICS TblOpcionesAyuda.IntNuevo					
				END TRY  
				BEGIN CATCH  
				END CATCH

				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntNuevo' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN                    
					ALTER TABLE TblOpcionesAyuda
					DROP COLUMN IntNuevo;
				END				


				/********** CASO 747588 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoAyuda' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN
					ALTER TABLE TblOpcionesAyuda
					ADD IntEstadoAyuda int NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'DatFechaAyuda' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN
					ALTER TABLE TblOpcionesAyuda
					ADD DatFechaAyuda DateTime NOT NULL default(getdate());
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrAyudaHGI' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN
					ALTER TABLE TblOpcionesAyuda
					ADD StrAyudaHGI nvarchar(MAX) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoAyudaHGI' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN
					ALTER TABLE TblOpcionesAyuda
					ADD IntEstadoAyudaHGI int NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'DatFechaAyudaHGI' AND TABLE_NAME = 'TblOpcionesAyuda')
				BEGIN
					ALTER TABLE TblOpcionesAyuda
					ADD DatFechaAyudaHGI DateTime NOT NULL default(getdate());
				END


				/********** CASO 747595 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'Aplicacion' AND TABLE_NAME = 'TblReportes')
				BEGIN
					ALTER TABLE TblReportes
					ADD Aplicacion int NOT NULL default(23);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrGrupo' AND TABLE_NAME = 'TblReportes')
				BEGIN
					ALTER TABLE TblReportes
					ADD StrGrupo varchar(50) NOT NULL default('0');
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrSubGrupo' AND TABLE_NAME = 'TblReportes')
				BEGIN
					ALTER TABLE TblReportes
					ADD StrSubGrupo varchar(50) NOT NULL default('0');
				END


				/********** CASO 746955 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCostoSaldoNegativo' AND TABLE_NAME = 'Tblempresas')
				BEGIN
					ALTER TABLE Tblempresas
					ADD IntCostoSaldoNegativo bit NOT NULL default(0);
				END";

			if (app_codigo < 23)
			{
				sql = sql + @"/********** CASO 720400 - Nuevo Permiso **********/
				IF not exists
			   (SELECT * FROM TblOpciones where IdOpcion = '10640B')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

				INSERT INTO TblOpciones(Aplicacion, IdOpcion, Descripcion, Menu, Edicion, control, OpcionPadre, IdImagen, Auditoria, IntActual, IntHabAuditoria, StrUrl, StrClaseCss, IntTipo, IdSeguridad)
					VALUES(1, '10640B', 'Impresion Lote', 'Impresion Lote', 3, 'UImpresionLote', '1063', 1, 0, 1, 0, NULL, NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "10640B") + ProcesosGenerales.PermisosXPerfil(1, "10640B") + ProcesosGenerales.PermisosXUsuario(1, "10640B")
				+ @"/********** CASO 747788 Nuevos Permisos **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '10221')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (1,	'10221', 'Inventario - Toma Física', 'Ppal', 1, 'MTomaFisica', '1022', 1, 0, 1, 1, NULL, NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "10221") + ProcesosGenerales.PermisosXPerfil(1, "10221") + ProcesosGenerales.PermisosXUsuario(1, "10221")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '102211')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (1,	'102211', 'Toma Física', 'Ppal', 1, 'MTomaFisica', '10221', 1, 0, 1, 1, NULL, NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "102211") + ProcesosGenerales.PermisosXPerfil(1, "102211") + ProcesosGenerales.PermisosXUsuario(1, "102211")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '102212')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (1,	'102212', 'Toma Física por fecha', 'Ppal', 3, 'MTomaFisicaFecha', '10221', 1, 0, 1, 1, NULL, NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "102212") + ProcesosGenerales.PermisosXPerfil(1, "102212") + ProcesosGenerales.PermisosXUsuario(1, "102212");
			}

			if (app_codigo >= 23)
			{
				sql = sql + @"/********** CASO 747595 - Nuevos Permisos Happgi **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '26500')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'26500','Reportes',	'Ppal',	3, 'Reportes',	26,	0,	0,	1,	0, NULL, 'icon-primitive-dot',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "26500") + ProcesosGenerales.PermisosXPerfil(26, "26500") + ProcesosGenerales.PermisosXUsuario(26, "26500")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '265001')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'265001','Maestros',	'Ppal',	3, 'Reportes',	26500,	0,	0,	1,	0, NULL, 'icon-primitive-dot',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "265001") + ProcesosGenerales.PermisosXPerfil(26, "265001") + ProcesosGenerales.PermisosXUsuario(26, "265001")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650011')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650011','Maestros',	'Ppal',	3, 'Reportes',	265001,	0,	0,	1,	0, 'POSRMaestros', 'icon-primitive-dot',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "2650011") + ProcesosGenerales.PermisosXPerfil(26, "2650011") + ProcesosGenerales.PermisosXUsuario(26, "2650011")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '265002')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'265002','Movimientos',	'Ppal',	3, 'Reportes',	26500,	0,	0,	1,	0, NULL, 'icon-primitive-dot',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "265002") + ProcesosGenerales.PermisosXPerfil(26, "265002") + ProcesosGenerales.PermisosXUsuario(26, "265002")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650021')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650021','Documentos',	'Ppal',	3, 'Reportes',	265002,	0,	0,	1,	0, 'POSRDocumentos', 'icon-file-presentation',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "2650021") + ProcesosGenerales.PermisosXPerfil(26, "2650021") + ProcesosGenerales.PermisosXUsuario(26, "2650021")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650022')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650022','Punto de Venta',	'Ppal',	3, 'Reportes',	265002,	0,	0,	1,	0, 'POSRPuntodeVenta', 'icon-typewriter',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "2650022") + ProcesosGenerales.PermisosXPerfil(26, "2650022") + ProcesosGenerales.PermisosXUsuario(26, "2650022")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650023')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650023','Inventarios',	'Ppal',	3, 'Reportes',	265002,	0,	0,	1,	0, 'POSRInventarios', 'icon-clipboard5',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "2650023") + ProcesosGenerales.PermisosXPerfil(26, "2650023") + ProcesosGenerales.PermisosXUsuario(26, "2650023")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650024')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650024','Cartera',	'Ppal',	3, 'Reportes',	265002,	0,	0,	1,	0, 'POSRCartera', 'font-size-icon fas fa-file-invoice-dollar',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "2650024") + ProcesosGenerales.PermisosXPerfil(26, "2650024") + ProcesosGenerales.PermisosXUsuario(26, "2650024")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '265003')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'265003','Gestión',	'Ppal',	3, 'Reportes',	26500,	0,	0,	1,	0, NULL, 'icon-primitive-dot',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "265003") + ProcesosGenerales.PermisosXPerfil(26, "265003") + ProcesosGenerales.PermisosXUsuario(26, "265003")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650031')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650031','Costos',	'Ppal',	3, 'Reportes',	265003,	0,	0,	1,	0, 'POSRCostos', 'icon-coins',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "2650031") + ProcesosGenerales.PermisosXPerfil(26, "2650031") + ProcesosGenerales.PermisosXUsuario(26, "2650031")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '265004')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'265004','Sistema',	'Ppal',	3, 'Reportes',	26500,	0,	0,	1,	0, NULL, 'icon-primitive-dot',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "265004") + ProcesosGenerales.PermisosXPerfil(26, "265004") + ProcesosGenerales.PermisosXUsuario(26, "265004")
				+ @"IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '2650041')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (26,	'2650041','Seguridad',	'Ppal',	3, 'Reportes',	265004,	0,	0,	1,	0, 'POSRSeguridad', 'icon-hammer-wrench',	0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(26, "265004") + ProcesosGenerales.PermisosXPerfil(26, "265004") + ProcesosGenerales.PermisosXUsuario(26, "265004");
			}

			return sql;
		}
	}
}
