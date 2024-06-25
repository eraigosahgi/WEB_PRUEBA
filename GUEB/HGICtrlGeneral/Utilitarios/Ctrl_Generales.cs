using FworkHgi;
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

		public string UtilidadesGenerales(string opcion_utilidad)
		{
			try
			{
				string respuesta = string.Empty;

				switch (opcion_utilidad)
				{
					//Quitar Espacios
					case "231063110":
					case "264061411":
						respuesta = QuitaEspacios();
						break;

					//Crear Presentaciones
					case "23106315":
					case "26406145":
						respuesta = CreaProdPresentacion();
						break;

					//Crear Lotes
					case "231063111":
					case "264061412":
						respuesta = CreaProdLote();
						break;
				}

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Elimina los espacios 
		/// </summary>
		/// <returns></returns>
		public string QuitaEspacios()
		{
			try
			{
				string respuesta = string.Empty;

				string PstrProducto;
				string Strsql;
				var Cmd = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

				DataTable dt;
				int cantidad = 500000;
				Strsql = "SELECT Top " + cantidad + " *" + Environment.NewLine;
				Strsql += "FROM TblDetalleDocumentos" + Environment.NewLine;
				Strsql += "WHERE StrProducto LIKE ' %'" + Environment.NewLine;
				Strsql += "or StrProducto LIKE '% '" + Environment.NewLine;

				dt = new DataTable();

				dt = Cmd.SelectSqlDataSet(Strsql, "TblDetalleDocumentos").Tables["TblDetalleDocumentos"];

				int J;

				if (dt != null)
				{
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
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea el lote por defecto (0) para todos los productos
		/// </summary>
		/// <returns></returns>
		public string CreaProdLote()
		{
			try
			{
				string respuesta = string.Empty;

				string PstrProducto;
				string Strsql;
				DataTable dt;
				Strsql = " select StrIdProducto as Producto from TblProductos";
				var Cmd = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
				dt = new DataTable();
				dt = Cmd.SelectSql(Strsql);
				int J;


				HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				for (J = 0; J <= dt.Rows.Count - 1; J++)
				{
					PstrProducto = dt.Rows[J]["Producto"].ToString();

					FworkHgi.Cl_FuncionesBD.CreaLote(PstrProducto,ref obj_variables_globales);
				}

				return "Proceso Realizado";
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea la presentación por defecto (0) para todos los productos, según unidad principal del producto
		/// </summary>
		/// <returns></returns>
		public string CreaProdPresentacion()
		{
			try
			{
				string PstrProducto;
				string PstrUnidad;
				string Strsql;
				var Cmd = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
				DataTable dt;
				Strsql = " select StrIdProducto as Producto,StrUnidad as Unidad from TblProductos";
				dt = new DataTable();
				dt = Cmd.SelectSql(Strsql);
				int J;

				HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				for (J = 0; J <= dt.Rows.Count - 1; J++)
				{
					PstrProducto = dt.Rows[J]["Producto"].ToString();
					PstrUnidad = dt.Rows[J]["Unidad"].ToString();
					FworkHgi.Cl_FuncionesBD.CreaPresentacion(PstrProducto, PstrUnidad, true, ref obj_variables_globales);
				}

				return "Proceso Realizado";
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

		}


	}
}
