using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version2023110
	{
		/// <summary>
		/// Script versión 2023.1 Rev1
		/// Código Versión: 2023111
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023111()
		{
			string sql = @"
				/********** CASO 700943 **********/
				ALTER TABLE TblBalanzaRegistros
				DROP CONSTRAINT PK_TblBalanzaRegistros;

				ALTER TABLE TblBalanzaRegistros
				ADD IntRegistro int NOT NULL IDENTITY(1,1);

				ALTER TABLE TblBalanzaRegistros
				ADD CONSTRAINT PK_TblBalanzaRegistros PRIMARY KEY (IntRegistro);

				/********** CASO 701286 **********/
				ALTER TABLE TblEmpleados DISABLE TRIGGER ALL

				UPDATE TblEmpleados
				SET IntIndentificacionAlterna = 0

				ALTER TABLE TblEmpleados ENABLE TRIGGER ALL

				ALTER TABLE TblEmpleados
				ALTER COLUMN IntIndentificacionAlterna smallint NOT NULL;
				
				UPDATE TblRegistro SET IntVersionBd = '2023111'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.1 Rev2
		/// Código Versión: 2023112
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023112()
		{
			string sql = @"		
				/********** CASO 701915 **********/
				IF EXISTS
				( SELECT sys.objects.name,*
					FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
					WHERE sys.stats.name = ('IntPorcentaje') and sys.objects.name='TblParametrosContabilidadAdm')
					BEGIN
						Drop statistics TblParametrosContabilidadAdm.IntPorcentaje
					END;

				ALTER TABLE TblParametrosContabilidadAdm
				ALTER COLUMN IntPorcentaje numeric(17,6);

				UPDATE TblRegistro SET IntVersionBd = '2023112'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.1 Rev6
		/// Código Versión: 2023116
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023116()
		{
			string sql = @"
				/********** CASO 707035 **********/
				ALTER TABLE TblEmpresas
				ADD BitAutoGuardarPos bit NOT NULL DEFAULT(-1);

				UPDATE TblRegistro SET IntVersionBd = '2023116'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.1 Rev7
		/// Código Versión: 2023117
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023117()
		{
			string sql = @"
				/********** CASO 707035 **********/
				ALTER TABLE TblTransacciones
				ADD IntCreaEncabezadoDoc smallint NOT NULL DEFAULT(0);

				UPDATE TblRegistro SET IntVersionBd = '2023117'				
				";

			return sql;
		}

	}
}

