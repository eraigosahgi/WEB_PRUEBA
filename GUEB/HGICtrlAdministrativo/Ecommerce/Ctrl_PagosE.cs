using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.Ecommerce;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Ecommerce
{
    public class Ctrl_PagosE : BaseObject<TblPasarelaPagosPI>
    {
        #region Constructores 

        public Ctrl_PagosE(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios web 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Construye la petición para dar inicio al reporte del pago electrónico en la plataforma de servicios.
        /// </summary>
        /// <param name="datos_peticion">datos_peticion</param>
        /// <returns>objeto_envio</returns>
        public TblPasarelaPagosPI DatosPeticionReporte(PeticionInicioPagosE datos_peticion)
        {
            try
            {
                TblPasarelaPagosPI objeto_envio = new TblPasarelaPagosPI();

                //Corresponde al id del registro (pago).
                objeto_envio.StrIdSeguridadRegistro = Guid.NewGuid();

                //Indica id seguridad del documento, para este caso el mismo del registro
                objeto_envio.StrIdSeguridad = objeto_envio.StrIdSeguridadRegistro.ToString();
                objeto_envio.StrIdSeguridadDoc = objeto_envio.StrIdSeguridadRegistro;
                objeto_envio.DatFechaDocumento = Cl_Fecha.GetFecha();
                objeto_envio.DatFechaVencDocumento = Cl_Fecha.GetFecha();
                objeto_envio.DatFechaRegistro = Cl_Fecha.GetFecha();
                objeto_envio.StrComercioData = null;

                /******************** OBTIENE LOS DATOS DEL BANCO ********************/
                Ctrl_Bancos clase_banco = new Ctrl_Bancos(autenticacion);
    
                TblBancos datos_banco = clase_banco.ConsultarCodigo(datos_peticion.CodigoBanco).FirstOrDefault();

                /******************** VALIDA LA COFIGURACIÓN DE LA PASARELA ********************/
                if (datos_banco == null)
                    throw new Exception("Entidad bancaria no encontrada.");

                if (!string.IsNullOrWhiteSpace(datos_banco.StrComercioConfigId))
                    objeto_envio.StrIdSeguridadComercio = new Guid(datos_banco.StrComercioConfigId);
                else
                    throw new Exception("La entidad financiera no tiene un operador de pagos asociado.");

                objeto_envio.StrPagoIdPlataforma = "";

                objeto_envio.StrIdDocumento = Guid.NewGuid().ToString();

                objeto_envio.IntPagoEstado = EstadoPago.Pendiente.GetHashCode();
                objeto_envio.IntValor = datos_peticion.DetallePago.Sum(x => x.ValorPago);

                if (objeto_envio.IntValor <= 0)
                    throw new ApplicationException("El valor del pago no puede ser menor o igual a 0 (cero).");

                objeto_envio.IntValorIva = 0;
                objeto_envio.IntVlrTotalDocumento = objeto_envio.IntValor;
                objeto_envio.StrDescripcionPago = string.Empty;
                objeto_envio.StrCampo1 = string.Empty;
                objeto_envio.StrCampo2 = string.Empty;
                objeto_envio.StrCampo3 = string.Empty;

                /******************** OBTIENE LOS DATOS DEL TERCERO ********************/
                Ctrl_Terceros clase_tercero = new Ctrl_Terceros(autenticacion);               
                TblTerceros datos_tercero = clase_tercero.ObtenerCodigoTercero(datos_peticion.CodigoTercero, "*", "*", "*", "*", "*").FirstOrDefault();

                if (datos_tercero == null)
                    throw new Exception("Identificación del Tercero no encontrada.");

                objeto_envio.StrClienteTipoId = datos_tercero.StrTipoId;
                objeto_envio.StrClienteIdentificacion = datos_tercero.StrIdTercero;
                objeto_envio.StrClienteNombre = string.Format("{0} {1} {2} {3}", datos_tercero.StrNombre1, datos_tercero.StrNombre2, datos_tercero.StrApellido1, datos_tercero.StrApellido2);

                /******************** VALIDA QUE EL TERCERO CONTENGA LOS CAMPOS OBLIGATORIOS PARA EL PAGOS ********************/
                if (!string.IsNullOrWhiteSpace(datos_tercero.StrMail))
                    objeto_envio.StrClienteEmail = datos_tercero.StrMail;
                else
                    throw new Exception("El tercero no tiene un e-mail asociado.");

                if (!string.IsNullOrWhiteSpace(datos_tercero.StrTelefono))
                    objeto_envio.StrClienteTelefono = datos_tercero.StrTelefono;
                else
                    throw new Exception("El tercero no tiene número telefónico asociado.");

                objeto_envio.StrPagoTicketID = string.Empty;
                objeto_envio.StrPagoTransaccionCUS = string.Empty;
                objeto_envio.IntPagoClicloTransaccion = 0;
                objeto_envio.StrPagoCodBanco = null;
                objeto_envio.IntPagoCodServicio = 0;
                objeto_envio.IntPagoFormaPago = 0;
                objeto_envio.StrPagoCodFranquicia = "";
                objeto_envio.DatFechaVerificacion = Cl_Fecha.GetFecha();
                objeto_envio.StrMensajeVerificacion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoPago>(objeto_envio.IntPagoEstado));
                objeto_envio.IntIdAplicativo = 0;
                objeto_envio.StrRutaProcedencia = ""; //datos_peticion.RutaProcedencia;
                objeto_envio.StrRutaDestino = "";//string.Format("{0}{1}?compania={2}&empresa={3}", datos_peticion.RutaServicios, "ProcesosWeb/Pagos/DocumentosPago.aspx", this.CodigoCompania, this.CodigoEmpresa);

                //Ruta de la api para sincronizar.
                objeto_envio.StrRutaSync = string.Format("{0}{1}", datos_peticion.RutaServicios, "Api/PagosE/Recepcion");

                objeto_envio.StrAuthToken = autenticacion.Empresa_Identificacion;
                objeto_envio.StrIdTercero = autenticacion.Empresa_Identificacion;

                objeto_envio.IntAuthCompania = Convert.ToInt32(autenticacion.Codigo_Cia);
                objeto_envio.IntAuthEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto_envio.IntSincronizacion = true;
                objeto_envio.DatFechaSync = Cl_Fecha.GetFecha();
                objeto_envio.StrIdSeguridadPago = null;
                objeto_envio.StrIdPlataforma = null;

                /******************** CONSTRUYE LA ENCRIPCIÓN DE LOS DATOS DE LA EMPRESA PARA EL INICIO DE LA PETICIÓN ********************/
                objeto_envio.StrAuthIdEmpresa = Cl_Seguridad.Encriptar_SHA256(objeto_envio.StrIdSeguridadRegistro.ToString() + "-" + objeto_envio.StrClienteIdentificacion + "-" + objeto_envio.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + objeto_envio.StrIdSeguridadComercio + "-" + objeto_envio.IntValor.ToString("0.##"));

                /******************** CONVIERTE EL OBJETO A FORMATO JSON Y LUEGO A BASE64 ********************/
                var ObjetoPago = JsonConvert.SerializeObject(objeto_envio);
                var bytes = System.Text.Encoding.UTF8.GetBytes(ObjetoPago);
                string datos_retorno_peticion = System.Convert.ToBase64String(bytes);

                /******************** REGISTRA EL ENCABEZADO DEL PAGO ********************/
                TblEncabezadoPagosE encabezado_pago = new TblEncabezadoPagosE();
                encabezado_pago.StrIdRegistro = objeto_envio.StrIdSeguridadRegistro;
                encabezado_pago.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                encabezado_pago.IntEstadoVerificacion = 0;
                encabezado_pago.DatFecha = Cl_Fecha.GetFecha();
                encabezado_pago.StrCliente = datos_peticion.CodigoTercero;
                encabezado_pago.IntEstadoPago = EstadoPago.Pendiente.GetHashCode();

                //Codigo del banco interno del sistema.
                encabezado_pago.StrCodigoBancoPago = datos_peticion.CodigoBanco;
                encabezado_pago.StrCampo1 = string.Empty;
                encabezado_pago.StrCampo2 = string.Empty;
                encabezado_pago.StrCampo3 = string.Empty;
                encabezado_pago.IntValorPago = objeto_envio.IntValor;
                encabezado_pago.StrPeticionInicio = System.Convert.FromBase64String(datos_retorno_peticion);
                encabezado_pago.IntDocPago = 0;
                AgregarEncabezado(encabezado_pago);

                /******************** REGISTRA LOS DETALLES DEL PAGO ********************/

                PagoElectronicoDocumentos pago_electronico_doc = new PagoElectronicoDocumentos();
                foreach (PagoElectronicoDocumentos item_detalle in datos_peticion.DetallePago)
                {
                    try
                    {
                        item_detalle.IdRegistro = encabezado_pago.StrIdRegistro;
                        item_detalle.IdBanco = encabezado_pago.StrCodigoBancoPago;

                        AgregarDetalle(pago_electronico_doc.ConvertirDetalle(item_detalle));
                    }
                    catch (Exception)
                    {
                    }
                }

                return objeto_envio;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega los detalles del pago electrónico en la base de datos.
        /// </summary>
        /// <param name="datos_almacenamiento">datos_almacenamiento</param>
        /// <returns>Datos almacenados</returns>
        public TblDetallesPagoE AgregarDetalle(TblDetallesPagoE datos_almacenamiento)
        {
            try
            {
                datos_almacenamiento.IdSeguridad = Guid.NewGuid();

                //Inserta el pago en la base de datos
                context.TblDetallesPagoE.Add(datos_almacenamiento);
                context.SaveChanges();

                return datos_almacenamiento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el encabezado de los pagos en línea.
        /// </summary>
        /// <param name="datos_almacenamiento">datos_almacenamiento</param>
        /// <returns>Datos almacenados</returns>
        public TblEncabezadoPagosE AgregarEncabezado(TblEncabezadoPagosE datos_almacenamiento)
        {
            try
            {
                datos_almacenamiento.IdSeguridad = Guid.NewGuid();

                //Inserta el pago en la base de datos
                context.TblEncabezadoPagosE.Add(datos_almacenamiento);
                context.SaveChanges();

                return datos_almacenamiento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #region Obtener
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los detalles asociados a un pago electrónico por id de registro del encabezado
        /// </summary>
        /// <param name="id_registro">id_registro</param>
        /// <returns>lista de los detalles asociados a un pago electrónico por id de registro del encabezado</returns>
        public List<PagoElectronicoDocumentos> Obtener(Guid id_registro)
        {
            try
            {
                PagoElectronicoDocumentos Pago_Electronic_Doc = new PagoElectronicoDocumentos();

                var detalles_pago = (from item in context.TblDetallesPagoE
                                     where item.StrIdRegistro == id_registro
                                     select item).ToList();

                return (from detalle in detalles_pago select (Pago_Electronic_Doc.ConvertirDetalle(detalle))).ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los pagos Detallados
        /// Incluye: Encabezado del pago, Cliente asociado y documento generado
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="id_registro">id_registro</param>
        /// <param name="estado_verificacion">estado_verificacion</param>
        /// <returns>Obtiene los Pagos Detallados</returns>
        public List<PagoElectronicoConfirmacion> ObtenerPagosE(DateTime fecha_inicial, DateTime fecha_final, string codigo_tercero, string id_registro, string estado_verificacion)
        {
            try
            {
                PagoElectronicoConfirmacion Pago_E_Confirm = new PagoElectronicoConfirmacion();

                short estado = -1;
                short.TryParse(estado_verificacion, out estado);

                fecha_final = fecha_final.AddDays(1);

                var pagos_electronicos = (from item in context.TblEncabezadoPagosE
                                          where (item.DatFecha >= fecha_inicial.Date && item.DatFecha <= fecha_final.Date)
                                          && (item.StrCliente.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                          && (item.StrIdHgi.Equals(id_registro) || id_registro.Equals("*"))
                                          && (item.IntEstadoVerificacion == estado || id_registro.Equals("*"))
                                          orderby item.DatFecha
                                          select item).ToList();

                foreach (var item in pagos_electronicos)
                {
                    if (item.StrPeticionInicio == null)
                    {
                        item.StrPeticionInicio = new byte[0];
                    }
                }

                return (from item in pagos_electronicos select Pago_E_Confirm.ConvertirEncabezado(item)).ToList();
            }

            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los pagos Detallados
		/// Incluye: Encabezado del pago, Cliente asociado y documento generado
        /// </summary>
        /// <param name="id_registro">id_registro</param>
        /// <returns>Pagos Detallados</returns>
        public List<PagoConfirmacionDetallado> ObtenerPagosDetallados(string id_registro)
        {
            try
            {
                List<PagoElectronicoConfirmacion> encabezado_pagos = new List<PagoElectronicoConfirmacion>();
                List<PagoConfirmacionDetallado> retorno = new List<PagoConfirmacionDetallado>();
                PagoElectronicoConfirmacion Pago_E_Confirm = new PagoElectronicoConfirmacion();

                Guid new_guid;
                Guid.TryParse(id_registro, out new_guid);

                var pagos_detallados = (from item in context.TblEncabezadoPagosE
                                        where item.StrIdRegistro == new_guid
                                        select item).ToList();

                foreach (var item in pagos_detallados)
                {
                    if (item.StrPeticionInicio == null)
                    {
                        item.StrPeticionInicio = new byte[0];
                    }
                }

                encabezado_pagos = (from item in pagos_detallados select (Pago_E_Confirm.ConvertirEncabezado(item))).ToList();


                List<string> terceros = new List<string>();
                terceros = pagos_detallados.Select(x => x.StrCliente).Distinct().ToList();

                List<Tercero> datos_terceros = new List<Tercero>();
                Ctrl_Terceros clase_tercero = new Ctrl_Terceros(autenticacion);

                foreach (var item in terceros)
                {
                    datos_terceros.Add(clase_tercero.ObtenerTercero(item));
                }

                Ctrl_DocumentosPago clase_doc_pago = new Ctrl_DocumentosPago(autenticacion);

                foreach (var item in encabezado_pagos)
                {
                    PagoConfirmacionDetallado item_retorno = new PagoConfirmacionDetallado();
                    item_retorno.EncabezadoPago = item;
                    item_retorno.ClientePago = datos_terceros.Where(x => x.NumeroIdentificacion == item.Cliente).FirstOrDefault();

                    //Valida que el registro contenga una transacción y un número de documento.
                    if (!string.IsNullOrWhiteSpace(item.TransaccionPago) && item.NumeroPago > 0)
                    {
                        //Valida el tipo de documento generado y obtiene la información.
                        if (item.TipoPago == TipoPagoRecibo.ReciboCaja.GetHashCode())
                        {
                            Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(autenticacion);
                            TblDocPagos doc_pago = clase_doc_pago.Obtener(autenticacion.App_Parametros.UsuarioCodigoEmpresa, item.TransaccionPago, item.NumeroPago);

                            if (doc_pago != null)
                                item_retorno.ReciboCaja = ctrl_DocPagos.ConvertirWS(doc_pago);
                        }
                        else
                        {
                            Ctrl_DocumentoDetallePago documento = new Ctrl_DocumentoDetallePago(autenticacion);
                            DocumentoDetallePago doc = documento.ObtenerDocumentos(item.TransaccionPago, item.NumeroPago.ToString()).FirstOrDefault();

                            if (doc != null)
                                item_retorno.DocumentoPago = doc;
                        }
                    }

                    retorno.Add(item_retorno);
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el encabezado del pago por id del registro.
        /// </summary>
        /// <param name="id_seguridad_registro">id_seguridad_registro</param>
        /// <returns>Encabezado del pago por id del registro</returns>
        public TblEncabezadoPagosE ObtenerIdRegistro(Guid id_seguridad_registro)
        {
            try
            {
                TblEncabezadoPagosE datos_pago = (from pago in context.TblEncabezadoPagosE
                                                  where pago.StrIdRegistro.Equals(id_seguridad_registro)
                                                  select pago).FirstOrDefault();

                return datos_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los pagos pendientes por verificar en la base de datos.
		/// si encuentra pagos, los verifica en la plataforma de servicios,
		/// si ya fueron verificados (estado 0 ó 1) los actualiza, sino los añade a la lista de retorno.
        /// </summary>
        /// <param name="identificacion_tercero">identificacion_tercero</param>
        /// <param name="incluir_todos">incluir_todos</param>
        /// <returns></returns>
        public List<TblPasarelaPagosPI> ObtenerPendientes(string identificacion_tercero, bool incluir_todos = false)
        {
            try
            {
                List<TblPasarelaPagosPI> datos_retorno = new List<TblPasarelaPagosPI>();

                List<TblEncabezadoPagosE> pagos_pendientes = (from item in context.TblEncabezadoPagosE
                                                              where (item.StrCliente.Equals(identificacion_tercero) || identificacion_tercero.Equals("*"))
                                                              && item.IntEstadoVerificacion == 0
                                                              && item.StrIdRegistro != Guid.Empty
                                                              select item).ToList();

                foreach (TblEncabezadoPagosE item in pagos_pendientes)
                {
                    try
                    {
                        TblPasarelaPagosPI objeto_verificacion = VerificarPagoApi(item.StrIdRegistro);

                        if (objeto_verificacion != null)
                        {
                            if (objeto_verificacion.StrIdSeguridadRegistro != Guid.Empty)
                            {

                                objeto_verificacion.IntPagoEstado = EstadoPago.Pendiente2.GetHashCode();
                                if (objeto_verificacion.IntPagoEstado == EstadoPago.Aprobado.GetHashCode() || objeto_verificacion.IntPagoEstado == EstadoPago.Rechazado.GetHashCode())
                                {
                                    ActualizarRegistroEncabezado(item.StrIdRegistro, objeto_verificacion);

                                    if (incluir_todos)
                                        datos_retorno.Add(objeto_verificacion);
                                }
                                else
                                    datos_retorno.Add(objeto_verificacion);
                            }
                            else
                            {
                                item.IntEstadoVerificacion = 1;
                                ActualizarEncabezado(item);
                            }
                        }
                    }
                    catch (Exception excepcion)
                    {
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return datos_retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Id de registro
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Id de registro</returns>
        public TblEncabezadoPagosE Consultar(Guid codigo)
        {
            var datos = (from item in context.TblEncabezadoPagosE
                         where item.StrIdRegistro.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Actualizar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Construye los datos del encabezado del pago para actualizar el registro en la base de datos.
        /// </summary>
        /// <param name="id_seguridad_registro">id_seguridad_registro</param>
        /// <param name="datos_pago">datos_pago</param>
        /// <returns></returns>
        public TblEncabezadoPagosE ActualizarRegistroEncabezado(Guid id_seguridad_registro, TblPasarelaPagosPI datos_pago)
        {
            try
            {
                bool generar_recibo = false;
                TblEncabezadoPagosE datos_encabezado = new TblEncabezadoPagosE();

                if (id_seguridad_registro != null)
                    datos_encabezado = ObtenerIdRegistro(id_seguridad_registro);

                if (datos_encabezado == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el pago", datos_pago.StrIdSeguridadPago));

                else
                {
                    //Valida que el estado sea diferente de "pendiente por iniciar en entidad financiera". y construye el objeto de actualización
                    if (datos_pago.IntPagoEstado != EstadoPago.Pendiente.GetHashCode() && datos_pago.IntPagoEstado != EstadoPago.Rechazado.GetHashCode())
                    {
                        datos_encabezado.StrCodigoBanco = datos_pago.StrPagoCodBanco.ToString();
                        datos_encabezado.StrDescripcionBanco = datos_pago.StrPagoDesBanco;
                        datos_encabezado.StrCodigoFranquicia = datos_pago.StrPagoCodFranquicia;
                        datos_encabezado.IntCicloTransaccion = datos_pago.IntPagoClicloTransaccion;
                        datos_encabezado.IntCodigoServicio = datos_pago.IntPagoCodServicio;
                        datos_encabezado.IntEstadoPago = datos_pago.IntPagoEstado;
                        datos_encabezado.IntFormaPago = datos_pago.IntPagoFormaPago;
                        datos_encabezado.StrTicketId = datos_pago.StrPagoTicketID;
                        datos_encabezado.StrTransaccionPago = datos_pago.StrPagoTransaccionCUS;
                    }
                    else
                    {
                        datos_encabezado.IntEstadoPago = datos_pago.IntPagoEstado;
                        datos_encabezado.StrIdHgi = datos_pago.StrIdSeguridadPago;
                    }

                    if (datos_pago.IntPagoEstado == EstadoPago.Rechazado.GetHashCode() || datos_pago.IntPagoEstado == EstadoPago.Aprobado.GetHashCode())
                    {
                        datos_encabezado.DatFechaVerificacion = Cl_Fecha.GetFecha();
                        datos_encabezado.IntEstadoVerificacion = 1;
                    }

                    datos_encabezado.StrIdHgi = datos_pago.StrIdSeguridadPago;
                    datos_encabezado.StrIdPlataforma = datos_pago.StrIdPlataforma;
                    datos_encabezado.StrMensaje = datos_pago.StrMensajeVerificacion;

                    //Valida si se genera el recibo de caja o pago (pos), si el pago es exitoso
                    if (datos_encabezado.IntEstadoPago == EstadoPago.Aprobado.GetHashCode())
                        generar_recibo = true;


                    if (generar_recibo)
                    {
                        int punto_venta = 0;

                        List<DocumentoPagos> recibo_caja = new List<DocumentoPagos>();
                        List<DocumentoDetallePago> documento_pos = new List<DocumentoDetallePago>();
                        List<PagoElectronicoDocumentos> documentos_para_pago = new List<PagoElectronicoDocumentos>();

                        documentos_para_pago = Obtener(datos_encabezado.StrIdRegistro);

                        Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);
                        TblTransacciones datos_transaccion = ctrl_Transacciones.ConsultarTransaccion(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documentos_para_pago.FirstOrDefault().Transaccion);

                        punto_venta = datos_transaccion.IntPuntoVenta;

                        try
                        {
                            if (punto_venta == 0)
                            {
                                //Genera recibo de caja, inserta en TblDocPagos.
                                recibo_caja = CrearDocumento(datos_pago, documentos_para_pago, datos_encabezado.StrCodigoBancoPago, datos_transaccion);

                                if (recibo_caja.FirstOrDefault().Error == null)
                                {
                                    datos_encabezado.IntDocPago = recibo_caja.FirstOrDefault().Documento;
                                    datos_encabezado.IntTipoPago = (short)TipoPagoRecibo.ReciboCaja.GetHashCode();
                                    datos_encabezado.StrTransDocPago = recibo_caja.FirstOrDefault().Transaccion;
                                }
                            }
                            else
                            {
                                //Genera documento de pago (pos), inserta en TblDocumentosPago.
                                documento_pos = CrearPago(datos_pago, documentos_para_pago, datos_encabezado.StrCodigoBancoPago);
                                datos_encabezado.IntDocPago = documento_pos.FirstOrDefault().NumeroDocumento;
                                datos_encabezado.IntTipoPago = (short)TipoPagoRecibo.PagoPtoVenta.GetHashCode();
                                datos_encabezado.StrTransDocPago = documento_pos.FirstOrDefault().CodigoTransaccion;
                            }
                        }
                        catch (Exception excepcion)
                        {
                            throw new ArgumentException(string.Format("Documento de pago no generado. {0} - {1}", excepcion.Message, excepcion.InnerException));
                        }
                    }

                    //Actualiza el registro en la base de datos.
                    datos_encabezado = ActualizarEncabezado(datos_encabezado);
                }

                return datos_encabezado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los datos del encabezado del pago en la base de datos.
        /// </summary>
        /// <param name="item">item</param>
        /// <returns>Datos del encabezado actualizados</returns>
        public TblEncabezadoPagosE ActualizarEncabezado(TblEncabezadoPagosE item)
        {
            TblEncabezadoPagosE datos_retorno = null;

            try
            {
                if (item == null)
                    throw new ApplicationException("No se encontraron datos.");

                datos_retorno = Consultar(item.StrIdRegistro);

                if (datos_retorno == null)
                {
                    //Si no existe en la BD la , lo insertamos como nuevo
                    context.TblEncabezadoPagosE.Add(item);
                    context.SaveChanges();
                    datos_retorno = item;
                }
                else
                {
                    var datos = context.Entry(datos_retorno);
                    datos.CurrentValues.SetValues(item);

                    // Proteger clave primaria 
                    datos.Property(pob => pob.StrIdRegistro).IsModified = false;
                    datos.State = EntityState.Modified;

                    context.SaveChanges();
                }
                return datos_retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Crear
        /// <summary>
        /// crea el documento de pago - TblDocPago
        /// </summary>
        /// <param name="respuesta">respuesta</param>
        /// <param name="documentos_para_pago">documentos_para_pago</param>
        /// <param name="codigo_banco">codigo_banco</param>
        /// <param name="datos_transaccion">datos_transaccion</param>
        /// <returns>Lista de documento de pago creados</returns>
        private List<DocumentoPagos> CrearDocumento(TblPasarelaPagosPI respuesta, List<PagoElectronicoDocumentos> documentos_para_pago, string codigo_banco, HGIData.Modelo.TblTransacciones datos_transaccion)
        {
            try
            {
                List<DocumentoPagos> documento_pago = new List<DocumentoPagos>();

                ////obtiene los parametros de la empresa
                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = ctrl_Empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                DocumentoPagos encabezadoDoc = new DocumentoPagos();

                encabezadoDoc.Ano = (short)Cl_Fecha.GetFecha().Year;
                encabezadoDoc.Beneficiario = "";
                encabezadoDoc.Caja = "";
                encabezadoDoc.Copia = "";
                encabezadoDoc.Diferencia = 0;
                encabezadoDoc.Documento = 0;
                encabezadoDoc.Empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                encabezadoDoc.Estado = 0;
                encabezadoDoc.Exportado = 0;
                encabezadoDoc.Fecha = Cl_Fecha.GetFecha();
                encabezadoDoc.FechaGraba = Cl_Fecha.GetFecha();
                encabezadoDoc.FechaPago = Cl_Fecha.GetFecha();
                encabezadoDoc.Impresiones = 0;
                encabezadoDoc.Observaciones = "";
                encabezadoDoc.Pago = respuesta.IntValor;
                encabezadoDoc.Periodo = (short)Cl_Fecha.GetFecha().Month;
                encabezadoDoc.Recibido = 0;
                encabezadoDoc.Tercero = respuesta.StrClienteIdentificacion;
                encabezadoDoc.Transaccion = datos_transaccion.IntTipoReciboPago.ToString();
                encabezadoDoc.Vinculado = "0";

                // procesa forma de pago
                PagoForma formaPago = new PagoForma();

                formaPago.Empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                formaPago.Transaccion = datos_transaccion.IntTipoReciboPago.ToString();
                formaPago.Documento = 0;
                formaPago.Registro = 1;
                formaPago.Caja = "0";

                int forma_pago = respuesta.IntPagoFormaPago;

                //valida si la forma de pago es PSE
                if (forma_pago == 29 || forma_pago == 0)
                {
                    formaPago.Banco = codigo_banco;
                    formaPago.FormaPago = Convert.ToInt16(datos_empresa.TblFormaDefPagoPSE);
                }
                //valida si la forma de pago es tarjeta de Crédito.
                else if (forma_pago == 31 || forma_pago == 32)
                {
                    Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(autenticacion);
                    TblDocumentos doc = ctrl_Documentos.ObtenerDocumento(documentos_para_pago.FirstOrDefault().Transaccion.ToString(), documentos_para_pago.FirstOrDefault().Documento.ToString());

                    Ctrl_ProductosClase ctrl_ProductosClase = new Ctrl_ProductosClase(autenticacion);
                    TblClases datos_clase = ctrl_ProductosClase.Consultar(doc.StrClase);

                    formaPago.Banco = datos_clase.StrIdBancoTCredito.ToString();
                    formaPago.FormaPago = Convert.ToInt16(datos_empresa.TblFormaDefPagoTaCredito);
                }

                formaPago.DocumentoReferencia = string.Format("{0}", respuesta.StrIdSeguridadPago);
                formaPago.Valor = Convert.ToDecimal(respuesta.IntValor);
                formaPago.Naturaleza = 1;


                // agrega la forma de pago
                encabezadoDoc.PagoForma = new List<PagoForma>();
                encabezadoDoc.PagoForma.Add(formaPago);

                // procesa los detalles de pagos
                List<PagoDetalle> documentosPagados = new List<PagoDetalle>();
                int registro_detalle = 1;

                foreach (PagoElectronicoDocumentos item in documentos_para_pago)
                {
                    PagoDetalle detallePago = new PagoDetalle();
                    detallePago.Empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                    detallePago.Transaccion = datos_transaccion.IntTipoReciboPago.ToString();
                    detallePago.Documento = 0;
                    detallePago.Registro = registro_detalle;
                    detallePago.DocumentoCartera = Convert.ToInt32(item.Documento.ToString());
                    detallePago.TransaccionCartera = item.Transaccion.ToString();
                    detallePago.Pago = Convert.ToDecimal(item.ValorPago.ToString());
                    detallePago.Tercero = respuesta.StrClienteIdentificacion;
                    detallePago.Tercero2 = respuesta.StrClienteIdentificacion;
                    detallePago.Naturaleza = 2;
                    detallePago.Base = 0;
                    detallePago.Base2 = 0;
                    detallePago.Detalle = string.Format("Pago Electrónico, Ticked ID:{0}", respuesta.StrPagoTicketID);

                    if (!string.IsNullOrWhiteSpace(respuesta.StrPagoTransaccionCUS))
                        detallePago.Detalle = string.Format("{0} - Código Transacción (CUS): {1}", detallePago.Detalle, respuesta.StrPagoTransaccionCUS);

                    detallePago.Autocompletar = true;

                    documentosPagados.Add(detallePago);

                    registro_detalle++;
                }

                encabezadoDoc.PagoDetalle = documentosPagados;

                documento_pago.Add(encabezadoDoc);

                // genera el pago en HGInet
                Ctrl_DocumentosPago ctrl_DocumentosPago = new Ctrl_DocumentosPago(autenticacion);
                List<DocumentoPagos> documento_generado = ctrl_DocumentosPago.AgregarDocumento(documento_pago);

                return documento_generado;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Crea el pago del documento - TblDocumentosPago
        /// </summary>
        /// <param name="respuesta">respuesta</param>
        /// <param name="documentos_para_pago">documentos_para_pago</param>
        /// <param name="codigo_banco">codigo_banco</param>
        /// <returns>Lista de documento detalle pago</returns>
        private List<DocumentoDetallePago> CrearPago(TblPasarelaPagosPI respuesta, List<PagoElectronicoDocumentos> documentos_para_pago, string codigo_banco)
        {
            try
            {
                List<DocumentoDetallePago> documentos_pago = new List<DocumentoDetallePago>();
                //obtiene los parametros de la empresa
                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = ctrl_Empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                foreach (PagoElectronicoDocumentos item in documentos_para_pago)
                {
                    DocumentoDetallePago registro = new DocumentoDetallePago();

                    registro.CodigoBanco = codigo_banco;
                    registro.CodigoEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                    registro.CodigoTransaccion = item.Transaccion.ToString();

                    int forma_pago = respuesta.IntPagoFormaPago;

                    if (forma_pago == 29)
                        registro.CodigoFormaPago = Convert.ToInt16(datos_empresa.TblFormaDefPagoPSE);
                    else if (forma_pago == 31 || forma_pago == 32)
                        registro.CodigoFormaPago = Convert.ToInt16(datos_empresa.TblFormaDefPagoTaCredito);

                    //Código CUS del pago electrónico.
                    registro.CodigoTransaccionReferencia = respuesta.StrPagoTransaccionCUS;
                    //Id del pago electrónico
                    registro.DocumentoReferencia = respuesta.StrIdSeguridadPago;
                    registro.NumeroDocumento = Convert.ToInt32(item.Documento.ToString());
                    registro.Valor = Convert.ToDecimal(item.ValorPago.ToString());

                    documentos_pago.Add(registro);
                }

                //Agrega los pagos en HGI
                Ctrl_DocumentosPago ctrl_DocumentosPago = new Ctrl_DocumentosPago(autenticacion);
                List<DocumentoDetallePago> documento_generado = ctrl_DocumentosPago.Agregar(documentos_pago);

                return documento_generado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Verificación del pago.
        /// </summary>
        /// <param name="id_registro">id_registro</param>
        /// <returns>Pago verificado</returns>
        public TblPasarelaPagosPI VerificarPagoApi(Guid id_registro)
        {
            try
            {
                TblPasarelaPagosPI objeto_verificacion = new TblPasarelaPagosPI();

                Ctrl_Compania ctrl_Compania = new Ctrl_Compania(autenticacion);
                TblParametrosCia datos_compañia = ctrl_Compania.Consultar();

                if (datos_compañia == null)
                    throw new ApplicationException("No se encontraron los parámetros de la compañía");

                if (string.IsNullOrWhiteSpace(datos_compañia.StrUrlPlataformaServicios))
                    throw new ApplicationException("No se encontraró una url configurada para plataforma de servicios.");

                string ruta = datos_compañia.StrUrlPlataformaServicios;

                Cl_ClienteRest<TblPasarelaPagosPI> cliente = new Cl_ClienteRest<TblPasarelaPagosPI>(string.Format("{0}/Api/VerificarEstado?IdSeguridadPago={1}&StrIdSeguridadRegistro={2}", ruta, id_registro, id_registro), TipoContenido.Applicationjson.GetHashCode(), "");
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
                    string cifado_validacion = Cl_Seguridad.Encriptar_SHA256(objeto_verificacion.StrIdSeguridadRegistro.ToString() + "-" + objeto_verificacion.StrClienteIdentificacion + "-" + objeto_verificacion.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + objeto_verificacion.StrIdSeguridadComercio + "-" + objeto_verificacion.IntValor.ToString("0.##"));

                    if (objeto_verificacion.StrAuthIdEmpresa != null)
                        if (!objeto_verificacion.StrAuthIdEmpresa.Equals(cifado_validacion))
                            throw new ApplicationException("Solicitud no procesada; el pago no fue verificado.");
                }

                return objeto_verificacion;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("{Error en la verificación del pago en la plataforma .0}", excepcion.Message), excepcion.InnerException);
            }
        }

        #endregion

        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Verifica el pago en la plataforma de servicios y actualiza el registro en base de datos.
        /// </summary>
        /// <param name="id_registro">id_registro</param>
        /// <returns>Objeto verificado</returns>
        public PagoConfirmacionDetallado Verificar(Guid id_registro)
        {
            TblEncabezadoPagosE datos_bd = ObtenerIdRegistro(id_registro);
            PagoConfirmacionDetallado item_retorno = new PagoConfirmacionDetallado();

            if (datos_bd != null)
            {
                if (datos_bd.IntEstadoVerificacion == 0)
                {
                    TblPasarelaPagosPI respuesta_api = VerificarPagoApi(id_registro);
                    if (respuesta_api != null)
                        if (respuesta_api.IntPagoEstado != EstadoPago.Pendiente.GetHashCode())
                            datos_bd = ActualizarRegistroEncabezado(id_registro, respuesta_api);
                }

                Ctrl_Terceros clase_tercero = new Ctrl_Terceros(autenticacion);
                Ctrl_DocPagos clase_doc_pago = new Ctrl_DocPagos(autenticacion);
                PagoElectronicoConfirmacion pago_electronico_confirmacion = new PagoElectronicoConfirmacion();

                item_retorno.EncabezadoPago = pago_electronico_confirmacion.ConvertirEncabezado(datos_bd);
                item_retorno.ClientePago = clase_tercero.ObtenerTercero(datos_bd.StrCliente);

                //Valida que el registro contenga una transacción y un número de documento.
                if (!string.IsNullOrWhiteSpace(datos_bd.StrTransDocPago) && datos_bd.IntDocPago > 0)
                {
                    //Valida el tipo de documento generado y obtiene la información.
                    if (datos_bd.IntTipoPago == TipoPagoRecibo.ReciboCaja.GetHashCode())
                    {  
                        TblDocPagos doc_pago = clase_doc_pago.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, datos_bd.StrTransDocPago, datos_bd.IntDocPago.Value);

                        if (doc_pago != null)
                            item_retorno.ReciboCaja = clase_doc_pago.Convertir(doc_pago, true);
                    }
                    else
                    {
                        Ctrl_DocumentoDetallePago documento = new Ctrl_DocumentoDetallePago(autenticacion);
                        DocumentoDetallePago doc = documento.ObtenerDocumentos(datos_bd.StrTransDocPago, datos_bd.IntDocPago.ToString()).FirstOrDefault();

                        if (doc != null)
                            item_retorno.DocumentoPago = doc;
                    }
                }

            }

            return item_retorno;
        }

        #endregion

    }
}
