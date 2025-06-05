using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class Version20252100
	{

		/// <summary>
		/// Script versión 2025.2
		/// Código Versión: 20252100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20252100(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.2 Rev5 ****************************************/

				/********** CASO 791944 - Nuevo Campo TblDetalleDocumentos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPeso' AND TABLE_NAME = 'TblDetalleDocumentos')
				BEGIN
					ALTER TABLE TblDetalleDocumentos
					ADD IntPeso numeric(17,5) NOT NULL DEFAULT(0);
				END


				/********** CASO 791941 - Nuevo Campo TblTransacciones - TblPresentacion **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPeso' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntPeso smallint NOT NULL DEFAULT(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPesoMenudeo' AND TABLE_NAME = 'TblPresentacion')
				BEGIN
					ALTER TABLE TblPresentacion
					ADD IntPesoMenudeo numeric(17,5) NOT NULL DEFAULT(0);
				END


				/********** CASO 803192 - Actualización información Medios Magneticos **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos DISABLE TRIGGER ALL;			
				
				UPDATE TblMMConceptos SET StrDescripcion = '1519 - Valor patrimonial a 31 de diciembre de Activos Biológicos Plantas.' WHERE StrIdConcepto = '1519';
				UPDATE TblMMConceptos SET StrDescripcion = '1520 - Valor patrimonial a 31 de diciembre de Activos Biológicos Animales' WHERE StrIdConcepto = '1520';
				UPDATE TblMMConceptos SET StrDescripcion = '1521 - Valor patrimonial de la casa o apartamento de habitación (Inciso 2 Art. 295-3 ET)' WHERE StrIdConcepto = '1521';
				UPDATE TblMMConceptos SET StrDescripcion = '1522 - Valor patrimonial de lotes rurales y fincas' WHERE StrIdConcepto = '1522';
				UPDATE TblMMConceptos SET StrDescripcion = '1523 - Valor patrimonial de lotes urbanos.' WHERE StrIdConcepto = '1523';
				UPDATE TblMMConceptos SET StrDescripcion = '1524 - Valor patrimonial de otros bienes inmuebles. (No relacionados en los conceptos 1512, 1513 y 1519.' WHERE StrIdConcepto = '1524';
				UPDATE TblMMConceptos SET StrDescripcion = '1525 - Valor patrimonial de otros bienes muebles' WHERE StrIdConcepto = '1525';
				UPDATE TblMMConceptos SET StrDescripcion = '1526 - Valor patrimonial de otros activos. (No relacionados en los artículos 29 y 30 de la presente resolución y en los conceptos de este artículo)' WHERE StrIdConcepto = '1526';
				UPDATE TblMMConceptos SET StrDescripcion = '2216 - El valor de saldo de los pasivos de entidades financieras donde no sea posible identificar al acreedor nacional. Se debe reportar con el NIT de la entidad informante' WHERE StrIdConcepto = '2216';
				UPDATE TblMMConceptos SET StrDescripcion = '2217 - El valor de saldo de los pasivos de entidades financieras donde no sea posible identificar al acreedor del exterior. Se debe reportar con el NIT de la entidad informante.' WHERE StrIdConcepto = '2217';
				UPDATE TblMMConceptos SET StrDescripcion = '4019 - Ingresos brutos constitutivos de ganancia ocasional' WHERE StrIdConcepto = '4019';
				UPDATE TblMMConceptos SET StrDescripcion = '4020 - Ingresos brutos por venta de acciones de sociedades o compañías que no cotizan en bolsa que constituyan renta. (Incluye las acciones recibidas por cesión y donación).' WHERE StrIdConcepto = '4020';
				UPDATE TblMMConceptos SET StrDescripcion = '4021 - Ingresos brutos por venta de acciones de sociedades o compañías que no cotizan en bolsa que se constituyan ganancia ocasional. (Incluye las acciones recibidas por cesión y donación).' WHERE StrIdConcepto = '4021';
				UPDATE TblMMConceptos SET StrDescripcion = '5089 - Valor compra de acciones de sociedades que no cotizan en bolsa.' WHERE StrIdConcepto = '5089';
				UPDATE TblMMConceptos SET StrDescripcion = '5090 - Valor donación de acciones de sociedades que no cotizan en bolsa.' WHERE StrIdConcepto = '5090';
				UPDATE TblMMConceptos SET StrDescripcion = '5091 - Valor cesión de acciones de sociedades que no cotizan en bolsa.' WHERE StrIdConcepto = '5091';
				UPDATE TblMMConceptos SET StrDescripcion = '5092 - Valor del pago que constituye ingreso en especie para el beneficiario (Art. 29-1 E.T.)' WHERE StrIdConcepto = '5092';
				UPDATE TblMMConceptos SET StrDescripcion = '5093 - Donaciones de bebidas ultraprocesadas y azucaradas a los bancos de alimentos por los responsables del impuesto a estos bienes. E.T. art. 513-1, par 5, adicionado por el art. 54 L. 2277/2022.' WHERE StrIdConcepto = '5093';
				UPDATE TblMMConceptos SET StrDescripcion = '5094 - Donaciones de productos comestibles ultraprocesados industrialmente y/o con alto contenido de azúcares añadidos, sodio o grasas saturadas a los bancos de alimentos por los responsables del impuesto a estos bienes. E.T. art. 513-6, par. 4, adicionado por el art. 54 L. 2277/2022.' WHERE StrIdConcepto = '5094';
				UPDATE TblMMConceptos SET StrDescripcion = '5095 - Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de hidrocarburos por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1' WHERE StrIdConcepto = '5095';
				UPDATE TblMMConceptos SET StrDescripcion = '5096 - Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de gas por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1' WHERE StrIdConcepto = '5096';
				UPDATE TblMMConceptos SET StrDescripcion = '5097 - Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de carbón por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1' WHERE StrIdConcepto = '5097';
				UPDATE TblMMConceptos SET StrDescripcion = '5098 - Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de otros minerales y piedras preciosas por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1' WHERE StrIdConcepto = '5098';
				UPDATE TblMMConceptos SET StrDescripcion = '5099 - Pago por concepto de regalías pagadas a la Nación u otros entes territoriales por la explotación de sal y materiales de construcción por entes diferentes a los organismos descentralizados. E.T., art. 115, par. 1' WHERE StrIdConcepto = '5099';
				UPDATE TblMMConceptos SET StrDescripcion = '8339 - Descuento por el gravamen a los movimientos financieros. Artículo 912 del ET' WHERE StrIdConcepto = '8339';
				UPDATE TblMMConceptos SET StrDescripcion = '8423 - Deducción por pérdida en la enajenación de bonos para la seguridad, art. 4.1 345/1996 derogado por art. 96 L. 2277/2022.' WHERE StrIdConcepto = '8423';
				UPDATE TblMMConceptos SET StrDescripcion = '8424 - Deducción por pérdida en la enajenación de bonos de solidaridad para la paz. art. 5. L. 487/1998 derogado por art. 96. L. 2277/2022,' WHERE StrIdConcepto = '8424';
				UPDATE TblMMConceptos SET StrDescripcion = '8425 - Deducción del 120% de salarios y prestaciones sociales por contratación de adulto mayor sin pensión. L. 2040/2020, art. 2.' WHERE StrIdConcepto = '8425';
				UPDATE TblMMConceptos SET StrDescripcion = '9070 - Exclusión de IVA en comercialización de animales vivos, excepto los animales domésticos de compañía. E.T., art. 476, num. 25., modificado Ley 2277/2022, art. 76' WHERE StrIdConcepto = '9070';
				UPDATE TblMMConceptos SET StrDescripcion = '9072 - Exclusión de IVA en el servicio de faenamiento. E.T. art. 476, num. 25 A' WHERE StrIdConcepto = '9072';

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos ENABLE TRIGGER ALL;


				/********** CASO 792012 - Nuevo Campo TblParametrosContabilidadAdm **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrFPagoDian' AND TABLE_NAME = 'TblParametrosContabilidadAdm')
				BEGIN
					ALTER TABLE TblParametrosContabilidadAdm
					ADD StrFPagoDian varchar(50) NULL;
				END


				/********** CASO 793269 - Nuevo Campo TblProductos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpSaludable' AND TABLE_NAME = 'TblProductos')
				BEGIN
					ALTER TABLE TblProductos
					ADD IntImpSaludable numeric(17, 5) NOT NULL DEFAULT(0);
				END


				/********** CASO 797729 - Nuevos Campos TblPromocion - TblTransacciones **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCantidad' AND TABLE_NAME = 'TblPromocion')
				BEGIN
					ALTER TABLE TblPromocion
					ADD IntCantidad numeric(17, 5) NOT NULL DEFAULT(0);
				END

				BEGIN TRY  
					ALTER TABLE TblPromocion 
					DROP CONSTRAINT PK_TblPromocion;
				END TRY  
				BEGIN CATCH  
				END CATCH	

				IF exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'DatFechaF' AND TABLE_NAME = 'TblPromocion')
				BEGIN TRY 
					DROP STATISTICS TblReportesCampos.DatFechaF	
				END TRY  
				BEGIN CATCH  
				END CATCH

				ALTER TABLE TblPromocion
				ADD CONSTRAINT PK_TblPromocion PRIMARY KEY (DatFechaI, DatFechaF, StrLinea, StrGrupo, StrProducto, StrClase, StrTipo, StrPParametro1, IntCantidad);

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor' AND TABLE_NAME = 'TblPromocion')
				BEGIN
					ALTER TABLE TblPromocion
					ADD IntValor numeric(17, 5) NOT NULL DEFAULT(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPromocionxCantidad' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntPromocionxCantidad smallint NOT NULL DEFAULT(0);
				END


				/********** Nuevos Campos TblTransacciones - TblRegistro **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntFormatoPlataformaFE' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntFormatoPlataformaFE int NOT NULL Default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrNombreComercialAdd' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrNombreComercialAdd varchar(150) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDireccionAdd' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrDireccionAdd varchar(80) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTelefonoAdd' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrTelefonoAdd varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrCorreoAdd' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrCorreoAdd varchar(200) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrCiudadAdd' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrCiudadAdd varchar(200) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntClienteTramitado' AND TABLE_NAME = 'TblRegistro')
				BEGIN
					ALTER TABLE TblRegistro
					ADD IntClienteTramitado bit NOT NULL Default(0);
				END


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiPos(auth)

				+ @"/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}


		/// <summary>
		/// Script versión 2025.2 Rev1
		/// Código Versión: 20252101
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20252101(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.2 Rev1 ****************************************/

				/********** Ajuste Permisos **********/
				ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;
				DELETE FROM TblOpcXPerfil WHERE Opcion = '0' and Aplicacion > 0;
				ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;

				ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL;
				DELETE FROM TblOpcXUsuario WHERE Opcion = '0' and Aplicacion > 0;
				ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL;

				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;
				DELETE FROM TblOpciones WHERE IdOpcion = '0' and Aplicacion > 0;
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;


				/********** CASO 811909 - Nuevos Campos TblVariables **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTipo' AND TABLE_NAME = 'TblVariables')
				BEGIN
					ALTER TABLE TblVariables
					ADD IntTipo smallint NOT NULL DEFAULT(0);
				END


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEstado' AND TABLE_NAME = 'TblVariables')
				BEGIN
					ALTER TABLE TblVariables
					ADD IntEstado smallint NOT NULL DEFAULT(1);
				END


				/********** CASO 806485 - Actualización Datos **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosContabilidadAdm DISABLE TRIGGER ALL;	

				UPDATE TblParametrosContabilidadAdm
				Set IntValor = 'AutRetencion'
				WHERE IntValor = 'ReteCree'

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosContabilidadAdm ENABLE TRIGGER ALL;";

			return sql;
		}


		/// <summary>
		/// Script versión 2025.2 Rev2
		/// Código Versión: 20252102
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20252102(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.2 Rev2 ****************************************/

				/********** CASO 806485 - Actualización Datos **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos DISABLE TRIGGER ALL;	
				
				UPDATE TblMMConceptos
				SET StrDescripcion = '5015 - El valor de los impuestos solicitados como deducción'
				WHERE StrIdConcepto = '5015'

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMConceptos ENABLE TRIGGER ALL;


				/********** CASO 812922 - Actualización Campo TblVariables/StrDescripcion **********/
				IF EXISTS 
				(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDescripcion' AND TABLE_NAME = 'TblVariables' AND TABLE_SCHEMA = 'dbo')
				BEGIN
					IF EXISTS (SELECT 1 FROM sys.stats 
					WHERE name = 'StrDescripcion' AND object_id = OBJECT_ID('dbo.TblVariables'))
					BEGIN
						DROP STATISTICS dbo.TblVariables.StrDescripcion;
					END;

					ALTER TABLE dbo.TblVariables
					ALTER COLUMN StrDescripcion VARCHAR(200);
				END;";

			return sql;
		}

		/// <summary>
		/// Script versión 2025.2 Rev3
		/// Código Versión: 20252103
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20252103(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.2 Rev3 ****************************************/
				/********** Nuevos Campos TblTransacciones **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDetalleAddFE1' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrDetalleAddFE1 varchar(500) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDetalleAddFE2' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrDetalleAddFE2 varchar(500) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDetalleAddFE3' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrDetalleAddFE3 varchar(500) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDetalleAddFE4' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrDetalleAddFE4 varchar(500) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDetalleAddFE5' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD StrDetalleAddFE5 varchar(500) NULL;
				END";

			return sql;
		}


	}
}
