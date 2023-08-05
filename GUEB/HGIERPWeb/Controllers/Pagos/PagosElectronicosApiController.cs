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

        [AllowAnonymous]
        [HttpPost]
        [Route("Api/PagosElectronicos/IniciarPagoHGIPay")]
        public HttpResponseMessage IniciarPagoHGIPay(TblPasarelaPagosPI objeto_base, bool completar, bool nueva_licencia = false)
        {
            try
            {
                Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();

                objeto_base.IntIdAplicativo = AplicativosPlataforma.Happgi.GetHashCode();
                objeto_base.StrIdSeguridadComercio = Guid.Parse(Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE"));
                objeto_base.StrAuthToken = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");

                string datos_peticion = ctrl_pagos.IniciarPagoHGIPay(objeto_base, completar, nueva_licencia);

                return Request.CreateResponse(HttpStatusCode.OK, datos_peticion);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/HgipayActualizarPago")]
        public IHttpActionResult HgipayActualizarPago(ObjResumenPago datos)
        {
            try
            {
                //Almacena la peticion tal y como llega de Payvalida
                try
                {
                    Ctrl_Pagos ctrl = new Ctrl_Pagos();

                    //var datos = ctrl.ConsultarEstadoPagoHGIPay(Objeto.payment_identifier);

                    if (datos.Estado == 0)
                    {
                        Utilitario.Almacenar(JsonConvert.SerializeObject(datos), datos.StrClienteIdentificacion);
                        ctrl.NotificacionCompra(datos);
                    }
                    else
                    {
                        string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                        string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");

                        string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, datos.StrClienteIdentificacion);

                        try
                        {
                            if (datos.Estado != 2)
                            {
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
                //Almacena la peticion tal y como llega de Payvalida
                try
                {
                    Ctrl_Pagos ctrl = new Ctrl_Pagos();
                    //var datos = ctrl.ConsultarEstadoPagoHGIPay(Objeto.payment_identifier);

                    string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                    string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");
                    string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, datos.StrClienteIdentificacion);

                    //Aprobado
                    if (datos.Estado == 0)
                    {
                        RespuestaLicenciaHappgi respuesta_licencia = null;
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
                                        respuesta_licencia = JsonConvert.DeserializeObject<RespuestaLicenciaHappgi>(json);

                                        if (respuesta_licencia != null)
                                        {
                                            if (respuesta_licencia.InfoServidor == null)
                                            {
                                                //Crear base de datos

                                                string nombre_bd = string.Format("HP{0}", respuesta_licencia.TerceroIdentificacion);

                                                string ruta_rest = string.Format("{0}/Api/CrearClienteNuevo?nombre_db={1}&edicion={2}&enviar_correo=true", respuesta_licencia.IP, nombre_bd, respuesta_licencia.LicenciasRegistradas.FirstOrDefault().EdicionAplicativo);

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
                var datos = ctrl.ConsultarEstadoPagoHGIPay(payment_identifier);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
