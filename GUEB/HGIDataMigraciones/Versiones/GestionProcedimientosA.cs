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
			Sql = "CREATE PROCEDURE [dbo].[Sp_Cartera]		 " + Environment.NewLine;
			Sql += "-- Declaracion de variables para el cursor" + Environment.NewLine;

			Sql += "@periodo varchar(100) = NULL," + Environment.NewLine;
			Sql += "@ano varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_empresa varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_tercero varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_local varchar(100) = NULL,	" + Environment.NewLine;
			Sql += "@tipo_cartera varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_grupo varchar(100) = NULL," + Environment.NewLine;
			Sql += "@codigo_clase varchar(100) = NULL," + Environment.NewLine;
			Sql += "@cuenta_por_cobrar varchar = '*'," + Environment.NewLine;
			Sql += "@cuenta_por_pagar varchar = '*' ," + Environment.NewLine;
			Sql += "@modo_cartera smallint = NULL," + Environment.NewLine;
			Sql += " @codigo_documento int = -1," + Environment.NewLine;
			Sql += " @codigo_transaccion varchar(100)  = NULL," + Environment.NewLine;
			Sql += "@codigo_Vendedor varchar(100) = NULL," + Environment.NewLine;
			Sql += "@sql  varchar(max)= NULL," + Environment.NewLine;
			Sql += "@condicion varchar(Max) = NULL " + Environment.NewLine;

			Sql += "As" + Environment.NewLine;
			Sql += "BEGIN" + Environment.NewLine;

			Sql += "Set NOCOUNT On;" + Environment.NewLine;

			Sql += "IF @periodo <> '*'  " + Environment.NewLine;
			Sql += "BEGIN " + Environment.NewLine;
			Sql += "SET	@periodo  = CONVERT(int, @periodo) " + Environment.NewLine;
			Sql += "SET @condicion  = ' AND QryCartera.IntPeriodo = '+ @periodo " + Environment.NewLine;
			Sql += "END " + Environment.NewLine;

			Sql += "IF @ano <> '*' " + Environment.NewLine;
			Sql += "BEGIN " + Environment.NewLine;
			Sql += "SET	@ano  = CONVERT(int, @ano) " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND QryCartera.IntAno = '+ @ano " + Environment.NewLine;
			Sql += "END " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @codigo_empresa = '*'" + Environment.NewLine;
			Sql += "SET @codigo_empresa  = NULL" + Environment.NewLine;
			Sql += "ELSE" + Environment.NewLine;
			Sql += "SET	@codigo_empresa  = CONVERT(smallint, @codigo_empresa) " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += " IF @codigo_tercero <> '*' " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion +  ' AND TblDocumentos.StrTercero In ('+ @codigo_tercero +')' " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @codigo_local <> '*' " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND TblDocumentos.StrLocal = '+ @codigo_local" + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @tipo_cartera <> '*' " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND QryCartera.StrTipoCartera = '+ @tipo_cartera " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += " IF @codigo_grupo <> '*' " + Environment.NewLine;
			Sql += " SET @condicion  = @condicion +   ' AND QryCartera.StrGrupo = '+ @codigo_grupo " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @cuenta_por_cobrar <> '*' " + Environment.NewLine;
			Sql += "BEGIN " + Environment.NewLine;
			Sql += "SET	@cuenta_por_cobrar  = CONVERT(smallint, @cuenta_por_cobrar) " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion +  ' AND TblTransacciones.IntCxC = '+ @cuenta_por_cobrar  " + Environment.NewLine;
			Sql += "END " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @cuenta_por_pagar <> '*'  " + Environment.NewLine;
			Sql += "BEGIN " + Environment.NewLine;
			Sql += "SET	@cuenta_por_pagar  = CONVERT(smallint, @cuenta_por_pagar) " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND TblTransacciones.IntCxP = '+ @cuenta_por_pagar " + Environment.NewLine;
			Sql += "END " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @codigo_clase <> '*' " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND TblDocumentos.StrClase = ' +@codigo_clase" + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += " IF @codigo_documento <> -1 " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND QryCartera.IntDocumento = '+ CONVERT(varchar, @codigo_documento)" + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @codigo_transaccion <> '*' " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND QryCartera.IntTransaccion = '+''''+@codigo_transaccion+''''" + Environment.NewLine;
			Sql += " " + Environment.NewLine;


			Sql += "If @codigo_vendedor <> '*' " + Environment.NewLine;
			Sql += "SET @condicion  = @condicion + ' AND TblVendedores.StrIdVendedor in ('+@codigo_vendedor +')' " + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "IF @modo_cartera = 0 or @modo_cartera is null" + Environment.NewLine;

			Sql += " set @sql= 'INSERT INTO TmpSp_Cartera  SELECT  QryCartera.IntEmpresa, QryCartera.IntAno, QryCartera.IntPeriodo, QryCartera.IntTransaccion, QryCartera.IntDocumento,  TblDocumentos.StrTercero, QryCartera.IntCuota, QryCartera.DatVencimiento," + Environment.NewLine;
			Sql += "        QryCartera.DatFecha, QryCartera.IntEdadDoc, QryCartera.IntEdadDocDoc,QryCartera.StrGrupo, " + Environment.NewLine;
			Sql += "       QryCartera.IntSaldoI, QryCartera.IntSaldoF, QryCartera.StrTipoCartera, TblDocumentos.IntDocRef, TblDocumentos.StrClase, " + Environment.NewLine;
			Sql += "       QryCartera.IntVrDocumento, QryCartera.IntIngresos, QryCartera.IntPagos, TblDocumentos.StrLocal, TblLocales.StrDescripcion as StrDescripcionLocal, " + Environment.NewLine;
			Sql += "        QryCartera.IntIntereses, TblVendedores.StrIdVendedor " + Environment.NewLine;
			Sql += "   FROM QryCartera " + Environment.NewLine + Environment.NewLine;

			Sql += "   INNER JOIN TblTransacciones On QryCartera.IntEmpresa = TblTransacciones.IntEmpresa And QryCartera.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
			Sql += "   INNER JOIN TblDocumentos On QryCartera.IntEmpresa = TblDocumentos.IntEmpresa And QryCartera.IntTransaccion = TblDocumentos.IntTransaccion And QryCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
			Sql += "   INNER JOIN TblVendedores On TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
			Sql += "   INNER JOIN TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
			Sql += "   INNER JOIN TblLocales On TblDocumentos.StrLocal = TblLocales.StrIdLocal" + Environment.NewLine + Environment.NewLine;

			Sql += "  WHERE (QryCartera.IntEmpresa = '+ @codigo_empresa +' OR '+ @codigo_empresa +' IS NULL)'" + Environment.NewLine;
			Sql += "    +@condicion +" + Environment.NewLine;
			Sql += "    'And (QryCartera.IntSaldoF Is Not NULL)" + Environment.NewLine;
			Sql += "    And (QryCartera.IntSaldoF <> 0)" + Environment.NewLine;
			Sql += "  ORDER BY QryCartera.DatVencimiento'" + Environment.NewLine;
			Sql += " " + Environment.NewLine;

			Sql += "Else If @modo_cartera = 1" + Environment.NewLine;
			Sql += "    set @sql= 'INSERT INTO TmpSp_Cartera SELECT QryCartera.IntEmpresa, QryCartera.IntAno, QryCartera.IntPeriodo, QryCartera.IntTransaccion,QryCartera.IntDocumento, TblDocumentos.StrTercero, ''0'' AS IntCuota,  QryCartera.DatVencimiento," + Environment.NewLine;
			Sql += "       QryCartera.DatFecha, max(QryCartera.IntEdadDoc) as IntEdadDoc , max(QryCartera.IntEdadDocDoc) as IntEdadDocDoc, ''0'' AS StrGrupo," + Environment.NewLine;
			Sql += "       SUM(QryCartera.IntSaldoI) AS IntSaldoI, SUM(QryCartera.IntSaldoF) AS IntSaldoF, ''0'' AS StrTipoCartera,  ''0'' AS IntDocRef, ''0'' AS StrClase, " + Environment.NewLine;
			Sql += "       SUM(QryCartera.IntVrDocumento) AS IntVrDocumento,  SUM(QryCartera.IntIngresos) AS IntIngresos, sum (QryCartera.IntPagos) as IntPagos , TblDocumentos.StrLocal, TblLocales.StrDescripcion AS StrDescripcionLocal, " + Environment.NewLine;
			Sql += "       SUM(QryCartera.IntIntereses) AS IntIntereses,TblVendedores.StrIdVendedor " + Environment.NewLine;
			Sql += "   FROM QryCartera " + Environment.NewLine;
			Sql += "   INNER JOIN TblTransacciones ON QryCartera.IntEmpresa = TblTransacciones.IntEmpresa AND QryCartera.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
			Sql += "   INNER JOIN TblDocumentos ON QryCartera.IntEmpresa = TblDocumentos.IntEmpresa AND QryCartera.IntTransaccion = TblDocumentos.IntTransaccion AND QryCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
			Sql += "   INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
			Sql += "   INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
			Sql += "   INNER JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" + Environment.NewLine + Environment.NewLine;

			Sql += "  WHERE (QryCartera.IntEmpresa = '+ @codigo_empresa +' OR '+ @codigo_empresa +' IS NULL)'" + Environment.NewLine;
			Sql += "      +@condicion + " + Environment.NewLine;
			Sql += "      'AND (QryCartera.IntSaldoF IS NOT NULL)" + Environment.NewLine;
			Sql += "      AND (QryCartera.IntSaldoF <> 0)" + Environment.NewLine + Environment.NewLine;

			Sql += "  GROUP BY QryCartera.IntEmpresa, TblDocumentos.StrTercero, QryCartera.IntDocumento, QryCartera.IntTransaccion," + Environment.NewLine;
			Sql += "      QryCartera.IntAno, QryCartera.IntPeriodo, QryCartera.DatVencimiento," + Environment.NewLine;
			Sql += "     QryCartera.DatFecha, " + Environment.NewLine;
			Sql += "     TblDocumentos.StrLocal, TblLocales.StrDescripcion, TblVendedores.StrIdVendedor" + Environment.NewLine + Environment.NewLine;

			Sql += "  ORDER BY QryCartera.DatVencimiento'" + Environment.NewLine;

			Sql += "DELETE FROM TmpSp_Cartera" + Environment.NewLine;
			Sql += "exec(@sql)" + Environment.NewLine;
			Sql += "Select * From TmpSp_Cartera " + Environment.NewLine;
			Sql += "End" + Environment.NewLine;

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
			Sql = "CREATE PROCEDURE [dbo].[Sp_SaldosProductos]	 " + Environment.NewLine;
			Sql += "-- Declaracion de variables para el cursor" + Environment.NewLine;

			Sql += @"@StrProducto varchar(50) = NULL,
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
					                And IntAno = @IntAno
					                And IntPeriodo = @IntPeriodo
	
                END " + Environment.NewLine;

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
				@TransaccionPago NVARCHAR(50)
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
						IntRegistroTransporte, IntValorImpPlastico, IntVrImpuesto2, IntPeso
					)
					SELECT
						NEWID(), IntEmpresa, IntTransaccion, @NuevoIntDocumento, StrProducto, StrLote,
						StrTalla, StrColor, IntBodega, StrSerie, StrSerie1, StrSerie2, StrSerie3,
						IntCantidadDoc, IntCantidad, StrUnidad, IntFactor, IntValorUnitario, IntValorTotal,
						IntPorDescuento, IntValorDescuento, IntValorIva, IntVrImpuesto1, IntValorCosto,
						IntValorUnitarioW, IntDocRefD, IntCostoAgregado, IntReteFte, IntSaldoI, IntVUSaldoI,
						IntSaldoF, IntVUSaldoF, DatFecha1, DatFecha2, StrSucursal, StrCCosto, StrSubCCosto,
						StrDescripcion1, StrTercero, StrVinculado, StrVendedor, IntTipo, IntImpresion,
						IntGratis, IntVlrBaseImpto, IntBienCubierto, StrUbicacion, StrActivoFijo,
						IntRegistroTransporte, IntValorImpPlastico, IntVrImpuesto2, IntPeso
					FROM TblDetalleDocumentos
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal;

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
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal

					--------------------------
					-- Copia de Pagos
					--------------------------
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

					--------------------------
					-- Copia de DocPagos
					--------------------------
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


					--Detalle Pago
					INSERT INTO [dbo].[TblDetallePagos]    ( [IdSeguridad],      [IntEmpresa]           ,[IntTipoRecibo]           ,[IntRecibo]           ,[IntRegistro]           ,[IntTransaccion]
						   ,[IntDocumento]           ,[IntCuota]           ,[StrConcepto]           ,[StrGrupo]           ,[StrTipoCartera]           ,[IntPago]           ,[IntGrupo]           ,[IntDocRef]
						   ,[StrTercero]           ,[StrTercero2]           ,[IntNaturaleza]           ,[StrCuentaNIIF]           ,[StrCuentaPCGA]           ,[IntBase]           ,[IntBase2]           ,[StrSucursal]
						   ,[StrCCosto]           ,[StrSubCCosto]           ,[StrDetalle]           )
					 SELECT 
						NEWID(), [IntEmpresa]      ,@TransaccionPago      ,@NuevoIntDocumento      ,[IntRegistro]      ,IntTransaccion,      
					       IntDocumento ,[IntCuota]      ,[StrConcepto]      ,[StrGrupo]      ,[StrTipoCartera]      ,[IntPago]      ,[IntGrupo]      ,[IntDocRef]
						  ,[StrTercero]      ,[StrTercero2]      ,[IntNaturaleza]     ,[StrCuentaNIIF]      ,[StrCuentaPCGA]      ,[IntBase]      ,[IntBase2]      ,[StrSucursal]
						  ,[StrCCosto]      ,[StrSubCCosto]      ,[StrDetalle]      
					  FROM [dbo].[TblDetallePagos]
					  WHERE IntEmpresa = @Empresa AND (IntTipoRecibo = @TransaccionPago or IntTipoRecibo = @Transaccion) AND IntRecibo = @IntDocumentoTemporal;

					 --------------------------
					-- Copia de DocPagos
					--------------------------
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
					WHERE IntEmpresa = @Empresa AND IntTransaccion = @Transaccion AND IntDocumento = @IntDocumentoTemporal;

					DELETE TblDocPagos        
					WHERE IntEmpresa = @Empresa AND IntTipoRecibo = @TransaccionPago AND IntRecibo = @IntDocumentoTemporal;

					DELETE TblForPagos        
					WHERE IntEmpresa = @Empresa AND IntTipoRecibo = @Transaccion AND IntRecibo = @IntDocumentoTemporal;

				END TRY
				BEGIN CATCH
					DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
					RAISERROR(@ErrorMsg, 16, 1);
				END CATCH
			END";

			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);
		}

	}
}
