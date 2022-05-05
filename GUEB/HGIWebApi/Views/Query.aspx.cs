using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using HGICtrlUtilidades;
using HGIData.Modelo;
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
			try
			{
				if (!string.IsNullOrWhiteSpace(Request.Form["auth"]))
				{

					ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.Form["auth"]);
					HiddenFieldAuth.Value = Request.Form["auth"];

					Guid id_seguridad = new Guid(Request.Form["datos_formato"]);
					HiddenFieldFormato.Value = Request.Form["datos_formato"];

					string url_retorno = Request.Form["url_retorno"];
					HiddenFieldUrl.Value = Request.Form["url_retorno"];

					try
					{
						string trx_prueba = (Request.Form["trx_prueba"]);
						string doc_prueba = (Request.Form["doc_prueba"]);
					}
					catch (Exception)
					{
					}


					ASPxQueryBuilder1.JSProperties["cpRutaRegreso"] = url_retorno;

					//Obtiene la información del formato.				

				}


				MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(@"DESAQA-PC\SQL2014", "QA_Hgi", "Hgi", "Hgi", MsSqlAuthorizationType.SqlServer);
				DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

				///***************************************************************
				string sql_query = ObtenerScript();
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
				/////*************************************************************
			}
			catch (Exception excepcion)
			{
				Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CargarAlerta('" + excepcion.Message + "')", true);
			}
		}

		protected void ASPxQueryBuilder1_SaveQuery(object sender, DevExpress.XtraReports.Web.SaveQueryEventArgs e)
		{
			//ObjConexion au = new ObjConexion();
			ModeloAutenticacion auth;

			MotorBd motor = new MotorBd();
			auth = new ModeloAutenticacion("811021438", @"DESAQA-PC\SQL2014", "QA_Hgi", "Hgi", "Hgi", 1, 1, "1", motor);


			SelectQuery query = e.ResultQuery;
			string queryString = e.SelectStatement;

			string json_sql = JsonConvert.SerializeObject(query);
			query.Name = "Query";


			DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource();
			ds.Queries.Add(e.ResultQuery);
			string serializedQuery = ds.SaveToXml().ToString();


			ActualizarQuery(serializedQuery);

			//reporte.query_sql = serializedQuery;

			//ctrl_informes.Actualizar(reporte);



		}



		public string ObtenerScript()
		{
			//objeto_ayuda

			try
			{
				string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
				string archivo_ayuda = string.Format(@"{0}\Diccionarios\Scripts\Query.txt", raiz);

				StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);
				string sql_script = reader.ReadToEnd();
				reader.Close();

				return sql_script;
			}
			catch (Exception ex)
			{
				return "";
			}
		}

		public bool ActualizarQuery(string query)
		{
			StreamWriter sw = null;
			try
			{
				string raiz = Cl_Directorio.ObtenerDirectorioRaiz();



				string ruta_origen = string.Format(@"{0}\Diccionarios\Scripts\Query.txt", raiz);


				sw = new StreamWriter(ruta_origen, false, Encoding.ASCII);
				sw.Write(query);

				sw.Close();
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