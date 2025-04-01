using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20251100
	{

		/// <summary>
		/// Script versión 2025.1
		/// Código Versión: 20251100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20251100(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2024.4 ****************************************/

				/********** CASO 776816 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDescripcion' AND TABLE_NAME = 'TmpExtracto')
				BEGIN
					ALTER TABLE TmpExtracto
					ADD StrDescripcion varchar(250) NULL;
				END


				/********** CASO 776307 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDecimalesEnsamble' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntDecimalesEnsamble smallint NOT NULL Default(0);
				END


				/********** CASO 778182 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCosto' AND TABLE_NAME = 'TblEnsamble')
				BEGIN
					ALTER TABLE TblEnsamble
					ADD IntCosto decimal(17,5) NOT NULL Default(0);
				END


				/********** CASO 782770 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVisibleEnConsulta' AND TABLE_NAME = 'TblBodegas')
				BEGIN
					ALTER TABLE TblBodegas
					ADD IntVisibleEnConsulta smallint NOT NULL Default(1);
				END


				/********** CASO 782171 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpuesto1Costo' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntImpuesto1Costo bit NOT NULL Default(0);
				END


				/********** CASO 782654 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrMailCorporativo' AND TABLE_NAME = 'TblEmpleados')
				BEGIN
					ALTER TABLE TblEmpleados
					ADD StrMailCorporativo Varchar(200) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'DatFechaExpedicionDoc' AND TABLE_NAME = 'TblEmpleados')
				BEGIN
					ALTER TABLE TblEmpleados
					ADD DatFechaExpedicionDoc Datetime NULL;
				END


				/********** CASO 785107 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntReliquidaxBodega' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntReliquidaxBodega bit NOT NULL default(0);
				END


				/********** CASO 788577 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'DatExpiracionTokenWS' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD DatExpiracionTokenWS DateTime NULL;
				END


				/********** CASO 771588 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntOrdCompras' AND TABLE_NAME = 'TblMaxMinInf')
				BEGIN
					ALTER TABLE TblMaxMinInf
					ADD IntOrdCompras decimal(17,5) NOT NULL default(0);
				END


				/********** Nuevo Campo TblAplicativosServidores - Ajuste .Dat ERP **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrNombreCompania' AND TABLE_NAME = 'TblAplicativosServidores')
				BEGIN
					ALTER TABLE TblAplicativosServidores
					ADD StrNombreCompania varchar(200) NULL;
				END


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

			+ GestionPermisos.PermisosAdministrativo(auth)
			+ GestionPermisos.PermisosPos(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}

		/// <summary>
		/// Script versión 2025.1 Rev1
		/// Código Versión: 20251101
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20251101(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.1 Rev1 ****************************************/

				/********** CASO 799006 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipoLecturaTicket' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntTipoLecturaTicket smallint NOT NULL Default(0);
				END
 
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDivideLecturaTicket' AND TABLE_NAME = 'TblUnidades')
				BEGIN
					ALTER TABLE TblUnidades
					ADD IntDivideLecturaTicket smallint NOT NULL Default(0);
				END";

			return sql;
		}


		/// <summary>
		/// Script versión 2025.1 Rev2
		/// Código Versión: 20251102
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20251102(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.1 Rev2 ****************************************/
				
				/********** CASO 801288 - Se eliminan permisos **********/
				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL
				DELETE FROM TblOpcXPerfil WHERE Opcion = '3064' OR Opcion = '30631'
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL
				DELETE FROM TblOpcXUsuario WHERE Opcion = '3064' OR Opcion = '30631'
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL

				ALTER TABLE Tblopciones DISABLE TRIGGER ALL
				DELETE FROM Tblopciones WHERE IdOpcion = '3064' OR IdOpcion = '30631'
				ALTER TABLE Tblopciones ENABLE TRIGGER ALL

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosHappgiNomina(auth)
				+ GestionPermisos.PermisosNomina(auth)
				+ GestionPermisos.PermisosHappgiCRM(auth)

				+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}


		/// <summary>
		/// Script versión 2025.1 Rev3
		/// Código Versión: 20251103
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20251103(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.1 Rev3 ****************************************/
				
				/********** CASO 802712 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntBusquedaPosTactil' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntBusquedaPosTactil smallint NOT NULL DEFAULT(0);
				END


				/********** Nuevos Campos TblUsuarios **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdTokenCo' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IdTokenCo uniqueidentifier NULL;
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdTokenNo' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IdTokenNo uniqueidentifier NULL;
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdTokenPos' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IdTokenPos uniqueidentifier NULL;
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresaCrm' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEmpresaCrm smallint NOT NULL DEFAULT(1);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntAnoCrm' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntAnoCrm smallint NOT NULL DEFAULT(YEAR(getdate()));
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPeriodoCrm' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntPeriodoCrm smallint NOT NULL DEFAULT(MONTH(getdate()));
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoCrm' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoCrm smallint NOT NULL DEFAULT(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdTokenCrm' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IdTokenCrm uniqueidentifier NULL;
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresaWms' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEmpresaWms smallint NOT NULL DEFAULT(1);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntAnoWms' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntAnoWms smallint NOT NULL DEFAULT(YEAR(getdate()));
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPeriodoWms' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntPeriodoWms smallint NOT NULL DEFAULT(MONTH(getdate()));
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoWms' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoWms smallint NOT NULL DEFAULT(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdTokenWms' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IdTokenWms uniqueidentifier NULL;
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresaPh' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEmpresaPh smallint NOT NULL DEFAULT(1);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntAnoPh' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntAnoPh smallint NOT NULL DEFAULT(YEAR(getdate()));
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPeriodoPh' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntPeriodoPh smallint NOT NULL DEFAULT(MONTH(getdate()));
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoPh' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoPh smallint NOT NULL DEFAULT(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IdTokenPh' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IdTokenPh uniqueidentifier NULL;
				END";

			return sql;
		}


		/// <summary>
		/// Script versión 2025.1 Rev4
		/// Código Versión: 20251104
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20251104(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.1 Rev4 ****************************************/
				

				/********** Nuevos Campos TblUsuarios **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoAdmWeb' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoAdmWeb smallint NOT NULL DEFAULT(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoCoWeb' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoCoWeb smallint NOT NULL DEFAULT(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoNoWeb' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoNoWeb smallint NOT NULL DEFAULT(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstadoPosWeb' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD IntEstadoPosWeb smallint NOT NULL DEFAULT(0);
				END


				/********** CASO 806422 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPagReporteI' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntPagReporteI int NOT NULL DEFAULT(20);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPagReporteF' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntPagReporteF int NOT NULL DEFAULT(20000);
				END


				/********** CASO 806422 - Nuevas Tablas **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblReportesFiltros')
				BEGIN
					CREATE TABLE TblReportesFiltros(
						StrIdReporte nvarchar(3) NOT NULL,
						StrCampoFiltro nvarchar(100) NOT NULL,
						StrTipoFiltro bigint NOT NULL,
						StrFiltroTabla nvarchar(100) NULL,
						StrFiltroCampoValor nvarchar(100) NULL,
						StrFiltroCampoDescripcion nvarchar(100) NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblReportesFiltros PRIMARY KEY CLUSTERED 
					(
						StrIdReporte ASC,
						StrCampoFiltro ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblReportesFiltros ADD  CONSTRAINT DF_TblReportesFiltros_StrTipoFiltro  DEFAULT ((0)) FOR StrTipoFiltro
					ALTER TABLE TblReportesFiltros ADD  CONSTRAINT DF_TblReportesFiltros_IdSeguridad  DEFAULT (newid()) FOR IdSeguridad
					ALTER TABLE TblReportesFiltros  WITH CHECK ADD  CONSTRAINT FK_TblReportesFiltros_TblReportes FOREIGN KEY(StrIdReporte)

					REFERENCES TblReportes (StrIdReporte)
					ALTER TABLE TblReportesFiltros CHECK CONSTRAINT FK_TblReportesFiltros_TblReportes
					EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Si es cero, es porque el filtro viene de una tabla, si es uno, es porque es una tabla que se debe llenar, ejemplo, una lista para indicar que 1 es compras y 2 es ventas' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TblReportesFiltros', @level2type=N'COLUMN',@level2name=N'StrTipoFiltro'
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblReportesFiltrosLista')
				BEGIN
					CREATE TABLE TblReportesFiltrosLista(
						StrIdReporte nvarchar(3) NOT NULL,
						StrCampoFiltro nvarchar(100) NOT NULL,
						StrValor nvarchar(100) NOT NULL,
						StrDescripcion nvarchar(100) NOT NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblReportesFiltrosLista PRIMARY KEY CLUSTERED 
					(
						StrIdReporte ASC,
						StrCampoFiltro ASC,
						StrValor ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]
					ALTER TABLE TblReportesFiltrosLista ADD  CONSTRAINT DF_TblReportesFiltrosLista_IdSeguridad  DEFAULT (newid()) FOR [IdSeguridad]
					ALTER TABLE TblReportesFiltrosLista  WITH CHECK ADD  CONSTRAINT FK_TblReportesFiltrosLista_TblReportesFiltros FOREIGN KEY(StrIdReporte, StrCampoFiltro)	REFERENCES TblReportesFiltros (StrIdReporte, StrCampoFiltro)
					ALTER TABLE TblReportesFiltrosLista CHECK CONSTRAINT FK_TblReportesFiltrosLista_TblReportesFiltros
				END";

			return sql;
		}
	}
}
