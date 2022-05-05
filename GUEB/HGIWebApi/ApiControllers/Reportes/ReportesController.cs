using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Native.Sql;
using DevExpress.DataAccess.Sql;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Xml.Linq;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Reportes
{
	public class ReportesController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Happgi;

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Reportes/Consultar")]
		public HttpResponseMessage Consultar(string parametros, string tipo_fecha, DateTime fecha_desde, DateTime fecha_hasta)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				var resultado = string.Empty;

				string script_sql = ObtenerScript();

				MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);
				DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

				///***************************************************************
				string sql_query = ObtenerScript();
				if (!string.IsNullOrEmpty(sql_query))
				{
					ds.LoadFromXml(XElement.Parse(sql_query));
					SelectQuery query = ds.Queries[0] as SelectQuery;

					ds.Connection.Open();

					DBSchema schema = ds.Connection.GetDBSchema();
					string sql = query.GetSql(schema);

					parametros = parametros.Replace(",and,", "º");
					var param = parametros.Split('º');

					try
					{
						foreach (string item in param)
						{
							var datos = item.Split(',');
							string nombre_parametro = datos[0].ToString();
							string operador_logico = datos[1].ToString();
							string valor_parametro = datos[2].ToString();

							sql = RetornarScriptConParametros(sql, query.Parameters, nombre_parametro, valor_parametro);
						}
					}
					catch (Exception ex)
					{
						string ee = ex.Message;

					}


					sql = RetornarScriptSinParametros(sql, query.Parameters, auth, tipo_fecha, fecha_desde, fecha_hasta);

					ds.Connection.Close();

					HGIErp.Ctrl_Administrativo admin = new HGIErp.Ctrl_Administrativo();

					try
					{
						//Se llena variables globales necesarias para los procesos del ERP
						admin.ConexionBD(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

					}
					catch (ExcepcionHgi e)
					{
						string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

						Cl_RegistroLog.Guardar(string.Format("{0}-{1}", auth.Empresa_Identificacion, auth.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

						ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
					}

					FworkHgi.Cl_EjecutarSQL ctrl_datos = new FworkHgi.Cl_EjecutarSQL();

					DataTable result = ctrl_datos.SelectSql(sql);

					//Respuesta exitosa
					return Request.CreateResponse(HttpStatusCode.OK, result);
				}





				return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron los datos para la consulta");

			}
			catch (OutOfMemoryException e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, "La información que intenta consultar tiene muchos registros, por favor intente colocar algunos filtros.");
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}


		public string RetornarScriptSinParametros(string script, List<DevExpress.DataAccess.Sql.QueryParameter> lista_parametros, ModeloAutenticacion auth, string tipo_fecha, DateTime fecha_desde, DateTime fecha_hasta)
		{

			fecha_desde = fecha_desde.Date;

			fecha_hasta = new DateTime(fecha_hasta.Year, fecha_hasta.Month, fecha_hasta.Day, 23, 59, 59, 999);

			string FechaInicio = fecha_desde.ToString(Cl_Fecha.formato_fecha_hora);
			string FechaFin = fecha_hasta.ToString(Cl_Fecha.formato_fecha_hora);

			

			if (tipo_fecha == "Periodo")
			{
				Ctrl_Calendario calendario = new Ctrl_Calendario(auth);

				var periodo = calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

				FechaInicio = periodo.DatFechaInicial.Value.ToString(Cl_Fecha.formato_fecha_hora);

				FechaFin = new DateTime(periodo.DatFechaFinal.Value.Year, periodo.DatFechaFinal.Value.Month, periodo.DatFechaFinal.Value.Day, 23, 59, 59, 999).ToString(Cl_Fecha.formato_fecha_hora);
				
			}

			if (tipo_fecha == "Fecha")
			{								
				 FechaFin = new DateTime(fecha_desde.Year, fecha_desde.Month, fecha_desde.Day, 23, 59, 59, 999).ToString(Cl_Fecha.formato_fecha_hora);
			}

			foreach (DevExpress.DataAccess.Sql.QueryParameter item in lista_parametros)
			{

				if (item.Name.ToLower().ToString() == "empresa")
				{
					script = script.Replace(string.Format("@{0}", item.Name), auth.App_Parametros.UsuarioCodigoEmpresa.ToString());
					//break;
				}
				else
				{
					string tipo_dato = ObtenerTipoDato((item.Type).Name);

					switch (tipo_dato)
					{
						case "string":
							script = script.Replace(string.Format("@{0}", item.Name), " '' or 1=1 ");
							break;
						case "date":
							if (item.Name.ToLower().ToString() == "fechadesde")
							{
								script = script.Replace(string.Format("@{0}", item.Name), "'" + FechaInicio + "'");
							}
							if (item.Name.ToLower().ToString() == "fechahasta")
							{
								script = script.Replace(string.Format("@{0}", item.Name), "'" + FechaFin + "'");
							}

							break;
						case "number":
							script = script.Replace(string.Format("@{0}", item.Name), " 0 or 1=1 ");
							break;
						case "boolean":
							script = script.Replace(string.Format("@{0}", item.Name), " 0 or 1=1 ");
							break;
						default:
							break;
					}
				}

			}

			return script;
		}

		public string RetornarScriptConParametros(string script, List<DevExpress.DataAccess.Sql.QueryParameter> lista_parametros, string parametro, string valor)
		{

			foreach (DevExpress.DataAccess.Sql.QueryParameter item in lista_parametros)
			{

				if (parametro == item.Name)
				{
					string tipo_dato = ObtenerTipoDato((item.Type).Name);

					switch (tipo_dato)
					{
						case "string":
							return script.Replace(string.Format("@{0}", parametro), string.Format("'{0}' ", valor));

						case "datetime":
							return script.Replace(string.Format("@{0}", parametro), string.Format("'{0}' ", Convert.ToDateTime(valor)));
						case "number":
							return script.Replace(string.Format("@{0}", parametro), string.Format("{0} ", valor));
						case "boolean":
							return script.Replace(string.Format("@{0}", parametro), string.Format("{0} ", valor));
						default:
							break;
					}
				}

			}

			return script;

		}


		[JwtAuthentication]
		[HttpGet]
		[Route("api/Reportes/ConsultarFiltros")]
		public HttpResponseMessage ConsultarFiltros(bool valida_permiso = true)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				var resultado = string.Empty;

				string script_sql = ObtenerScript();



				MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);
				DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

				///***************************************************************
				string sql_query = ObtenerScript();
				if (!string.IsNullOrEmpty(sql_query))
				{
					//ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);
					ds.LoadFromXml(XElement.Parse(sql_query));
					SelectQuery query = ds.Queries[0] as SelectQuery;

					List<Campo> campos = new List<Campo>();

					//foreach (DevExpress.DataAccess.Sql.Column item in query.Columns)
					//{
					//	Campo campo = new Campo();
					//	campo.dataField = string.Format("{0}.{1}", ((DevExpress.DataAccess.Sql.ColumnExpression)item.Expression).Table.ActualName, ((DevExpress.DataAccess.Sql.ColumnExpression)item.Expression).ColumnName);
					//	campo.caption = item.Alias;
					//	campos.Add(campo);
					//}

					string[] tipo_condicion = { "=" };
					foreach (DevExpress.DataAccess.Sql.QueryParameter item in query.Parameters)
					{
						if (item.Name.ToLower() != "empresa" && item.Name.ToLower() != "fechadesde" && item.Name.ToLower() != "fechahasta")
						{
							Campo campo = new Campo();
							campo.dataField = item.Name;// string.Format("{0}.{1}", ((DevExpress.DataAccess.Sql.ColumnExpression)item.Expression).Table.ActualName, ((DevExpress.DataAccess.Sql.ColumnExpression)item.Expression).ColumnName);
							campo.caption = item.Name;
							campo.dataType = ObtenerTipoDato((item.Type).Name); //(item.Type).Name.ToLower();
							campo.filterOperations = tipo_condicion;
							campos.Add(campo);
						}



					}

					//Respuesta exitosa
					return Request.CreateResponse(HttpStatusCode.OK, campos);
				}





				return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron los datos para la consulta");

			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		public string ObtenerTipoDato(string tipo)
		{

			switch (tipo)
			{
				case "Expression":
				case "String":
					return "string";
				case "DateTime":
					return "date";
				case "Int16":
				case "Int32":
				case "Int64":
				case "Single":
				case "Double":
				case "Decimal":
					return "number";
				case "Boolean":
					return "boolean";
				default:
					break;
			}
			return "string";
		}

		public class Campo
		{
			public string caption { get; set; }
			public string dataField { get; set; }
			public string dataType { get; set; }
			public string[] filterOperations { get; set; }
			//public lookup lookup { get; set; }
		}

		public class lookup
		{
			public string dataSource { get; set; }
		}





		public string ObtenerScript()
		{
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


		private DataSet ToDataSet(SqlDataSource sds)
		{
			sds.RebuildResultSchema();
			DataSet ds = new DataSet();
			DataTable dt = new DataTable("Data");
			ResultSet rs = (sds as IListSource).GetList() as ResultSet;
			ResultTable rt = rs.Tables.First();
			List<String> columnList = new List<string>();

			dt.Clear();

			if (rt != null)
			{
				//Add columns  
				foreach (ResultColumn rc in rt.Columns)
				{
					DataColumn dc = new DataColumn(rc.DisplayName);
					dc.DataType = rc.PropertyType;
					dt.Columns.Add(rc.DisplayName);
					columnList.Add(rc.DisplayName);
				}

				//Add rows  
				for (int i = 0; i < rt.Count; i++)
				{
					DataRow dr = dt.NewRow();
					ArrayList rowVals = new ArrayList();

					foreach (ResultColumn rc in rt.Columns)
					{
						rowVals.Add(rc.GetValue((ResultRow)((IList)rt)[i]));
					}

					dr.ItemArray = rowVals.ToArray();
					dt.Rows.Add(dr);
					dr.AcceptChanges();
				}

				ds.Tables.Add(dt);
			}

			return ds;
		}

		private List<Campo> ObtenerColumnas(SqlDataSource sds)
		{
			sds.RebuildResultSchema();
			DataSet ds = new DataSet();
			DataTable dt = new DataTable("Data");
			ResultSet rs = (sds as IListSource).GetList() as ResultSet;
			ResultTable rt = rs.Tables.First();
			List<String> columnList = new List<string>();

			dt.Clear();

			List<Campo> campos = new List<Campo>();
			if (rt != null)
			{
				//Add columns  
				foreach (ResultColumn rc in rt.Columns)
				{
					DataColumn dc = new DataColumn(rc.DisplayName);
					dc.DataType = rc.PropertyType;
					dt.Columns.Add(rc.DisplayName);
					columnList.Add(rc.DisplayName);

					Campo campo = new Campo();
					campo.dataField = rc.Name;
					campos.Add(campo);
				}


			}

			return campos;
		}

	}
}
