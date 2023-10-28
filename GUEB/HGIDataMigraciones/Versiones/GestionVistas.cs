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
	public class GestionVistas
	{
		public static void QryDocumentosDetalle(ObjAutenticacion auth)
		{
			try
			{
				//Cl_Versiones.EstablecerConfiguracionRegional()
				string Strsql = "SELECT TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntTransaccion" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
				Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
				Strsql += ",Sum(TblDetalleDocumentos.IntValorCosto) AS IntCosto " + Environment.NewLine;
				Strsql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) AS IntSubTotal " + Environment.NewLine;
				Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto2) AS IntVrImpuesto2 " + Environment.NewLine;
				Strsql += "FROM TblDetalleDocumentos" + Environment.NewLine;
				Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  AND TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " + Environment.NewLine;
				Strsql += "GROUP BY TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntTransaccion" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
				Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
				Cl_FuncionesBD.ActualizaConsulta("QryDocumentosDetalle", Strsql, conexion_sql);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}
	}
}
