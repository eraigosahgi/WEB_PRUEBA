using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Utilitarios
{
	public class Ctrl_Generales : BaseObject<TblEmpresas>
	{
		#region Constructores
		public Ctrl_Generales(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion
		public  string UtilidadesGenerales(string opcion_utilidad)
		{
			try
			{
				string respuesta = string.Empty;
				
				switch (opcion_utilidad)
				{
					case "231063110":
						respuesta = QuitaEspacios();
						break;
				}

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public string QuitaEspacios()
		{
			string respuesta = string.Empty;
			
			string PstrProducto;
			string Strsql;
			var Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

			DataTable dt;
			int cantidad = 500000;
			Strsql = "SELECT Top " + cantidad + " *" + Environment.NewLine;
			Strsql += "FROM TblDetalleDocumentos" + Environment.NewLine;
			Strsql += "WHERE StrProducto LIKE ' %'" + Environment.NewLine;
			Strsql += "or StrProducto LIKE '% '" + Environment.NewLine;

			dt = new DataTable();

			dt = Cmd.SelectSqlDataSet(Strsql, "TblDetalleDocumentos").Tables["TblDetalleDocumentos"];

			int J;

			if (dt != null) {
				for (J = 0; J <= dt.Rows.Count - 1; J++)
				{
					PstrProducto = dt.Rows[J]["StrProducto"].ToString();
					if (PstrProducto.Trim() != PstrProducto)
					{
						PstrProducto = PstrProducto.Trim();
						dt.Rows[J]["StrProducto"] = PstrProducto;
					}
				}

				Cmd.ActualizarDatosDataSet2("TblDetalleDocumentos");

				if (dt.Rows.Count < cantidad)
					respuesta = string.Format("Registros Actualizados: {0}", dt.Rows.Count);
				else
					respuesta = string.Format("{0} Registros Actualizados Repetir nuevamente el Proceso", dt.Rows.Count);

				Cmd = null;
				dt = null;
			}
					

			

			return respuesta;
		}


	}
}
