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
			string titulo_pagina = "Query";
			try
			{
				string url_origen = Request.UrlReferrer?.ToString() ?? string.Empty;
				titulo_pagina = (url_origen.Contains("happgi")) ? "Happgi" : "HGI ERP";
			}
			catch (Exception)
			{
			}

			Page.Title = titulo_pagina;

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


        }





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

                string mensaje = string.Format("El reporte {0} - {1} ha sido actualizado correctamente.", tabla_reporte.StrIdReporte, tabla_reporte.StrDescripcion);

                ASPxQueryBuilder1.JSProperties["cpTextoBtnNotificacion"] = "Salir";
                ASPxQueryBuilder1.JSProperties["cpMensajeNotificacion"] = mensaje;
                ASPxQueryBuilder1.JSProperties["cpTituloNotificacion"] = "Proceso éxitoso";

                ActualizarCamposReportes(tabla_reporte.StrIdReporte, query);
                return true;
            }
            catch (Exception ex)
            {
                sw.Close();
                return false;
            }
        }


        /// <summary>
        /// Metodo para incluir o eliminar campos del reporte actual
        /// </summary>
        /// <param name="reporte"></param>
        /// <param name="sql_query"></param>
        /// <returns></returns>
        public bool ActualizarCamposReportes(string reporte, string sql_query)
        {

            //Se debe quitar el comentario, una vez se agregue la tabla tblreportescampos
            ReportesController _ctrl = new ReportesController();
            ModeloAutenticacion auth = _ctrl.ObtenerModeloReportes();

            Ctrl_ReportesCampos ctrl_RC = new Ctrl_ReportesCampos(auth);

            //MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, MsSqlAuthorizationType.SqlServer);
            MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);

            //MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);
            DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);


            List<ColumnasReporte> lista_columnas_manejador_reporte = new List<ColumnasReporte>();
            ///***************************************************************			
            if (!string.IsNullOrEmpty(sql_query))
            {
                ds.LoadFromXml(XElement.Parse(sql_query));
                SelectQuery query = ds.Queries[0] as SelectQuery;


                //Agregar las columnas nuevas al reporte
                foreach (DevExpress.DataAccess.Sql.Column item in query.Columns)
                {
                    ///Agregamos la columna a este objeto para luego consultar las columnas 
                    ///que no estan en el manejador de reporte y si estan en la tabla
                    ColumnasReporte columna_manejador_reporte = new ColumnasReporte();
                    columna_manejador_reporte.nombre_columna = item.ActualName;
                    lista_columnas_manejador_reporte.Add(columna_manejador_reporte);

                    try
                    {
                        var columna = ctrl_RC.ConsultarColumnaReporte(reporte, item.ActualName);

                        if (columna == null)
                        {
                            TblReportesCampos campo = new TblReportesCampos();

                            campo.StrIdReporte = reporte;
                            campo.StrColumna = item.ActualName;
                            campo.StrTipo = "";
                            campo.IntTotaliza = false;
                            campo.IntOrden = 0;
                            ctrl_RC.Insertar(campo);
                        }
                    }
                    catch (Exception)
                    {

                    }
                }

                //Eliminar las columnas de la tabla que ya no estan en base de datos
                List<TblReportesCampos> campos = new List<TblReportesCampos>();

                campos = ctrl_RC.Consultar(reporte);

                foreach (TblReportesCampos campo in campos)
                {
                    try
                    {
                        var columna = lista_columnas_manejador_reporte.Where(x => x.nombre_columna.Equals(campo.StrColumna)).FirstOrDefault();

                        if (columna == null)
                        {
                            if (!campo.StrColumna.ToUpper().Contains(" AS "))
                            {
                                ctrl_RC.Eliminar(campo);
                            }
                        }
                    }
                    catch (Exception)
                    {

                    }
                }

            }

            return true;

        }


        /// <summary>
        /// Objeto para cargar la lista de columnas de manejador de reportes
        /// para poder usarlo para conciliar con la lista de columnas de la tabla
        /// </summary>
        public class ColumnasReporte
        {
            public string nombre_columna { get; set; }
        }



    }

}