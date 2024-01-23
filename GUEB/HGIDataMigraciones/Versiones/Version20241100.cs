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
				END


				/********** CASO 744002 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpuesto2Costo' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntImpuesto2Costo bit NOT NULL default(0);
				END


				/********** CASO 746711 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrPlacaCaja' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrPlacaCaja varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrUbicacionCaja' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrUbicacionCaja varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTipoCaja' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrTipoCaja varchar(50) NULL;
				END" + Environment.NewLine;

			if (app_codigo < 23)
			{
				sql = sql + @"/********** CASO 720400 Nuevo Permiso **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL"
				+ Environment.NewLine
				+ GestionPermisos.GestionPermisoBD(1, "10640B", "Impresion Lote", "UImpresionLote", "Ppal", 3, "Impresión Lote", "1063", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(1, "10640B") + ProcesosGenerales.PermisosXUsuario(1, "10640B")

				+ @"/********** CASO 747788 Nuevos Permisos **********/"
				+ GestionPermisos.GestionPermisoBD(1, "10221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "1022", 1, 1)
				+ ProcesosGenerales.PermisosXPerfil(1, "10221") + ProcesosGenerales.PermisosXUsuario(1, "10221")

				+ GestionPermisos.GestionPermisoBD(1, "102211", "Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "10221", 1, 1)
				+ ProcesosGenerales.PermisosXPerfil(1, "102211") + ProcesosGenerales.PermisosXUsuario(1, "102211")

				+ GestionPermisos.GestionPermisoBD(1, "102212", "Toma Física por fecha", "MTomaFisicaFecha", "Ppal", 3, "Toma Física de Inventario por fecha", "10221", 1, 1)
				+ ProcesosGenerales.PermisosXPerfil(1, "102212") + ProcesosGenerales.PermisosXUsuario(1, "102212")


				+ @"/********** CASO 733828 Nuevo Permiso **********/"
				+ GestionPermisos.GestionPermisoBD(4, "402112", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "40211", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(4, "402112", true) + ProcesosGenerales.PermisosXUsuario(4, "402112")

				+ GestionPermisos.GestionPermisoBD(1, "102118", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "10211", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(1, "102118", true) + ProcesosGenerales.PermisosXUsuario(1, "102118")

				+ GestionPermisos.GestionPermisoBD(4, "402132", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "40213", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(4, "402132", true) + ProcesosGenerales.PermisosXUsuario(4, "402132")


				+ @"/********** CASO 734428 Nuevo Permiso **********/"
				+ GestionPermisos.GestionPermisoBD(4, "402133", "Estado de Caja", "CmdEstadoCaja1", "EstadoDeCaja", -1, "Estado de Caja", "40213", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(4, "402133", true) + ProcesosGenerales.PermisosXUsuario(4, "402133")

				+ GestionPermisos.GestionPermisoBD(4, "402134", "Recuados", "CmdRecaudos", "Recaudos", -1, "Recaudos", "40213", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(4, "402134", true) + ProcesosGenerales.PermisosXUsuario(4, "402134")

				+ GestionPermisos.GestionPermisoBD(4, "402135", "Retiro", "CmdRetiro", "Retiro", -1, "Retiro", "40213", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(4, "402135", true) + ProcesosGenerales.PermisosXUsuario(4, "402135")

				+ GestionPermisos.GestionPermisoBD(4, "402136", "Cerrar Caja", "CmdCerrarCaja", "CerrarCaja", -1, "Cerrar Caja", "40213", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(4, "402136", true) + ProcesosGenerales.PermisosXUsuario(4, "402136")


				+ @"/********** CASO 731333 Nuevo Permiso **********/"
				+ GestionPermisos.GestionPermisoBD(1, "104162", "Produccion vs Ensamble", "IProduccionvsEnsamble", "Ppal", 3, "Produccion vs Ensamble", "10416", 1, 0)
				+ ProcesosGenerales.PermisosXPerfil(1, "104162") + ProcesosGenerales.PermisosXUsuario(1, "104162")

				+ Environment.NewLine
				+ @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL";
			}

			if (app_codigo >= 23)
			{
				sql = sql +
					@"/********** CASO 747595 - Nuevos Permisos Happgi **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL"
				+ Environment.NewLine
				+ GestionPermisos.GestionPermisoBD(26, "26500", "Reportes", "Reportes", "Ppal", 3, "", "26", 0, 0, "icon-primitive-dot")
				+ ProcesosGenerales.PermisosXPerfil(26, "26500") + ProcesosGenerales.PermisosXUsuario(26, "26500")

				+ GestionPermisos.GestionPermisoBD(26, "265001", "Maestros", "Reportes", "Ppal", 3, "", "26500", 0, 0, "icon-primitive-dot")
				+ ProcesosGenerales.PermisosXPerfil(26, "265001") + ProcesosGenerales.PermisosXUsuario(26, "265001")

				+ GestionPermisos.GestionPermisoBD(26, "2650011", "Maestros", "Reportes", "Ppal", 3, "", "265001", 0, 0, "icon-primitive-dot", "POSRMaestros")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650011") + ProcesosGenerales.PermisosXUsuario(26, "2650011")

				+ GestionPermisos.GestionPermisoBD(26, "265002", "Movimientos", "Reportes", "Ppal", 3, "", "26500", 0, 0, "icon-primitive-dot")
				+ ProcesosGenerales.PermisosXPerfil(26, "265002") + ProcesosGenerales.PermisosXUsuario(26, "265002")

				+ GestionPermisos.GestionPermisoBD(26, "2650021", "Documentos", "Reportes", "Ppal", 3, "", "265002", 0, 0, "icon-file-presentation", "POSRDocumentos")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650021") + ProcesosGenerales.PermisosXUsuario(26, "2650021")

				+ GestionPermisos.GestionPermisoBD(26, "2650022", "Punto de Venta", "Reportes", "Ppal", 3, "", "265002", 0, 0, "icon-typewriter", "POSRPuntodeVenta")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650022") + ProcesosGenerales.PermisosXUsuario(26, "2650022")

				+ GestionPermisos.GestionPermisoBD(26, "2650023", "Inventarios", "Reportes", "Ppal", 3, "", "265002", 0, 0, "icon-clipboard5", "POSRInventarios")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650023") + ProcesosGenerales.PermisosXUsuario(26, "2650023")

				+ GestionPermisos.GestionPermisoBD(26, "2650024", "Cartera", "Reportes", "Ppal", 3, "", "265002", 0, 0, "font-size-icon fas fa-file-invoice-dollar", "POSRCartera")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650024") + ProcesosGenerales.PermisosXUsuario(26, "2650024")

				+ GestionPermisos.GestionPermisoBD(26, "265003", "Gestión", "Reportes", "Ppal", 3, "", "26500", 0, 0, "icon-primitive-dot")
				+ ProcesosGenerales.PermisosXPerfil(26, "265003") + ProcesosGenerales.PermisosXUsuario(26, "265003")

				+ GestionPermisos.GestionPermisoBD(26, "2650031", "Costos", "Reportes", "Ppal", 3, "", "265003", 0, 0, "icon-coins", "POSRCostos")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650031") + ProcesosGenerales.PermisosXUsuario(26, "2650031")

				+ GestionPermisos.GestionPermisoBD(26, "265004", "Sistema", "Reportes", "Ppal", 3, "", "26500", 0, 0, "icon-primitive-dot")
				+ ProcesosGenerales.PermisosXPerfil(26, "265004") + ProcesosGenerales.PermisosXUsuario(26, "265004")

				+ GestionPermisos.GestionPermisoBD(26, "2650041", "Seguridad", "Reportes", "Ppal", 3, "", "265004", 0, 0, "icon-hammer-wrench", "POSRSeguridad")
				+ ProcesosGenerales.PermisosXPerfil(26, "2650041") + ProcesosGenerales.PermisosXUsuario(26, "2650041")

				+ GestionPermisos.GestionPermisoBD(26, "26401494", "Denominaciones", "ADenominaciones", "Ppal", 1, "Denominaciones de moneda", "264014", 1, 1, "icon-cash3", "Denominaciones")
				+ ProcesosGenerales.PermisosXPerfil(26, "26401494") + ProcesosGenerales.PermisosXUsuario(26, "26401494")
				
				+ Environment.NewLine
				+ @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL";
			}

			return sql;
		}
	}
}
