using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20241100
	{
		/// <summary>
		/// Script versión 2024.1
		/// Código Versión: 20241100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20241100(ObjAutenticacion auth)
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
				WHERE COLUMN_NAME = 'StrPlacaCaja' AND TABLE_NAME = 'TblCajas')
				BEGIN
					ALTER TABLE TblCajas
					ADD StrPlacaCaja varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrUbicacionCaja' AND TABLE_NAME = 'TblCajas')
				BEGIN
					ALTER TABLE TblCajas
					ADD StrUbicacionCaja varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTipoCaja' AND TABLE_NAME = 'TblCajas')
				BEGIN
					ALTER TABLE TblCajas
					ADD StrTipoCaja varchar(50) NULL;
				END


				/********** CASO 746711 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntOpcionEnvioDianPos' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntOpcionEnvioDianPos int NOT NULL default(0);
				END" + Environment.NewLine;

			if (auth.app_codigo < 23)
			{
				sql = sql + @"/********** CASO 720400 Nuevo Permiso **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL"
						+ Environment.NewLine
						+ GestionPermisos.GestionPermisoBD(1, "10640B", "Impresion Lote", "UImpresionLote", "Ppal", 3, "Impresión Lote", "1063", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(1, "10640B") + ProcesosGenerales.PermisosXUsuario(1, "10640B")

						+ @"/********** CASO 747788 Nuevos Permisos **********/"
						+ GestionPermisos.GestionPermisoBD(1, "10221", "Inventario - Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "1022", 1, 1)
						+ ProcesosGenerales.PermisosXPerfil(1, "10221") + ProcesosGenerales.PermisosXUsuario(1, "10221")

						+ GestionPermisos.GestionPermisoBD(1, "102211", "Toma Física", "MTomaFisica", "Ppal", 1, "Toma Física de Inventario", "10221", 1, 1)
						+ ProcesosGenerales.PermisosXPerfil(1, "102211") + ProcesosGenerales.PermisosXUsuario(1, "102211")

						+ GestionPermisos.GestionPermisoBD(1, "102212", "Toma Física por Fecha", "MTomaFisicaFecha", "Ppal", 3, "Toma Física de Inventario por fecha", "10221", 1, 1)
						+ ProcesosGenerales.PermisosXPerfil(1, "102212") + ProcesosGenerales.PermisosXUsuario(1, "102212")


						+ @"/********** CASO 733828 Nuevo Permiso **********/"
						+ GestionPermisos.GestionPermisoBD(4, "402112", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "40211", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "402112", true) + ProcesosGenerales.PermisosXUsuario(4, "402112")

						+ GestionPermisos.GestionPermisoBD(1, "102118", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "10211", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(1, "102118", true) + ProcesosGenerales.PermisosXUsuario(1, "102118")

						+ GestionPermisos.GestionPermisoBD(4, "402132", "Saldos Inventario", "SaldosInventario", "SaldosInventario", -1, "Saldos Inventarios", "40213", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "402132", true) + ProcesosGenerales.PermisosXUsuario(4, "402132")


						+ @"/********** CASO 734428 Nuevo Permiso **********/"
						+ GestionPermisos.GestionPermisoBD(4, "402133", "Estado de Caja", "CmdEstadoCaja1", "EstadoDeCaja", -1, "Estado de Caja", "40213", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "402133", true) + ProcesosGenerales.PermisosXUsuario(4, "402133")

						+ GestionPermisos.GestionPermisoBD(4, "402134", "Recaudos", "CmdRecaudos", "Recaudos", -1, "Recaudos", "40213", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "402134", true) + ProcesosGenerales.PermisosXUsuario(4, "402134")

						+ GestionPermisos.GestionPermisoBD(4, "402135", "Retiro", "CmdRetiro", "Retiro", -1, "Retiro", "40213", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "402135", true) + ProcesosGenerales.PermisosXUsuario(4, "402135")

						+ GestionPermisos.GestionPermisoBD(4, "402136", "Cerrar Caja", "CmdCerrarCaja", "CerrarCaja", -1, "Cerrar Caja", "40213", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(4, "402136", true) + ProcesosGenerales.PermisosXUsuario(4, "402136")


						+ @"/********** CASO 731333 Nuevo Permiso **********/"
						+ GestionPermisos.GestionPermisoBD(1, "104162", "Produccion vs Ensamble", "IProduccionvsEnsamble", "Ppal", 1, "Produccion vs Ensamble", "10416", 1, 0)
						+ ProcesosGenerales.PermisosXPerfil(1, "104162") + ProcesosGenerales.PermisosXUsuario(1, "104162")

						+ Environment.NewLine
						+ @"/*Se habilitan todos los trigger de la tabla*/
							ALTER TABLE TblOpciones ENABLE TRIGGER ALL";
			}

			if (auth.app_codigo >= 23)
			{
				sql = sql +
					@"	/********** Se eliminan opciones de permisos de la Aplicación 26 para todos los perfiles **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL

						DELETE FROM TblOpcXPerfil WHERE Aplicacion=26

						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

						/********** Se eliminan opciones de permisos de la Aplicación 26 para todos los usuarios **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL

						DELETE FROM TblOpcXUsuario WHERE Aplicacion=26

						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

						/********** Se eliminan opciones de permisos de la Aplicación 26 **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL

						DELETE FROM TblOpciones WHERE Aplicacion=26

						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones ENABLE TRIGGER ALL

						/********** CASO 747595 - Nuevos Permisos Happgi **********/
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL"
				+ Environment.NewLine
				+ GestionPermisos.PermisosHappgiPos(auth)

				+ Environment.NewLine
				+ @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL";
			}

			return sql;
		}


		/// <summary>
		/// Script versión 2024.1 Rev2
		/// Código Versión: 20241102
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20241102(ObjAutenticacion auth)
		{
			string sql = @"";

			if (auth.app_codigo >= 23)
			{
				sql = sql + @"/********** CASO 720400 Nuevo Permiso **********/
								/*Se Inahiblitan todos los trigger de la tabla*/
								ALTER TABLE TblOpciones DISABLE TRIGGER ALL"

								+ Environment.NewLine


								+ GestionPermisos.GestionPermisoBD(23, "23199", "Otras Aplicaciones", "UOtrasAP", "Ppal", 1, "", "23101", 0, 1, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(23, "23199") + ProcesosGenerales.PermisosXUsuario(23, "23199")

								+ GestionPermisos.GestionPermisoBD(23, "231991", "Maestros", "UMOtrasAp", "Ppal", 1, "Maestros Otras Aplicaciones", "23199", 0, 1, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(23, "231991") + ProcesosGenerales.PermisosXUsuario(23, "231991")

								+ GestionPermisos.GestionPermisoBD(23, "23199101", "Plan de Cuentas", "AplanContable", "Ppal", 1, "Maestra PUC", "23199", 1, 1, "icon-file-text3", "PlanContable")
								+ ProcesosGenerales.PermisosXPerfil(23, "23199101") + ProcesosGenerales.PermisosXUsuario(23, "23199101")

								+ GestionPermisos.GestionPermisoBD(23, "23500", "Reportes", "Reportes", "Ppal", 1, "", "23", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(23, "23500") + ProcesosGenerales.PermisosXUsuario(23, "23500")

								+ GestionPermisos.GestionPermisoBD(23, "235001", "Movimientos", "Reportes", "Ppal", 1, "", "23500", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(23, "235001") + ProcesosGenerales.PermisosXUsuario(23, "235001")

								+ GestionPermisos.GestionPermisoBD(23, "2350011", "Documentos", "Reportes", "Ppal", 1, "", "235001", 0, 0, "icon-file-presentation", "ADRDocumentos")
								+ ProcesosGenerales.PermisosXPerfil(23, "2350011") + ProcesosGenerales.PermisosXUsuario(23, "2350011")

								+ GestionPermisos.GestionPermisoBD(23, "2350012", "Cartera", "Reportes", "Ppal", 1, "", "235001", 0, 0, "font-size-icon fas fa-file-invoice-dollar", "ADSRCartera")
								+ ProcesosGenerales.PermisosXPerfil(23, "2350012") + ProcesosGenerales.PermisosXUsuario(23, "2350012")

								+ GestionPermisos.GestionPermisoBD(23, "2350013", "Inventarios", "Reportes", "Ppal", 1, "", "235001", 0, 0, "icon-clipboard5", "ADRInventarios")
								+ ProcesosGenerales.PermisosXPerfil(23, "2350013") + ProcesosGenerales.PermisosXUsuario(23, "2350013")

								+ GestionPermisos.GestionPermisoBD(23, "2350014", "Pedidos", "Reportes", "Ppal", 1, "", "235001", 0, 0, "fas fa-file-signature", "ADRPedidos")
								+ ProcesosGenerales.PermisosXPerfil(23, "2350014") + ProcesosGenerales.PermisosXUsuario(23, "2350014")

								+ GestionPermisos.GestionPermisoBD(23, "2350015", "Tesoreria", "Reportes", "Ppal", 1, "", "235001", 0, 0, "icon-coins", "ADRTesoreria")
								+ ProcesosGenerales.PermisosXPerfil(23, "2350015") + ProcesosGenerales.PermisosXUsuario(23, "2350015")

								+ GestionPermisos.GestionPermisoBD(23, "235002", "Gestión", "Reportes", "Ppal", 1, "", "23500", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(23, "235002") + ProcesosGenerales.PermisosXUsuario(23, "235002")

								+ GestionPermisos.GestionPermisoBD(23, "2350021", "Costos", "Reportes", "Ppal", 1, "", "235002", 0, 0, "icon-coins", "ADRCostos")
								+ ProcesosGenerales.PermisosXPerfil(23, "2350021") + ProcesosGenerales.PermisosXUsuario(23, "2350021")


								+ GestionPermisos.GestionPermisoBD(24, "24500", "Reportes", "Reportes", "Ppal", 1, "", "24", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(24, "24500") + ProcesosGenerales.PermisosXUsuario(24, "24500")

								+ GestionPermisos.GestionPermisoBD(24, "245001", "Generales", "Reportes", "Ppal", 1, "", "24500", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(24, "245001") + ProcesosGenerales.PermisosXUsuario(24, "245001")

								+ GestionPermisos.GestionPermisoBD(24, "2450011", "Contables", "Reportes", "Ppal", 1, "", "245001", 0, 0, "icon-file-presentation", "CONRContables")
								+ ProcesosGenerales.PermisosXPerfil(24, "2450011") + ProcesosGenerales.PermisosXUsuario(24, "2450011")

								+ GestionPermisos.GestionPermisoBD(24, "2450012", "Tributarios", "Reportes", "Ppal", 1, "", "245001", 0, 0, "icon-stats-growth", "CONRTributarios")
								+ ProcesosGenerales.PermisosXPerfil(24, "2450012") + ProcesosGenerales.PermisosXUsuario(24, "2450012")


								+ GestionPermisos.GestionPermisoBD(25, "25500", "Reportes", "Reportes", "Ppal", 1, "", "25", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(25, "25500") + ProcesosGenerales.PermisosXUsuario(25, "25500")

								+ GestionPermisos.GestionPermisoBD(25, "255001", "Informes Nómina", "Reportes", "Ppal", 1, "", "25500", 0, 0, "icon-primitive-dot")
								+ ProcesosGenerales.PermisosXPerfil(25, "255001") + ProcesosGenerales.PermisosXUsuario(25, "255001")

								+ GestionPermisos.GestionPermisoBD(25, "2550011", "Liquidación", "Reportes", "Ppal", 1, "", "255001", 0, 0, "icon-file-presentation", "NOMRInformesNomina")
								+ ProcesosGenerales.PermisosXPerfil(25, "2550011") + ProcesosGenerales.PermisosXUsuario(25, "2550011")

								+ GestionPermisos.GestionPermisoBD(25, "2550012", "Planilla Pago", "Reportes", "Ppal", 1, "", "255001", 0, 0, "icon-coins", "NOMRPlanillaPago")
								+ ProcesosGenerales.PermisosXPerfil(25, "2550012") + ProcesosGenerales.PermisosXUsuario(25, "2550012")

								+ Environment.NewLine

								+ @"/*Se habilitan todos los trigger de la tabla*/
								ALTER TABLE TblOpciones ENABLE TRIGGER ALL";
			}

			return sql;
		}

		/// <summary>
		/// Script versión 2024.1 Rev3
		/// Código Versión: 20241103
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20241103(ObjAutenticacion auth)
		{
			string sql = @"
				/********** Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntUltAppAuth' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntUltAppAuth smallint NULL;
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEdicion' AND TABLE_NAME = 'TblReportes')
				BEGIN
					ALTER TABLE TblReportes
					ADD IntEdicion int NULL;
				END";

			if (auth.app_codigo >= 23)
			{
				sql += GestionPermisos.GestionPermisoBD(23, "23106", "Utilitarios", "Utilitarios", "Ppal", -1, "", "23", 0, 1, "icon-primitive-dot")
					+ ProcesosGenerales.PermisosXPerfil(23, "23106") + ProcesosGenerales.PermisosXUsuario(23, "23106")

				+ GestionPermisos.GestionPermisoBD(23, "231062", "Tesorería", "UGTesoreria", "Ppal", -1, "Tesorería", "23106", 0, 1, "icon-primitive-dot")
				+ ProcesosGenerales.PermisosXPerfil(23, "231062") + ProcesosGenerales.PermisosXUsuario(23, "231062")

				+ GestionPermisos.GestionPermisoBD(23, "2310621", "Dispersión de Fondos", "UTPagos", "Ppal", -1, "Pago Electrónicos", "231062", 1, 0, "fas fa-file-invoice-dollar", "DispersionFondosAd")
				+ ProcesosGenerales.PermisosXPerfil(23, "2310621") + ProcesosGenerales.PermisosXUsuario(23, "2310621")

				+ GestionPermisos.GestionPermisoBD(23, "23500", "Reportes", "Reportes", "Ppal", -1, "", "23", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(23, "235001", "Movimientos", "Reportes", "Ppal", -1, "", "23500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(23, "2350011", "Documentos", "Reportes", "Ppal", -1, "", "235001", 0, 0, "icon-file-presentation", "ADRDocumentos")
				+ GestionPermisos.GestionPermisoBD(23, "2350012", "Cartera", "Reportes", "Ppal", -1, "", "235001", 0, 0, "font-size-icon fas fa-file-invoice-dollar", "ADSRCartera")
				+ GestionPermisos.GestionPermisoBD(23, "2350013", "Inventarios", "Reportes", "Ppal", -1, "", "235001", 0, 0, "icon-clipboard5", "ADRInventarios")
				+ GestionPermisos.GestionPermisoBD(23, "2350014", "Pedidos", "Reportes", "Ppal", -1, "", "235001", 0, 0, "fas fa-file-signature", "ADRPedidos")
				+ GestionPermisos.GestionPermisoBD(23, "2350015", "Tesoreria", "Reportes", "Ppal", -1, "", "235001", 0, 0, "icon-coins", "ADRTesoreria")
				+ GestionPermisos.GestionPermisoBD(23, "235002", "Gestión", "Reportes", "Ppal", -1, "", "23500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(23, "2350021", "Costos", "Reportes", "Ppal", -1, "", "235002", 0, 0, "icon-coins", "ADRCostos")
				+ GestionPermisos.GestionPermisoBD(24, "24500", "Reportes", "Reportes", "Ppal", -1, "", "24", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(24, "245001", "Generales", "Reportes", "Ppal", -1, "", "24500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(24, "2450011", "Contables", "Reportes", "Ppal", -1, "", "245001", 0, 0, "icon-file-presentation", "CONRContables")
				+ GestionPermisos.GestionPermisoBD(24, "2450012", "Tributarios", "Reportes", "Ppal", -1, "", "245001", 0, 0, "icon-stats-growth", "CONRTributarios")
				+ GestionPermisos.GestionPermisoBD(25, "25306", "Utilitarios", "Utilitarios", "Ppal", -1, "", "25", 0, 1, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(25, "253061", "Generar Datos", "UGGenerarDatos", "Ppal", -1, "Exportar Datos", "25306", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(25, "2530612", "Dispersión de Fondos", "UPagosElectronicos", "Ppal", -1, "Pagos Electronicos", "253061", 1, 0, "fas fa-file-invoice", "DispersionFondos")
				+ GestionPermisos.GestionPermisoBD(25, "25500", "Reportes", "Reportes", "Ppal", -1, "", "25", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(25, "255001", "Informes Nómina", "Reportes", "Ppal", -1, "", "25500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(25, "2550011", "Liquidación", "Reportes", "Ppal", -1, "", "255001", 0, 0, "icon-file-presentation", "NOMRInformesNomina")
				+ GestionPermisos.GestionPermisoBD(25, "2550012", "Planilla Pago", "Reportes", "Ppal", -1, "", "255001", 0, 0, "icon-coins", "NOMRPlanillaPago");
			}
			else
			{
				sql += GestionPermisos.GestionPermisoBD(4, "404144", "Cuadre Caja", "ICuadreCaja", "Ppal", 1, "Cuadre Caja", "40414", 1, 0)
					+ ProcesosGenerales.PermisosXPerfil(4, "404144") + ProcesosGenerales.PermisosXUsuario(4, "404144");
			}

			return sql;
		}


		/// <summary>
		/// Script versión 2024.1 Rev4
		/// Código Versión: 20241104
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20241104(ObjAutenticacion auth)
		{
			string sql = @"
				/********** CASO 753994 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntOpcionImpresion' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntOpcionImpresion int NOT NULL default(0);
				END"

				//INFORMES POS
				+ GestionPermisos.EliminarPermisoBD(26, "26404")
				+ GestionPermisos.EliminarPermisoBD(26, "264041")
				+ GestionPermisos.EliminarPermisoBD(26, "2640411")
				+ GestionPermisos.EliminarPermisoBD(26, "26404111")
				+ GestionPermisos.EliminarPermisoBD(26, "26404113")
				+ GestionPermisos.EliminarPermisoBD(26, "26404117")
				+ GestionPermisos.EliminarPermisoBD(26, "26404118")
				+ GestionPermisos.EliminarPermisoBD(26, "264041191")
				+ GestionPermisos.EliminarPermisoBD(26, "2640412")
				+ GestionPermisos.EliminarPermisoBD(26, "26404121")
				+ GestionPermisos.EliminarPermisoBD(26, "26404124")
				+ GestionPermisos.EliminarPermisoBD(26, "26404125")
				+ GestionPermisos.EliminarPermisoBD(26, "2640413")
				+ GestionPermisos.EliminarPermisoBD(26, "26404131")
				+ GestionPermisos.EliminarPermisoBD(26, "26404132")
				+ GestionPermisos.EliminarPermisoBD(26, "26404134")
				+ GestionPermisos.EliminarPermisoBD(26, "2640422")
				+ GestionPermisos.EliminarPermisoBD(26, "26404221")
				+ GestionPermisos.EliminarPermisoBD(26, "26404911")
				+ GestionPermisos.GestionPermisoBD(26, "26500", "Reportes", "Reportes", "Ppal", 1, "", "26", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(26, "265001", "Maestros", "Reportes", "Ppal", 1, "", "26500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(26, "2650011", "Maestros", "Reportes", "Ppal", 1, "", "265001", 0, 0, "icon-primitive-dot", "POSRMaestros")
				+ GestionPermisos.GestionPermisoBD(26, "265002", "Movimientos", "Reportes", "Ppal", 1, "", "26500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(26, "2650021", "Documentos", "Reportes", "Ppal", 1, "", "265002", 0, 0, "icon-file-presentation", "POSRDocumentos")
				+ GestionPermisos.GestionPermisoBD(26, "2650022", "Punto de Venta", "Reportes", "Ppal", 1, "", "265002", 0, 0, "icon-typewriter", "POSRPuntodeVenta")
				+ GestionPermisos.GestionPermisoBD(26, "2650023", "Inventarios", "Reportes", "Ppal", 1, "", "265002", 0, 0, "icon-clipboard5", "POSRInventarios")
				+ GestionPermisos.GestionPermisoBD(26, "2650024", "Cartera", "Reportes", "Ppal", 1, "", "265002", 0, 0, "font-size-icon fas fa-file-invoice-dollar", "POSRCartera")
				+ GestionPermisos.GestionPermisoBD(26, "265003", "Gestión", "Reportes", "Ppal", 1, "", "26500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(26, "2650031", "Costos", "Reportes", "Ppal", 1, "", "265003", 0, 0, "icon-coins", "POSRCostos")
				+ GestionPermisos.GestionPermisoBD(26, "265004", "Sistema", "Reportes", "Ppal", 1, "", "26500", 0, 0, "icon-primitive-dot")
				+ GestionPermisos.GestionPermisoBD(26, "2650041", "Seguridad", "Reportes", "Ppal", 1, "", "265004", 0, 0, "icon-hammer-wrench", "POSRSeguridad");

			return sql;
		}

		/// <summary>
		/// Script versión 2024.1 Rev5
		/// Código Versión: 20241105
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20241105(ObjAutenticacion auth)
		{
			string sql = GestionPermisos.GestionPermisoBD(26, "26401493", "Tarifas Cree", "ATarifasCree", "Ppal", 1, "Tarifas del Cree", "264014", 1, 1, "icon-percent", "TarifasCree")
				+ GestionPermisos.GestionPermisoBD(26, "2640213", "Punto de Venta", "MPtoVenta", "Ppal", 1, "Punto de Venta", "264021", 1, 0, "icon-screen3", "PuntoDeVenta")
				+ GestionPermisos.EliminarPermisoBD(26, "2640116");

			return sql;
		}

	}
}
