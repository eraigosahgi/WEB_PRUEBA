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


				/********** Tabla Nuevo - TblOfertas  **********/
				IF NOT EXISTS (
					SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
					WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblOfertas')
				BEGIN
					CREATE TABLE dbo.TblOfertas (
						IntIdOferta      int NOT NULL PRIMARY KEY CLUSTERED,
						StrNombre        varchar(200) NOT NULL,
						StrObservaciones varchar(MAX) NULL,
						DatFechaI        datetime NOT NULL,
						DatFechaF        datetime NOT NULL,
						IntDescuento     numeric(17, 5) NOT NULL CONSTRAINT DF_TblOfertas_IntDescuento DEFAULT (0),
						StrDescuento     varchar(50) NOT NULL CONSTRAINT DF_TblOfertas_StrDescuento DEFAULT ('*'),
						IntCantidad      numeric(17, 5) NOT NULL CONSTRAINT DF_TblOfertas_IntCantidad DEFAULT (0),
						IntValor         numeric(17, 5) NOT NULL CONSTRAINT DF_TblOfertas_IntValor DEFAULT (0),
						IdSeguridad      uniqueidentifier NOT NULL CONSTRAINT DF_TblOfertas_IdSeguridad DEFAULT (NEWID())
					);
				END;


				IF NOT EXISTS (
					SELECT 1 FROM dbo.TblOfertas
					WHERE IntIdOferta = 0)
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					 ALTER TABLE TblOfertas DISABLE TRIGGER ALL;

					INSERT INTO TblOfertas (IntIdOferta, StrNombre, DatFechaI, DatFechaF, StrDescuento)
					VALUES (0, 'GENERAL', GETDATE(), DATEADD(DAY, 30, GETDATE()), DEFAULT);

					/*Se Habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOfertas ENABLE TRIGGER ALL;
				END;


				IF NOT EXISTS (
					SELECT * FROM INFORMATION_SCHEMA.COLUMNS
					WHERE COLUMN_NAME = 'IntIdOferta' AND TABLE_NAME = 'TblPromocion')
				BEGIN
					ALTER TABLE TblPromocion
					ADD IntIdOferta int NOT NULL DEFAULT(0);
				END


				IF NOT EXISTS (
					SELECT 1 FROM sys.foreign_keys
					WHERE name = 'FK_TblPromocion_TblOfertas')
				BEGIN
					ALTER TABLE dbo.TblPromocion WITH CHECK ADD CONSTRAINT FK_TblPromocion_TblOfertas FOREIGN KEY (IntIdOferta)
					REFERENCES dbo.TblOfertas (IntIdOferta);
				END;


				/********** CASO 819210 - Nuevo Campo TblAnos  **********/
				IF NOT EXISTS
				(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblAnos' AND COLUMN_NAME = 'IntValAprendLec')
				BEGIN
					ALTER TABLE dbo.TblAnos
					ADD IntValAprendLec DECIMAL(17, 5) NOT NULL DEFAULT 0.75;
				END

				/********** CASO 819298 - Nuevos Campos TblAnos  **********/
				IF NOT EXISTS
				(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblAnos' AND COLUMN_NAME = 'IntHoraIni')
				BEGIN
					ALTER TABLE dbo.TblAnos
					ADD IntHoraIni varchar(5) NOT NULL default('06:00');
				END


				IF NOT EXISTS
				(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblAnos' AND COLUMN_NAME = 'IntHoraFin')
				BEGIN
					ALTER TABLE dbo.TblAnos
					ADD IntHoraFin varchar(5) NOT NULL default('21:00');
				END

                /*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblTerceros DISABLE TRIGGER ALL;

				UPDATE TblTerceros
				SET    IntTipoCuenta = '3'
				WHERE  LEFT(StrCuenta, 1) = '3'
				  AND  LEN(StrCuenta)    = 10
				  AND  StrEntidad        = '51'
				  AND  IntTipoCuenta='2';

				UPDATE TblTerceros
				SET    IntTipoCuenta = '2'        
				WHERE  IntTipoCuenta = '3'
				  AND NOT (
						LEFT(StrCuenta, 1) = '3'
					AND LEN(StrCuenta)    = 10
					AND StrEntidad        = '51'
				  );

				/*Se Habilitan todos los trigger de la tabla*/
				ALTER TABLE TblTerceros ENABLE TRIGGER ALL;

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblBancos DISABLE TRIGGER ALL;

				UPDATE TblBancos
				SET IntTipoCuenta = CASE 
					WHEN IntTipoCuenta = '2' THEN '3'
					WHEN IntTipoCuenta = '1' THEN '2'
					WHEN IntTipoCuenta = '0' THEN '1'
					ELSE IntTipoCuenta
				END
				WHERE IntTipoCuenta IN ('0', '1', '2');

				/*Se Habilitan todos los trigger de la tabla*/
				ALTER TABLE TblBancos ENABLE TRIGGER ALL;


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

                + GestionPermisos.PermisosAdministrativo(auth)
                + GestionPermisos.PermisosPos(auth)
                + GestionPermisos.PermisosHappgiAdministrativo(auth)
                + GestionPermisos.PermisosHappgiPos(auth)

                + @"
				UPDATE TblOpciones
				SET OpcionPadre = '1092'
				WHERE IdOpcion = '10637'

				UPDATE TblOpciones
				SET OpcionPadre = '1092'
				WHERE IdOpcion = '10638'

				/*Se Habilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

            return sql;
        }


        /// <summary>
        /// Script versión 2025.3 Rev1
        /// Código Versión: 20253101
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20253101(ObjAutenticacion auth)
        {
            string sql = @"
				/**************************************** VERSIÓN 2025.3 REV1 ****************************************/

                /********** CASO 820989 - Actualización Campos TblEmpresas **********/
                /*Se Inahiblitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas DISABLE TRIGGER ALL;

                update TblEmpresas
                Set IntTerDireccionDef = 0,
                IntTerTelefonoDef = 0,
                IntTerCodPostalDef = 0,
                IntTerMailDef = 0

                /*Se Habilitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas ENABLE TRIGGER ALL;


                /********** Nuevo Campo TblDetalleDocumentos **********/
				IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IdProductoPpal' AND TABLE_NAME = 'TblDetalleDocumentos')
                BEGIN
	                ALTER TABLE TblDetalleDocumentos
	                ADD IdProductoPpal UNIQUEIDENTIFIER NULL;
                END";

            return sql;
        }

        /// <summary>
        /// Script versión 2025.3 Rev3
        /// Código Versión: 20253103
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20253103(ObjAutenticacion auth)
        {
            string sql = @"
				/**************************************** VERSIÓN 2025.3 REV3 ****************************************/

                /*Se Inahiblitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas DISABLE TRIGGER ALL;"

               + GestionPermisos.PermisosHappgiPos(auth)

               + @"/*Se Habilitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas ENABLE TRIGGER ALL;";

            return sql;
        }

        /// <summary>
        /// Script versión 2025.3 Rev4
        /// Código Versión: 20253104
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20253104(ObjAutenticacion auth)
        {
            string sql = @"
				/**************************************** VERSIÓN 2025.3 REV4 ****************************************/

                /*Se Inahiblitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas DISABLE TRIGGER ALL;"

               + GestionPermisos.PermisosHappgiPos(auth)

               + @"/*Se Habilitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas ENABLE TRIGGER ALL;";

            return sql;
        }

        /// <summary>
        /// Script versión 2025.3 Rev5
        /// Código Versión: 20253105
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20253105(ObjAutenticacion auth)
        {
            string sql = @"
				/**************************************** VERSIÓN 2025.3 REV5 ****************************************/

                /********** Nuevo Campo TblPlantillasReportes **********/
				IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'StrPlantillaAgrupaciones' AND TABLE_NAME = 'TblPlantillasReportes')
                BEGIN
	                ALTER TABLE TblPlantillasReportes
	                ADD StrPlantillaAgrupaciones varchar(MAX) NULL;
                END


                /********** Nuevos Campos TblUsuarios **********/
                IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IntMuestraImagenPv' AND TABLE_NAME = 'TblUsuarios')
                BEGIN
	                ALTER TABLE TblUsuarios
	                ADD IntMuestraImagenPv smallint NOT NULL DEFAULT(0);
                END

                IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IntMuestraListaPrPv' AND TABLE_NAME = 'TblUsuarios')
                BEGIN
	                ALTER TABLE TblUsuarios
	                ADD IntMuestraListaPrPv smallint NOT NULL DEFAULT(0);
                END

                IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IntListaPrecioPv' AND TABLE_NAME = 'TblUsuarios')
                BEGIN
	                ALTER TABLE TblUsuarios
	                ADD IntListaPrecioPv smallint NOT NULL DEFAULT(1);
                END

                IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IntMuestraExistenciaTotalPv' AND TABLE_NAME = 'TblUsuarios')
                BEGIN
	                ALTER TABLE TblUsuarios
	                ADD IntMuestraExistenciaTotalPv smallint NOT NULL DEFAULT(0);
                END

                IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IntMuestraBodegaPv' AND TABLE_NAME = 'TblUsuarios')
                BEGIN
	                ALTER TABLE TblUsuarios
	                ADD IntMuestraBodegaPv smallint NOT NULL DEFAULT(0);
                END

                IF not exists(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'IntTiempoVistaConsultaPv' AND TABLE_NAME = 'TblUsuarios')
                BEGIN
	                ALTER TABLE TblUsuarios
	                ADD IntTiempoVistaConsultaPv smallint NOT NULL DEFAULT(10);
                END


                /*Se Inahiblitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas DISABLE TRIGGER ALL;"

               + GestionPermisos.PermisosHappgiPos(auth)

               + @"/*Se Habilitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas ENABLE TRIGGER ALL;";

            return sql;
        }

        /// <summary>
        /// Script versión 2025.3 Rev6
        /// Código Versión: 20253106
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20253106(ObjAutenticacion auth)
        {
            string sql = @"
				/**************************************** VERSIÓN 2025.3 REV6 ****************************************/

                /*Se Inahiblitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas DISABLE TRIGGER ALL;"

               + GestionPermisos.PermisosHappgiPos(auth)

               + @"/*Se Habilitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas ENABLE TRIGGER ALL;";

            return sql;
        }

    }
}
