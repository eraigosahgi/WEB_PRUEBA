using FworkHgi;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIWebApi.Controllers
{
    public class BalanzasApiController : ApiController
    {
        [HttpGet]
        [Route("api/Transacciones/Consultar")]
        public HttpResponseMessage Consultar()
        {
            try
            {

                if (CrearConexion())
                {
                    Almacenar("Transacciones/Consultar");
                    var datos = Cl_FuncionesBD.GetTransacciones();
                    Almacenar("Fin de Transacciones/Consultar");
                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, datos);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise los parametros de conexión en el archivo web.config del proyecto HGIWebApi");
                }
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [HttpGet]
        [Route("api/Bodegas/Consultar")]
        public HttpResponseMessage ConsultarBodegas()
        {
            try
            {

                if (CrearConexion())
                {
                    Almacenar("Bodegas/Consultar");
                    var datos = Cl_FuncionesBD.GetBodegas();
                    Almacenar("Fin de Bodegas/Consultar");
                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, datos);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise los parametros de conexión en el archivo web.config del proyecto HGIWebApi");
                }
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [HttpGet]
        [Route("api/Productos/Consultar")]
        public HttpResponseMessage ConsultarProductos()
        {
            try
            {

                if (CrearConexion())
                {
                    Almacenar("Productos/Consultar");
                    var sql = "SELECT StrIdProducto,StrDescripcion,StrUnidad FROM TblProductos";
					ObjVariablesGlobales obj_variables_globales = null;

					Cl_EjecutarSQL ejecuta = new Cl_EjecutarSQL();
                    DataSet datos = ejecuta.SelectSqlDataSet(sql, "TB1",true, ref obj_variables_globales);

                    DataTable result = datos.Tables[0];
                    Almacenar("Fin de Productos/Consultar");
                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise los parametros de conexión en el archivo web.config del proyecto HGIWebApi");
                }
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [HttpGet]
        [Route("api/UnidadMedida/Consultar")]
        public HttpResponseMessage ConsultarUnidadMedida()
        {
            try
            {

                if (CrearConexion())
                {
                    Almacenar("UnidadMedida/Consultar");
                    var sql = "SELECT StrIdUnidad,StrDescripcion FROM TblUnidades";
					ObjVariablesGlobales obj_variables_globales = null;

					Cl_EjecutarSQL ejecuta = new Cl_EjecutarSQL();
                    DataSet datos = ejecuta.SelectSqlDataSet(sql, "TB1",true, ref obj_variables_globales);

                    DataTable result = datos.Tables[0];
                    Almacenar("Fin de UnidadMedida/Consultar");
                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise los parametros de conexión en el archivo web.config del proyecto HGIWebApi");
                }
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        [HttpPost]
        [Route("api/Balanzas/GuardarRegistro")]
        public HttpResponseMessage GuardarRegistro(List<ObjRegistroBalanza> lista_registros)
        {
            try
            {

                if (CrearConexion())
                {
                    Almacenar("Inicio Balanzas/GuardarRegistro");

                    try
                    {
                        Almacenar(string.Format("GuardarRegistro JSON: ", JsonConvert.SerializeObject(lista_registros)));
                    }
                    catch (Exception)
                    {
                    }

                    foreach (ObjRegistroBalanza registro in lista_registros)
                    {
                        try
                        {
                            try
                            {
                                Almacenar(string.Format("registro {0}", JsonConvert.SerializeObject(registro)));
                            }
                            catch (Exception)
                            {

                            }
                           
                            var datos = Cl_FuncionesBD.GuardarRegistroBalanza(registro.IntBodega, registro.StrEANDoc, registro.StrProducto, registro.IntCantidad.ToString(), registro.StrVendedor);
                        }
                        catch (Exception ex)
                        {
                            Almacenar(string.Format("Error en registro {0}", ex.Message));
                        }
                    }

                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
                }
                else
                {
                    Almacenar("No se pudo establecer la conexión, por favor revise los parametros de conexión en el archivo web.config del proyecto HGIWebApi");
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo establecer la conexión, por favor revise los parametros de conexión en el archivo web.config del proyecto HGIWebApi");
                }
            }
            catch (Exception e)
            {
                Almacenar(string.Format("Error api/Balanzas/GuardarRegistro {0}", e.Message));
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Actualiza las variables de conexion
        /// </summary>
        /// <returns></returns>
        public bool CrearConexion()
        {
            Cl_VariablesGlobales.ServidorSQL = ConfigurationManager.AppSettings["Servidor_BD"].ToString();
            Cl_VariablesGlobales.BaseDatosSql = ConfigurationManager.AppSettings["BD"].ToString();
            Cl_VariablesGlobales.UsrSql = ConfigurationManager.AppSettings["UserBD"].ToString();
            Cl_VariablesGlobales.PwdSql = ConfigurationManager.AppSettings["PassBD"].ToString();
            Cl_VariablesGlobales.ModoAut = 1;
            Cl_VariablesGlobales.IdAplicativo = 23;

            Almacenar("Obtener datos de conexion ");
            return true;
        }


        public class ObjRegistroBalanza
        {
            public string IntBodega { get; set; }
            public string StrEANDoc { get; set; }
            public string StrProducto { get; set; }
            public string StrVendedor { get; set; }
            public double IntCantidad { get; set; }

        }

        public void Almacenar(object mensaje)
        {

            try
            {
                if (ConfigurationManager.AppSettings["Log"].ToString() == "1")
                {
                    StreamWriter sw = null;

                    try
                    {
                        // obtiene la ruta del archivo de auditoria
                        string ruta_log = string.Format(@"{0}\logs\", ObtenerDirectorioRaiz());

                        // asegura la existencia del archivo
                        CrearDirectorio(ruta_log);

                        // ruta completa del archivo de auditoria
                        ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, "Balanza", GetFecha().ToString(formato_fecha_hginet));

                        // asegura la creación del archivo de auditoría
                        Crear(ruta_log);

                        // valida la existencia del archivo
                        if (!ValidarExistencia(ruta_log))
                            throw new ApplicationException("Error al obtener la ruta del archivo de log.");

                        sw = new StreamWriter(ruta_log, true);

                        sw.WriteLine(string.Format("{0}", mensaje));
                        // sw.Flush(); para borrar lo que ya esta escrito
                        sw.Close();

                    }
                    catch (Exception excepcion)
                    {

                    }
                }

            }
            catch (Exception)
            {


            }


        }

        public static string ObtenerDirectorioRaiz()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        public static string CrearDirectorio(string ruta)
        {
            if (!ruta.EndsWith(@"\"))
                ruta = string.Format(@"{0}\", ruta);

            if (!Directory.Exists(ruta))
                Directory.CreateDirectory(ruta);

            return ruta;
        }

        public static DateTime GetFecha()
        {
            TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            return TimeZoneInfo.ConvertTime(DateTime.Now, timeZoneInfo);
        }

        public static readonly string formato_fecha_hginet = @"yyyy-MM-dd";

        public static bool Crear(string ruta)
        {
            if (!File.Exists(ruta))
            {
                FileStream fs = File.Create(ruta);
                fs.Close();
            }
            return true;
        }

        public static bool ValidarExistencia(string ruta)
        {
            if (File.Exists(ruta))
                return true;
            else
                return false;
        }

    }
}
