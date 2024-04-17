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
		public static void Sp_Inventario(ObjAutenticacion auth)
		{
			string Sql = "";
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

			// borrar 
			Sql = "drop PROCEDURE Sp_Inventario";
			Cl_Funciones.EjecutaInstruccion(Sql, 1, conexion_sql);

			// creamos la vista para el Sp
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

			// Crear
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
                        talla.StrDescripcion As TallaDescripcion, " + Environment.NewLine;
			Sql += "lotes.IntPrecio as PrecioLote, lotes.IntOrden as OrdenLote, lotes.IntEstado as Estado, color.IntOrden as OrdenColor, talla.IntOrden as OrdenTalla" + Environment.NewLine;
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


	}
}
