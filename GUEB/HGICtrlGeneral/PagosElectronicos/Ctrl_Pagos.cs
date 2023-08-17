using HGICtrlGeneral.Correos;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.PagosElectronicos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.PagosElectronicos
{
    public class Ctrl_Pagos
    {

        #region HGIPay

        /// <summary>
        /// Construye el objeto de la petición e inicia el proceso de de pagos.
        /// Retorna la url de redireccción al comercio.
        /// </summary>
        /// <param name="objeto_base"></param>
        /// <param name="completar"></param>
        /// <param name="tipo_proceso">0: Renovación/Mejora - 1: Compra (Cliente nuevo) - 2: Recarga Planes</param>
        /// <returns></returns>
        public string IniciarPagoHGIPay(TblPasarelaPagosPI objeto_base, bool completar = false, short tipo_proceso = 0)
        {
            try
            {
                RegistroHGIPagos RegHGIPagos = new RegistroHGIPagos();
                RegHGIPagos.country = 343;
                RegHGIPagos.description = objeto_base.StrDescripcionPago;
                RegHGIPagos.email = objeto_base.StrClienteEmail;
                RegHGIPagos.payment_identifier = Guid.NewGuid();
                RegHGIPagos.money = "COP";
                RegHGIPagos.client = (string.IsNullOrEmpty(objeto_base.StrIdTercero)) ? objeto_base.StrAuthToken : objeto_base.StrIdTercero;
                RegHGIPagos.iva = "0.0";
                RegHGIPagos.user_di = objeto_base.StrClienteTipoId;
                RegHGIPagos.method = objeto_base.IntPagoFormaPago.ToString();

                try
                {
                    RegHGIPagos.name = objeto_base.StrClienteNombre;
                }
                catch (Exception)
                {
                    RegHGIPagos.name = objeto_base.StrClienteNombre;
                }

                RegHGIPagos.di = objeto_base.StrClienteIdentificacion;
                RegHGIPagos.ComercioHGIpay = objeto_base.StrIdSeguridadComercio.ToString();
                RegHGIPagos.mobile_phone = objeto_base.StrClienteTelefono;
                RegHGIPagos.amount = objeto_base.IntValor.ToString();
                RegHGIPagos.datakey = Cl_InfoConfiguracionServer.ObtenerAppSettings("Datakey_Pagos");

                switch (tipo_proceso)
                {
                    //RENOVACIÓN / MEJORA
                    case 0:
                        RegHGIPagos.url_confirmation = string.Format("{0}/api/HgipayActualizarPago", Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublica_Happgi"));
                        RegHGIPagos.url_response = "";
                        Utilitario.Almacenar("Se inicia proceso de pago RENOVACIÓN / MEJORA ", objeto_base.StrClienteIdentificacion);
                        break;

                    //COMPRA (NUEVO CLIENTE)
                    case 1:
                        RegHGIPagos.url_confirmation = string.Format("{0}/api/HgipayNuevoCliente", Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublica_Happgi"));
                        RegHGIPagos.url_response = string.Format("{0}/registro.html", Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlComercialHappgi"));
                        Utilitario.Almacenar("Se inicia proceso de pago COMPRA (NUEVO CLIENTE) ", objeto_base.StrClienteIdentificacion);
                        break;

                    //RECARGA PLAN
                    case 2:
                        RegHGIPagos.url_confirmation = string.Format("{0}/api/HgipayRecargaPlan", Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublica_Happgi"));
                        RegHGIPagos.url_response = "";
                        Utilitario.Almacenar("Se inicia proceso de pago RECARGA PLAN ", objeto_base.StrClienteIdentificacion);
                        break;

                    default:
                        RegHGIPagos.url_confirmation = "";
                        RegHGIPagos.url_response = "";
                        Utilitario.Almacenar("Se inicia proceso de pago Sin Opcion Clara ", objeto_base.StrClienteIdentificacion);
                        break;
                }

                if (string.IsNullOrEmpty(Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublica_HGIPay")))
                {
                    throw new ApplicationException("No se ha definido una URL para HGIPay");
                }
                string UrlHGIPasarelaPagos = string.Format("{0}registrar", Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublica_HGIPay"));

                var Result = RegistrarPago(RegHGIPagos, UrlHGIPasarelaPagos);
                ////Se asigna la url que retorna el servicio de HGIPay
                string ruta_inicio = Result.url_response;

                return ruta_inicio;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Registra el pago directamente en HGIPay
        /// </summary>
        /// <param name="Datos"></param>
        /// <param name="UrlHgipay"></param>
        /// <returns></returns>
        public RegistroHGIPagos_Respuesta RegistrarPago(RegistroHGIPagos Datos, string UrlHgipay)
        {

            try
            {
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(UrlHgipay);

                request.Method = "POST";
                request.ContentType = "application/json";

                string ObjeDatos = JsonConvert.SerializeObject(Datos);

                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                byte[] bytes = encoding.GetBytes(ObjeDatos);

                request.ContentLength = bytes.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(bytes, 0, bytes.Length);
                }
                string resp = string.Empty;

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    resp = reader.ReadToEnd();
                }

                RegistroHGIPagos_Respuesta Result = new RegistroHGIPagos_Respuesta();

                ResultadoPrevioRegistroHGIPasarelaPagos datos;
                try
                {
                    datos = JsonConvert.DeserializeObject<ResultadoPrevioRegistroHGIPasarelaPagos>(resp);
                    if (datos.CODE != "0000")
                    {
                        throw new ApplicationException(datos.DESC);
                    }

                }
                catch (Exception ex)
                {
                    string error = ex.Message;
                    throw;
                }

                try
                {
                    Result.Estado = datos.DATA.Estado;
                    Result.IdSeguridad = datos.DATA.IdSeguridad;
                    Result.url_response = datos.DATA.url_response;
                    Result.TicketId = datos.DATA.TicketId;

                }
                catch (Exception e)
                {
                    var resultado_error = JsonConvert.DeserializeObject<ResultadoPrevioRegistroHGIPasarelaPagos>(resp);

                }

                return Result;
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("Error en el proceso de pago  " + excepcion.Message, Datos.client);
                throw new ApplicationException(string.Format("Error Registro HGI Pasarela Pagos : {0}", excepcion.Message));
            }

        }

        /// <summary>
        /// Consulta el estado de un pago en hgipay
        /// </summary>
        /// <param name="IdSeguridad"></param>
        /// <returns></returns>
        public RespuestaHGIPagos ConsultarEstadoPagoHGIPay(string IdSeguridad)
        {
            Utilitario.Almacenar("ConsultarEstadoPagoHGIPay ", "Happgi");
            string UrlPasarela = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublica_HGIPay");
            Utilitario.Almacenar("RutaPublica_HGIPay " + UrlPasarela, "Happgi");
            string Datakey_Pagos = Cl_InfoConfiguracionServer.ObtenerAppSettings("Datakey_Pagos");
            Utilitario.Almacenar("Datakey_Pagos " + Datakey_Pagos, "Happgi");

            RespuestaHGIPagos respuesta = new RespuestaHGIPagos();

            try
            {

                ServicePointManager.Expect100Continue = true;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                string resp;
                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format("{0}/ConsultarID?datakey={1}&IdSeguridad={2}", UrlPasarela, Datakey_Pagos, IdSeguridad));

                try
                {
                    Utilitario.Almacenar("request url " + string.Format("{0}/ConsultarID?datakey={1}&IdSeguridad={2}", UrlPasarela, Datakey_Pagos, IdSeguridad), "Happgi");
                }
                catch (Exception)
                {
                    
                }

                //request.UseDefaultCredentials = true;
                //request.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

                request.Method = "GET";
                //request.ContentType = "application/json; charset=utf-8";
                //request.Accept = "application/json; charset=utf-8";

                Utilitario.Almacenar("request 2", "Happgi");
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                Utilitario.Almacenar("request 3", "Happgi");
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    Utilitario.Almacenar("StreamReader ", "Happgi");
                    resp = reader.ReadToEnd();
                    respuesta = JsonConvert.DeserializeObject<RespuestaHGIPagos>(resp);
                }

                try
                {
                    throw new ApplicationException(string.Format("Salio de la consulta VerificarRespPago: {0}", JsonConvert.SerializeObject(respuesta)));
                }
                catch (Exception ex)
                {
                    Utilitario.Almacenar("ex StreamReader " + ex.Message, "Happgi");
                }

                return respuesta;
            }
            catch (WebException ex)
            {
                Utilitario.Almacenar("ex StreamReader2 " + ex.Message, "Happgi");
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
            catch (Exception ex)
            {
                Utilitario.Almacenar("ex StreamReader3 " + ex.Message, "Happgi");
                throw;
            }
        }


        /// <summary>
        /// Notifica al area encargada sobre el pago realizado desde happgi por renovacion o mejora de plan
        /// </summary>
        /// <param name="pago"></param>
        public void NotificacionCompra(ObjResumenPago pago, RespuestaLicenciaHappgi licencia = null)
        {
            try
            {
                string destinatario_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");
                string url_plataforma = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
                string MailAdministracion = Cl_InfoConfiguracionServer.ObtenerAppSettings("Email_Administrativo");
                string EmpresaPagos = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");
                string Serial = Cl_InfoConfiguracionServer.ObtenerAppSettings("AplicacionPlataformaServicios");

                /*NOTIFICACIÓN CLIENTE*/
                string ruta_plantilla_html_cliente = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_notificacion_renovacion_happgi.html");
                ruta_plantilla_html_cliente = string.Format("{0}", ruta_plantilla_html_cliente);


                if (!string.IsNullOrWhiteSpace(ruta_plantilla_html_cliente))
                {
                    FileInfo file = new FileInfo(ruta_plantilla_html_cliente);
                    string contenido_html = file.OpenText().ReadToEnd();
                    List<DestinatarioEmail> lista_destinatario = new List<DestinatarioEmail>();
                    //if (datos_comprador != null)
                    //{
                    string nombre_cliente = string.Format("{0} {1}", pago.Referencia1, pago.Referencia2);
                    contenido_html = contenido_html.Replace("{NombreCompletoCliente}", nombre_cliente);
                    DestinatarioEmail destinatario = new DestinatarioEmail();
                    destinatario.Email = MailAdministracion;
                    destinatario.Nombre = nombre_cliente;
                    destinatario.Tipo = TipoDestinatario.Para;
                    lista_destinatario.Add(destinatario);

                    destinatario = new DestinatarioEmail();
                    destinatario.Email = destinatario_defecto;
                    destinatario.Nombre = "happgi";
                    destinatario.Tipo = TipoDestinatario.Desde;
                    lista_destinatario.Add(destinatario);

                    //if (documento_ecommerce.GuidDocumento.HasValue)
                    string id_cliente = pago.StrClienteIdentificacion.ToString();

                    if (licencia != null)
                    {
                        id_cliente = string.Format("{0} {1}-{2}", licencia.TerceroTipoId, licencia.TerceroIdentificacion, licencia.TerceroDv);

                        contenido_html = contenido_html.Replace("{TipoPersonaEmpresa}", string.Format("<label style=\"font-weight: bolder;\">Tipo Persona: </label>{0}<br />", (licencia.TerceroTipoPersona == 0) ? "Natural" : "Jurídica"));
                        contenido_html = contenido_html.Replace("{DireccionEmpresa}", string.Format("<label style=\"font-weight: bolder;\">Dirección: </label>{0}<br />", licencia.TerceroDireccion));
                        contenido_html = contenido_html.Replace("{TelefonoEmpresa}", string.Format("<label style=\"font-weight: bolder;\">Teléfono: </label>{0}<br />", licencia.TerceroTelefono));

                        if (licencia.InfoServidor != null)
                            pago.Descripcion = string.Format("{0}<br />Servidor: {1}<br />Base Datos: {2}", pago.Descripcion, licencia.InfoServidor.Servidor, licencia.InfoServidor.BaseDatos);
                    }
                    else
                    {
                        contenido_html = contenido_html.Replace("{TipoPersonaEmpresa}", string.Empty);
                        contenido_html = contenido_html.Replace("{DireccionEmpresa}", string.Empty);
                        contenido_html = contenido_html.Replace("{TelefonoEmpresa}", string.Empty);
                    }

                    try
                    {
                        contenido_html = contenido_html.Replace("{ClienteIdentificacion}", id_cliente);
                    }
                    catch (Exception) { }

                    try
                    {
                        contenido_html = contenido_html.Replace("{NombreEmpresa}", pago.StrClienteNombre.ToString());
                    }
                    catch (Exception) { }

                    try
                    {
                        contenido_html = contenido_html.Replace("{ClienteEmail}", pago.StrClienteEmail.ToString());
                    }
                    catch (Exception) { }

                    contenido_html = contenido_html.Replace("{NumeroPedido}", pago.TicketId.ToString());
                    contenido_html = contenido_html.Replace("{ValorPedido}", Convert.ToDecimal(pago.Valor).ToString("#,##0"));
                    contenido_html = contenido_html.Replace("{FechaPagoPedido}", Convert.ToDateTime(pago.FechaRegistro).ToString("yyyy-MM-dd"));
                    contenido_html = contenido_html.Replace("{FormaPagoPedido}", Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormasPago>(Convert.ToInt32(pago.MetodoPago))));

                    try
                    {
                        contenido_html = contenido_html.Replace("{DetallesPedido}", pago.Descripcion);
                    }
                    catch (Exception)
                    {

                    }

                    List<MensajeContenido> list_mensaje_contenido = new List<MensajeContenido>();
                    MensajeContenido contenido_mensaje = new MensajeContenido();

                    //construye el objeto de contenido para el envío del mensaje.
                    contenido_mensaje.UnoaUno = false;
                    contenido_mensaje.Asunto = "TRANSACCIÓN HAPPGI";
                    contenido_mensaje.Emails = lista_destinatario;
                    contenido_mensaje.ContenidoHtml = contenido_html;

                    list_mensaje_contenido.Add(contenido_mensaje);

                    Cl_MailRest.Enviar(url_plataforma, Serial, EmpresaPagos, list_mensaje_contenido);
                }
            }
            catch (Exception exception)
            {
                Utilitario.Almacenar(exception.Message, "900802574", "HgipayActualizarPago");
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        #endregion

        public string IniciarPago(TblPasarelaPagosPI objeto_base, bool completar = false)
        {
            try
            {
                if (completar)
                    objeto_base = Completar(objeto_base);

                /******************** CONVIERTE EL OBJETO A FORMATO JSON Y LUEGO A BASE64 ********************/
                var objeto_pago = JsonConvert.SerializeObject(objeto_base);
                var bytes = Encoding.UTF8.GetBytes(objeto_pago);
                string datos_retorno_peticion = Convert.ToBase64String(bytes);

                return datos_retorno_peticion;

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public TblPasarelaPagosPI Completar(TblPasarelaPagosPI objeto_base)
        {
            try
            {
                objeto_base.StrIdSeguridadRegistro = Guid.NewGuid();
                objeto_base.StrIdSeguridad = objeto_base.StrIdSeguridadRegistro.ToString();

                if (objeto_base.StrIdSeguridadDoc == Guid.Empty)
                    objeto_base.StrIdSeguridadDoc = objeto_base.StrIdSeguridadRegistro;

                if (objeto_base.DatFechaDocumento == DateTime.MinValue)
                    objeto_base.DatFechaDocumento = Cl_Fecha.GetFecha();

                if (objeto_base.DatFechaVencDocumento == DateTime.MinValue)
                    objeto_base.DatFechaVencDocumento = Cl_Fecha.GetFecha();

                objeto_base.DatFechaRegistro = Cl_Fecha.GetFecha();
                objeto_base.StrComercioData = null;

                objeto_base.StrPagoIdPlataforma = "";
                objeto_base.StrIdDocumento = Guid.NewGuid().ToString();

                objeto_base.IntPagoEstado = EstadoPago.Pendiente.GetHashCode();

                if (objeto_base.IntValor <= 0)
                    throw new ApplicationException("El valor del pago no puede ser menor o igual a 0 (cero).");

                objeto_base.IntValorIva = 0;

                objeto_base.StrCampo1 = string.Empty;
                objeto_base.StrCampo2 = string.Empty;
                objeto_base.StrCampo3 = string.Empty;

                objeto_base.StrPagoTicketID = string.Empty;
                objeto_base.StrPagoTransaccionCUS = string.Empty;
                objeto_base.IntPagoClicloTransaccion = 0;
                objeto_base.StrPagoCodBanco = "0";
                objeto_base.IntPagoCodServicio = 0;
                objeto_base.IntPagoFormaPago = 0;
                objeto_base.StrPagoCodFranquicia = "";
                objeto_base.DatFechaVerificacion = Cl_Fecha.GetFecha();
                objeto_base.StrMensajeVerificacion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoPago>(objeto_base.IntPagoEstado));

                objeto_base.StrRutaProcedencia = CodigosAplicativo.Happgi.GetHashCode().ToString();

                if (string.IsNullOrWhiteSpace(objeto_base.StrRutaDestino))
                    objeto_base.StrRutaDestino = "";

                /*try
				{
					objeto_base.StrAuthToken = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");
				}
				catch (Exception)
				{
					objeto_base.StrAuthToken = "811021438";
				}

				try
				{
					objeto_base.StrIdTercero = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");
				}
				catch (Exception)
				{
					objeto_base.StrIdTercero = "811021438";
				}*/

                objeto_base.IntAuthCompania = 1;
                objeto_base.IntAuthEmpresa = 1;
                objeto_base.IntSincronizacion = true;
                objeto_base.DatFechaSync = Cl_Fecha.GetFecha();
                objeto_base.StrIdSeguridadPago = null;
                objeto_base.StrIdPlataforma = null;

                /******************** CONSTRUYE LA ENCRIPCIÓN DE LOS DATOS DE LA EMPRESA PARA EL INICIO DE LA PETICIÓN ********************/
                objeto_base.StrAuthIdEmpresa = Cl_Seguridad.Encriptar_SHA256(objeto_base.StrIdSeguridadRegistro.ToString() + "-" + objeto_base.StrClienteIdentificacion + "-" + objeto_base.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + objeto_base.StrIdSeguridadComercio + "-" + objeto_base.IntValor.ToString("0.##").Replace(",", "."));

                return objeto_base;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception);
            }
        }

        /// <summary>
        ///Valida el estado del pago en plataforma de servicios
        /// </summary>
        /// <param name="IdSeguridadPago"></param>
        /// <param name="StrIdSeguridadRegistro"></param>
        /// <param name="ruta_plataforma">ruta de plataforma intermedia</param>
        /// <returns></returns>
        public static TblPasarelaPagosPI VerificarPagoApi(Guid IdSeguridadPago, Guid StrIdSeguridadRegistro, string ruta_plataforma)
        {
            try
            {
                TblPasarelaPagosPI objeto_verificacion = new TblPasarelaPagosPI();

                Cl_ClienteRest<TblPasarelaPagosPI> cliente = new Cl_ClienteRest<TblPasarelaPagosPI>(string.Format("{0}/Api/VerificarEstado?IdSeguridadPago={1}&StrIdSeguridadRegistro={2}", ruta_plataforma, IdSeguridadPago, StrIdSeguridadRegistro), TipoContenido.Applicationjson.GetHashCode(), "");
                try
                {
                    objeto_verificacion = cliente.GET();
                }
                catch (Exception ex)
                {
                    var cod = cliente.CodHttp;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }

                if (objeto_verificacion != null)
                {
                    string cifado_validacion = Cl_Seguridad.Encriptar_SHA256(objeto_verificacion.StrIdSeguridadRegistro.ToString() + "-" + objeto_verificacion.StrClienteIdentificacion + "-" + objeto_verificacion.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + objeto_verificacion.StrIdSeguridadComercio + "-" + objeto_verificacion.IntValor.ToString("0.##").Replace(",", "."));


                    if (objeto_verificacion.StrAuthIdEmpresa != null)
                        if (!objeto_verificacion.StrAuthIdEmpresa.Equals(cifado_validacion))
                            throw new ApplicationException("Solicitud no procesada; el pago no fue verificado.");
                }

                return objeto_verificacion;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Error en la verificación del pago en la plataforma - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

    }
}
