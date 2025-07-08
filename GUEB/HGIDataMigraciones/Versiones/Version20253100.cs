using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	class Version20253100
	{
		/// <summary>
		/// Script versión 2025.3
		/// Código Versión: 20253100
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20253100(ObjAutenticacion auth)
		{
			string sql = @"
				/**************************************** VERSIÓN 2025.3 ****************************************/

				/********** CASO 809215 - Nueva Tabla TblBalanzaCOM  **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblBalanzaCOM')
				BEGIN
					CREATE TABLE TblBalanzaCOM (
					IdSeguridad UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
					StrUsuario VARCHAR(100) NOT NULL,
					IntPeso NUMERIC(17,5) NOT NULL,
					CONSTRAINT PK_TblBalanzaCOM PRIMARY KEY (StrUsuario)
					);
				END


				/********** CASO 808125 - Nuevo Campo TblEmpresas  **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntSoloProdConSaldo' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntSoloProdConSaldo smallint NOT NULL DEFAULT(0);
				END


				/********** CASO 808125 - Nuevo Campo TblTerceros  **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCalculaPuntos' AND TABLE_NAME = 'TblTerceros')
				BEGIN
					ALTER TABLE TblTerceros
					ADD IntCalculaPuntos smallint NOT NULL DEFAULT(1);
				END


				/********** CASO 808120 - Nuevos Campos  **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntContratoNominaE' AND TABLE_NAME = 'TblPrestacionesNominaE')
				BEGIN
					ALTER TABLE TblPrestacionesNominaE
					ADD IntContratoNominaE int NOT NULL DEFAULT(0);
				END

				BEGIN TRY
					ALTER TABLE TblPrestacionesNominaE
					DROP CONSTRAINT PK_TblPrestacionesNominaE;
				END TRY
				BEGIN CATCH
				END CATCH

				ALTER TABLE TblPrestacionesNominaE
				ADD CONSTRAINT PK_TblPrestacionesNominaE PRIMARY KEY (IntEmpresa, IntAno, IntMes, StrEmpleado, IntContratoNominaE);


				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntContratoNominaE' AND TABLE_NAME = 'TblPrestaciones')
				BEGIN
					ALTER TABLE TblPrestaciones
					ADD IntContratoNominaE int NOT NULL DEFAULT(0);
				END

				BEGIN TRY
					ALTER TABLE TblPrestaciones
					DROP CONSTRAINT PK_TblPrestaciones;
				END TRY
				BEGIN CATCH
				END CATCH

				ALTER TABLE TblPrestaciones
				ADD CONSTRAINT PK_TblPrestaciones PRIMARY KEY (StrEmpleado, IntContratoNominaE);

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

				+ GestionPermisos.PermisosAdministrativo(auth)

				+ @"
				UPDATE TblOpciones
				SET OpcionPadre = '1092'
				WHERE IdOpcion = '10637'

				UPDATE TblOpciones
				SET OpcionPadre = '1092'
				WHERE IdOpcion = '10638'

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

			return sql;
		}

	}
}
