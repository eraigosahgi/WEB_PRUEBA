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
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;
				"

			+ GestionPermisos.PermisosAdministrativo(auth)
			+ GestionPermisos.PermisosPos(auth)

			+ @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}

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
	}
}
