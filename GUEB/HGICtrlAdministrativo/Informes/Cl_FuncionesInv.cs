using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Informes
{
	public class Cl_FuncionesInv
	{
		public void CalcularDiferenciasFisico(byte PDiferencias, bool PSoloFisico1, ModeloAutenticacion auth, TblEmpresas datos_empresa)
		{
			// Public Shared Sub CalcularDiferenciasFisico(ByVal PstrBodega As String, ByVal PstrLineaI As String, ByVal PstrLineaF As String, ByVal PstrGrupoI As String, ByVal PstrGrupoF As String, ByVal PstrTercero As String, ByVal PForma As String, ByVal PstrProductoI As String, ByVal PstrProductoF As String, ByVal PbytDiferencias As Byte)
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);
			string Strsql;
			Strsql = "DELETE  From TblFisicoInf " + Environment.NewLine;
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
			Strsql = "Update TblFisico" + Environment.NewLine;
			Strsql += "Set IntCantidad = IntFisico - IntEntradas + IntSalidas" + Environment.NewLine;
			Strsql += "Where IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			Strsql += "And IntAno = " + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
			Strsql += "And IntPeriodo = " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

			// Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote )" & vbCrLf
			// Strsql += "SELECT " & Cl_VariablesGlobales.auth.App_Parametros.UsuarioCodigoEmpresa & " AS Expr1, TblBodegas.IntIdBodega, TblProductos.StrIdProducto, TblLotes.StrLote" & vbCrLf
			// Strsql += "FROM TblBodegas, TblProductos" & vbCrLf
			// Strsql += "INNER JOIN TblLotes ON TblProductos.StrIdProducto = TblLotes.StrProducto" & vbCrLf
			// Strsql += "WHERE TblProductos.IntKardex = 1" & vbCrLf
			// Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote,StrTalla,StrColor )" + Environment.NewLine;
			Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor" + Environment.NewLine;
			Strsql += "From QrySaldosInv as TblSaldosInv" + Environment.NewLine;
			Strsql += "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
			Strsql += "WHERE TblSaldosInv.IntEmpresa=" + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			Strsql += "And TblSaldosInv.IntAno=" + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
			Strsql += "And TblSaldosInv.IntPeriodo=" + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			Strsql += "And TblProductos.IntKardex = 1" + Environment.NewLine;
			// Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "INSERT INTO TblFisicoInf ( IntEmpresa, IntBodega, StrProducto, StrLote,StrTalla,StrColor )" + Environment.NewLine;
			Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor" + Environment.NewLine;
			Strsql += "From QrySaldosInv as TblSaldosInv" + Environment.NewLine;
			// Strsql += "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			Strsql += "WHERE TblSaldosInv.IntEmpresa=" + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			Strsql += "And TblSaldosInv.IntAno=" + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
			Strsql += "And TblSaldosInv.IntPeriodo=" + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			// Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
			Strsql += "Union " + Environment.NewLine;
			Strsql += "SELECT IntEmpresa, IntBodega, StrProducto,StrLote,StrTalla,StrColor" + Environment.NewLine;
			Strsql += "From TblFisico" + Environment.NewLine;
			Strsql += "WHERE IntEmpresa=" + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			Strsql += "And IntAno=" + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
			Strsql += "And IntPeriodo=" + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			// Strsql += "And TblProductos.IntKardex = 1" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

			// se borra la informacion si tiene solo fisico
			if (PSoloFisico1)
			{
				Strsql = "Delete From TblFisicoInf " + Environment.NewLine;
				Strsql += "Where IntExistencia = 0" + Environment.NewLine;

				Strsql += "And cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote + '-' +  StrTalla + '-' +  StrColor not in(" + Environment.NewLine;
				Strsql += "Select cast(Intempresa as varchar) + '-' +  StrProducto + '-' +  IntBodega + '-' +  StrLote  + '-' +  StrTalla + '-' +  StrColor" + Environment.NewLine;
				Strsql += "From TblFisico" + Environment.NewLine;
				Strsql += "Where IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				Strsql += "And IntAno = " + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
				Strsql += "And IntPeriodo = " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
				Strsql += ")" + Environment.NewLine;

				Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
			}
			// Strsql = "UPDATE TblFisicoInf " & vbCrLf
			// Strsql += "SET TblFisicoInf.InTExistencia = Tblfisico.intcantidad" & vbCrLf
			// Strsql += "From TblFisicoInf INNER JOIN TblFisico ON TblFisicoInf.IntEmpresa = TblFisico.IntEmpresa AND TblFisicoInf.StrProducto = TblFisico.StrProducto AND TblFisicoInf.StrLote = TblFisico.StrLote AND TblFisicoInf.IntBodega = TblFisico.IntBodega" & vbCrLf
			// Strsql += "WHERE TblFisico.IntAno=" & Cl_VariablesGlobales.auth.App_Parametros.UsuarioAnyo & vbCrLf
			// Strsql += "AND TblFisico.IntPeriodo= " & Cl_VariablesGlobales.auth.App_Parametros.UsuarioPeriodo & vbCrLf
			// Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "UPDATE TblFisicoInf " + Environment.NewLine;
			Strsql += "SET TblFisicoInf.InTExistencia = Tblfisico.intcantidad" + Environment.NewLine;
			Strsql += ", TblFisicoInf.IntImprimir = Tblfisico.IntImprimir" + Environment.NewLine;
			Strsql += ", TblFisicoInf.StrObservaciones = Tblfisico.StrObservaciones" + Environment.NewLine;
			Strsql += "From TblFisicoInf INNER JOIN TblFisico ON TblFisicoInf.IntEmpresa = TblFisico.IntEmpresa ";
			Strsql += "AND TblFisicoInf.StrProducto = TblFisico.StrProducto" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.IntBodega = TblFisico.IntBodega" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrLote = TblFisico.StrLote" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrTalla = TblFisico.StrTalla" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrColor = TblFisico.StrColor" + Environment.NewLine;
			Strsql += "WHERE TblFisico.IntEmpresa=" + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			Strsql += "And TblFisico.IntAno=" + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
			Strsql += "AND TblFisico.IntPeriodo= " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

			// Strsql = "UPDATE TblFisicoInf" & vbCrLf
			// Strsql += "SET TblFisicoInf.IntKardex = tblsaldosInv.intcantidadfinal" & vbCrLf
			// Strsql += ",TblFisicoInf.IntCosto = tblsaldosInv.intValorFinal" & vbCrLf
			// Strsql += "From TblFisicoInf " & vbCrLf
			// Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON (TblFisicoInf.IntBodega = TblSaldosInv.IntBodega) AND (TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa) AND (TblFisicoInf.StrProducto = TblSaldosInv.StrProducto) AND (TblFisicoInf.StrLote = TblSaldosInv.StrLote)" & vbCrLf
			// Strsql += "WHERE TblSaldosInv.IntAno=" & Cl_VariablesGlobales.auth.App_Parametros.UsuarioAnyo & vbCrLf
			// Strsql += "And TblSaldosInv.IntPeriodo=" & Cl_VariablesGlobales.auth.App_Parametros.UsuarioPeriodo & vbCrLf
			// Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "UPDATE TblFisicoInf" + Environment.NewLine;
			Strsql += "SET TblFisicoInf.IntKardex = tblsaldosInv.intcantidadfinal" + Environment.NewLine;
			Strsql += ",TblFisicoInf.IntCosto = case when tblsaldosInv.intValorFinal is null then 0 else TblSaldosInv.IntValorFinal end" + Environment.NewLine;
			Strsql += "From TblFisicoInf " + Environment.NewLine;
			// Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON (TblFisicoInf.IntBodega = TblSaldosInv.IntBodega) AND (TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa) AND (TblFisicoInf.StrProducto = TblSaldosInv.StrProducto) AND (TblFisicoInf.StrLote = TblSaldosInv.StrLote)" & vbCrLf
			Strsql += "INNER JOIN QrySaldosInv as TblSaldosInv ON TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" + Environment.NewLine;
			Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrProducto = TblSaldosInv.StrProducto" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrLote = TblSaldosInv.StrLote" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrTalla = TblSaldosInv.StrTalla" + Environment.NewLine;
			Strsql += "AND TblFisicoInf.StrColor = TblSaldosInv.StrColor" + Environment.NewLine;
			Strsql += "WHERE TblSaldosInv.IntEmpresa=" + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			Strsql += "And TblSaldosInv.IntAno=" + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
			Strsql += "And TblSaldosInv.IntPeriodo=" + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

			if (datos_empresa.IntCostoLote == 0)
			{
				Strsql = "  update TblFisicoinf set intcosto = case when tblsaldosInv.intValorFinal is null then 0 else TblFisicoInf.IntCosto end" + Environment.NewLine;
				Strsql += "From TblFisicoInf " + Environment.NewLine;
				Strsql += "INNER Join QrySaldosInv As TblSaldosInv On TblFisicoInf.IntEmpresa = TblSaldosInv.IntEmpresa" + Environment.NewLine;
				Strsql += "And TblFisicoInf.IntBodega = TblSaldosInv.IntBodega " + Environment.NewLine;
				Strsql += " And TblFisicoInf.StrProducto = TblSaldosInv.StrProducto " + Environment.NewLine;
				Strsql += "WHERE TblSaldosInv.IntEmpresa=" + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				Strsql += "And TblSaldosInv.IntAno=" + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
				Strsql += "And TblSaldosInv.IntPeriodo=" + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;
				Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
			}
			Strsql = "UPDATE TblFisicoInf SET TblFisicoInf.IntDiferencia = [tblfisicoinf].[IntExistencia]-[tblfisicoinf].[IntKardex]" + Environment.NewLine;
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
		}
	}
}
