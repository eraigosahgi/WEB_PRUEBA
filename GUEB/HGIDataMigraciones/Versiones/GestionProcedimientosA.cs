using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class GestionProcedimientosA
	{
        /// <summary>
        /// Procedimiento almacenado Sp_Cartera
        /// </summary>
        /// <param name="auth"></param>
        public static void Sp_Cartera(ObjAutenticacion auth)
        {
            string Sql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            //Elimina el SP 
            Sql = "drop PROCEDURE Sp_Cartera";
            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

            //Crear el SP
            Sql = @"CREATE PROCEDURE [dbo].[Sp_Cartera]
                    -- Declaracion de variables para el cursor
                    @periodo varchar(100) = NULL,
                    @ano varchar(100) = NULL,
                    @codigo_empresa varchar(100) = NULL,
                    @codigo_tercero varchar(100) = NULL,
                    @codigo_local varchar(100) = NULL,
                    @tipo_cartera varchar(100) = NULL,
                    @codigo_grupo varchar(100) = NULL,
                    @codigo_clase varchar(100) = NULL,
                    @cuenta_por_cobrar varchar = '*',
                    @cuenta_por_pagar varchar = '*',
                    @modo_cartera smallint = NULL,
                    @codigo_documento int = -1,
                    @codigo_transaccion varchar(100) = NULL,
                    @codigo_Vendedor varchar(100) = NULL,
                    @sql varchar(max) = NULL,
                    @condicion varchar(Max) = NULL

                    AS
                    BEGIN
                    Set NOCOUNT On;

                     IF @periodo IS NOT NULL AND @periodo <> '*'
                    BEGIN
                        SET @condicion = ISNULL(@condicion, '') + ' AND QryCartera.IntPeriodo = ' + CONVERT(varchar(10), CONVERT(int, @periodo));
                    END

                    IF @ano IS NOT NULL AND @ano <> '*'
                    BEGIN
                        SET @condicion = ISNULL(@condicion, '') + ' AND QryCartera.IntAno = ' + CONVERT(varchar(10), CONVERT(int, @ano));
                    END

                    IF @codigo_empresa = '*'
                        SET @codigo_empresa = NULL
                    ELSE
                        SET @codigo_empresa = CONVERT(smallint, @codigo_empresa)

                    IF @codigo_tercero <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblDocumentos.StrTercero In (' + @codigo_tercero + ')'

                    IF @codigo_local <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblDocumentos.StrLocal = ' + @codigo_local

                    IF @tipo_cartera <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND QryCartera.StrTipoCartera = ' + @tipo_cartera

                    IF @codigo_grupo <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND QryCartera.StrGrupo = ' + @codigo_grupo

                    IF @cuenta_por_cobrar <> '*'
                    BEGIN
                        SET @cuenta_por_cobrar = CONVERT(smallint, @cuenta_por_cobrar)
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblTransacciones.IntCxC = ' + @cuenta_por_cobrar
                    END

                    IF @cuenta_por_pagar <> '*'
                    BEGIN
                        SET @cuenta_por_pagar = CONVERT(smallint, @cuenta_por_pagar)
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblTransacciones.IntCxP = ' + @cuenta_por_pagar
                    END

                    IF @codigo_clase <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblDocumentos.StrClase = ' + @codigo_clase

                    IF @codigo_documento <> -1
                        SET @condicion = ISNULL(@condicion, '') + ' AND QryCartera.IntDocumento = ' + CONVERT(varchar, @codigo_documento)

                    IF @codigo_transaccion <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND QryCartera.IntTransaccion = ' + '''' + @codigo_transaccion + ''''

                    If @codigo_vendedor <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblVendedores.StrIdVendedor in (' + @codigo_vendedor + ')'

                    If @codigo_vendedor <> '*'
                        SET @condicion = ISNULL(@condicion, '') + ' AND TblVendedores.StrIdVendedor in (' + @codigo_vendedor + ')'

                    IF @modo_cartera = 0 OR @modo_cartera IS NULL
                      SET @sql = 'INSERT INTO TmpSp_Cartera SELECT QryCartera.IntEmpresa, QryCartera.IntAno, QryCartera.IntPeriodo, QryCartera.IntTransaccion, QryCartera.IntDocumento, TblDocumentos.StrTercero, QryCartera.IntCuota, QryCartera.DatVencimiento,
                            QryCartera.DatFecha, QryCartera.IntEdadDoc, QryCartera.IntEdadDocDoc,QryCartera.StrGrupo, 
                            QryCartera.IntSaldoI, QryCartera.IntSaldoF, QryCartera.StrTipoCartera, TblDocumentos.IntDocRef, TblDocumentos.StrClase, 
                            QryCartera.IntVrDocumento, QryCartera.IntIngresos, QryCartera.IntPagos, TblDocumentos.StrLocal, TblLocales.StrDescripcion as StrDescripcionLocal, 
                            QryCartera.IntIntereses, TblVendedores.StrIdVendedor
                       FROM QryCartera
                       INNER JOIN TblTransacciones On QryCartera.IntEmpresa = TblTransacciones.IntEmpresa And QryCartera.IntTransaccion = TblTransacciones.IntIdTransaccion
                       INNER JOIN TblDocumentos On QryCartera.IntEmpresa = TblDocumentos.IntEmpresa And QryCartera.IntTransaccion = TblDocumentos.IntTransaccion And QryCartera.IntDocumento = TblDocumentos.IntDocumento
                       INNER JOIN TblVendedores On TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor
                       INNER JOIN TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero
                       INNER JOIN TblLocales On TblDocumentos.StrLocal = TblLocales.StrIdLocal
                       WHERE(QryCartera.IntEmpresa = ' + @codigo_empresa + ' OR ' + @codigo_empresa +' IS NULL)'
                       + @condicion +
                       'AND (QryCartera.IntSaldoF Is NOT NULL)
                        AND(QryCartera.IntSaldoF <> 0)
                        ORDER BY QryCartera.DatVencimiento'

                    Else If @modo_cartera = 1
                        SET @sql = 'INSERT INTO TmpSp_Cartera SELECT QryCartera.IntEmpresa, QryCartera.IntAno, QryCartera.IntPeriodo, QryCartera.IntTransaccion,QryCartera.IntDocumento, TblDocumentos.StrTercero, ''0'' AS IntCuota, QryCartera.DatVencimiento,
                             QryCartera.DatFecha, max(QryCartera.IntEdadDoc) as IntEdadDoc , max(QryCartera.IntEdadDocDoc) as IntEdadDocDoc, ''0'' AS StrGrupo,
                             SUM(QryCartera.IntSaldoI)AS IntSaldoI, SUM(QryCartera.IntSaldoF) AS IntSaldoF, ''0'' AS StrTipoCartera, ''0'' AS IntDocRef, ''0'' AS StrClase,
                             SUM(QryCartera.IntVrDocumento) AS IntVrDocumento, SUM(QryCartera.IntIngresos) AS IntIngresos, sum(QryCartera.IntPagos) as IntPagos, TblDocumentos.StrLocal, TblLocales.StrDescripcion AS StrDescripcionLocal,
                             SUM(QryCartera.IntIntereses) AS IntIntereses, TblVendedores.StrIdVendedor
                       FROM QryCartera
                       INNER JOIN TblTransacciones ON QryCartera.IntEmpresa = TblTransacciones.IntEmpresa AND QryCartera.IntTransaccion = TblTransacciones.IntIdTransaccion
                       INNER JOIN TblDocumentos ON QryCartera.IntEmpresa = TblDocumentos.IntEmpresa AND QryCartera.IntTransaccion = TblDocumentos.IntTransaccion AND QryCartera.IntDocumento = TblDocumentos.IntDocumento
                       INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor
                       INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero
                       INNER JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal
                       WHERE(QryCartera.IntEmpresa = ' + @codigo_empresa + ' OR ' + @codigo_empresa + ' IS NULL)'
                          + @condicion +
                          'AND (QryCartera.IntSaldoF IS NOT NULL)
                           AND(QryCartera.IntSaldoF <> 0)

                       GROUP BY QryCartera.IntEmpresa, TblDocumentos.StrTercero, QryCartera.IntDocumento, QryCartera.IntTransaccion,
                          QryCartera.IntAno, QryCartera.IntPeriodo, QryCartera.DatVencimiento,
                          QryCartera.DatFecha,
                          TblDocumentos.StrLocal, TblLocales.StrDescripcion, TblVendedores.StrIdVendedor
                        ORDER BY QryCartera.DatVencimiento'

                    DELETE FROM TmpSp_Cartera
                    EXEC(@sql)
                    SELECT * FROM TmpSp_Cartera
                    END";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
        }

        /// <summary>
        /// Procedimiento almacenado Sp_Inventario
        /// </summary>
        /// <param name="aut"></param>
        public static void Sp_Inventario(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			//Elimina el SP 
			Sql = @"IF OBJECT_ID('dbo.Sp_Inventario', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_Inventario;
				END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			//Crea la vista para el Sp
			Sql = @"SELECT [IntEmpresa]
                  ,[IntAno]
                  ,[IntPeriodo]
                  ,[StrProducto]
                  ,[IntBodega]
                  ,[StrLote]
                  ,[StrTalla]
                  ,[StrColor]
                  ,[StrUbicacion]
                  ,[IntSaldoI]
                  ,[IntEntradas]
                  ,[IntSalidas]
                  ,[IntCantidadFinal]
                  ,[IntValorFinal]
                  ,[IntValorTotalFinal] from qrysaldosInv
                   WHERE IntAno = year(GETDATE())
                   AND IntPeriodo = MONTH(GETDATE()) ";

			Cl_FuncionesBD.ActualizaConsulta("QrySaldosMovil", Sql, conexion_sql);

			//Crear el SP
			Sql = "CREATE PROCEDURE [dbo].[Sp_Inventario]	 " + Environment.NewLine;
			Sql += "-- Declaracion de variables para el cursor" + Environment.NewLine;

			Sql += "@codigo_empresa varchar(100) = NULL" + Environment.NewLine;
			Sql += ",@Intano int" + Environment.NewLine;
			Sql += ",@Intperiodo int," + Environment.NewLine;
			Sql += "@codigo_producto varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_bodega varchar(100) = NULL,	" + Environment.NewLine;
			Sql += "@codigo_lote varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_talla varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_color varchar(100) = NULL," + Environment.NewLine;
			Sql += " @sku varchar(100) = NULL," + Environment.NewLine;
			Sql += "@ean varchar(100) = NULL" + Environment.NewLine;

			Sql += "AS" + Environment.NewLine;
			Sql += "BEGIN" + Environment.NewLine;

			Sql += "SET NOCOUNT ON;" + Environment.NewLine;

			Sql += "IF @codigo_producto = '*' " + Environment.NewLine;
			Sql += "SET @codigo_producto = NULL" + Environment.NewLine;
			Sql += "ELSE" + Environment.NewLine;
			Sql += "SET	@codigo_producto = @codigo_producto" + Environment.NewLine;

			Sql += "IF @codigo_bodega = '*'" + Environment.NewLine;
			Sql += "SET @codigo_bodega  = NULL" + Environment.NewLine;
			Sql += "ELSE" + Environment.NewLine;
			Sql += "SET	@codigo_bodega  =  @codigo_bodega" + Environment.NewLine;


			Sql += "IF @codigo_lote = '*'" + Environment.NewLine;
			Sql += "SET @codigo_lote = NULL" + Environment.NewLine;
			Sql += "ELSE" + Environment.NewLine;
			Sql += "SET	@codigo_lote = @codigo_lote" + Environment.NewLine;

			Sql += "IF @codigo_talla = '*'" + Environment.NewLine;
			Sql += "SET @codigo_talla = NULL" + Environment.NewLine;
			Sql += "ELSE " + Environment.NewLine;
			Sql += "SET	@codigo_talla = @codigo_talla" + Environment.NewLine;

			Sql += "IF @codigo_color = '*'" + Environment.NewLine;
			Sql += "SET @codigo_color = NULL" + Environment.NewLine;
			Sql += "ELSE" + Environment.NewLine;
			Sql += "SET	@codigo_color = @codigo_color" + Environment.NewLine;

			Sql += "IF @codigo_empresa = '*'" + Environment.NewLine;
			Sql += "SET @codigo_empresa  = NULL" + Environment.NewLine;
			Sql += "ELSE " + Environment.NewLine;
			Sql += "SET	@codigo_empresa  = CONVERT(smallint, @codigo_empresa) " + Environment.NewLine;

			Sql += "  IF @sku = '*' " + Environment.NewLine;
			Sql += " SET @sku = NULL" + Environment.NewLine;
			Sql += "     Else" + Environment.NewLine;
			Sql += " SET	@sku = @sku" + Environment.NewLine;
			Sql += " IF @ean = '*' " + Environment.NewLine;
			Sql += " SET @ean = NULL" + Environment.NewLine;
			Sql += "   Else" + Environment.NewLine;
			Sql += "SET	@ean = @ean" + Environment.NewLine;


			Sql += "SELECT saldo.IntEmpresa, saldo.StrProducto as StrIdProducto, saldo.IntBodega, lotes.StrLote, saldo.IntAno, saldo.IntPeriodo, lotes.StrTalla, lotes.StrColor, " + Environment.NewLine;
			Sql += " saldo.IntCantidadFinal, " + Environment.NewLine;
			Sql += "saldo.IntValorFinal, " + Environment.NewLine;
			Sql += @" lotes.StrSKU, lotes.StrEAN,
                        lotes.DatVencimiento As VencimientoLote,
                        lotes.IntPrecio As PrecioLote,
                        Color.StrDescripcion As ColorDescripcion,
                        talla.StrDescripcion As TallaDescripcion,
						lotes.IntOrden as OrdenLote, 
						lotes.IntEstado as Estado, 
						color.IntOrden as OrdenColor, 
						talla.IntOrden as OrdenTalla" + Environment.NewLine;
			Sql += "FROM  TblProductos As producto " + Environment.NewLine;
			Sql += "inner JOIN TblLotes As lotes  On lotes.StrProducto = producto.StridProducto" + Environment.NewLine;
			Sql += @" left JOIN qrysaldosmovil As saldo  On producto.StrIdProducto = saldo.StrProducto   And Lotes.StrLote = saldo.StrLote And lotes.StrTalla = saldo.StrTalla 
                                     And lotes.StrColor=  saldo.Strcolor   " + Environment.NewLine;
			Sql += " JOIN TblColores as color ON color.StrIdColor = lotes.StrColor" + Environment.NewLine;
			Sql += " JOIN TblTallas as talla ON talla.StrIdTalla = lotes.StrTalla" + Environment.NewLine;
			Sql += "WHERE producto.IntKardex = 1 AND producto.IntVigente = 1" + Environment.NewLine;
			Sql += "AND saldo.IntPeriodo = @IntPeriodo " + Environment.NewLine;
			Sql += "AND saldo.IntAno	= @IntAno" + Environment.NewLine;
			Sql += "AND (saldo.StrProducto = @codigo_producto OR @codigo_producto IS NULL)" + Environment.NewLine;
			Sql += " AND (saldo.IntBodega = @codigo_bodega  OR @codigo_bodega  IS NULL)" + Environment.NewLine;
			Sql += "AND (saldo.StrLote = @codigo_lote OR @codigo_lote IS NULL)" + Environment.NewLine;
			Sql += " AND (saldo.StrTalla = @codigo_talla OR @codigo_talla IS NULL)" + Environment.NewLine;
			Sql += " AND (saldo.StrColor = @codigo_color OR @codigo_color IS NULL)" + Environment.NewLine;
			Sql += " AND (saldo.IntEmpresa = @codigo_empresa OR @codigo_empresa IS NULL)" + Environment.NewLine;
			Sql += "  AND (lotes.StrSKU = @sku OR @sku IS NULL)" + Environment.NewLine;
			Sql += "AND (lotes.StrEAN = @ean OR @ean IS NULL)" + Environment.NewLine;

			Sql += "ORDER  BY saldo.IntBodega, saldo.StrLote, saldo.StrProducto" + Environment.NewLine;

			Sql += "OPTION (RECOMPILE)" + Environment.NewLine;
			Sql += "END" + Environment.NewLine;

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

		/// <summary>
		/// Procedimiento almacenado Sp_EntradasProductos
		/// </summary>
		/// <param name="auth"></param>
		public static void Sp_EntradasProductos(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			//Elimina el SP 
			Sql = @"IF OBJECT_ID('dbo.Sp_EntradasProductos', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_EntradasProductos;
				END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			//Crear el SP
			Sql = "CREATE PROCEDURE [dbo].[Sp_EntradasProductos]	 " + Environment.NewLine;
			Sql += "-- Declaracion de variables para el cursor" + Environment.NewLine;

			Sql += "  @StrProducto varchar(50) = NULL,	" + Environment.NewLine;
			Sql += " @IntEmpresa int = NULL	" + Environment.NewLine;
			Sql += " AS " + Environment.NewLine;
			Sql += "  BEGIN  " + Environment.NewLine;
			Sql += @"                 
                    SET NOCOUNT ON;

                    SELECT TblDetalleDocumentos.IntTransaccion as Tr
		                , TblTransacciones.StrDescripcion as Descripcion
		                , TblDetalleDocumentos.IntDocumento as Doc
		                , TblDocumentos.DatFecha as Fecha
		                , TblTerceros.StrIdTercero as Tercero
		                , TblTerceros.StrNombre as Nombre
		                , TblDetalleDocumentos.IntCantidadDoc as Cantidad
		                , TblDetalleDocumentos.IntVAlorUnitario as Valor
		                , TblDetalleDocumentos.IntValorCosto / TblDetalleDocumentos.IntCantidadDoc as Costo
		                , TblDetalleDocumentos.strserie as Serie
		                , TblDetalleDocumentos.strLote as Lote
		                ,TblDetalleDocumentos.StrProducto as Producto
		                FROM TblDetalleDocumentos 
		                INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa
		                INNER JOIN TblTerceros  ON  TblTerceros.StrIdTercero = TblDocumentos.StrTercero
		                INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion 
		                Where TblDetalleDocumentos.StrProducto = @StrProducto
			                And TblTransacciones.IntVisible = 1  
			                And TblTransacciones.IntEmpresa = @IntEmpresa
			                And TblTransacciones.IntTipoTransaccion = 1  
			                And TblDetalleDocumentos.IntCantidadDoc <> 0 
		                ORDER BY TblDocumentos.DatFecha DESC	
                END " + Environment.NewLine;

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

		/// <summary>
		/// Procedimiento almacenado Sp_SaldosBancos
		/// </summary>
		/// <param name="auth"></param>
		public static void Sp_SaldosBancos(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			//Elimina el SP 
			Sql = @"IF OBJECT_ID('dbo.Sp_SaldosBancos', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_SaldosBancos;
				END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			// Crear
			Sql = "CREATE PROCEDURE [dbo].[Sp_SaldosBancos]	 " + Environment.NewLine;
			Sql += "-- Declaracion de variables para el cursor" + Environment.NewLine;

			Sql += @" @StrBanco varchar(50) = NULL
                    AS
                    BEGIN
	
	                    SET NOCOUNT ON;

                        Select StrBanco as Banco 
			                    ,IntEmpresa as Empresa 
			                    ,IntAno as Ano
			                    ,IntPeriodo as Periodo
			                    ,IntSaldoI as  SaldoI
			                    ,IntSaldoF as  SaldoF
			                     From TblSaldosBancos
			                     Where StrBanco = @StrBanco
			                     Order By IntAno Desc,IntPeriodo Desc
	
                    END " + Environment.NewLine;

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

		/// <summary>
		/// Procedimiento almacenado Sp_SaldosBancos
		/// </summary>
		/// <param name="auth"></param>
		public static void Sp_SaldosProductos(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			//Elimina el SP 
			Sql = @"IF OBJECT_ID('dbo.Sp_SaldosProductos', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_SaldosProductos;
				END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			// Crear
			Sql = @"CREATE PROCEDURE [dbo].[Sp_SaldosProductos]
                -- Declaracion de variables para el cursor
                StrProducto varchar(50) = NULL,
	            @IntAno int = NULL,
	            @IntPeriodo int = NULL,
	            @IntEmpresa int = NULL	
                AS
                BEGIN	
	                SET NOCOUNT ON;
                    SELECT
			                TblSaldosInv.IntEmpresa as Empresa
			                ,TblSaldosInv.StrProducto AS Producto
			                ,TblSaldosInv.IntBodega AS Bodega
			                ,StrLote as Lote
			                ,TblSaldosInv.StrTalla as Talla
			                ,TblSaldosInv.StrColor as Color
			                ,IntCantidadFinal as Saldo
			                ,IntValorFinal as Costo
			                ,TblMaximoMinimo.StrUbicacion AS Ubicacion
			                From QrySaldosInv as TblSaldosInv
			                LEFT OUTER JOIN TblMaximoMinimo ON TblSaldosInv.IntBodega = TblMaximoMinimo.IntBodega 
			                AND TblSaldosInv.StrProducto = TblMaximoMinimo.StrProducto
			                WHERE TblSaldosInv.StrProducto = @StrProducto
					        AND IntAno = @IntAno
					        AND IntPeriodo = @IntPeriodo	
                END
                OPTION (RECOMPILE)" + Environment.NewLine;

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

		/// <summary>
		/// Procedimiento almacenado Sp_SalidasProductos
		/// </summary>
		/// <param name="auth"></param>
		public static void Sp_SalidasProductos(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			//Elimina el SP 
			Sql = @"IF OBJECT_ID('dbo.Sp_SalidasProductos', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_SalidasProductos;
				END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			// Crear
			Sql = "CREATE PROCEDURE [dbo].[Sp_SalidasProductos]	 " + Environment.NewLine;
			Sql += "-- Declaracion de variables para el cursor" + Environment.NewLine;

			Sql += @" @StrProducto varchar(50) = '',	
	            @IntEmpresa int = NULL
	
            AS
            BEGIN
	
	            SET NOCOUNT ON;

	            SELECT TblDetalleDocumentos.IntTransaccion as Tr
					            ,TblTransacciones.StrDescripcion as Descripcion
					            ,TblDetalleDocumentos.IntDocumento as Doc
					            ,TblDocumentos.DatFecha as Fecha
					            ,TblTerceros.StrIdTercero as Tercero
					            ,TblTerceros.StrNombre as Nombre
					            ,TblDetalleDocumentos.IntCantidadDoc as Cantidad
					            ,TblDetalleDocumentos.IntValorUnitario as Valor ,TblDetalleDocumentos.strserie as Serie
					            ,TblDetalleDocumentos.IntValorCosto / TblDetalleDocumentos.IntCantidadDoc as Costo
					            ,TblDetalleDocumentos.strLote as Lote
					            ,TblDetalleDocumentos.StrTalla as Talla 
					            ,TblDetalleDocumentos.StrColor as Color 																	
					            FROM TblDetalleDocumentos 
					            INNER JOIN TblDocumentos  ON TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento 
					            AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion 
					            AND TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa
					            INNER JOIN TblTerceros  ON  TblTerceros.StrIdTercero = TblDocumentos.StrTercero
					            INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa 
					            AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion 
					            Where TblDetalleDocumentos.StrProducto =  @StrProducto
						            And TblTransacciones.IntVisible = 1  
						            And TblTransacciones.IntEmpresa =  @IntEmpresa
						            And TblTransacciones.IntTipoTransaccion in(4,20)  
						            And TblDetalleDocumentos.IntCantidadDoc <> 0 
					            ORDER BY TblDocumentos.DatFecha DESC

            END" + Environment.NewLine;

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

		/// <summary>
		/// Procedimiento almacenado sp_TemporalADocumentoReal (POS WEB)
		/// </summary>
		/// <param name="auth"></param>
		public static void sp_TemporalADocumentoReal(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			//Elimina el SP 
			Sql = @"IF OBJECT_ID('dbo.sp_TemporalADocumentoReal', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.sp_TemporalADocumentoReal;
				END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			//Crear el SP
			Sql = @"CREATE PROCEDURE [dbo].[sp_TemporalADocumentoReal]
				@Empresa INT,
				@Transaccion NVARCHAR(50),
				@IntDocumentoTemporal INT,
				@NuevoIntDocumento INT,
				@IdSeguridad UNIQUEIDENTIFIER,
				@DocumentoElectronico bit,
				@TransaccionPago NVARCHAR(50),
				@TransaccionAux NVARCHAR(50)
			AS
			BEGIN
				SET NOCOUNT ON;
				BEGIN TRY

				ALTER TABLE dbo.TblFacturaE       DISABLE TRIGGER ALL; 
				ALTER TABLE dbo.TblDocumentos       DISABLE TRIGGER ALL; 
				ALTER TABLE dbo.TblDetalleDocumentos       DISABLE TRIGGER ALL; 
				ALTER TABLE dbo.TblDocumentosPago       DISABLE TRIGGER ALL; 
				ALTER TABLE dbo.TblDetallePagos       DISABLE TRIGGER ALL; 
				ALTER TABLE dbo.TblForPagos       DISABLE TRIGGER ALL; 
				ALTER TABLE dbo.TblDocPagos       DISABLE TRIGGER ALL; 

					---------------------------------------
					-- Se actualiza el documento principal
					---------------------------------------
					----------------------------
					-- Copia de cabecera limpia
					----------------------------
					INSERT INTO TblDocumentos (
						IdSeguridad, IntEmpresa, IntTransaccion, IntDocumento, IntAno, IntPeriodo,
						IntAnoCartera, IntPeriodoCartera, DatFecha, DatVencimiento, StrTercero, IntVinculado,
						StrTerceroAux, StrOportunidad, StrDVendedor, StrTransportador, IntBodegaDes,
						IntBodega, StrClase, StrMoneda, StrSucursal, StrCCosto, StrSubCCosto,
						StrProductoP, StrLoteP, IntCantidadP, IntBaseP, StrTipoEvento, IntTranAux,
						IntDocRef, StrLocal, StrReferencia, StrReferencia1, StrReferencia2, StrReferencia3,
						StrConceptoDocAdicional, StrPlazo, StrFormaDePagoDian, IntTipoDoc, IntValor,
						IntSubtotal, IntDDescuento, IntIva, IntVrImpuesto1, IntFletes, IntIntereses,
						intPorIntereses, IntOtrosCobros, IntTotal, IntRetFte, IntRetCree, IntRetIva,
						IntRetIca, IntNeto, IntCostoAgregado, IntPago, IntCambio, StrObservaciones,
						StrCampo1, IntPasoCupo, IntControl, IntEstado, IntExportado, IntGestion,
						IntTotalesManual, Impresiones, IntActivacion, IntPedido, IntPorDescuento,
						IntPorDescuentoFin, IntValDescuentoFin, DatFeclDescuentoFin, IntInteres,
						IntRegistros, IntCartera, IntCuotas, IntIntervaloCuotas, IntConceptoNotasDian,
						IntTipoPuntos, IntPuntos, DatVencimientoPuntos, IntSaldoPuntos, IntPuntosPVenc,
						IntCaja, IntTurno, IntTCantidad, IntValor1, IntValor2, IntValor3, IntValor4,
						DatFecha1, DatFecha2, DatFecha3, DatFecha4, IntValorPar1, IntValorPar2, IntValorPar3,
						IntValorPar4, DatFechaGra, StrUsuarioGra, StrParametroDoc, StrFacturaECufe,
						StrTipoCartera, IntCosto1, IntBienCubierto, IdSeguridadEnvio, IntSincronizado,
						StrMsjSincronizado, IntDependenciaAux, StrTranCostos, StrDocCostos
					)
					SELECT
						@IdSeguridad, IntEmpresa, IntTransaccion, @NuevoIntDocumento, IntAno, IntPeriodo,
						IntAnoCartera, IntPeriodoCartera, DatFecha, DatVencimiento, StrTercero, IntVinculado,
						StrTerceroAux, StrOportunidad, StrDVendedor, StrTransportador, IntBodegaDes,
						IntBodega, StrClase, StrMoneda, StrSucursal, StrCCosto, StrSubCCosto,
						StrProductoP, StrLoteP, IntCantidadP, IntBaseP, StrTipoEvento, IntTranAux,
						IntDocRef, StrLocal, StrReferencia, StrReferencia1, StrReferencia2, StrReferencia3,
						StrConceptoDocAdicional, StrPlazo, StrFormaDePagoDian, IntTipoDoc, IntValor,
						IntSubtotal, IntDDescuento, IntIva, IntVrImpuesto1, IntFletes, IntIntereses,
						intPorIntereses, IntOtrosCobros, IntTotal, IntRetFte, IntRetCree, IntRetIva,
						IntRetIca, IntNeto, IntCostoAgregado, IntPago, IntCambio, StrObservaciones,
						StrCampo1, IntPasoCupo, IntControl, IntEstado, IntExportado, IntGestion,
						IntTotalesManual, Impresiones, IntActivacion, IntPedido, IntPorDescuento,
						IntPorDescuentoFin, IntValDescuentoFin, DatFeclDescuentoFin, IntInteres,
						IntRegistros, IntCartera, IntCuotas, IntIntervaloCuotas, IntConceptoNotasDian,
						IntTipoPuntos, IntPuntos, DatVencimientoPuntos, IntSaldoPuntos, IntPuntosPVenc,
						IntCaja, IntTurno, IntTCantidad, IntValor1, IntValor2, IntValor3, IntValor4,
						DatFecha1, DatFecha2, DatFecha3, DatFecha4, IntValorPar1, IntValorPar2, IntValorPar3,
						IntValorPar4, DatFechaGra, StrUsuarioGra, StrParametroDoc, StrFacturaECufe,
						StrTipoCartera, IntCosto1, IntBienCubierto, IdSeguridadEnvio, IntSincronizado,
						StrMsjSincronizado, IntDependenciaAux, StrTranCostos, StrDocCostos
					FROM TblDocumentos
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal;
					
					----------------------------------------
					-- Se actualiza el documento auxiliar
					----------------------------------------
					INSERT INTO TblDocumentos (
						IdSeguridad, IntEmpresa, IntTransaccion, IntDocumento, IntAno, IntPeriodo,
						IntAnoCartera, IntPeriodoCartera, DatFecha, DatVencimiento, StrTercero, IntVinculado,
						StrTerceroAux, StrOportunidad, StrDVendedor, StrTransportador, IntBodegaDes,
						IntBodega, StrClase, StrMoneda, StrSucursal, StrCCosto, StrSubCCosto,
						StrProductoP, StrLoteP, IntCantidadP, IntBaseP, StrTipoEvento, IntTranAux,
						IntDocRef, StrLocal, StrReferencia, StrReferencia1, StrReferencia2, StrReferencia3,
						StrConceptoDocAdicional, StrPlazo, StrFormaDePagoDian, IntTipoDoc, IntValor,
						IntSubtotal, IntDDescuento, IntIva, IntVrImpuesto1, IntFletes, IntIntereses,
						intPorIntereses, IntOtrosCobros, IntTotal, IntRetFte, IntRetCree, IntRetIva,
						IntRetIca, IntNeto, IntCostoAgregado, IntPago, IntCambio, StrObservaciones,
						StrCampo1, IntPasoCupo, IntControl, IntEstado, IntExportado, IntGestion,
						IntTotalesManual, Impresiones, IntActivacion, IntPedido, IntPorDescuento,
						IntPorDescuentoFin, IntValDescuentoFin, DatFeclDescuentoFin, IntInteres,
						IntRegistros, IntCartera, IntCuotas, IntIntervaloCuotas, IntConceptoNotasDian,
						IntTipoPuntos, IntPuntos, DatVencimientoPuntos, IntSaldoPuntos, IntPuntosPVenc,
						IntCaja, IntTurno, IntTCantidad, IntValor1, IntValor2, IntValor3, IntValor4,
						DatFecha1, DatFecha2, DatFecha3, DatFecha4, IntValorPar1, IntValorPar2, IntValorPar3,
						IntValorPar4, DatFechaGra, StrUsuarioGra, StrParametroDoc, StrFacturaECufe,
						StrTipoCartera, IntCosto1, IntBienCubierto, IdSeguridadEnvio, IntSincronizado,
						StrMsjSincronizado, IntDependenciaAux, StrTranCostos, StrDocCostos
					)
					SELECT
						NEWID(), IntEmpresa, IntTransaccion, @NuevoIntDocumento, IntAno, IntPeriodo,
						IntAnoCartera, IntPeriodoCartera, DatFecha, DatVencimiento, StrTercero, IntVinculado,
						StrTerceroAux, StrOportunidad, StrDVendedor, StrTransportador, IntBodegaDes,
						IntBodega, StrClase, StrMoneda, StrSucursal, StrCCosto, StrSubCCosto,
						StrProductoP, StrLoteP, IntCantidadP, IntBaseP, StrTipoEvento, IntTranAux,
						IntDocRef, StrLocal, StrReferencia, StrReferencia1, StrReferencia2, StrReferencia3,
						StrConceptoDocAdicional, StrPlazo, StrFormaDePagoDian, IntTipoDoc, IntValor,
						IntSubtotal, IntDDescuento, IntIva, IntVrImpuesto1, IntFletes, IntIntereses,
						intPorIntereses, IntOtrosCobros, IntTotal, IntRetFte, IntRetCree, IntRetIva,
						IntRetIca, IntNeto, IntCostoAgregado, IntPago, IntCambio, StrObservaciones,
						StrCampo1, IntPasoCupo, IntControl, IntEstado, IntExportado, IntGestion,
						IntTotalesManual, Impresiones, IntActivacion, IntPedido, IntPorDescuento,
						IntPorDescuentoFin, IntValDescuentoFin, DatFeclDescuentoFin, IntInteres,
						IntRegistros, IntCartera, IntCuotas, IntIntervaloCuotas, IntConceptoNotasDian,
						IntTipoPuntos, IntPuntos, DatVencimientoPuntos, IntSaldoPuntos, IntPuntosPVenc,
						IntCaja, IntTurno, IntTCantidad, IntValor1, IntValor2, IntValor3, IntValor4,
						DatFecha1, DatFecha2, DatFecha3, DatFecha4, IntValorPar1, IntValorPar2, IntValorPar3,
						IntValorPar4, DatFechaGra, StrUsuarioGra, StrParametroDoc, StrFacturaECufe,
						StrTipoCartera, IntCosto1, IntBienCubierto, IdSeguridadEnvio, IntSincronizado,
						StrMsjSincronizado, IntDependenciaAux, StrTranCostos, StrDocCostos
					FROM TblDocumentos
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccionaux AND IntDocumento = @IntDocumentoTemporal AND @TransaccionAux <> '0';

					--------------------------
					-- Copia de Detalles
					--------------------------
					INSERT INTO TblDetalleDocumentos (
						IdSeguridad, IntEmpresa, IntTransaccion, IntDocumento, StrProducto, StrLote,
						StrTalla, StrColor, IntBodega, StrSerie, StrSerie1, StrSerie2, StrSerie3,
						IntCantidadDoc, IntCantidad, StrUnidad, IntFactor, IntValorUnitario, IntValorTotal,
						IntPorDescuento, IntValorDescuento, IntValorIva, IntVrImpuesto1, IntValorCosto,
						IntValorUnitarioW, IntDocRefD, IntCostoAgregado, IntReteFte, IntSaldoI, IntVUSaldoI,
						IntSaldoF, IntVUSaldoF, DatFecha1, DatFecha2, StrSucursal, StrCCosto, StrSubCCosto,
						StrDescripcion1, StrTercero, StrVinculado, StrVendedor, IntTipo, IntImpresion,
						IntGratis, IntVlrBaseImpto, IntBienCubierto, StrUbicacion, StrActivoFijo,
						IntRegistroTransporte, IntValorImpPlastico, IntVrImpuesto2, IntPeso, IdProductoPpal
					)
					SELECT
						IdSeguridad, IntEmpresa, IntTransaccion, @NuevoIntDocumento, StrProducto, StrLote,
						StrTalla, StrColor, IntBodega, StrSerie, StrSerie1, StrSerie2, StrSerie3,
						IntCantidadDoc, IntCantidad, StrUnidad, IntFactor, IntValorUnitario, IntValorTotal,
						IntPorDescuento, IntValorDescuento, IntValorIva, IntVrImpuesto1, IntValorCosto,
						IntValorUnitarioW, IntDocRefD, IntCostoAgregado, IntReteFte, IntSaldoI, IntVUSaldoI,
						IntSaldoF, IntVUSaldoF, DatFecha1, DatFecha2, StrSucursal, StrCCosto, StrSubCCosto,
						StrDescripcion1, StrTercero, StrVinculado, StrVendedor, IntTipo, IntImpresion,
						IntGratis, IntVlrBaseImpto, IntBienCubierto, StrUbicacion, StrActivoFijo,
						IntRegistroTransporte, IntValorImpPlastico, IntVrImpuesto2, IntPeso, IdProductoPpal
					FROM TblDetalleDocumentos
					WHERE IntEmpresa = @Empresa AND (IntTransaccion = @Transaccion or IntTransaccion = @TransaccionAux) AND IntDocumento = @IntDocumentoTemporal;

					------------------------------------------
					--- Cuotas Documento
					------------------------------------------
					INSERT INTO TblDocumentosCuotas (
						IntEmpresa, IntTransaccion, IntDocumento, IntCuota, DatVencimiento,
						IntPorcentaje, IntValor, IntInteres, IntCapital, IdSeguridad
					)
					SELECT
						IntEmpresa, IntTransaccion, @NuevoIntDocumento, IntCuota, DatVencimiento,
						IntPorcentaje, IntValor, IntInteres, IntCapital, NEWID()
					FROM TblDocumentosCuotas
					WHERE IntEmpresa = @Empresa AND (IntTransaccion = @Transaccion or IntTransaccion = @TransaccionAux) AND IntDocumento = @IntDocumentoTemporal

					------------------------------------------
					-- Copia de Pagos [Pago punto de venta]
					------------------------------------------
					INSERT INTO TblDocumentosPago (
						IdSeguridad, IntEmpresa, IntTransaccion, IntDocumento, IntForPago, StrDocref,
						IdRegistro, StrBanco, StrTransref, IntDenominacion, IntCant, IntPuntos,
						IntValorUni, IntValor, StrObservaciones
					)
					SELECT
						NEWID(), IntEmpresa, IntTransaccion, @NuevoIntDocumento, IntForPago, StrDocref,
						IdRegistro, StrBanco, StrTransref, IntDenominacion, IntCant, IntPuntos,
						IntValorUni, IntValor, StrObservaciones
					FROM TblDocumentosPago
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal;

					-----------------------------------------------------------
					-- Copia de DocPagos [Encabezado Documentos de pago]
					------------------------------------------------------------
					INSERT INTO dbo.TblDocPagos(
						IdSeguridad,IntEmpresa, IntTipoRecibo
						,IntRecibo ,DatFecha ,StrTercero ,IntVinculado ,StrVendedor
						,StrMoneda ,IntRecibido ,StrObservaciones ,IntEstado ,IntAno
						,IntPeriodo ,DatFechaPago ,IntPosFechado ,StrBeneficiario ,IntPago
						,IntDiferencia ,IntExportado ,StrCopia ,DatFechaGra ,StrUsuarioGra
						,IntCaja ,Impresiones ,IntActivacion ,StrParametroDoc 
						,IntGestion)
					SELECT 
						NEWID(),IntEmpresa, IntTipoRecibo
						,@NuevoIntDocumento ,DatFecha ,StrTercero ,IntVinculado ,StrVendedor
						,StrMoneda ,IntRecibido ,StrObservaciones ,IntEstado ,IntAno
						,IntPeriodo ,DatFechaPago ,IntPosFechado ,StrBeneficiario ,IntPago
						,IntDiferencia ,IntExportado ,StrCopia ,DatFechaGra ,StrUsuarioGra
						,IntCaja ,Impresiones ,IntActivacion ,StrParametroDoc 
						,IntGestion
					FROM TblDocPagos
					WHERE IntEmpresa = @Empresa AND (IntTipoRecibo = @TransaccionPago or IntTipoRecibo = @Transaccion) AND IntRecibo = @IntDocumentoTemporal;
					
					-----------------------------------------------
					--Detalle Pago [Detalles Documentos de pago]
					-----------------------------------------------
					INSERT INTO dbo.TblDetallePagos(
						IdSeguridad, IntEmpresa, IntTipoRecibo
						,IntRecibo, IntRegistro, IntTransaccion, IntDocumento
						,IntCuota, StrConcepto, StrGrupo, StrTipoCartera
						,IntPago, IntGrupo, IntDocRef, StrTercero
						,StrTercero2, IntNaturaleza, StrCuentaNIIF
						,StrCuentaPCGA, IntBase, IntBase2, StrSucursal
						,StrCCosto, StrSubCCosto, StrDetalle
					)
					SELECT 
						NEWID(), IntEmpresa, IntTipoRecibo
						,@NuevoIntDocumento, IntRegistro, IntTransaccion, IntDocumento
						,IntCuota, StrConcepto, StrGrupo, StrTipoCartera
						,IntPago, IntGrupo, IntDocRef, StrTercero
						,StrTercero2, IntNaturaleza, StrCuentaNIIF
						,StrCuentaPCGA, IntBase, IntBase2, StrSucursal
						,StrCCosto, StrSubCCosto, StrDetalle
					FROM dbo.TblDetallePagos
					  WHERE IntEmpresa = @Empresa AND (IntTipoRecibo = @TransaccionPago or IntTipoRecibo = @Transaccion) AND IntRecibo = @IntDocumentoTemporal;

					--------------------------------------------------------------
					-- Copia de DocPagos [Movimiento del banco Documentos de pago]
					---------------------------------------------------------------
					INSERT INTO dbo.TblForPagos
						(IdSeguridad ,IntEmpresa ,IntTipoRecibo ,IntRecibo ,IntRegistro
						,IntForPago ,StrBanco ,StrDocumento ,IntValor ,IntSaldo
						,IntConciliado ,IntNaturaleza ,StrCaja ,IntTurno)
					 SELECT 		
						NEWID() ,IntEmpresa ,IntTipoRecibo ,@NuevoIntDocumento ,IntRegistro
						,IntForPago ,StrBanco ,StrDocumento ,IntValor ,IntSaldo
						,IntConciliado ,IntNaturaleza ,StrCaja ,IntTurno 
					 FROM TblForPagos
					 WHERE IntEmpresa = @Empresa AND (IntTipoRecibo = @TransaccionPago or IntTipoRecibo = @Transaccion) AND IntRecibo = @IntDocumentoTemporal;
					  --------------------------
					-- Documento Electronico
					--------------------------
					--Si el Documento es electronico, debe crear el documento
					   IF (@DocumentoElectronico = 1)
							BEGIN
								INSERT INTO TblFacturaE
								(
									IdSeguridad,
									IntProceso,
									IntEstado,
									IntEstadoFacturaE,
									IntTransaccion,
									IntDocumento,
									IntEmpresa,
									IntVersionFe,
									IntEnviar
								)
								VALUES 
								(
									@IdSeguridad,
									0,
									0,
									0,
									@Transaccion,
									@NuevoIntDocumento,
									@Empresa,
									2,  -- Versión de la DIAN
									1
								);
							END	
		 
					--------------------------
					-- Limpieza datos temporales
					--------------------------
					DELETE FROM TblDetalleDocumentos
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal;

					DELETE FROM TblDocumentosPago
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal;

					DELETE TblDocumentos        
					WHERE IntEmpresa = @Empresa AND (IntTransaccion = @Transaccion or IntTransaccion = @TransaccionAux ) AND IntDocumento = @IntDocumentoTemporal;

					DELETE TblDocPagos        
					WHERE IntEmpresa = @Empresa AND (IntTipoRecibo = @TransaccionPago or IntTipoRecibo = @Transaccion) AND IntRecibo = @IntDocumentoTemporal;

					DELETE TblForPagos        
					WHERE IntEmpresa = @Empresa AND (IntTipoRecibo = @TransaccionPago or IntTipoRecibo = @Transaccion) AND IntRecibo = @IntDocumentoTemporal;

				END TRY
				BEGIN CATCH
					DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
					RAISERROR(@ErrorMsg, 16, 1);
				END CATCH
			END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

        /// <summary>
		/// Procedimiento almacenado sp_AgregarSecundariosDeEnsambleADetalle (POS WEB)
		/// </summary>
		/// <param name="auth"></param>
        public static void sp_AgregarSecundariosDeEnsambleADetalle(ObjAutenticacion auth)
        {
            string Sql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            //Elimina el SP 
            Sql = @"IF OBJECT_ID('dbo.sp_AgregarSecundariosDeEnsambleADetalle', 'P') IS NOT NULL
                BEGIN
					DROP PROCEDURE dbo.sp_AgregarSecundariosDeEnsambleADetalle;
				END";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

            //Crear el SP
            Sql = @"CREATE PROCEDURE [dbo].[sp_AgregarSecundariosDeEnsambleADetalle]
                (
                    @IntEmpresa           SMALLINT,
                    @IntTransaccion       VARCHAR(50),
                    @IntDocumento         INT,
                    @IdEnsamble           UNIQUEIDENTIFIER,           -- Id del ensamble (para IdProductoPpal)
                    @StrProductoPPal      VARCHAR(50),

                    @PXFactor             BIT = 0,
                    @PIntBaseProd         NUMERIC(17,5) = 0,
                    @PIntCantidadProducto NUMERIC(17,8) = 1,
                    @PTipoEnsamble        INT = 0,
                    @StrBodegaDefault     VARCHAR(50) = '0',

                    @StrLote              VARCHAR(50) = '0',
                    @StrTalla             VARCHAR(50) = '0',
                    @StrColor             VARCHAR(50) = '0',
                    @StrSucursal          VARCHAR(50)= '0',
                    @StrCCosto            VARCHAR(50)= '0',
                    @StrSubCCosto         VARCHAR(50)= '0',
                    @StrTercero           VARCHAR(50),
                    @StrVinculado         VARCHAR(50),
                    @StrVendedor          VARCHAR(50),
                    @StrUbicacion         VARCHAR(50) = '',

                    @IntImpresion         SMALLINT = 0,
                    @IntGratis            BIT = 1,
                    @IntBienCubierto      SMALLINT = 0,
                    @IntRegistroTransporte BIT = 0,

                    @IntAno               INT = NULL,
                    @IntPeriodo           INT = NULL,

                    @SaldoXLote           BIT = 1,
                    @SaldoXTalla          BIT = 1,
                    @SaldoXColor          BIT = 1,
                    @SaldoXUbicacion      BIT = 0,
                    @PXBodega             BIT = 1,
                    @BodegasVisibles      BIT = 0,

                    @IncluirIntermedios   BIT = 0       -- 0: solo hojas; 1: hojas + intermedios
                )
                AS
                BEGIN
                    SET NOCOUNT ON;

                    IF @IntAno IS NULL     SET @IntAno = YEAR(GETDATE());
                    IF @IntPeriodo IS NULL SET @IntPeriodo = MONTH(GETDATE());

                    -- Políticas por transacción
                    DECLARE @IntLotexVencimiento BIT     = 0;
                    DECLARE @ControlExistencias   TINYINT = 0;  -- 0=sin, 1=advierte, 2=bloquea
                    DECLARE @PEnsambleXBodega     BIT     = 0;

                    SELECT
                        @IntLotexVencimiento = ISNULL(t.IntLotexVencimiento, 0),
                        @ControlExistencias   = CONVERT(TINYINT, ISNULL(t.IntControlExistencias, 0)),
                        @PEnsambleXBodega     = ISNULL(t.IntEnsamblexBodega, 0)
                    FROM dbo.TblTransacciones AS t
                    WHERE t.IntIdTransaccion = @IntTransaccion
                      AND t.IntEmpresa       = @IntEmpresa;

                    BEGIN TRY
                        BEGIN TRAN;

                        --------------------------------------------------------------------------------
                        -- BOM MULTINIVEL con prevención de ciclos
                        --------------------------------------------------------------------------------
                        ;WITH Bom AS
                        (
                            -- ANCLA: componentes directos del principal (solo vigentes en TblProductos)
                            SELECT
                                e.StrProductoPPal,
                                e.StrProductoSecundario,
                                e.IntCantidad                                 AS CantidadBase,
                                e.StrBodega                                    AS BodegaEnsamble,
                                e.StrDetalle                                   AS Detalle,
                                e.IntTipo                                      AS TipoComp,
                                e.StrUnidad                                    AS UnidadComp,
                                e.IdSeguridad                                  AS IdSegEnsamble,
                                e.IntOrden, e.IntId,
                                CAST(CASE WHEN @PXFactor = 1
                                          THEN e.IntCantidad / 100.0 * @PIntBaseProd
                                          ELSE e.IntCantidad
                                     END AS NUMERIC(38,10))                    AS FactorEslabon,
                                CAST(CASE WHEN @PXFactor = 1
                                          THEN e.IntCantidad / 100.0 * @PIntBaseProd
                                          ELSE e.IntCantidad
                                     END AS NUMERIC(38,10))                    AS FactorAcumulado,
                                1                                              AS Nivel,
                                CAST('>' + e.StrProductoPPal + '>' + e.StrProductoSecundario + '>' AS NVARCHAR(MAX)) AS Path
                            FROM dbo.TblEnsamble e
                            INNER JOIN dbo.TblProductos p
                                ON p.StrIdProducto = e.StrProductoSecundario
                               AND p.IntVigente    = 1
                            WHERE e.IntEmpresa = @IntEmpresa
                              AND e.StrProductoPPal = @StrProductoPPal
                              AND (@PTipoEnsamble = 0 OR e.IntTipo = @PTipoEnsamble)

                            UNION ALL

                            -- RECURSIVO: explota secundarios que también sean ensamble (solo vigentes)
                            SELECT
                                e2.StrProductoPPal,
                                e2.StrProductoSecundario,
                                e2.IntCantidad,
                                e2.StrBodega,
                                e2.StrDetalle,
                                e2.IntTipo,
                                e2.StrUnidad,
                                e2.IdSeguridad,
                                e2.IntOrden, e2.IntId,
                                CAST(CASE WHEN @PXFactor = 1
                                          THEN e2.IntCantidad / 100.0 * @PIntBaseProd
                                          ELSE e2.IntCantidad
                                     END AS NUMERIC(38,10))                                    AS FactorEslabon,
                                CAST(b.FactorAcumulado *
                                     (CASE WHEN @PXFactor = 1
                                           THEN e2.IntCantidad / 100.0 * @PIntBaseProd
                                           ELSE e2.IntCantidad
                                      END) AS NUMERIC(38,10))                                   AS FactorAcumulado,
                                b.Nivel + 1                                                    AS Nivel,
                                CAST(b.Path + e2.StrProductoSecundario + '>' AS NVARCHAR(MAX)) AS Path
                            FROM dbo.TblEnsamble e2
                            INNER JOIN Bom b
                                ON b.StrProductoSecundario = e2.StrProductoPPal
                            INNER JOIN dbo.TblProductos p2
                                ON p2.StrIdProducto = e2.StrProductoSecundario
                               AND p2.IntVigente    = 1
                            WHERE e2.IntEmpresa = @IntEmpresa
                              AND (@PTipoEnsamble = 0 OR e2.IntTipo = @PTipoEnsamble)
                              -- Evita ciclos
                              AND CHARINDEX('>' + e2.StrProductoSecundario + '>', b.Path) = 0
                              -- Tope de seguridad adicional
                              AND b.Nivel < 30
                        ),
                        Hijos AS
                        (
                            SELECT DISTINCT StrProductoPPal
                            FROM dbo.TblEnsamble
                            WHERE IntEmpresa = @IntEmpresa
                        ),
                        Calculado AS
                        (
                            SELECT
                                b.StrProductoSecundario,
                                b.CantidadBase,
                                b.BodegaEnsamble,
                                b.Detalle,
                                b.TipoComp,
                                b.UnidadComp,
                                b.IdSegEnsamble,
                                b.IntOrden, b.IntId,
                                CAST(b.FactorAcumulado * @PIntCantidadProducto AS NUMERIC(17,8)) AS IntCantidadCalc,
                                CASE WHEN @PEnsambleXBodega = 1 THEN b.BodegaEnsamble ELSE @StrBodegaDefault END AS BodegaEfectiva,
                                b.Nivel,
                                CASE WHEN EXISTS (SELECT 1 FROM Hijos h WHERE h.StrProductoPPal = b.StrProductoSecundario)
                                     THEN 0 ELSE 1 END AS EsHoja
                            FROM Bom b
                        ),
                        Seleccion AS
                        (
                            SELECT *
                            FROM Calculado c
                            WHERE (@IncluirIntermedios = 1) OR (c.EsHoja = 1)
                        ),
                        LoteElegido AS
                        (
                            SELECT s.*,
                                   CAST(CASE WHEN @IntLotexVencimiento = 1 THEN ISNULL(L.StrLote,  @StrLote)  ELSE @StrLote  END AS VARCHAR(50)) AS LoteSel,
                                   CAST(CASE WHEN @IntLotexVencimiento = 1 THEN ISNULL(L.StrTalla, @StrTalla) ELSE @StrTalla END AS VARCHAR(50)) AS TallaSel,
                                   CAST(CASE WHEN @IntLotexVencimiento = 1 THEN ISNULL(L.StrColor, @StrColor) ELSE @StrColor END AS VARCHAR(50)) AS ColorSel
                            FROM Seleccion s
                            OUTER APPLY (
                                SELECT TOP (1) Q.StrLote, Q.StrTalla, Q.StrColor
                                FROM dbo.QrySaldosInvCant AS Q
                                INNER JOIN dbo.TblLotes AS TL
                                    ON  Q.StrProducto = TL.StrProducto
                                    AND Q.StrLote     = TL.StrLote
                                    AND Q.StrTalla    = TL.StrTalla
                                    AND Q.StrColor    = TL.StrColor
                                WHERE Q.IntEmpresa     = @IntEmpresa
                                  AND Q.IntAno         = @IntAno
                                  AND Q.IntPeriodo     = @IntPeriodo
                                  AND Q.StrProducto    = s.StrProductoSecundario
                                  AND (@PXBodega = 0 OR Q.IntBodega = s.BodegaEfectiva)
                                  AND Q.IntCantidadFinal > 0
                                ORDER BY CASE WHEN Q.IntCantidadFinal >= s.IntCantidadCalc THEN 0 ELSE 1 END,
                                         TL.DatVencimiento ASC
                            ) AS L
                        ),
                        ConSaldo AS
                        (
                            SELECT le.*,
                                   ISNULL((
                                      SELECT SUM(Q2.IntCantidadFinal)
                                      FROM dbo.QrySaldosInvCant AS Q2
                                      WHERE Q2.IntEmpresa   = @IntEmpresa
                                        AND Q2.IntAno       = @IntAno
                                        AND Q2.IntPeriodo   = @IntPeriodo
                                        AND Q2.StrProducto  = le.StrProductoSecundario
                                        AND (@PXBodega    = 0 OR Q2.IntBodega = le.BodegaEfectiva)
                                        AND (@SaldoXLote  = 0 OR Q2.StrLote   = le.LoteSel)
                                        AND (@SaldoXTalla = 0 OR Q2.StrTalla  = le.TallaSel)
                                        AND (@SaldoXColor = 0 OR Q2.StrColor  = le.ColorSel)
                                        AND (@SaldoXUbicacion = 0 OR Q2.StrUbicacion = @StrUbicacion)
                                        AND (@BodegasVisibles = 0 OR (@PXBodega = 0 AND Q2.IntBodega IN (
                                              SELECT b.IntIdBodega FROM dbo.TblBodegas b WHERE b.IntVisibleEnConsulta = 1
                                        )))
                                   ), 0) AS SaldoDisp
                            FROM LoteElegido le
                        )
                        SELECT *
                        INTO #ConSaldo
                        FROM ConSaldo
                        OPTION (MAXRECURSION 0);

                        --------------------------------------------------------------------------------
                        -- Validación de existencias: BLOQUEA cuando @ControlExistencias = 2
                        --------------------------------------------------------------------------------
                  IF @ControlExistencias IN (1,2)
						BEGIN
							IF EXISTS (SELECT 1 FROM #ConSaldo WHERE SaldoDisp < IntCantidadCalc)
							BEGIN
								DECLARE @Msg NVARCHAR(MAX);

								SELECT @Msg =
								STUFF((
									SELECT CHAR(10) +
										   N'  • Producto=' + ISNULL(CONVERT(NVARCHAR(200), cs.StrProductoSecundario), N'(null)') +
										   N' | Bod='      + ISNULL(CONVERT(NVARCHAR(50),  cs.BodegaEfectiva),   N'(null)') +
										   N' | Lote='     + ISNULL(CONVERT(NVARCHAR(100), cs.LoteSel),          N'(null)') +
										   N' | Talla='    + ISNULL(CONVERT(NVARCHAR(50),  cs.TallaSel),         N'(null)') +
										   N' | Color='    + ISNULL(CONVERT(NVARCHAR(50),  cs.ColorSel),         N'(null)') +
										   N' | Req='      + CONVERT(NVARCHAR(40), cs.IntCantidadCalc) +
										   N' | Saldo='    + CONVERT(NVARCHAR(40), cs.SaldoDisp)
									FROM #ConSaldo cs
									WHERE cs.SaldoDisp < cs.IntCantidadCalc
									ORDER BY cs.StrProductoSecundario, cs.BodegaEfectiva, cs.LoteSel, cs.TallaSel, cs.ColorSel
									FOR XML PATH(''), TYPE
								).value('.', 'NVARCHAR(MAX)'), 1, 1, N'');

								SET @Msg =
									CASE WHEN @ControlExistencias = 2
										 THEN N'Saldo inexistente en componentes del ensamble de '
										 ELSE N'Advertencia: saldo insuficiente en componentes del ensamble de '
									END
									+ CONVERT(NVARCHAR(200), @StrProductoPPal) + N':' + CHAR(10)
									+ ISNULL(@Msg, N'');

								IF @ControlExistencias = 2
								BEGIN
									-- BLOQUEA
									DROP TABLE #ConSaldo;
									THROW 51001, @Msg, 1;
								END
								ELSE
								BEGIN
									-- ADVIERTE (no bloquea): emitir el mensaje en trozos por el límite de RAISERROR
									DECLARE @chunk NVARCHAR(1024);
									WHILE LEN(@Msg) > 0
									BEGIN
										SET @chunk = SUBSTRING(@Msg, 1, 1024);
										RAISERROR(@chunk, 10, 1) WITH NOWAIT;  -- severidad informativa
										SET @Msg = SUBSTRING(@Msg, 1025, 2147483647);
									END
									-- Continúa el flujo normal (inserta y COMMIT)
								END
							END
						END

                        --------------------------------------------------------------------------------
                        -- Serie base (HHmmssfff) + correlativo por renglón
                        --------------------------------------------------------------------------------
                        DECLARE @SerieBase CHAR(9);
                        SET @SerieBase =
                              RIGHT('0' + CAST(DATEPART(HOUR, SYSDATETIME())   AS VARCHAR(2)), 2)
                            + RIGHT('0' + CAST(DATEPART(MINUTE, SYSDATETIME()) AS VARCHAR(2)), 2)
                            + RIGHT('0' + CAST(DATEPART(SECOND, SYSDATETIME()) AS VARCHAR(2)), 2)
                            + RIGHT('000' + CAST(DATEPART(MILLISECOND, SYSDATETIME()) AS VARCHAR(3)), 3);
							DECLARE @SerieBaseInt INT = CONVERT(INT, @SerieBase);

                        ;WITH ParaInsertar AS
                        (
                            SELECT
                                cs.*,
                                ROW_NUMBER() OVER (
                                    --ORDER BY cs.StrProductoSecundario, cs.BodegaEfectiva, cs.LoteSel, cs.TallaSel, cs.ColorSel, cs.IntOrden, cs.IntId
                                    ORDER BY cs.IntOrden, cs.IntId
                                ) AS rn
                            FROM #ConSaldo cs
                            WHERE (@ControlExistencias IN (0,1,3) OR cs.SaldoDisp >= cs.IntCantidadCalc)
                        )
                        --------------------------------------------------------------------------------
                        -- INSERT en TblDetalleDocumentos
                        --------------------------------------------------------------------------------
                        INSERT INTO dbo.TblDetalleDocumentos
                        (
                            IntEmpresa, IntTransaccion, IntDocumento,
                            StrProducto, StrLote, StrTalla, StrColor, IntBodega,
                            StrSerie, StrSerie1, StrSerie2, StrSerie3,
                            IntCantidadDoc, IntCantidad, StrUnidad, IntFactor,
                            IntValorUnitario, IntValorTotal,
                            IntPorDescuento, IntValorDescuento, IntValorIva, IntVrImpuesto1,
                            IntValorCosto, IntValorUnitarioW, IntDocRefD, IntCostoAgregado,
                            IntReteFte, IntSaldoI, IntVUSaldoI, IntSaldoF, IntVUSaldoF,
                            DatFecha1, DatFecha2,
                            StrSucursal, StrCCosto, StrSubCCosto,
                            StrDescripcion1, StrTercero, StrVinculado, StrVendedor,
                            IntTipo, IntImpresion, IdSeguridad, IntGratis,
                            IntVlrBaseImpto, IntBienCubierto, StrUbicacion, StrActivoFijo,
                            IntRegistroTransporte, IntValorImpPlastico, IntVrImpuesto2, IntPeso,
                            IdProductoPpal
                        )
                        SELECT
                            @IntEmpresa, @IntTransaccion, @IntDocumento,
                            p.StrProductoSecundario,
                            p.LoteSel, p.TallaSel, p.ColorSel,
                            p.BodegaEfectiva,

                            -- Serie = HHmmssfff + correlativo (4 dígitos)
                           -- 9 dígitos numéricos (luego lo CASTeamos a VARCHAR(9) para la columna texto)
							CAST(
								  ( (@SerieBaseInt / 1000) * 1000 )                                 -- HHmmss000
								+ ( ( (@SerieBaseInt % 1000) + (p.rn - 1) ) % 1000 )                 -- miliseg + rn (mod 1000)
								AS VARCHAR(9)
							) AS StrSerie,
                            '' AS StrSerie1, '' AS StrSerie2, '' AS StrSerie3,

                            CAST(p.IntCantidadCalc AS NUMERIC(17,8)) AS IntCantidadDoc,
                            CAST(p.IntCantidadCalc AS NUMERIC(17,8)) AS IntCantidad,
                            p.UnidadComp                                  AS StrUnidad,
                            CAST(CASE WHEN @PXFactor = 1 THEN p.CantidadBase ELSE 1 END AS NUMERIC(17,5)) AS IntFactor,

                            CAST(0 AS NUMERIC(17,5))  AS IntValorUnitario,
                            CAST(0 AS NUMERIC(20,5))  AS IntValorTotal,

                            CAST(0 AS NUMERIC(17,10)) AS IntPorDescuento,
                            CAST(0 AS NUMERIC(17,5))  AS IntValorDescuento,
                            CAST(0 AS NUMERIC(17,5))  AS IntValorIva,
                            CAST(0 AS NUMERIC(17,5))  AS IntVrImpuesto1,

                            CAST(0 AS NUMERIC(20,5))  AS IntValorCosto,
                            CAST(0 AS NUMERIC(17,5))  AS IntValorUnitarioW,
                            0                         AS IntDocRefD,
                            CAST(0 AS NUMERIC(17,5))  AS IntCostoAgregado,

                            CAST(0 AS NUMERIC(17,5))  AS IntReteFte,
                            CAST(0 AS NUMERIC(17,5))  AS IntSaldoI,
                            CAST(0 AS NUMERIC(17,5))  AS IntVUSaldoI,
                            CAST(0 AS NUMERIC(17,5))  AS IntSaldoF,
                            CAST(0 AS NUMERIC(17,5))  AS IntVUSaldoF,

                            NULL AS DatFecha1, NULL AS DatFecha2,

                            @StrSucursal, @StrCCosto, @StrSubCCosto,
                            p.Detalle, @StrTercero, @StrVinculado, @StrVendedor,

                            CAST(p.TipoComp AS SMALLINT) AS IntTipo,
                            @IntImpresion,
                            NEWID() AS IdSeguridad,
                            @IntGratis,

                            CAST(0 AS NUMERIC(17,5))  AS IntVlrBaseImpto,
                            @IntBienCubierto,
                            @StrUbicacion,
                            '' AS StrActivoFijo,

                            @IntRegistroTransporte,
                            CAST(0 AS NUMERIC(17,5))  AS IntValorImpPlastico,
                            CAST(0 AS NUMERIC(17,5))  AS IntVrImpuesto2,
                            CAST(0 AS NUMERIC(17,5))  AS IntPeso,

                            @IdEnsamble AS IdProductoPpal
                        FROM ParaInsertar p;

                        -- Compatibilidad SQL Server 2014: eliminar la tabla temporal
                        IF OBJECT_ID('tempdb..#ConSaldo') IS NOT NULL
                            DROP TABLE #ConSaldo;

                        COMMIT;
                    END TRY
                    BEGIN CATCH
                        IF XACT_STATE() <> 0 ROLLBACK;
                        THROW;
                    END CATCH
                END";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
        }


        /// <summary>
		/// Procedimiento almacenado Sp_ObtenerDetalleCertRetencion (POS WEB)
		/// </summary>
		/// <param name="auth"></param>
		public static void Sp_ObtenerDetalleCertRetencion(ObjAutenticacion auth)
        {
            string Sql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            //Elimina el SP 
            Sql = @"IF OBJECT_ID('dbo.Sp_ObtenerDetalleCertRetencion', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_ObtenerDetalleCertRetencion;
				END";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

            //Crear el SP
            Sql = @"CREATE PROCEDURE dbo.Sp_ObtenerDetalleCertRetencion
                    @fecha_inicio datetime,
                    @fecha_final datetime,
                    @cuenta_inicial varchar(50),
                    @cuenta_final varchar(50),
                    @codigo_tercero varchar(50),
                    @modo_contable varchar(10), /*** PCGA o NIIF ***/
                    @CodigoEmpresa int
                AS
                BEGIN
                    SET NOCOUNT ON;

                    DECLARE @nit_dian varchar(20) = '800197268';
                    DECLARE @periodo_cierre int = 13;
                    DECLARE @comprobante_saldos varchar(10) = '0';

                    DECLARE @cuenta_ini varchar(50) = NULLIF(LTRIM(RTRIM(@cuenta_inicial)), '*');
                    DECLARE @cuenta_fin varchar(50) = NULLIF(LTRIM(RTRIM(@cuenta_final)), '*');

                    SET @cuenta_ini = NULLIF(@cuenta_ini, '');
                    SET @cuenta_fin = NULLIF(@cuenta_fin, '');

                    DECLARE @cuenta_ini_len int, @cuenta_fin_len int;
                    IF @cuenta_ini IS NULL SET @cuenta_ini_len = NULL ELSE SET @cuenta_ini_len = LEN(@cuenta_ini);
                    IF @cuenta_fin IS NULL SET @cuenta_fin_len = NULL ELSE SET @cuenta_fin_len = LEN(@cuenta_fin);

                    DECLARE @cuenta_ini_int int, @cuenta_fin_int int;
                    IF @cuenta_ini IS NULL OR @cuenta_ini LIKE '%[^0-9]%'
                        SET @cuenta_ini_int = NULL;
                    ELSE
                        SET @cuenta_ini_int = CONVERT(int, @cuenta_ini);

                    IF @cuenta_fin IS NULL OR @cuenta_fin LIKE '%[^0-9]%'
                        SET @cuenta_fin_int = NULL;
                    ELSE
                        SET @cuenta_fin_int = CONVERT(int, @cuenta_fin);

                    DECLARE @tercero_filtro varchar(50) = NULLIF(LTRIM(RTRIM(@codigo_tercero)), '*');

                    IF (@modo_contable = 'PCGA')
                    BEGIN
                        SELECT d.IntEmpresa AS Empresa, d.StrTercero AS Tercero, SUM((d.IntDebito - d.IntCredito) * -1) AS Valor, SUM(CASE WHEN d.IntDebito = 0 THEN d.IntBase  ELSE -d.IntBase  END) AS Base1, SUM(CASE WHEN d.IntDebito = 0 THEN d.IntBase2 ELSE -d.IntBase2 END) AS Base2, 'PCGA' AS Modo, d.StrCuentaPCGA AS Cuenta, pcga.StrDescripcion AS Descripcion
                        FROM TblConDetalleDocumentos AS d
                        INNER JOIN TblConDocumentos AS doc ON d.StrComprobante = doc.StrComprobante AND d.IntDocumento = doc.IntDocumento
                        INNER JOIN TblPlanContablePCGA AS pcga ON d.StrCuentaPCGA = pcga.StrIdCuenta
                        WHERE
                            d.IntEmpresa = @CodigoEmpresa
                            AND doc.StrComprobante <> @comprobante_saldos
                            AND doc.IntPeriodo < @periodo_cierre
                            AND d.StrTercero <> @nit_dian AND (@tercero_filtro IS NULL OR d.StrTercero = @tercero_filtro)
                            AND d.DatFecha >= @fecha_inicio AND d.DatFecha <= @fecha_final
                            AND (@cuenta_ini_int IS NULL OR (LEFT(d.StrCuentaPCGA, @cuenta_ini_len) NOT LIKE '%[^0-9]%' AND CONVERT(int, LEFT(d.StrCuentaPCGA, @cuenta_ini_len)) >= @cuenta_ini_int))
                            AND (@cuenta_fin_int IS NULL OR (LEFT(d.StrCuentaPCGA, @cuenta_fin_len) NOT LIKE '%[^0-9]%' AND CONVERT(int, LEFT(d.StrCuentaPCGA, @cuenta_fin_len)) <= @cuenta_fin_int))
                        GROUP BY d.IntEmpresa, d.StrTercero, d.StrCuentaPCGA, pcga.StrDescripcion
                        ORDER BY d.StrTercero, d.StrCuentaPCGA;
                        RETURN;
                    END
                    ELSE IF (@modo_contable = 'NIIF')
                    BEGIN
                        SELECT d.IntEmpresa AS Empresa, d.StrTercero AS Tercero, SUM((d.IntDebito - d.IntCredito) * -1) AS Valor, SUM(CASE WHEN d.IntDebito = 0 THEN d.IntBase  ELSE -d.IntBase  END) AS Base1, SUM(CASE WHEN d.IntDebito = 0 THEN d.IntBase2 ELSE -d.IntBase2 END) AS Base2, 'NIIF' AS Modo, d.StrCuentaNIIF AS Cuenta, niif.StrDescripcion AS Descripcion
                        FROM TblConDetalleDocumentos AS d
                        INNER JOIN TblConDocumentos AS doc ON d.StrComprobante = doc.StrComprobante AND d.IntDocumento = doc.IntDocumento
                        INNER JOIN TblPlanContableNIIF AS niif ON d.StrCuentaNIIF = niif.StrIdCuenta
                        WHERE
                            d.IntEmpresa = @CodigoEmpresa
                            AND doc.StrComprobante <> @comprobante_saldos
                            AND doc.IntPeriodo < @periodo_cierre
                            AND d.StrTercero <> @nit_dian AND (@tercero_filtro IS NULL OR d.StrTercero = @tercero_filtro)
                            AND d.DatFecha >= @fecha_inicio
                            AND d.DatFecha <= @fecha_final
                            AND (@cuenta_ini_int IS NULL OR (LEFT(d.StrCuentaNIIF, @cuenta_ini_len) NOT LIKE '%[^0-9]%' AND CONVERT(int, LEFT(d.StrCuentaNIIF, @cuenta_ini_len)) >= @cuenta_ini_int))
                            AND (@cuenta_fin_int IS NULL OR (LEFT(d.StrCuentaNIIF, @cuenta_fin_len) NOT LIKE '%[^0-9]%' AND CONVERT(int, LEFT(d.StrCuentaNIIF, @cuenta_fin_len)) <= @cuenta_fin_int))
                        GROUP BY d.IntEmpresa, d.StrTercero, d.StrCuentaNIIF, niif.StrDescripcion
                        ORDER BY d.StrTercero, d.StrCuentaNIIF;
                        RETURN;
                    END
                END";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
        }


        /// <summary>
		/// Procedimiento almacenado Sp_ProcesarDatosOutbox (POS WEB)
        /// Este proceso es para el trabajo en modo desconectado, mediante el cual, se realiza la gestión de datos en las diferentes tablas del sistema.
		/// </summary>
		/// <param name="auth"></param>
        public static void Sp_ProcesarDatosOutbox(ObjAutenticacion auth)
        {
            string Sql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            //Elimina el SP 
            Sql = @"IF OBJECT_ID('dbo.Sp_ProcesarDatosOutbox', 'P') IS NOT NULL
				BEGIN
					DROP PROCEDURE dbo.Sp_ProcesarDatosOutbox;
				END";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

            //Crear el SP
            Sql = @"/*
                ALTER DATABASE PRUEBA_OUTBOX SET COMPATIBILITY_LEVEL = 130; -> cambio en nivel de compatibilidad para uso de JSON nativo con OPENJSON y JSON_VALUE 2016

                LISTADOS Y VARIABLES
                *** CÓDIGOS PROCESOS: según campo IntTipoEvento:
                      (1)POST (INSERT: IdSeguridad = IdSeguridadRegistro)
                      (2)PUT (UPDATE por IdSeguridad = IdSeguridadRegistro)
                      (3)DELETE (DELETE por IdSeguridad = IdSeguridadRegistro)
                *** CÓDIGOS ESTADOS: (0)Pendiente - (-1)Error - (1)En Proceso - (2)OK
                *** @CantLote: cantidad de registros a procesar por lote (por defecto 200)
                *** @SchemaName: esquema de las tablas destino (por defecto 'dbo')

                CONSIDERACIONES
                *** Consulta los registros con IntEstadoRegistro = 0 para procesarlos
                *** Actualiza los registros a 1 (en proceso) antes del cursor para evitar dobles procesos.
                *** Al finalizar el proceso actualiza el estado de cada registro (2)OK, (-1)Error y almacena cualquier novedad en caso de ser necesario.
                *** Repite hasta que no haya más registros IntEstadoRegistro = 0
                */
                ALTER PROCEDURE dbo.Sp_ProcesarDatosOutbox
                  @CantLote int = 200,
                  @SchemaName sysname = N'dbo'
                AS
                BEGIN
                  SET NOCOUNT ON;
                  SET XACT_ABORT OFF;

                  DECLARE @Round int = 0;

                  DECLARE @FechaActual datetime2(3) = SYSUTCDATETIME();

                  /*Reserva un lote de datos (marca con estado en-proceso) para evitar procesamientos duplicados*/
                  DECLARE @EnProceso TABLE (IdSeguridad uniqueidentifier PRIMARY KEY);

                  ;WITH Lote AS (
                    SELECT TOP (@CantLote) *
                    FROM dbo.TblOutBox WITH (ROWLOCK, READPAST, UPDLOCK)
                    WHERE IntEstadoRegistro = 0
                    ORDER BY DatFechaRegistro, IdSeguridad
                  )
                  UPDATE Lote
                     SET IntEstadoRegistro = 1,
                         DatFechaSync      = @FechaActual,
                         StrLog = ISNULL(StrLog,'') + CONCAT(@FechaActual, ' | INICIO | Lote en PROCESO', CHAR(13), CHAR(10))
                  OUTPUT inserted.IdSeguridad INTO @EnProceso;

                  /*Define el cursor solo para el lote marcado con estado 1 (En proceso)*/
                  DECLARE @IdOutbox uniqueidentifier,
                          @Tipo smallint,
                          @Tabla varchar(100),
                          @Nivel smallint,
                          @IdSeguridadRegistro uniqueidentifier,
                          @Json nvarchar(max),
                          @Origen varchar(50),
                          @FechaReg datetime,
                          @Log varchar(max);

                  DECLARE curOutbox CURSOR FAST_FORWARD FOR
                    SELECT IdSeguridad, IntTipoEvento, StrTabla, IntNivelTabla,
                           IdSeguridadRegistro, CAST(StrDatosTabla AS nvarchar(max)),
                           StrOrigen, DatFechaRegistro, StrLog
                    FROM dbo.TblOutBox
                    WHERE IdSeguridad IN (SELECT IdSeguridad FROM @EnProceso)
                    ORDER BY DatFechaRegistro, IdSeguridad;

                  OPEN curOutbox;
                  FETCH NEXT FROM curOutbox INTO @IdOutbox, @Tipo, @Tabla, @Nivel, @IdSeguridadRegistro, @Json, @Origen, @FechaReg, @Log;

                  WHILE @@FETCH_STATUS = 0
                  BEGIN
                    BEGIN TRY
                      DECLARE @TablaDestino nvarchar(258) = QUOTENAME(@SchemaName) + N'.' + QUOTENAME(@Tabla);
                      DECLARE @ColsInsert   nvarchar(max) = N'';
                      DECLARE @ValsInsert   nvarchar(max) = N'';
                      DECLARE @SetUpdate    nvarchar(max) = N'';
                      DECLARE @TieneCols    bit;
                      DECLARE @sql          nvarchar(max) = N'';
                      DECLARE @params       nvarchar(max) = N'@pIdSeguridadRegistro uniqueidentifier, @pJson nvarchar(max)';

                      IF @Tipo NOT IN (1,2,3)
                        THROW 51000, 'IntTipoEvento inválido (1:POST - 2:PUT - 3:DELETE).', 1;

                        /*Valida la existencia de la tabla de origen*/
                      IF NOT EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
                                     WHERE s.name=@SchemaName AND t.name=@Tabla)
                        THROW 51001, 'La tabla de destino no existe.', 1;

                        /* Valida la existencia del campo IdSeguridad en la tabla de destino */
                      IF NOT EXISTS (SELECT 1 FROM sys.columns c
                                     JOIN sys.tables t ON t.object_id=c.object_id
                                     JOIN sys.schemas s ON s.schema_id=t.schema_id
                                     WHERE s.name=@SchemaName AND t.name=@Tabla AND c.name='IdSeguridad')
                        THROW 51002, 'La tabla de destino no contiene el campo IdSeguridad.', 1;

                      /*Construye dinámicamente el WITH de OPENJSON*/
                      DECLARE @meta TABLE (
                        ColName    sysname,
                        TypeName   sysname,
                        max_length int,
                        precision  int,
                        scale      int
                      );

                      INSERT INTO @meta
                      SELECT c.name, ty.name, c.max_length, c.precision, c.scale
                      FROM sys.columns c
                      JOIN sys.tables t  ON t.object_id=c.object_id
                      JOIN sys.schemas s ON s.schema_id=t.schema_id
                      JOIN sys.types  ty ON ty.user_type_id=c.user_type_id
                      WHERE s.name=@SchemaName AND t.name=@Tabla AND c.name<>'IdSeguridad';

                      SELECT @TieneCols = CASE WHEN EXISTS(SELECT 1 FROM @meta) THEN 1 ELSE 0 END;

                      /*Construye las expresiones por columna*/
                      IF @TieneCols = 1
                      BEGIN
                        ;WITH x AS (
                          SELECT
                            m.ColName,
                            m.TypeName,
                            m.max_length,
                            m.precision,
                            m.scale,
                            CASE
                              WHEN m.ColName LIKE 'Str%' THEN SUBSTRING(m.ColName,4,4000)
                              WHEN m.ColName LIKE 'Int%' THEN SUBSTRING(m.ColName,4,4000)
                              WHEN m.ColName LIKE 'Dat%' THEN SUBSTRING(m.ColName,4,4000)
                              WHEN m.ColName LIKE 'Dec%' THEN SUBSTRING(m.ColName,4,4000)
                              WHEN m.ColName LIKE 'Bit%' THEN SUBSTRING(m.ColName,4,4000)
                              WHEN m.ColName LIKE 'Id%'  THEN SUBSTRING(m.ColName,3,4000)
                              ELSE m.ColName
                            END AS KeyNoPref
                          FROM @meta m
                        ),
                        expr_raw AS (
                        /* Tipos de datos de los campos */
                          SELECT
                            ColName,
                            CASE
                              WHEN TypeName IN ('varchar','char')
                                THEN 'TRY_CONVERT(' + TypeName + '(' + CASE WHEN max_length<0 THEN 'max' ELSE CONVERT(varchar(10),max_length) END + '), COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('nvarchar','nchar')
                                THEN 'TRY_CONVERT(' + TypeName + '(' + CASE WHEN max_length<0 THEN 'max' ELSE CONVERT(varchar(10),max_length/2) END + '), COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('varbinary')
                                THEN 'TRY_CONVERT(varbinary(' + CASE WHEN max_length<0 THEN 'max' ELSE CONVERT(varchar(10),max_length) END + '), COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('decimal','numeric')
                                THEN 'TRY_CONVERT(' + TypeName + '(' + CONVERT(varchar(10),precision) + ',' + CONVERT(varchar(10),scale) + '), COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('int','bigint','smallint','tinyint','float','real')
                                THEN 'TRY_CONVERT(' + TypeName + ', COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('datetime','datetime2','smalldatetime','date','time')
                                THEN 'TRY_CONVERT(' + CASE WHEN TypeName='datetime' THEN 'datetime' WHEN TypeName='smalldatetime' THEN 'smalldatetime' WHEN TypeName='date' THEN 'date' WHEN TypeName='time' THEN 'time' ELSE 'datetime2(3)' END +
                                     ', COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('uniqueidentifier')
                                THEN 'TRY_CONVERT(uniqueidentifier, COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              WHEN TypeName IN ('bit')
                                THEN 'TRY_CONVERT(bit, COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                              ELSE
                                'TRY_CONVERT(' + TypeName + ', COALESCE(JSON_VALUE(@pJson, ''$.' + KeyNoPref + '''), JSON_VALUE(@pJson, ''$.' + ColName + ''')))'
                            END AS Expr
                          FROM x
                        ),
                        expr AS (
                          SELECT ColName, Expr,
                                 ROW_NUMBER() OVER (PARTITION BY ColName ORDER BY ColName) AS rn
                          FROM expr_raw
                        )
                        SELECT
                          @ColsInsert =
                            STUFF((SELECT ', '+QUOTENAME(ColName)
                                   FROM expr WHERE rn = 1
                                   FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,''),
                          @ValsInsert =
                            STUFF((SELECT ', '+Expr
                                   FROM expr WHERE rn = 1
                                   FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,''),
                          @SetUpdate =
                            STUFF((SELECT ', '+'T.'+QUOTENAME(ColName)+' = COALESCE('+Expr+', T.'+QUOTENAME(ColName)+')'
                                   FROM expr WHERE rn = 1
                                   FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,'');
                      END

                     /*Ejecuta los procesos según el campo IntTipoEvento*/
                      IF @Tipo = 1
                      /*POST: Inserta datos; los demás datos son tomados desde el campo StrDatosTabla (json)*/
                      BEGIN
                        IF @TieneCols = 1 AND LEN(@ColsInsert) > 0 AND LEN(@ValsInsert) > 0
                          SET @sql = N'INSERT INTO ' + @TablaDestino + N' (IdSeguridad, ' + @ColsInsert + N') ' + N'SELECT @pIdSeguridadRegistro, ' + @ValsInsert + N';';
                        ELSE
                          SET @sql = N'INSERT INTO ' + @TablaDestino + N' (IdSeguridad) VALUES (@pIdSeguridadRegistro);';
                      END
                      ELSE IF @Tipo = 2
                      /*PUT: Actualiza por IdSeguridad = @pIdSeguridadRegistro*/
                      BEGIN
                        IF @TieneCols = 1 AND LEN(@SetUpdate) > 0
                          SET @sql = N'UPDATE T SET ' + @SetUpdate + N'
                                      FROM ' + @TablaDestino + N' AS T
                                      WHERE T.IdSeguridad = @pIdSeguridadRegistro;';
                        ELSE
                          SET @sql = N'/* PUT sin columnas: no-op */ SELECT 1;';
                      END
                      ELSE IF @Tipo = 3
                      /*DELETE: Elimina por IdSeguridad*/
                      BEGIN
                        SET @sql = N'DELETE FROM ' + @TablaDestino + N' WHERE IdSeguridad = @pIdSeguridadRegistro;';
                      END

                      /*Ejecuta los procesos y registra los resultados*/
                      BEGIN TRAN;
                      EXEC sp_executesql @sql, @params,
                           @pIdSeguridadRegistro = @IdSeguridadRegistro,
                           @pJson                = @Json;
                      COMMIT TRAN;

                      UPDATE dbo.TblOutBox
                         SET IntEstadoRegistro = 2,
                             DatFechaSync      = SYSUTCDATETIME(),
                             StrLog = ISNULL(StrLog,'') + CONCAT(SYSUTCDATETIME(),' | OK | Tipo=',@Tipo,' Tabla=',@Tabla,
                                                                 ' IdReg=',CONVERT(varchar(36),@IdSeguridadRegistro), CHAR(13),CHAR(10))
                       WHERE IdSeguridad = @IdOutbox;
                    END TRY
                    BEGIN CATCH
                      IF XACT_STATE() <> 0 ROLLBACK TRAN;

                      DECLARE @Err nvarchar(4000) = CONCAT('ERROR ',ERROR_NUMBER(),' (',ERROR_SEVERITY(),'/',ERROR_STATE(),') ',
                                                           ISNULL(ERROR_PROCEDURE(),''),' L',ERROR_LINE(),': ',ERROR_MESSAGE());
                      UPDATE dbo.TblOutBox
                         SET IntEstadoRegistro = -1,
                             DatFechaSync      = SYSUTCDATETIME(),
                             StrLog = ISNULL(StrLog,'') + CONCAT(
                               SYSUTCDATETIME(),' | ERROR | ', @Err, CHAR(13),CHAR(10),
                               'SQL>> ', LEFT(@sql, 500), CHAR(13),CHAR(10))
                       WHERE IdSeguridad = @IdOutbox;
                    END CATCH;

                    FETCH NEXT FROM curOutbox INTO @IdOutbox, @Tipo, @Tabla, @Nivel, @IdSeguridadRegistro, @Json, @Origen, @FechaReg, @Log;
                  END

                  CLOSE curOutbox;
                  DEALLOCATE curOutbox;
                END
                GO";

            Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
        }


    }
}
