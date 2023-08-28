using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version2023310
	{
		/// <summary>
		/// Script versión 2023.3
		/// Código Versión: 20233100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20233100()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.3 ****************************************/

				/********** CASO 701148 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVacNominaE' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
				  ALTER TABLE TblEmpresas
				  ADD IntVacNominaE int NOT NULL default(0);
				END


				/********** CASO 701148 - Nueva Tabla **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblPrestacionesNominaE')
				BEGIN
					CREATE TABLE TblPrestacionesNominaE(
						IntEmpresa smallint NOT NULL,
						IntAno int NOT NULL,
						IntMes int NOT NULL,
						StrEmpleado varchar(50) NOT NULL,
						IntCesantiasDiasBase numeric(17, 5) NOT NULL,
						IntCesantiasDias numeric(17, 5) NOT NULL,
						IntCesantiasValor numeric(17, 5) NOT NULL,
						IntCesantiasIntereses numeric(17, 5) NOT NULL,
						IntVacacionesDiasBase numeric(17, 5) NOT NULL,
						IntVacacionesDias numeric(17, 5) NOT NULL,
						IntVacacionesValor numeric(17, 5) NOT NULL,
						IntPrimaDias numeric(17, 5) NOT NULL,
						IntPrimaValor numeric(17, 5) NOT NULL,
						IntSalario numeric(17, 5) NOT NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT [PK_TblPrestacionesNominaE] PRIMARY KEY CLUSTERED 
					(
						IntEmpresa ASC,
						IntAno ASC,
						IntMes ASC,
						StrEmpleado ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntCesantiasDias DEFAULT ((0)) FOR IntCesantiasDias
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntCesantiasValor DEFAULT ((0)) FOR IntCesantiasValor
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntCesantiasIntereses DEFAULT ((0)) FOR IntCesantiasIntereses
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntVacacionesDiasBase DEFAULT ((0)) FOR IntVacacionesDiasBase
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntVacacionesDias DEFAULT ((0)) FOR IntVacacionesDias
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntVacacionesValor DEFAULT ((0)) FOR IntVacacionesValor
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_Table_1_IntVacacionesDias1 DEFAULT ((0)) FOR IntPrimaDias
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_Table_1_IntVacacionesValor1 DEFAULT ((0)) FOR IntPrimaValor
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IntSalario DEFAULT ((0)) FOR IntSalario
					ALTER TABLE TblPrestacionesNominaE ADD CONSTRAINT DF_TblPrestacionesNominaE_IdSeguridad DEFAULT (newid()) FOR IdSeguridad
				END

				/********** CASO 703914 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrPinEstacionAd' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
				 ALTER TABLE TblUsuarios
				 ADD StrPinEstacionAd varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrPinEstacionCo' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD StrPinEstacionCo varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrPinEstacionNo' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD StrPinEstacionNo varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrPinEstacionPo' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD StrPinEstacionPo varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrUsuarioDesconecta' AND TABLE_NAME = 'TblUsuarios')
				BEGIN
					ALTER TABLE TblUsuarios
					ADD StrUsuarioDesconecta varchar(50) NULL;
				END


				/********** CASO 703918 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTopeRetiro' AND TABLE_NAME = 'TblCajas')
				BEGIN
					ALTER TABLE TblCajas
					ADD IntTopeRetiro numeric(18,0) NOT NULL default(0);
				END


				/********** CASO 704052 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntSubTotal' AND TABLE_NAME = 'TblNovedadesDocumentos')
				BEGIN
					ALTER TABLE TblNovedadesDocumentos
					ADD IntSubTotal numeric(17,5) NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntIva' AND TABLE_NAME = 'TblNovedadesDocumentos')
				BEGIN
					ALTER TABLE TblNovedadesDocumentos
					ADD IntIva numeric(17,5) NOT NULL default(0);
				END


				/********** CASO 705027 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCantidadxFactor' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntCantidadxFactor smallint NOT NULL default(0);
				END

				/********** CASO 705273 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntNoBloqueaxCupo' AND TABLE_NAME = 'TblTerceros')
				BEGIN
					ALTER TABLE TblTerceros
					ADD IntNoBloqueaxCupo smallint NOT NULL default(0);
				END


				/********** CASO 707789 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpPlastico' AND TABLE_NAME = 'TblProductos')
				BEGIN
					ALTER TABLE TblProductos
					ADD IntImpPlastico smallint NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntImpPlastico' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntImpPlastico smallint NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValorImpPlastico' AND TABLE_NAME = 'TblDetalleDocumentos')
				BEGIN
					ALTER TABLE TblDetalleDocumentos
					ADD IntValorImpPlastico numeric(17,5) NOT NULL default(0);
				END


				/********** CASO 712925 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrVendedor' AND TABLE_NAME = 'TblBalanzaRegistros')
				BEGIN
					ALTER TABLE TblBalanzaRegistros
					ADD StrVendedor varchar(50) NOT NULL default('0');
				END


				/********** CASO 704594 - Nuevo Permiso ERP **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '102116')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (1,	'102116', 'Gestion', 'Gestion', 2, 'CmdGestion', '10211', 1, 0,	1, 0, NULL,	NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "102116") + ProcesosGenerales.PermisosXPerfil(1, "102116") + ProcesosGenerales.PermisosXUsuario(1, "102116")
				+ @"
				/********** CASO 714243 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntAcumRentaExenta' AND TABLE_NAME = 'TblEmpleados')
				BEGIN
					ALTER TABLE TblEmpleados
					ADD IntAcumRentaExenta numeric(17,5) NOT NULL default(0);
				END


				/********** CASO 704052 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntSepararIntereses' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntSepararIntereses bit NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrProducto2' AND TABLE_NAME = 'TblGrupos')
				BEGIN
					ALTER TABLE TblGrupos
					ADD StrProducto2 varchar(50) NOT NULL default('0');
				END


				/********** CASO 712217 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntIngresoTicket' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntIngresoTicket smallint NOT NULL default(0);
				END


				/********** CASO 725070 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntProductoExcluido' AND TABLE_NAME = 'TblProductos')
				BEGIN
					ALTER TABLE TblProductos
					ADD IntProductoExcluido smallint NOT NULL default(0);
				END


				/********** CASO 715272 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntRegimenEspPlanU' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntRegimenEspPlanU smallint NOT NULL default(0);
				END

				
				/********** CASO 723571 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrF4Dato1' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrF4Dato1 varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrF4Dato2' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrF4Dato2 varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntF4ListasDePrecio' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntF4ListasDePrecio bit NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntF4TodasListas' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntF4TodasListas bit NOT NULL default(0);
				END


				/********** CASO 727010 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntModoActuaAuto' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntModoActuaAuto smallint NOT NULL default(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrSerial' AND TABLE_NAME = 'TblRegistro')
				BEGIN
					ALTER TABLE TblRegistro
					ADD StrSerial varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrFechaC' AND TABLE_NAME = 'TblRegistro')
				BEGIN
					ALTER TABLE TblRegistro
					ADD StrFechaC varchar(50) NULL;
				END
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.3
		/// Código Versión: 20233101
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20233101()
		{
			string sql = @"
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

				/********** CASO 720528 - Auditoria Opciones **********/
				UPDATE Tblopciones
				SET IntHabAuditoria = 1
				WHERE IdOpcion IN ('10531', '20531', '30531', '40531', '106317', '106318')


				/********** CASO 720526 - Actualiza edición de permiso **********/
				UPDATE TblOpciones
				SET Edicion = -1
				WHERE Idopcion = '23101493'

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;


				/********** CASO 704594 - Nuevo Permiso ERP **********/
				IF  not exists 
				(SELECT * FROM TblOpciones where IdOpcion = '102116')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (1,	'102116', 'Gestion', 'Gestion', 2, 'CmdGestion', '10211', 1, 0,	1, 0, NULL,	NULL, 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END"
				+ ProcesosGenerales.PermisoPerfilAdmin(1, "102116") + ProcesosGenerales.PermisosXPerfil(1, "102116") + ProcesosGenerales.PermisosXUsuario(1, "102116");

			return sql;
		}


	}
}
