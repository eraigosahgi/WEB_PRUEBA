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
		public static string GetScript_20241100()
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
				";

			return sql;
		}
	}
}
