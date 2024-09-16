using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Configuration;
using System.Web.Http;

namespace HGIERPWeb.Controllers.Registro
{
    public class LicenciamientoApiController : ApiController
    {
        [AllowAnonymous]
        [HttpGet]
        [Route("Api/Licenciamiento/ValidacionLicencia")]
        public HttpResponseMessage ValidacionLicencia(string identificacion_empresa, bool eliminar_archivo = false)
        {
            try
            {
                string cod_app = CodigosAplicativo.Happgi.GetHashCode().ToString();

                Peticion objeto_peticion = new Peticion();
                objeto_peticion.CodigoAplicativo = cod_app;
                objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
                objeto_peticion.EdicionAplicativo = 99;

                ValidarLicencia datos_licencia = new ValidarLicencia();
                datos_licencia.CodigoAplicativo = cod_app;
                datos_licencia.CodigoCompania = "-1";
                datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                datos_licencia.IdentificacionEmpresa = identificacion_empresa;

                // obtiene el parámetro de configuración para consultar la URL de Plataforma
                string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();

                //Se valida para que siempre elimine el archivo ya que estamos teniendo inconveniente con la renovacion de los contratos
                RespuestaLicenciaHappgi respuesta_licencia = ctl_licencia.ProcesarLicenciaHappgi(objeto_peticion, datos_licencia, ruta_plataforma_servicios, ruta_fisica, eliminar_archivo);

                if (DateTime.Now > respuesta_licencia.FechaVencimientoGracia && respuesta_licencia.Notificacion.Codigo == NotificacionCodigo.OK)
                {
                    return Request.CreateResponse(HttpStatusCode.Conflict, "Contrato no esta vigente");
                }

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Api/Licenciamiento/ELiminarJsonLicencias")]
        public HttpResponseMessage ELiminarJsonLicencias()
        {
            try
            {
                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
                bool respuesta_licencia = ctl_licencia.ELiminarJsonLicencias(ruta_fisica);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Api/Licenciamiento/ELiminarJsonLicenciaTercero")]
        public HttpResponseMessage ELiminarJsonLicenciaTercero(string identificacion)
        {
            try
            {
                // obtiene el parámetro de configuración para almacenar los archivos físicos
             

                Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();

                Utilitario.Almacenar("ELiminarJsonLicenciaTercero ", identificacion);

                string respuesta_licencia = ctl_licencia.ELiminarJsonLicenciaTercero(identificacion);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }


       

        [AllowAnonymous]
        [HttpGet]
        [Route("Api/Licenciamiento/ValidacionLicenciaEcommerce")]
        public HttpResponseMessage ValidacionLicenciaEcommerce()
        {
            try
            {
                RespuestaLicenciamiento respuesta_licencia = new RespuestaLicenciamiento();
                respuesta_licencia.IdentificacionEmpresa = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_NitEmpresa");
                respuesta_licencia.CodigoAplicativo = CodigosAplicativo.HGIEcommerce.GetHashCode().ToString();
                respuesta_licencia.CompaniaCodigo = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_CodigoCia");

                respuesta_licencia.DatosAdicionales = new InformacionAdicional();
                respuesta_licencia.DatosAdicionales.RutaServiciosWeb = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_IpServicios");
                respuesta_licencia.DatosAdicionales.CodigoEmpresa = Convert.ToInt16(Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_CodigoEmpresa"));
                respuesta_licencia.DatosAdicionales.RutaPublicaEcommerce = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_RutaPublica");
                respuesta_licencia.DatosAdicionales.InfoServidor = new InformacionServidor();
                respuesta_licencia.DatosAdicionales.InfoServidor.IdentificacionEmpresa = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_NitEmpresa");
                respuesta_licencia.DatosAdicionales.InfoServidor.Servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_ServidorBD");
                respuesta_licencia.DatosAdicionales.InfoServidor.BaseDatos = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_NombreBD");
                respuesta_licencia.DatosAdicionales.InfoServidor.UsuarioBd = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_UserBD");
                respuesta_licencia.DatosAdicionales.InfoServidor.ClaveBaseDatos = Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_PassBD");
                respuesta_licencia.DatosAdicionales.InfoServidor.CodigoEmpresaEcommerce = Convert.ToInt16(Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_CodigoEmpresa"));

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/Licenciamiento/LicenciaTemporal")]
        public HttpResponseMessage LicenciaTemporal(RespuestaLicenciaHappgi licencia_temporal, bool nueva_licencia = false)
        {
            try
            {
                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                Cl_ValidacionesLicencia.LicenciaTemporalHappgi(licencia_temporal, ruta_fisica, nueva_licencia);

                return Request.CreateResponse(HttpStatusCode.OK, new RespuestaLicenciaHappgi());
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/Licenciamiento/RecargaDocsFETemporal")]
        public HttpResponseMessage RecargaDocsFETemporal(RecargaDocsFE datos_recarga)
        {
            try
            {
                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                Cl_ValidacionesLicencia.RecargaDocsFETemporal(datos_recarga, ruta_fisica);

                return Request.CreateResponse(HttpStatusCode.OK, new RespuestaLicenciaHappgi());
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        public class Versiones
        {
            public string Version { get; set; }
            public string Descripcion { get; set; }
            public string Ruta { get; set; }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("api/Registro/RutaVersionEcommerce")]
        public HttpResponseMessage RutaVersionEcommerce(string version_bd, string identificacion_empresa)
        {
            try
            {
                string ruta_redireccion = string.Empty;

                string version_base = version_bd.Substring(0, 5);

                string ruta_directorio = AppDomain.CurrentDomain.BaseDirectory + "\\RutasEcommerce.json";

                IList<Versiones> versiones = new List<Versiones>();

                // lee el archivo Json con las versiones disponibles
                using (StreamReader file = File.OpenText(ruta_directorio))
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    JObject o2 = (JObject)JToken.ReadFrom(reader);
                    JArray a = (JArray)o2["RutasEcommerce"];

                    versiones = a.ToObject<IList<Versiones>>();

                    Versiones version = null;

                    if (identificacion_empresa.Equals("8890") || identificacion_empresa.Equals("8889") || identificacion_empresa.Equals("8888"))
                    {
                        version = versiones.Where(_url => _url.Version.Substring(0, 4).Equals(identificacion_empresa)).FirstOrDefault();
                    }
                    else
                    {
                        version = versiones.Where(_url => _url.Version.Substring(0, 5).Equals(version_base)).FirstOrDefault();
                    }

                    if (version != null)
                        ruta_redireccion = version.Ruta;
                    else
                        throw new Exception("La plataforma no se encuentra disponible en su versión actual.");
                }


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, ruta_redireccion);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para consultar lista de planes.
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("api/Planes/Consultar")]
        public HttpResponseMessage ConsultarPlanes()
        {
            // Obtener ruta servicio
            string url_portal_licenciamiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPortalLicenciamiento");

            List<dynamic> respuesta = new List<dynamic>();

            try
            {
                // Consumir servicio
                Cl_ClienteRest<List<dynamic>> cliente_rest = new Cl_ClienteRest<List<dynamic>>(string.Format("{0}/api/planes/consultarhappgi", url_portal_licenciamiento), 1, "");

                //object resultado;

                try
                {
                    // Consumir servicio
                    respuesta = cliente_rest.GET();

                    //// Conversión temporal nombre campos lista para que funcione con las listas actuales sin tener que modificarlas
                    //resultado = respuesta.Select(d => new
                    //{
                    //    idPlan = d.Codigo,
                    //    nombrePlan = d.Descripcion,
                    //    ordenPlan = d.ordenPlan,
                    //}).OrderBy(ob => ob.ordenPlan).ToArray();
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
            }
            catch (Exception ex)
            {
                //var cod = cliente_rest.CodHttp;
                //throw new ApplicationException(ex.Message, ex.InnerException);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para consultar lista de módulos por plan.
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("api/ModulosPlan/Consultar")]
        public HttpResponseMessage ConsultarModulosPlan(int id_plan)
        {
            // Obtener ruta servicio
            string url_portal_licenciamiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPortalLicenciamiento");

            List<ObjetoResModulos> respuesta = new List<ObjetoResModulos>();

            object resultado;

            try
            {
                // Consumir servicio
                Cl_ClienteRest<List<ObjetoResModulos>> cliente_rest = new Cl_ClienteRest<List<ObjetoResModulos>>(string.Format("{0}/api/modulosplan/consultar?idplan={1}", url_portal_licenciamiento, id_plan), 1, "");

                try
                {
                    // Consumir servicio
                    respuesta = cliente_rest.GET();

                    // Conversión temporal nombre campos lista para que funcione con las listas actuales sin tener que modificarlas
                    resultado = respuesta.Select(d => new
                    {
                        AplicacionCodigo = d.Codigo,
                        AplicacionDescripcion = d.Descripcion,
                    });
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                //var cod = cliente_rest.CodHttp;
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        /// <summary>
        /// Método para consultar lista de recargas por plan.
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("api/PlanRecarga/Consultar")]
        public HttpResponseMessage ConsultarRecargaPlan(int id_plan)
        {
            // Obtener ruta servicio
            string url_portal_licenciamiento = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPortalLicenciamiento");

            List<ObjetoRespRecarga> respuesta = new List<ObjetoRespRecarga>();

            try
            {
                // Consumir servicio
                Cl_ClienteRest<List<ObjetoRespRecarga>> cliente_rest = new Cl_ClienteRest<List<ObjetoRespRecarga>>(string.Format("{0}/api/planrecarga/consultar?idplan={1}", url_portal_licenciamiento, id_plan), 1, "");

                object resultado;

                try
                {
                    // Consumir servicio
                    respuesta = cliente_rest.GET();

                    // Conversión temporal nombre campos lista para que funcione con las listas actuales sin tener que modificarlas
                    resultado = respuesta.Select(d => new
                    {
                        Codigo = d.Codigo,
                        Descripcion = d.Descripcion,
                        cantidad = d.Cantidad,
                        valor = d.Valor,
                        Impuesto = d.Impuesto,
                        Total = d.Total,
                    });
                }
                catch (Exception ex)
                {
                    var cod = cliente_rest.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                //var cod = cliente_rest.CodHttp;
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public class ObjetoRespuestaPlanes
        {
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
            public int ordenPlan { get; set; }
        }

        public class ObjetoResModulos
        {
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
        }

        public class ObjetoRespRecarga
        {
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
            public string Cantidad { get; set; }
            public string Valor { get; set; }
            public string Impuesto { get; set; }
            public string Total { get; set; }
        }
    }
}
