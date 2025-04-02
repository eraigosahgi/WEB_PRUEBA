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
				END


				/********** CASO 803192 **********/

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos DISABLE TRIGGER ALL;
				ALTER TABLE TblMMConceptosFormato DISABLE TRIGGER ALL;
				ALTER TABLE TblMMFormatosValor DISABLE TRIGGER ALL;


				/*Inserta Conceptos en TblMMConceptos*/
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1519')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1519', 'Valor patrimonial a 31 de diciembre de Activos Biológicos Plantas.');
				END


				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1520')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1520', 'Valor patrimonial a 31 de diciembre de Activos Biológicos Animales');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1521')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES('1521', 'Valor patrimonial de la casa o apartamento de habitación (Inciso 2 Art. 295-3 ET)');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1522')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1522', 'Valor patrimonial de lotes rurales y fincas');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1523')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1523', 'Valor patrimonial de lotes urbanos.');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1524')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1524', 'Valor patrimonial de otros bienes inmuebles. (No relacionados en los conceptos 1512, 1513 y 1519.');
				END

					IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1525')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1525', 'Valor patrimonial de otros bienes muebles');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '1526')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('1526', 'Valor patrimonial de otros activos. (No relacionados en los artículos 29 y 30 de la presente resolución y en los conceptos de este artículo)');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '2216')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('2216', 'El valor de saldo de los pasivos de entidades financieras donde no sea posible identificar al acreedor nacional. Se debe reportar con el NIT de la entidad informante');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '2217')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('2217', 'El valor de saldo de los pasivos de entidades financieras donde no sea posible identificar al acreedor del exterior. Se debe reportar con el NIT de la entidad informante.');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '4019')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('4019', 'Ingresos brutos constitutivos de ganancia ocasional');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '4020')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('4020', 'Ingresos brutos por venta de acciones de sociedades o compañías que no cotizan en bolsa que constituyan renta. (Incluye las acciones recibidas por cesión y donación).');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '4021')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('4021', 'Ingresos brutos por venta de acciones de sociedades o compañías que no cotizan en bolsa que se constituyan ganancia ocasional. (Incluye las acciones recibidas por cesión y donación).');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5089')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5089', 'Valor compra de acciones de sociedades que no cotizan en bolsa.');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5090')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5090', 'Valor donación de acciones de sociedades que no cotizan en bolsa.');
				END

				 IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5091')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5091', 'Valor cesión de acciones de sociedades que no cotizan en bolsa.');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5092')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5092', 'Valor del pago que constituye ingreso en especie para el beneficiario (Art. 29-1 E.T.)');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5093')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5093', 'Donaciones de bebidas ultraprocesadas y azucaradas a los bancos de alimentos por los responsables del impuesto a estos bienes. E.T. art. 513-1, par 5, adicionado por el art. 54 L. 2277/2022.');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5094')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5094', 'Donaciones de productos comestibles ultraprocesados industrialmente y/o con alto contenido de azúcares añadidos, sodio o grasas saturadas a los bancos de alimentos por los responsables del impuesto a estos bienes. E.T. art. 513-6, par. 4, adicionado por el art. 54 L. 2277/2022.');
				END    
	
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5095')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES('5095', 'Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de hidrocarburos por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1');
				 END  
		
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5096')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5096', 'Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de gas por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1');
				END   
	
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5097')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5097', 'Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de carbón por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1');
				END  
   
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5098')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5098', 'Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de otros minerales y piedras preciosas por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '5099')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('5099', 'Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de sal y materiales de construcción por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '8339')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('8339', 'Descuento por el gravamen a los movimientos financieros. Artículo 912 del ET');
				END

				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '8423')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('8423', 'Deducción por pérdida en la enajenación de bonos para la seguridad, art. 4.1 345/1996 derogado por art. 96 L. 2277/2022.');
				END   
		
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '8424')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('8424', 'Deducción por pérdida en la enajenación de bonos de solidaridad para la paz. art. 5. L. 487/1998 derogado por art. 96. L. 2277/2022,');
				END   
	
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '8425')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('8425', 'Deducción del 120% de salarios y prestaciones sociales por contratación de adulto mayor sin pensión. L. 2040/2020, art. 2.');
				END    
	
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '9070')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('9070', 'Exclusión de IVA en comercialización de animales vivos, excepto los animales domésticos de compañía. E.T., art. 476, num. 25., modificado Ley 2277/2022, art. 76');
				END    
	
				IF not exists 
				(SELECT * FROM TblMMConceptos where StrIdConcepto = '9072')
				BEGIN
					INSERT INTO TblMMConceptos (StrIdConcepto,StrDescripcion) 
					VALUES ('9072', 'Exclusión de IVA en el servicio de faenamiento. E.T. art. 476, num. 25 A');
				END


				-- Formato 1001
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5089')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5089');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5090')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5090');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5091')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5091');
				END


				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5092')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5092');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5093')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5093');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5094')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5094');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5095')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5095');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5096')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5096');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5097')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5097');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5098')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5098');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5099')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5099');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1001' AND StrConcepto = '5100')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1001', '5100');
				END


				-- Formato 1004
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1004' AND StrConcepto = '8339')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1004', '8339');
				END


				-- Formato 1007
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1007' AND StrConcepto = '4019')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1007', '4019');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1007' AND StrConcepto = '4020')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1007', '4020');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1007' AND StrConcepto = '4021')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1007', '4021');
				END


				-- Formato 1009
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1009' AND StrConcepto = '2216')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1009', '2216');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1009' AND StrConcepto = '2217')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1009', '2217');
				END


				-- Formato 1011

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1105')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1105');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1502')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1502');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1512')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1512');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1513')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1513');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1519')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1519');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1521')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1521');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1522')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1522');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1523')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1523');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1524')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1524');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '1525')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '1525');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '8423')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '8423');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '8424')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '8424');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '8425')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '8425');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '9070')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '9070');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '1011' AND StrConcepto = '9072')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('1011', '9072');
				END


				-- Formato 5247
				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5089')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5089');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5090')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5090');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5091')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5091');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5092')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5092');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5093')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5093');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5094')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5094');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5095')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5095');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5096')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5096');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5097')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5097');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5098')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5098');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5099')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5099');
				END

				IF not exists
				(SELECT * FROM TblMMConceptosFormato where StrFormato = '5247' AND StrConcepto = '5100')
				BEGIN
					INSERT INTO TblMMConceptosFormato(StrFormato, StrConcepto)
					VALUES ('5247', '5100');
				END


				-- Formato 5247
				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '1005' AND IntValor = 3)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES (1005, 3, 'ivavcg' , 'IVA tratado como mayor valor del costo o gasto (Art.490 E.T.)');
				END

				IF not exists 
				(SELECT * FROM TblMMFormatosValor where StrFormato = '1010' AND IntValor = 4)
				BEGIN
					INSERT INTO TblMMFormatosValor(StrFormato, IntValor, StrCodigo, StrDescripcion)
					VALUES (1010, 4, 'ValPrm' , 'Valor prima en colocación de acciones a diciembre 31');
				END


				/*Actualización de código para formato 1010*/
				UPDATE TblMMFormatosValor
				SET StrCodigo = 'ValNom'
				WHERE StrFormato = '1010' AND IntValor = 1;

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos ENABLE TRIGGER ALL;
				ALTER TABLE TblMMConceptosFormato ENABLE TRIGGER ALL;
				ALTER TABLE TblMMFormatosValor ENABLE TRIGGER ALL;";

			return sql;
		}
	}
}
