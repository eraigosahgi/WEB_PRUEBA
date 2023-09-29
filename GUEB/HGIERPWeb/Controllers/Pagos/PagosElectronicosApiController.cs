using HGICtrlGeneral.PagosElectronicos;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIERPWeb.Controllers.Pagos
{
    public class PagosElectronicosApiController : ApiController
    {

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/PagosElectronicos/IniciarPago")]
        public HttpResponseMessage IniciarPago(TblPasarelaPagosPI objeto_base, bool completar)
        {
            try
            {

                Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();

                objeto_base.IntIdAplicativo = AplicativosPlataforma.Happgi.GetHashCode();
                objeto_base.StrIdSeguridadComercio = Guid.Parse(Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE"));
                objeto_base.StrAuthToken = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");

                string datos_peticion = ctrl_pagos.IniciarPago(objeto_base, completar);

                string ruta_plataforma = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");



                string ruta_completa = string.Format("{0}/Views/Pago.aspx?IdSeguridad={1}", ruta_plataforma, datos_peticion);

                return Request.CreateResponse(HttpStatusCode.OK, ruta_completa);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        //[AllowAnonymous]
        //[HttpPost]
        //[Route("Api/PagosElectronicos/IniciarPagoHGIPay")]
        //public HttpResponseMessage IniciarPagoHGIPay(TblPasarelaPagosPI objeto_base, bool completar, short tipo_proceso = 0)
        //{
        //    try
        //    {

        //        Utilitario.Almacenar("Se inicia proceso de pago", objeto_base.StrClienteIdentificacion);

        //        Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();

        //        objeto_base.IntIdAplicativo = AplicativosPlataforma.Happgi.GetHashCode();
        //        objeto_base.StrIdSeguridadComercio = Guid.Parse(Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE"));
        //        objeto_base.StrAuthToken = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");

        //        string datos_peticion = ctrl_pagos.IniciarPagoHGIPay(objeto_base, completar, tipo_proceso);

        //        Utilitario.Almacenar("Termino proceso de Iniciar pago ", objeto_base.StrClienteIdentificacion);

        //        return Request.CreateResponse(HttpStatusCode.OK, datos_peticion);
        //    }
        //    catch (Exception excepcion)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
        //    }
        //}

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/PagosElectronicos/IniciarPagoHGIPay")]
        public HttpResponseMessage IniciarPagoHGIPay(TblPasarelaPagosPI objeto_base, bool completar, short tipo_proceso = 0)
        {
            try
            {

                string url_portal_registro = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPortalLicenciamiento");
                string respuesta = string.Empty;

                Cl_ClienteRest<string> cliente = new Cl_ClienteRest<string>(string.Format("{0}/Api/PagosElectronicos/IniciarPagoHGIPay?completar={1}&tipo_proceso={2}", url_portal_registro, completar, tipo_proceso), TipoContenido.Applicationjson.GetHashCode(), "");
                try
                {
                    
                    respuesta = cliente.POST(objeto_base);

                }
                catch (Exception ex)
                {
                    var cod = cliente.CodHttp;
                    Utilitario.Almacenar(ex.Message, objeto_base.StrClienteIdentificacion);
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }


        //Obtiene los documentos y planes de HGIDocs
        [AllowAnonymous]
        [HttpGet]
        [Route("api/ObtenerPlanesHgiDocs")]
        public IHttpActionResult ObtenerPlanesHgiDocs(string Facturador)
        {
            try
            {
                string url_portal_registro = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPlataformaHGIDocs");
                dynamic respuesta;

                Cl_ClienteRest<dynamic> cliente = new Cl_ClienteRest<dynamic>(string.Format("{0}/Api/ObtenerPlanesHgiDocs?Facturador={1}", url_portal_registro, Facturador), TipoContenido.Applicationjson.GetHashCode(), "");
                try
                {

                    respuesta = cliente.GET();
                    return Ok(respuesta);

                }
                catch (Exception ex)
                {
                    var cod = cliente.CodHttp;                   
                }
                return Ok();
            }
            catch (Exception)
            {
                return Ok();
            }

        }

        [AllowAnonymous]
        [HttpGet]
        [Route("api/ObtenerSaldoHgiDocs")]
        public IHttpActionResult ObtenerSaldoHgiDocs(string Facturador)
        {
            try
            {
                string url_portal_registro = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPlataformaHGIDocs");
                dynamic respuesta;

                Cl_ClienteRest<dynamic> cliente = new Cl_ClienteRest<dynamic>(string.Format("{0}/Api/ObtenerSaldoHgiDocs?Facturador={1}", url_portal_registro, Facturador), TipoContenido.Applicationjson.GetHashCode(), "");
                try
                {

                    respuesta = cliente.GET();
                    return Ok(respuesta);

                }
                catch (Exception ex)
                {
                    var cod = cliente.CodHttp;
                }
                return Ok();
            }
            catch (Exception)
            {
                return Ok();
            }
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("api/HgipayActualizarPago")]
        public IHttpActionResult HgipayActualizarPago(ObjResumenPago datos)
        {
            try
            {
                //Almacena la peticion tal y como llega de hgipay
                try
                {


                    Ctrl_Pagos ctrl = new Ctrl_Pagos();

                    //var datos = ctrl.ConsultarEstadoPagoHGIPay(Objeto.payment_identifier);
                    Utilitario.Almacenar("HgipayActualizarPago ", datos.StrClienteIdentificacion);
                    Utilitario.Almacenar("HgipayActualizarPago Estado:" + datos.Estado, datos.StrClienteIdentificacion);
                    if (datos.Estado == 0)
                    {
                        Utilitario.Almacenar("HgipayActualizarPago  Pago Aprobado ", datos.StrClienteIdentificacion);

                        Utilitario.Almacenar(JsonConvert.SerializeObject(datos), datos.StrClienteIdentificacion);
                        ctrl.NotificacionCompra(datos);
                        Utilitario.Almacenar("HgipayActualizarPago  Pago Aprobado Envia Notificacion", datos.StrClienteIdentificacion);
                    }
                    else
                    {
                        Utilitario.Almacenar("HgipayActualizarPago Pago no aprobado Estado: " + datos.Estado, datos.StrClienteIdentificacion);
                        string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                        string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");

                        string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, datos.StrClienteIdentificacion);

                        try
                        {
                            if (datos.Estado != 2)
                            {
                                Utilitario.Almacenar("HgipayActualizarPago eliminar json de licencia por pago fallido o rechazado", datos.StrClienteIdentificacion);
                                Cl_Archivo.Borrar(ruta_licencia_completa);
                            }
                        }
                        catch (Exception) { }
                    }

                }
                catch (Exception) { }

                return Ok();
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("Error HgipayActualizarPago " + excepcion.Message, datos.StrClienteIdentificacion);
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/HgipayNuevoCliente")]
        public IHttpActionResult HgipayNuevoCliente(ObjResumenPago datos)
        {
            try
            {

                try
                {
                    Ctrl_Pagos ctrl = new Ctrl_Pagos();

                    Utilitario.Almacenar("HgipayNuevoCliente ", datos.StrClienteIdentificacion);

                    string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                    string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");
                    string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, datos.StrClienteIdentificacion);

                    Utilitario.Almacenar("HgipayNuevoCliente ruta_licencia_completa: " + ruta_licencia_completa, datos.StrClienteIdentificacion);

                    //Aprobado
                    if (datos.Estado == 0)
                    {
                        RespuestaLicenciaHappgi respuesta_licencia = null;
                        Utilitario.Almacenar("HgipayNuevoCliente Estado aprobado", datos.StrClienteIdentificacion);
                        //validar existencia de archivo json de licencia
                        if (File.Exists(ruta_licencia_completa))
                        {
                            Utilitario.Almacenar("HgipayNuevoCliente Si existe archivo de licencia", datos.StrClienteIdentificacion);

                            var webRequest = WebRequest.Create(ruta_licencia_completa);
                            using (var response = webRequest.GetResponse())
                            using (var content = response.GetResponseStream())
                            using (var reader = new StreamReader(content))
                            {
                                Utilitario.Almacenar("HgipayNuevoCliente recibe el reader ", datos.StrClienteIdentificacion);

                                string json = reader.ReadToEnd();
                                if (!string.IsNullOrWhiteSpace(json))
                                {
                                    Utilitario.Almacenar("HgipayNuevoCliente !string.IsNullOrWhiteSpace(json) ", datos.StrClienteIdentificacion);
                                    try
                                    {

                                        respuesta_licencia = JsonConvert.DeserializeObject<RespuestaLicenciaHappgi>(json);
                                        Utilitario.Almacenar("HgipayNuevoCliente respuesta_licencia " + respuesta_licencia, datos.StrClienteIdentificacion);

                                        if (respuesta_licencia != null)
                                        {
                                            Utilitario.Almacenar("HgipayNuevoCliente respuesta_licencia != null ", datos.StrClienteIdentificacion);

                                            if (respuesta_licencia.InfoServidor == null)
                                            {
                                                Utilitario.Almacenar("HgipayNuevoCliente respuesta_licencia.InfoServidor == null ", datos.StrClienteIdentificacion);
                                                //Crear base de datos

                                                string nombre_bd = string.Format("HP{0}", respuesta_licencia.TerceroIdentificacion);

                                                Utilitario.Almacenar("HgipayNuevoCliente nombre_bd: " + nombre_bd, datos.StrClienteIdentificacion);

                                                string ruta_rest = string.Format("{0}/Api/CrearClienteNuevo?nombre_db={1}&edicion={2}&enviar_correo=true", respuesta_licencia.IP, nombre_bd, respuesta_licencia.LicenciasRegistradas.FirstOrDefault().EdicionAplicativo);

                                                Utilitario.Almacenar("HgipayNuevoCliente ruta_rest: " + ruta_rest, datos.StrClienteIdentificacion);

                                                TblEmpresas datos_empresa = new TblEmpresas();
                                                datos_empresa.StrNit = respuesta_licencia.TerceroIdentificacion;
                                                datos_empresa.StrDV = respuesta_licencia.TerceroDv;
                                                datos_empresa.StrEmpresa = respuesta_licencia.TerceroNombre;
                                                datos_empresa.StrTipoId = respuesta_licencia.TerceroTipoId;
                                                datos_empresa.StrMail = respuesta_licencia.TerceroEmail;
                                                datos_empresa.StrDireccion = respuesta_licencia.TerceroDireccion;
                                                datos_empresa.StrTelefono = respuesta_licencia.TerceroTelefono;
                                                datos_empresa.IntTipoPersona = respuesta_licencia.TerceroTipoPersona;

                                                Cl_ClienteRest<InformacionServidor> cliente = new Cl_ClienteRest<InformacionServidor>(string.Format("{0}", ruta_rest), TipoContenido.Applicationjson.GetHashCode(), "");
                                                try
                                                {
                                                    InformacionServidor respuesta = cliente.POST(datos_empresa);
                                                    respuesta_licencia.InfoServidor = new InformacionServidor();
                                                    respuesta_licencia.InfoServidor = respuesta;
                                                }
                                                catch (Exception ex)
                                                {
                                                    var cod = cliente.CodHttp;
                                                    Utilitario.Almacenar(ex.Message, datos.StrClienteIdentificacion);
                                                    throw new ApplicationException(ex.Message, ex.InnerException);
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception exception)
                                    {
                                        Utilitario.Almacenar(exception.Message, datos.StrClienteIdentificacion);
                                    }
                                }
                            }
                            if (respuesta_licencia != null)
                            {
                                Cl_ValidacionesLicencia.LicenciaTemporalHappgi(respuesta_licencia, ruta_fisica, true);
                                //Crear archivo json de licencia
                                Utilitario.Almacenar(JsonConvert.SerializeObject(datos), datos.StrClienteIdentificacion);
                                ctrl.NotificacionCompra(datos, respuesta_licencia);
                            }

                        }
                    }
                    else
                    {
                        try
                        {
                            Cl_Archivo.Borrar(ruta_licencia_completa);
                        }
                        catch (Exception) { }
                    }

                }
                catch (Exception exception)
                {
                    Utilitario.Almacenar(exception.Message, datos.StrClienteIdentificacion);
                }

                return Ok();
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar(excepcion.Message, datos.StrClienteIdentificacion);
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("api/HgipayRecargaPlan")]
        public IHttpActionResult HgipayRecargaPlan(ObjResumenPago datos)
        {
            try
            {
                //Almacena la peticion tal y como llega de Payvalida
                try
                {
                    Ctrl_Pagos ctrl = new Ctrl_Pagos();

                    string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                    string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaRecargasFE).Replace("\\", @"\");
                    string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, datos.StrClienteIdentificacion).Replace("\\", @"\");

                    //Aprobado
                    if (datos.Estado == 0)
                    {
                        //validar existencia de archivo json de licencia
                        if (File.Exists(ruta_licencia_completa))
                        {
                            var webRequest = WebRequest.Create(ruta_licencia_completa);
                            using (var response = webRequest.GetResponse())
                            using (var content = response.GetResponseStream())
                            using (var reader = new StreamReader(content))
                            {

                                string json = reader.ReadToEnd();

                                if (!string.IsNullOrWhiteSpace(json))
                                {

                                    try
                                    {

                                        RecargaDocsFE datos_recarga = JsonConvert.DeserializeObject<RecargaDocsFE>(json);

                                        Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();

                                        //                              string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                                        //                              int ambiente_app = Convert.ToInt32(Cl_InfoConfiguracionServer.ObtenerAppSettings("AmbienteFE"));
                                        //string url_plataforma_fe = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(ambiente_app), 1);

                                        string url_plataforma_fe = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPlataformaHGIDocs");


                                        //Crear plan en FE
                                        string ruta_rest = string.Format("{0}/api/RecargaDocumentosHappgi?identificador_unico={1}&facturador={2}&cantidad={3}&valor_total={4}&fecha_vencimiento={5}", url_plataforma_fe, "1f23ea1564af496f93731d46583f13b5", datos_recarga.TerceroIdentificacion, datos_recarga.CantidadDocumentos, datos_recarga.ValorTotal.ToString().Replace(",", "."), datos_recarga.FechaVencimiento.Date);

                                        Cl_ClienteRest<string> cliente = new Cl_ClienteRest<string>(string.Format("{0}", ruta_rest), TipoContenido.Applicationjson.GetHashCode(), "");

                                        try
                                        {

                                            string respuesta = cliente.POST(datos);

                                            if (respuesta.Equals("Identificador unico, incorrecto"))
                                            {
                                                Utilitario.Almacenar(respuesta, datos.StrClienteIdentificacion);
                                                throw new ApplicationException(respuesta);
                                            }

                                            Utilitario.Almacenar(respuesta, datos.StrClienteIdentificacion);
                                        }
                                        catch (Exception ex)
                                        {

                                            Utilitario.Almacenar(ex.Message, datos.StrClienteIdentificacion);
                                            var cod = cliente.CodHttp;
                                            throw new ApplicationException(ex.Message, ex.InnerException);
                                        }
                                    }
                                    catch (Exception exception)
                                    {
                                        throw new ApplicationException(exception.Message, exception.InnerException);
                                    }
                                }
                            }

                            try
                            {
                                Cl_Archivo.Borrar(ruta_licencia_completa);
                            }
                            catch (Exception) { }
                            ctrl.NotificacionCompra(datos);
                        }

                    }
                    else if (datos.Estado == 1 || datos.Estado == 3)
                    {
                        try
                        {
                            Cl_Archivo.Borrar(ruta_licencia_completa);
                        }
                        catch (Exception) { }
                    }


                }
                catch (Exception exception)
                {
                    throw new ApplicationException(exception.Message, exception.InnerException);
                }

                return Ok();
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar(excepcion.Message, datos.StrClienteIdentificacion);
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        //[AllowAnonymous]
        //[HttpPost]
        //[Route("api/HgipayActualizarPago2")]
        //public IHttpActionResult HgipayActualizarPago2(string payment_identifier)
        //{
        //    try
        //    {
        //        //Almacena la peticion tal y como llega de Payvalida
        //        try
        //        {
        //            Ctrl_Pagos ctrl = new Ctrl_Pagos();

        //            var datos = ctrl.ConsultarEstadoPagoHGIPay(payment_identifier);

        //            if (datos.Estado == "0")
        //            {
        //                ctrl.NotificacionCompra(datos);
        //            }
        //            else
        //            {
        //                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
        //                string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");

        //                string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, datos.StrClienteIdentificacion);

        //                try
        //                {
        //                    Cl_Archivo.Borrar(ruta_licencia_completa);
        //                }
        //                catch (Exception) { }
        //            }

        //        }
        //        catch (Exception) { }

        //        return Ok();
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }
        //}


        [AllowAnonymous]
        [HttpGet]
        [Route("api/HgipayConsultarPago")]
        public HttpResponseMessage HgipayConsultarPago(string payment_identifier)
        {
            try
            {
                Ctrl_Pagos ctrl = new Ctrl_Pagos();
                Utilitario.Almacenar("HgipayConsultarPago", "Happgi");
                var datos = ctrl.ConsultarEstadoPagoHGIPay(payment_identifier);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("excepcion HgipayConsultarPago " + excepcion.Message, "Happgi");
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
