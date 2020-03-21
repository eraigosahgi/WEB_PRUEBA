EXEC('USE ModeloNet');

/***************  SCRIPT STOREPROCEDURE PARA VISUALIZACIÓN DE ERRORES TRY-CATCH ****************************/

-- Valida si existe el StoreProcedure 
IF OBJECT_ID ( 'sp_GetErrorInfo', 'P' ) IS NOT NULL 
    DROP PROCEDURE sp_GetErrorInfo;  
GO
  
-- Crea el StoreProcedure 
CREATE PROCEDURE sp_GetErrorInfo  
-- Declaracion de variables para el cursor
@textoSQL varchar(MAX) = NULL,
@tablaSQL varchar(MAX) = NULL
AS  
BEGIN
SELECT
	-- parámetros tablaSQL y textoSQL
	@tablaSQL As ScriptSQL,
	@textoSQL As ScriptSQL
    ,ERROR_NUMBER() AS ErrorNumber  
    ,ERROR_SEVERITY() AS ErrorSeverity  
    ,ERROR_STATE() AS ErrorState  
    ,ERROR_PROCEDURE() AS ErrorProcedure  
    ,ERROR_LINE() AS ErrorLine  
    ,ERROR_MESSAGE() AS ErrorMessage;  
END
GO



-- definición de variables del Script
DECLARE 
	@bd_name VARCHAR(256),  
    @table_name VARCHAR(256),  
	@table_constraint_name VARCHAR(256),
	@constraint_name VARCHAR(256), 
	@statistics_name VARCHAR(256), 
	@sSQLTrigger NVARCHAR(MAX),
	@sSQL NVARCHAR(MAX),
	@execSQL int,
	@validacionExecSQL int;

/* 0: no ejecuta procesos en base de datos porque TblAcciones ya contiene el campo  */
-- SITUACIÓN PARA VERSIONAMIENTO
SET @validacionExecSQL = 0;

/* 0: ejecuta sólo las consultas de SQL si no encuentra el campo IdSeguridad */
SET @execSQL = 1;

-- nombre de la base de datos
SET @bd_name = 'ModeloNet';

EXEC('USE ' + @bd_name);



/***************  SCRIPT PARA VALIDAR SI EJECUTA CAMBIOS DE BASE DE DATOS ****************************/
SET @validacionExecSQL = (SELECT
  COUNT(table_name) 
FROM
    INFORMATION_SCHEMA.TABLES T
WHERE
    T.TABLE_CATALOG = @bd_name AND
    T.TABLE_TYPE = 'BASE TABLE'
	AND TABLE_NAME = 'TblAcciones' AND
    EXISTS (
        SELECT  '1'  
        FROM INFORMATION_SCHEMA.COLUMNS C
        WHERE
            C.TABLE_CATALOG = T.TABLE_CATALOG AND
            C.TABLE_SCHEMA = T.TABLE_SCHEMA AND
            C.TABLE_NAME = T.TABLE_NAME AND
			C.DATA_TYPE = 'uniqueidentifier' AND
			C.COLUMN_NAME = 'IdSeguridad'
		) );


-- validación para ejecutar scripts
IF @validacionExecSQL = 1 BEGIN
	PRINT('NO EJECUTA SCRIPTS' + CHAR(10) + CHAR(10));
END

-- validación para ejecutar scripts
IF @validacionExecSQL = 0 BEGIN

		PRINT('EJECUTA SCRIPTS' + CHAR(10) + CHAR(10));
END



