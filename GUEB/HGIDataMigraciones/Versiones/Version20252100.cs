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
				/**************************************** VERSIÓN 2025.1 Rev5 ****************************************/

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
				
				UPDATE TblMMConceptos
				SET StrDescripcion = StrIdConcepto + ' - ' + StrDescripcion
				WHERE StrIdConcepto IN (
				'1519', '1520', '1521', '1522', '1523', '1524', '1525', '1526',
				'2216', '2217',
				'4019', '4020', '4021',
				'5089', '5090', '5091', '5092', '5093', '5094', '5095', '5096', '5097', '5098', '5099',
				'8339', '8423', '8424', '8425',
				'9070', '9072')
				AND StrDescripcion NOT LIKE StrIdConcepto + '-%';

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


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados DISABLE TRIGGER ALL;

				UPDATE TblEmpleados
				SET IntTipoCuenta = CASE 
					WHEN IntTipoCuenta = 2 THEN 3
					WHEN IntTipoCuenta = 1 THEN 2
					WHEN IntTipoCuenta = 0 THEN 1
					ELSE IntTipoCuenta
				END;

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados ENABLE TRIGGER ALL;


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiAdministrativo(auth)
				+ GestionPermisos.PermisosHappgiPos(auth)
				
				+ @"/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}

	}
}
