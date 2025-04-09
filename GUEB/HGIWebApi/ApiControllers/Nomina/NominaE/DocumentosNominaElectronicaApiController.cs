using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using WebApi.Jwt.Filters;
using System.Drawing;
using HGICtrlUtilidades.Objetos.Generales;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral;
using System.Data.SqlClient;
using System.Data;
using HGICtrlNomina.Procesos;
using System.IO;

namespace HGIWebApi.ApiControllers.Nomina.NominaE
{
    public class DocumentosNominaElectronicaApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.NomEnvio;

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosNominaElectronica/ConsultarPendientes")]
        public HttpResponseMessage ConsultarPendientes(string codigo_transaccion)
        {
            ModeloAutenticacion auth = null;
            try
            {
                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_NominaE ctrl_nom = new Ctrl_NominaE(auth);

                DataTable tabla = ctrl_nom.ConsultarPendientes();


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, ObtenerRespuesta(tabla));
            }
            catch (Exception e)
            {
                if (e.Message.Contains("El parámetro no es válido"))
                {
                    ReiniciarPool(auth.Empresa_Identificacion, e.StackTrace);
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "El proceso no se ejecuto con exito, por favor intente nuevamente.");
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosNominaElectronica/ConsultarEnviados")]
        public HttpResponseMessage ConsultarEnviados()
        {
            ModeloAutenticacion auth = null;
            try
            {
                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_NominaE ctrl_nom = new Ctrl_NominaE(auth);

                DataTable tabla = ctrl_nom.ConsultarEnviados();


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, ObtenerRespuesta(tabla));

            }
            catch (Exception e)
            {
                if (e.Message.Contains("El parámetro no es válido"))
                {
                    ReiniciarPool(auth.Empresa_Identificacion, e.StackTrace);
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "El proceso no se ejecuto con exito, por favor intente nuevamente.");
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosNominaElectronica/MensajedeInconsistencia")]
        public HttpResponseMessage MensajedeInconsistencia()
        {

            ModeloAutenticacion auth = null;
            try
            {

                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_NominaE controlador_nomina = new Ctrl_NominaE(auth);

                controlador_nomina.ValidarConceptosNull();

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "");

            }
            catch (Exception e)
            {

                if (e.Message.Contains("Los Siguientes Conceptos liquidados no tienen asignado un codigo de la DIAN"))
                {
                    string[] resultado = e.Message.Split('-');
                    string datos = @"<div>Favor revisar, realizar las correcciones del caso y después de esto retomar el proceso nuevamente</div>
								<di> Los Siguientes Conceptos liquidados no tienen asignado un codigo de la DIAN</div>
								<hr>
								<table style='width:100%'>
								  <tr>
									<th>StrConcepto</th>
									<th>Descripcion</th>
									<th>CodDIAN</th>
								  </tr>
								  <tr>
									";

                    string[] registros;
                    foreach (var item in resultado)
                    {
                        if (item.Contains("StrConcepto: "))
                        {
                            registros = item.Split(',');
                            datos += "<tr>";
                            foreach (var registro in registros)
                            {
                                string d = registro;
                                string[] reg = d.Split(':');
                                try
                                {
                                    datos += string.Format("<td>{0}</td>", reg[1]);
                                }
                                catch (Exception)
                                { }
                            }
                            datos += "</tr>";
                        }
                    }
                    datos += "</table>";
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, datos);
                }

                if (e.Message.Contains("El parámetro no es válido"))
                {
                    ReiniciarPool(auth.Empresa_Identificacion, e.StackTrace);
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "El proceso no se ejecuto con exito, por favor intente nuevamente.");
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosNominaElectronica/Enviar_List_FE")]
        public HttpResponseMessage Enviar_List_FE(List<RespuestaDocumentoNominaElectronica> objeto, int tipo_doc = 0, int ambiente = 1, string IdsetDian = "")
        {
            ModeloAutenticacion auth = null;
            try
            {

                if (objeto == null)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron registros en la petición");
                }

                if (objeto.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron registros en la petición");
                }

                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

                Ctrl_NominaE controlador_nomina = new Ctrl_NominaE(auth);

                DataTable tabla = new DataTable();

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(objeto);
                DataTable datos = JsonConvert.DeserializeObject<DataTable>(json);

                DataTable nueva_tabla = new DataTable(); //datos.Clone();

                if (tipo_doc > 0)
                {
                    //Se envia a actualizar datos en la tabla 
                    tabla = controlador_nomina.ActualizarAjuste(datos);

                    ////Luego como este proceso retorna toda la consulta de la tabla, se debe filtrar solo por los que se necesitan enviar a la DIAN
                    //string condicion = string.Empty;
                    //foreach (DataRow item in datos.Rows)
                    //{
                    //    if (!string.IsNullOrEmpty(condicion))
                    //    {
                    //        //Si ya viene una condicion, se coloca el or para que pueda filtrar por mas registros
                    //        condicion += " or ";
                    //    }
                    //    condicion += string.Format("(Empleado = '{0}' And Documento = {1} ) ", item["Empleado"].ToString(), item["Documento"].ToString());
                    //}
                    ////Se llena la nueva tabla con el filtro de los documentos enviados a Reemplazar
                    //nueva_tabla = tabla.Select(condicion).CopyToDataTable();

                }

                //Enviar Ambiente y el set DIAN
                controlador_nomina.EnviarNominaE(datos, tipo_doc, ambiente, IdsetDian);

                if (tipo_doc == 0)
                {
                    tabla = controlador_nomina.QueryPendientes();
                }
                else
                {
                    tabla = controlador_nomina.ConsultarEnviados();
                }
                var resultado = ObtenerRespuesta(tabla);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                if (e.Message.Contains("El parámetro no es válido"))
                {
                    ReiniciarPool(auth.Empresa_Identificacion, e.StackTrace);
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "El proceso no se ejecuto con exito, por favor intente nuevamente.");
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }



        public List<RespuestaDocumentoNominaElectronica> ObtenerRespuesta(DataTable registros)
        {
            string resultado = " 1 ";
            try
            {
                //SqlConnection cn_db = new SqlConnection();
                //SqlCommand cmd_db = new SqlCommand();

                //SqlDataReader registro;

                //cn_db.ConnectionString = string.Format("Data Source={0}; User ID='{1}';      Password = {2}; Initial Catalog = {3}; Trusted_Connection = True; MultipleActiveResultSets = True", auth.BD_Servidor, auth.BD_Usuario, auth.BD_Clave, auth.BD_Nombre);
                //resultado += " 2 ";
                //cn_db.Open();

                //resultado += " 3 ";
                ////Retrieve records from the Employees table into a DataReader.
                //cmd_db.Connection = cn_db;
                //resultado += " 4 ";
                //cmd_db.CommandText = sql;
                //resultado += " 5 ";
                //registro = cmd_db.ExecuteReader();
                //resultado += " 6 ";

                List<RespuestaDocumentoNominaElectronica> Lista_RespuestaDocumentoNominaElectronica = new List<RespuestaDocumentoNominaElectronica>();

                RespuestaDocumentoNominaElectronica r = new RespuestaDocumentoNominaElectronica();


                foreach (DataRow registro in registros.Rows)
                {



                    //while (registro.Read())
                    //{

                    //Nombre = myField["ColumnName"].ToString();
                    try
                    {

                        r = new RespuestaDocumentoNominaElectronica();


                        r.Enviar = Convert.ToBoolean(registro["Enviar"].ToString());
                        r.Empresa = Convert.ToInt32(registro["Empresa"].ToString());
                        r.Ano = Convert.ToInt32(registro["Ano"].ToString());
                        r.Mes = Convert.ToInt32(registro["Mes"].ToString());
                        r.Empleado = registro["Empleado"].ToString();
                        r.Nombre = registro["Nombre"].ToString();
                        r.Contrato = Convert.ToInt32(registro["Contrato"].ToString());
                        r.Documento = registro["Documento"].ToString();
                        r.RutaPDF = registro["RutaPDF"].ToString();
                        r.RutaXML = registro["RutaXML"].ToString();

                        try
                        {
                            r.IdSeguridad = string.Format("{0}_{1}_{2}_{3}_{4}_{5}", r.Empresa, r.Ano, r.Mes, r.Empleado, r.Contrato, r.Documento);
                        }
                        catch (Exception)
                        {
                            r.IdSeguridad = Guid.NewGuid().ToString();
                        }
                        try
                        {
                            r.FechaEnv = (string.IsNullOrEmpty(registro["FechaEnv"].ToString())) ? string.Empty : Convert.ToDateTime(registro["FechaEnv"].ToString()).ToString(Cl_Fecha.formato_fecha_hginet);
                        }
                        catch (Exception)
                        {
                            r.FechaEnv = string.Empty;
                        }

                        r.VariacionNomina = Convert.ToBoolean(registro["VariacionNomina"].ToString());
                        r.Mensaje = registro["Mensaje"].ToString();

                        try
                        {
                            r.Pagos = Convert.ToDecimal(registro["Pagos"].ToString());
                            r.Deducciones = Convert.ToDecimal(registro["Deducciones"].ToString());
                            r.NetoPagado = Convert.ToDecimal(registro["NetoPagado"].ToString());
                        }
                        catch (Exception)
                        {

                            ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                            string condicion = string.Format("Empleado = '{0}' And Documento = {1}", registro["Empleado"].ToString(), registro["Documento"].ToString());

                            DataTable datos = registros.Select(condicion).CopyToDataTable();

                            Ctrl_NominaE controlador_nomina = new Ctrl_NominaE(auth);

                            DataTable tabla = new DataTable();

                            tabla = controlador_nomina.ActualizarAjuste(datos);

                            DataTable nueva_tabla = tabla.Select(condicion).CopyToDataTable();

                            foreach (DataRow registro_act in nueva_tabla.Rows)
                            {
                                r.Pagos = Convert.ToDecimal(registro_act["Pagos"].ToString());
                                r.Deducciones = Convert.ToDecimal(registro_act["Deducciones"].ToString());
                                r.NetoPagado = Convert.ToDecimal(registro_act["NetoPagado"].ToString());
                            }

                            r.Mensaje = string.Format("Valores Actualizados - {0}", r.Mensaje);
                        }

                        Lista_RespuestaDocumentoNominaElectronica.Add(r);

                    }
                    catch (Exception ex)
                    {


                    }
                }
                //}
                //registro.Close();
                //cn_db.Close();
                return Lista_RespuestaDocumentoNominaElectronica;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(string.Format("{0} {1}", ex.Message, resultado));
            }
        }



        public class RespuestaDocumentoNominaElectronica
        {
            public string IdSeguridad { get; set; }
            public bool Enviar { get; set; }
            public int Empresa { get; set; }
            public int Ano { get; set; }
            public int Mes { get; set; }
            public string Empleado { get; set; }
            public string Nombre { get; set; }

            public int Contrato { get; set; }
            public string Documento { get; set; }
            public string FechaEnv { get; set; }
            public decimal Pagos { get; set; }
            public decimal Deducciones { get; set; }
            public decimal NetoPagado { get; set; }
            public string Mensaje { get; set; }
            public string RutaPDF { get; set; }
            public string RutaXML { get; set; }
            public bool VariacionNomina { get; set; }
        }



        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocumentosNominaElectronica/ActualizarAjuste")]
        public HttpResponseMessage ActualizarAjuste(List<RespuestaDocumentoNominaElectronica> objeto)
        {
            ModeloAutenticacion auth = null;
            try
            {

                if (objeto == null)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron registros en la petición");
                }

                if (objeto.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron registros en la petición");
                }
                auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(objeto);
                DataTable datos = JsonConvert.DeserializeObject<DataTable>(json);

                Ctrl_NominaE controlador_nomina = new Ctrl_NominaE(auth);

                //Enviar Ambiente y el set DIAN
                DataTable tabla = new DataTable();

                tabla = controlador_nomina.ActualizarAjuste(datos);

                var resultado = ObtenerRespuesta(tabla);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception e)
            {
                if (e.Message.Contains("El parámetro no es válido"))
                {
                    ReiniciarPool(auth.Empresa_Identificacion, e.StackTrace);
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "El proceso no se ejecuto con exito, por favor intente nuevamente.");
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        /// <summary>
        /// Reinicia el pool de aplicaciones del servicio
        /// </summary>
        /// <param name="tercero">Tercero</param>
        /// <param name="error">Error</param>
        public void ReiniciarPool(string tercero, string error)
        {
            try
            {

                Almacenar(string.Format("{0} : {1}", tercero, error));

                string url_pool = Cl_InfoConfiguracionServer.ObtenerAppSettings("url_pool");
                string url_retorno = string.Empty;

                Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}", url_pool), 1, "");
                try
                {
                    url_retorno = cliente_rest.GET();
                }
                catch (Exception)
                {
                    var cod = cliente_rest.CodHttp;
                }
            }
            catch (Exception e)
            {

            }


        }

        public static void Almacenar(object mensaje)
        {
            StreamWriter sw = null;

            try
            {
                // obtiene la ruta del archivo de auditoria
                string ruta_log = string.Format(@"{0}\logs\", Cl_Directorio.ObtenerDirectorioRaiz());

                // asegura la existencia del archivo
                Cl_Directorio.CrearDirectorio(ruta_log);

                // ruta completa del archivo de auditoria
                ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, "Happgi", Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));

                // asegura la creación del archivo de auditoría
                Cl_Archivo.Crear(ruta_log);

                // valida la existencia del archivo
                if (!Cl_Archivo.ValidarExistencia(ruta_log))
                    throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

                sw = new StreamWriter(ruta_log, true);

                sw.WriteLine(string.Format("{0}", mensaje));
                // sw.Flush(); para borrar lo que ya esta escrito
                sw.Close();

            }
            catch (Exception excepcion)
            {
                Almacenar(string.Concat(mensaje, excepcion.Message));
                //throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }

        }
    }
}