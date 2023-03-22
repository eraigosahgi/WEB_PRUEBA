using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version2023110
	{
		public static string GetScript_2023110()
		{
			string sql = @"
			/**************************************** VERSIÓN 2023.1 ****************************************/
				/********** CASO 700943 - Modificar Clave Primaria (REV1) **********/
				ALTER TABLE TblBalanzaRegistros
				DROP CONSTRAINT PK_TblBalanzaRegistros;

				ALTER TABLE TblBalanzaRegistros
				ADD IntRegistro int NOT NULL IDENTITY(1,1);

				ALTER TABLE TblBalanzaRegistros
				ADD CONSTRAINT PK_TblBalanzaRegistros PRIMARY KEY (IntRegistro);

				/********** CASO 701286 - Valor Defecto 0 - NOT NULL (REV1) **********/

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados DISABLE TRIGGER ALL

				/*Se actualiza valor de columna*/
				UPDATE TblEmpleados
				SET IntIndentificacionAlterna = 0

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados ENABLE TRIGGER ALL

				/*Se modifica columna - restricción NOT NULL*/
				ALTER TABLE TblEmpleados
				ALTER COLUMN IntIndentificacionAlterna smallint NOT NULL;


				/********** CASO 701915 - modificar cantidad de decimales de campo IntPorcentaje (REV2) **********/
				IF EXISTS
				( SELECT sys.objects.name,*
					FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
					WHERE sys.stats.name = ('IntPorcentaje') and sys.objects.name='TblParametrosContabilidadAdm')
					BEGIN
						Drop statistics TblParametrosContabilidadAdm.IntPorcentaje
					END;

				ALTER TABLE TblParametrosContabilidadAdm
				ALTER COLUMN IntPorcentaje numeric(17,6);


				/********** CASO 707035 - modificar cantidad de decimales de campo IntPorcentaje  (REV6)**********/
				ALTER TABLE TblEmpresas
				ADD BitAutoGuardarPos bit NOT NULL DEFAULT(-1);


				/**************************************** VERSIÓN 2023.2 ****************************************/

				/********** CASO 694408 - Nuevos Campos **********/
				ALTER TABLE TblEmpresas
				ADD IntCreaMaestroPV bit NOT NULL DEFAULT(0);

				ALTER TABLE TblEmpresas
				ADD IntCreaMaestroDoc bit NOT NULL DEFAULT(0);


				/********** CASO 680084 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntAlertaDiferenciaPrecio smallint NOT NULL DEFAULT(0);


				/********** CASO 685990 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntDependenciaTerceroAux smallint NOT NULL DEFAULT(0);

				ALTER TABLE TblDocumentos
				ADD IntDependenciaAux varchar(50) NOT NULL DEFAULT('0');

				/********** CASO 689851 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntVendedorPorCaja bit NOT NULL DEFAULT(0);


				/********** CASO 686555 - Nuevos Campos **********/

				/*Se eliminan claves primarias y relaciones en ambas tablas*/
				ALTER TABLE TblDetalleInformes
				DROP CONSTRAINT FK_TblDetalleInformes_TblInformes, PK_TblDetalleInformes;

				ALTER TABLE TblInformes
				DROP CONSTRAINT PK_TblInformes;

				/*Se crea campo IntEmpresa en ambas tablas*/
				ALTER TABLE TblInformes
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				ALTER TABLE TblDetalleInformes
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblInformes
				ADD CONSTRAINT PK_TblInformes PRIMARY KEY (IntEmpresa, IntIdInforme);

				ALTER TABLE TblDetalleInformes
				ADD CONSTRAINT PK_TblDetalleInformes PRIMARY KEY (IntEmpresa, IntInforme, StrLinea);

				/*Se crea relación en TblDetalleInformes*/
				ALTER TABLE TblDetalleInformes  WITH CHECK ADD  CONSTRAINT FK_TblDetalleInformes_TblInformes FOREIGN KEY(IntEmpresa, IntInforme)
				REFERENCES TblInformes (IntEmpresa, IntIdInforme)
				ON UPDATE CASCADE
				ON DELETE CASCADE
				
				UPDATE TblRegistro SET IntVersionBd = '2023111'
				
				";
			return sql;
		}

		public static string GetScript_2023111()
		{
			string sql = @"
			/**************************************** VERSIÓN 2023.1 ****************************************/
				/********** CASO 700943 - Modificar Clave Primaria (REV1) **********/
				ALTER TABLE TblBalanzaRegistros
				DROP CONSTRAINT PK_TblBalanzaRegistros;

				ALTER TABLE TblBalanzaRegistros
				ADD IntRegistro int NOT NULL IDENTITY(1,1);

				ALTER TABLE TblBalanzaRegistros
				ADD CONSTRAINT PK_TblBalanzaRegistros PRIMARY KEY (IntRegistro);

				/********** CASO 701286 - Valor Defecto 0 - NOT NULL (REV1) **********/

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados DISABLE TRIGGER ALL

				/*Se actualiza valor de columna*/
				UPDATE TblEmpleados
				SET IntIndentificacionAlterna = 0

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados ENABLE TRIGGER ALL

				/*Se modifica columna - restricción NOT NULL*/
				ALTER TABLE TblEmpleados
				ALTER COLUMN IntIndentificacionAlterna smallint NOT NULL;


				/********** CASO 701915 - modificar cantidad de decimales de campo IntPorcentaje (REV2) **********/
				IF EXISTS
				( SELECT sys.objects.name,*
					FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
					WHERE sys.stats.name = ('IntPorcentaje') and sys.objects.name='TblParametrosContabilidadAdm')
					BEGIN
						Drop statistics TblParametrosContabilidadAdm.IntPorcentaje
					END;

				ALTER TABLE TblParametrosContabilidadAdm
				ALTER COLUMN IntPorcentaje numeric(17,6);


				/********** CASO 707035 - modificar cantidad de decimales de campo IntPorcentaje  (REV6)**********/
				ALTER TABLE TblEmpresas
				ADD BitAutoGuardarPos bit NOT NULL DEFAULT(-1);


				/**************************************** VERSIÓN 2023.2 ****************************************/

				/********** CASO 694408 - Nuevos Campos **********/
				ALTER TABLE TblEmpresas
				ADD IntCreaMaestroPV bit NOT NULL DEFAULT(0);

				ALTER TABLE TblEmpresas
				ADD IntCreaMaestroDoc bit NOT NULL DEFAULT(0);


				/********** CASO 680084 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntAlertaDiferenciaPrecio smallint NOT NULL DEFAULT(0);


				/********** CASO 685990 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntDependenciaTerceroAux smallint NOT NULL DEFAULT(0);

				ALTER TABLE TblDocumentos
				ADD IntDependenciaAux varchar(50) NOT NULL DEFAULT('0');

				/********** CASO 689851 - Nuevos Campos **********/
				ALTER TABLE TblTransacciones
				ADD IntVendedorPorCaja bit NOT NULL DEFAULT(0);


				/********** CASO 686555 - Nuevos Campos **********/

				/*Se eliminan claves primarias y relaciones en ambas tablas*/
				ALTER TABLE TblDetalleInformes
				DROP CONSTRAINT FK_TblDetalleInformes_TblInformes, PK_TblDetalleInformes;

				ALTER TABLE TblInformes
				DROP CONSTRAINT PK_TblInformes;

				/*Se crea campo IntEmpresa en ambas tablas*/
				ALTER TABLE TblInformes
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				ALTER TABLE TblDetalleInformes
				ADD IntEmpresa smallint NOT NULL DEFAULT(1);

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblInformes
				ADD CONSTRAINT PK_TblInformes PRIMARY KEY (IntEmpresa, IntIdInforme);

				ALTER TABLE TblDetalleInformes
				ADD CONSTRAINT PK_TblDetalleInformes PRIMARY KEY (IntEmpresa, IntInforme, StrLinea);

				/*Se crea relación en TblDetalleInformes*/
				ALTER TABLE TblDetalleInformes  WITH CHECK ADD  CONSTRAINT FK_TblDetalleInformes_TblInformes FOREIGN KEY(IntEmpresa, IntInforme)
				REFERENCES TblInformes (IntEmpresa, IntIdInforme)
				ON UPDATE CASCADE
				ON DELETE CASCADE
				
				UPDATE TblRegistro SET IntVersionBd = '2023111'
				
				";
			return sql;
		}

	}
}

