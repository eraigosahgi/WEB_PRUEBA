using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using HGICtrlGeneral.Reportes;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.ApiControllers.Reportes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace HGIWebApi.Views
{
	public partial class Query : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				string id_seguridad = string.Empty;

				id_seguridad = Request.Form["IdSeguridad"];
				HiddenFieldIdSeguridad.Value = Request.Form["IdSeguridad"];
				ModeloAutenticacion auth = null;
				try
				{
					if (!string.IsNullOrWhiteSpace(Request.Form["auth"]))
					{

						auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.Form["auth"]);
						HiddenFieldAuth.Value = Request.Form["auth"];

						string url_retorno = Request.Form["url_retorno"];
						HiddenFieldUrl.Value = Request.Form["url_retorno"];

						ASPxQueryBuilder1.JSProperties["cpRutaRegreso"] = url_retorno;

					}

					if (!string.IsNullOrEmpty(id_seguridad))
					{

						string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
						string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
						string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
						string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
						string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

						MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, MsSqlAuthorizationType.SqlServer);
						DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

						///***************************************************************
						///
						Ctrl_Reportes ctrl = new Ctrl_Reportes(auth);
						string sql_query = ctrl.Consultar(Guid.Parse(id_seguridad)).StrReporte;
						if (!string.IsNullOrEmpty(sql_query))
						{
							ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);
							ds.LoadFromXml(XElement.Parse(sql_query));
							SelectQuery query = ds.Queries[0] as SelectQuery;
							ASPxQueryBuilder1.OpenConnection(connectionParameters, query);
						}
						else
						{

							ASPxQueryBuilder1.OpenConnection(connectionParameters);
						}
					}
					/////*************************************************************
				}
				catch (Exception excepcion)
				{
					Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CargarAlerta('" + excepcion.Message + "')", true);
				}
			} 
		}

		protected void ASPxQueryBuilder1_SaveQuery(object sender, DevExpress.XtraReports.Web.SaveQueryEventArgs e)
		{
			//ObjConexion au = new ObjConexion();
			//auth = new ModeloAutenticacion("811021438", @"DESAQA-PC\SQL2014", "QA_Hgi", "Hgi", "Hgi", 1, 1, "1", motor);


			MotorBd motor = new MotorBd();

			ReportesController _ctrl = new ReportesController();
			ModeloAutenticacion auth = _ctrl.ObtenerModeloReportes();


			SelectQuery query = e.ResultQuery;
			string queryString = e.SelectStatement;

			string json_sql = JsonConvert.SerializeObject(query);
			query.Name = "Query";


			DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource();
			ds.Queries.Add(e.ResultQuery);
			string serializedQuery = ds.SaveToXml().ToString();


			ActualizarQuery(serializedQuery, HiddenFieldIdSeguridad.Value);

			//reporte.query_sql = serializedQuery;

			//ctrl_informes.Actualizar(reporte);



		}



		//public string ObtenerScript()
		//{
		//	//objeto_ayuda

		//	try
		//	{
		//		string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
		//		string archivo_ayuda = string.Format(@"{0}\Diccionarios\Scripts\Query.txt", raiz);

		//		StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);
		//		string sql_script = reader.ReadToEnd();
		//		reader.Close();

		//		return sql_script;
		//	}
		//	catch (Exception ex)
		//	{
		//		return "";
		//	}
		//}

		public bool ActualizarQuery(string query, string reporte)
		{
			StreamWriter sw = null;
			try
			{
				string raiz = Cl_Directorio.ObtenerDirectorioRaiz();

				MotorBd motor = new MotorBd();

				ReportesController _ctrl = new ReportesController();
				ModeloAutenticacion auth = _ctrl.ObtenerModeloReportes();
				Ctrl_Reportes _reporte = new Ctrl_Reportes(auth);


				TblReportes tabla_reporte = _reporte.Consultar(Guid.Parse(reporte));

				tabla_reporte.StrReporte = query;
				_reporte.Actualizar(tabla_reporte);

				string mensaje = string.Format("El reporte {0} - {1} ha sido actualizado correctamente.",tabla_reporte.StrIdReporte, tabla_reporte.StrDescripcion);

				ASPxQueryBuilder1.JSProperties["cpTextoBtnNotificacion"] = "Salir";
				ASPxQueryBuilder1.JSProperties["cpMensajeNotificacion"] = mensaje;
				ASPxQueryBuilder1.JSProperties["cpTituloNotificacion"] = "Proceso éxitoso";

				//string ruta_origen = string.Format(@"{0}\Diccionarios\Scripts\Query" + reporte + ".txt", raiz);


				//sw = new StreamWriter(ruta_origen, false, Encoding.ASCII);
				//sw.Write(query);

				//sw.Close();
				return true;
			}
			catch (Exception ex)
			{
				sw.Close();
				return false;
			}
		}



	}

}