-- validación para ejecutar scripts
IF @validacionExecSQL = 0 BEGIN

		/***************  SCRIPT PARA TABLAS QUE YA CUENTAN CON EL CAMPO IdSeguridad ****************************/

		DECLARE cursor_tbls_update CURSOR LOCAL FOR 

		SELECT
			-- nombre de la tabla resultante de consulta
			table_name, 
	
			-- nombre del constraint del campo IdSeguridad de la tabla
			(SELECT D.name FROM SYS.default_constraints D 
				WHERE D.PARENT_OBJECT_ID = OBJECT_ID(T.TABLE_NAME) AND (D.PARENT_COLUMN_ID = (SELECT column_id FROM sys.columns WHERE NAME LIKE N'IdSeg%' AND object_id = OBJECT_ID(T.TABLE_NAME)))) as constrain,

			-- nombre del statistics del campo IdSeguridad de la tabla
			(SELECT s.name AS statistics_name FROM sys.stats AS s 
			INNER JOIN sys.stats_columns AS sc ON s.object_id = sc.object_id AND s.stats_id = sc.stats_id  
			INNER JOIN sys.columns AS c ON sc.object_id = c.object_id AND c.column_id = sc.column_id  
			WHERE s.object_id = OBJECT_ID(T.TABLE_NAME) AND c.name LIKE N'IdSeg%') AS statistics_name

		FROM
			INFORMATION_SCHEMA.TABLES T

		WHERE
			T.TABLE_CATALOG = @bd_name AND
			T.TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME LIKE 'Tbl%' AND
			EXISTS (
				SELECT *
				FROM INFORMATION_SCHEMA.COLUMNS C
				WHERE
					C.TABLE_CATALOG = T.TABLE_CATALOG AND
					C.TABLE_SCHEMA = T.TABLE_SCHEMA AND
					C.TABLE_NAME = T.TABLE_NAME AND
					C.DATA_TYPE = 'uniqueidentifier' AND
					C.COLUMN_NAME = 'IdSeguridad' 
				)

				ORDER BY  table_name ASC;

		OPEN cursor_tbls_update;

		FETCH NEXT FROM cursor_tbls_update INTO 
			@table_name, @table_constraint_name, @statistics_name;

		WHILE @@FETCH_STATUS = 0
			BEGIN
        
				/*** MUESTRA LA TABLA QUE REQUIERE PROCESAMIENTO ***/
				PRINT 'TABLA: '+ @table_name + '    CONSTRAINT: ' + @constraint_name + CHAR(10);

				/*** VALIDA SI EJECUTA SCRIPTS EN LA BASE DE DATOS ***/
				IF @execSQL = 1 BEGIN
		
					BEGIN TRY
						SET @sSQLTrigger ='ALTER TABLE [dbo].['+@table_name+'] DISABLE TRIGGER ALL';
						--PRINT @sSQLTrigger + CHAR(10);
						EXEC (@sSQLTrigger);
					END TRY 
					BEGIN CATCH  
						-- Execute error retrieval routine.  
						EXECUTE sp_GetErrorInfo @textoSQL = @sSQL, @tablaSQL = @table_name;
					END CATCH
		
					SET @sSQL = 'UPDATE [dbo].['+@table_name+'] SET [IdSeguridad] = NEWID() WHERE [IdSeguridad] IS NULL';		
					PRINT 'Actualizar registros con IdSeguridad en NULL';
					EXEC(@sSQL);
		
					BEGIN TRY

				
						SET @constraint_name = 'DF_'+@table_name+'_IdSeg';


						IF @table_constraint_name IS NOT NULL BEGIN
							PRINT('Constraint:' + @table_constraint_name)

							SET @sSQL ='ALTER TABLE [dbo].['+@table_name+'] DROP CONSTRAINT ' + @table_constraint_name;
							--PRINT @sSQL + CHAR(10);
							EXEC(@sSQL);
					
						END
				

						IF @statistics_name IS NOT NULL BEGIN
							BEGIN TRY
								SET @sSQL ='DROP STATISTICS  [dbo].['+@table_name+'].[IdSeguridad]';
								PRINT 'Statistics:' + @statistics_name + CHAR(10);
								EXEC(@sSQL);
							END TRY 
							BEGIN CATCH  
								-- Execute error retrieval routine.  
								EXECUTE sp_GetErrorInfo @textoSQL = @sSQL, @tablaSQL = @table_name;
							END CATCH
						END
				
						BEGIN TRY
							SET @sSQL ='ALTER TABLE [dbo].['+@table_name+'] ADD DEFAULT NEWID() FOR [IdSeguridad]';
							--PRINT @sSQL + CHAR(10);
							EXEC(@sSQL);
						END TRY 
						BEGIN CATCH  
							-- Execute error retrieval routine.  
							EXECUTE sp_GetErrorInfo @textoSQL = @sSQL, @tablaSQL = @table_name;
						END CATCH
				
						SET @sSQL = 'ALTER TABLE [dbo].['+@table_name+'] ALTER COLUMN IdSeguridad uniqueidentifier NOT NULL';
						--PRINT @sSQL + CHAR(10);
						EXEC(@sSQL);

						--SET @sSQL ='ALTER TABLE [dbo].['+@table_name+'] ADD CONSTRAINT ' + @constraint_name + ' DEFAULT NEWID() FOR [IdSeguridad]';
						--PRINT @sSQL + CHAR(10);
						--EXEC(@sSQL);

				
					END TRY 
					BEGIN CATCH  
						-- Execute error retrieval routine.  
						EXECUTE sp_GetErrorInfo @textoSQL = @sSQL, @tablaSQL = @table_name;
					END CATCH
		
					BEGIN TRY
						-- DESHABILITA TRIGGERS EN LA TABLA
						SET @sSQLTrigger ='ALTER TABLE [dbo].['+@table_name+'] ENABLE TRIGGER ALL';
						--PRINT @sSQLTrigger + CHAR(10);
						EXEC (@sSQLTrigger);
					END TRY 
					BEGIN CATCH  
						-- Execute error retrieval routine.  
						EXECUTE sp_GetErrorInfo @textoSQL = @sSQL, @tablaSQL = @table_name;
					END CATCH
		
					PRINT '*******************************************************************************************************' + CHAR(10) + CHAR(10);

				END


				FETCH NEXT FROM cursor_tbls_update INTO 
					@table_name, @table_constraint_name, @statistics_name;

		END;

		CLOSE cursor_tbls_update;

		DEALLOCATE cursor_tbls_update;





		/***************  SCRIPT PARA TABLAS QUE NO CUENTAN CON EL CAMPO IdSeguridad ****************************/


		DECLARE cursor_tbls_new CURSOR LOCAL FOR 

		SELECT
			table_name
		FROM
			INFORMATION_SCHEMA.TABLES T
		WHERE
			T.TABLE_CATALOG = @bd_name AND
			T.TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME LIKE 'Tbl%' AND
			NOT EXISTS (
				SELECT *
				FROM INFORMATION_SCHEMA.COLUMNS C
				WHERE
					C.TABLE_CATALOG = T.TABLE_CATALOG AND
					C.TABLE_SCHEMA = T.TABLE_SCHEMA AND
					C.TABLE_NAME = T.TABLE_NAME AND
					C.DATA_TYPE = 'uniqueidentifier' AND
					C.COLUMN_NAME = 'IdSeguridad'
				) 
		
				ORDER BY  table_name ASC;

 
		SET @table_name= '';
		SET @sSQL= '';


		OPEN cursor_tbls_new;


		FETCH NEXT FROM cursor_tbls_new INTO 
			@table_name;

		WHILE @@FETCH_STATUS = 0
			BEGIN
        
				/*** MUESTRA LA TABLA QUE REQUIERE PROCESAMIENTO ***/
				PRINT @table_name + CHAR(10);


				/*** VALIDA SI EJECUTA SCRIPTS EN LA BASE DE DATOS ***/
				IF @execSQL = 1 BEGIN

					SET @sSQL = 'BEGIN TRANSACTION;' + CHAR(10)
					+ 'SET QUOTED_IDENTIFIER ON;' + CHAR(10)
					+ 'SET ARITHABORT ON;' + CHAR(10)
					+ 'SET NUMERIC_ROUNDABORT OFF;' + CHAR(10)
					+ 'SET CONCAT_NULL_YIELDS_NULL ON;' + CHAR(10)
					+ 'SET ANSI_NULLS ON;' + CHAR(10)
					+ 'SET ANSI_PADDING ON;' + CHAR(10)
					+ 'SET ANSI_WARNINGS ON;' + CHAR(10)
					+ 'COMMIT;' + CHAR(10)
					+ 'BEGIN TRANSACTION;' + CHAR(10)
					+ 'ALTER TABLE dbo.'+@table_name+' ADD IdSeguridad uniqueidentifier NOT NULL CONSTRAINT DF_'+@table_name+'_IdSeguridad DEFAULT NEWID();' + CHAR(10)
					+ 'ALTER TABLE dbo.'+@table_name+' SET (LOCK_ESCALATION = TABLE);' + CHAR(10)
					+ 'COMMIT;'
					+ 'select Has_Perms_By_Name(N''dbo.'+@table_name+''', ''Object'', ''ALTER'') as ALT_Per, Has_Perms_By_Name(N''dbo.'+@table_name+''', ''Object'', ''VIEW DEFINITION'') as View_def_Per, Has_Perms_By_Name(N''dbo.'+@table_name+''', ''Object'', ''CONTROL'') as Contr_Per;' + CHAR(10)
		
					--PRINT @sSQL + CHAR(10) + CHAR(10);			

					BEGIN TRY
						PRINT('Crea campo IdSeguridad');
						EXEC(@sSQL);
					END TRY 
					BEGIN CATCH  
						-- Execute error retrieval routine.  
						EXECUTE sp_GetErrorInfo @textoSQL = @sSQL, @tablaSQL = @table_name;
					END CATCH
		
				END

				PRINT '*******************************************************************************************************' + CHAR(10) + CHAR(10);

				FETCH NEXT FROM cursor_tbls_new INTO 
					@table_name;

		END;

		CLOSE cursor_tbls_new;

		DEALLOCATE cursor_tbls_new;
END