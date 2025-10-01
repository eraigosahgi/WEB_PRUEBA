using HGIData.ControllerSql;
using HGIData.Modelo;
using HGInetFeAPI.ServicioNotaCredito;
using HGInetFeAPI.ServicioNotaDebito;
//using HGInetFeAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGInetFeAPI.ServicioFactura;
using DocumentoDetalle = HGInetFeAPI.ServicioFactura.DocumentoDetalle;
using DocumentoRespuesta = HGInetFeAPI.ServicioFactura.DocumentoRespuesta;
using Factura = HGInetFeAPI.ServicioFactura.Factura;
using Formato = HGInetFeAPI.ServicioFactura.Formato;
using System.Configuration;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Movimientos;
using System.IO;
using System.IO.Compression;
using HGICtrlPos;
using HGICtrlUtilidades.ManejoDatos;
using HGICtrlUtilidades.Funciones;
using HGInetFeAPI;
using System.Threading;
using System.Data;
using HGICtrlGeneral.HGIErp_Funciones;
using DevExpress.XtraReports.UI;
using System.Globalization;

namespace HGICtrlAdministrativo.Movimientos
{
    public partial class Ctrl_Documentos : BaseObject<TblDocumentos>
    {

        public bool Fe_Enviar(List<Guid> id_documentos, TblTransacciones transaccion, int formato_FE = 0, TblEmpresas empresa = null)
        {
            int LotePeticion = 0;
            int CantidadEnvioDoc = 100;
            bool instanciar = true;
            var Lista_documentos = (dynamic)null;
            var respuesta_Fe = (dynamic)null;
            var respuesta_error = (dynamic)null;
            Ctrl_DocumentosElectronicos _facturae = null;
            //List<TblFacturaE> doc_facturae = null;

            //Proceso para Obtener ruta de la plataforma segun el ambiente configurado en la transaccion
            AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(transaccion.IntEstadoFacturaE);

            // obtiene el parámetro de configuración para consultar la URL de Plataforma
            string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

            Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
            string url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);

            if (url_plataforma.Contains("No se encontró una configuración para el ambiente y la versión solicitados."))
            {
                throw new ApplicationException(url_plataforma);
            }
            //try
            //{

            if (id_documentos == null)
                throw new ApplicationException("No se encontraron datos.");

            //Obtengo el serial de FE de la empresa
            //Si empresa es null, entonces la consulta, de resto se va con lo que tenga la empresa
            if (empresa == null)
            {
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                empresa = _empresa.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);
            }

            if (empresa == null || string.IsNullOrEmpty(empresa.StrSerialFacturaE))
                throw new ApplicationException("No se encontro Serial de FE configurado en la Empresa");

            Ctrl_Terceros _obligado = new Ctrl_Terceros(autenticacion);
            TblTerceros obligado = _obligado.Consultar(empresa.StrNit);

            if (obligado == null)
                throw new ApplicationException(string.Format("No se encontraron datos del Obligado a facturar con identificación {0}", empresa.StrNit));

            /*Valida si el PDF será generado desde ERP Web o Desde FE para calcular el CUFE*/
            int habilita_formatos_web = Convert.ToInt32(Cl_InfoConfiguracionServer.ObtenerAppSettings("HabilitaFormatosWeb"));
            bool genera_pdf = false;

            switch (habilita_formatos_web)
            {
                case 1:
                    genera_pdf = true;
                    break;
                case 2:
                    TblRegistro registro_db = context.TblRegistro.FirstOrDefault();

                    if (registro_db.IntClienteTramitado)
                        genera_pdf = true;
                    break;
            }

            List<int> tipos_con_cufe = new List<int> { 
                TipoDocumentoElectronico.Factura.GetHashCode(),
                TipoDocumentoElectronico.NotaDebito.GetHashCode(),
                TipoDocumentoElectronico.NotaCredito.GetHashCode(),
                TipoDocumentoElectronico.ContingenciaFactura.GetHashCode(),
                TipoDocumentoElectronico.FacturaExportacion.GetHashCode(),
                TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode(),
                TipoDocumentoElectronico.POSelectronico.GetHashCode(),
                TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode(),
                TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode()
            };

            //solo se hace si es factura, notas, exportacion o contingencia
            if (genera_pdf && tipos_con_cufe.Contains(transaccion.IntTipoDocumentoElectronico))
                CalculoCufe(id_documentos, transaccion, obligado.StrIdTercero, false, empresa,obligado);

            foreach (Guid item in id_documentos)
            {
                try
                {
                    //se valida si hay que resetear por que ya se sincronizo segun la CantidadEnvioDoc 
                    if (instanciar == true)
                    {
                        //Proceso para validar que tipo de documento se va a enviar
                        if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
                        {
                            Lista_documentos = new List<HGInetFeAPI.ServicioFactura.Factura>();
                            respuesta_Fe = new List<HGInetFeAPI.ServicioFactura.DocumentoRespuesta>();
                            //Por si se presenta un error al momento de convertir el documento a objeto FE
                            respuesta_error = new HGInetFeAPI.ServicioFactura.DocumentoRespuesta();
                            respuesta_error.CodigoRegistro = item.ToString();
                            respuesta_Fe.Add(respuesta_error);
                        }
                        else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                        {
                            Lista_documentos = new List<HGInetFeAPI.ServicioNotaCredito.NotaCredito>();
                            respuesta_Fe = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta>();
                            respuesta_error = new HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta();
                            respuesta_error.CodigoRegistro = item.ToString();
                            respuesta_Fe.Add(respuesta_error);
                        }
                        else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode())
                        {
                            Lista_documentos = new List<HGInetFeAPI.ServicioNotaDebito.NotaDebito>();
                            respuesta_Fe = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta>();
                            respuesta_error = new HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta();
                            respuesta_error.CodigoRegistro = item.ToString();
                            respuesta_Fe.Add(respuesta_error);
                        }

                        //Si se requiere hacer modificaciones en las propiedades, comentar las validaciones anteriores y habilitar este codigo.
                        //Lista_documentos = new List<HGInetFeAPI.ServicioFactura.Factura>();
                        //List<DocumentoRespuesta> respuesta_Fe = new List<DocumentoRespuesta>();
                        //DocumentoRespuesta respuesta_error = new DocumentoRespuesta();
                        //respuesta_error.CodigoRegistro = item.ToString();
                        //respuesta_Fe.Add(respuesta_error);

                        instanciar = false;
                    }

                    var documento_Fe = (dynamic)null;

                    documento_Fe = ConvertirFe(item, empresa, transaccion, obligado, false, genera_pdf, formato_FE);
                    Lista_documentos.Add(documento_Fe);
                    LotePeticion += 1;

                    try
                    {
                        if (id_documentos.Count > CantidadEnvioDoc)
                        {
                            if (LotePeticion == CantidadEnvioDoc)
                            {
                                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
                                {
                                    respuesta_Fe = HGInetFeAPI.Ctl_Factura.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                                }
                                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                                {
                                    respuesta_Fe = HGInetFeAPI.Ctl_NotaCredito.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                                }
                                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode())
                                {
                                    respuesta_Fe = HGInetFeAPI.Ctl_NotaDebito.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                                }

                                LotePeticion = Lista_documentos.count;
                                instanciar = true;

                                //Actualiza TblFacturaE
                                _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                                _facturae.Actualizar(respuesta_Fe, transaccion);
                            }
                            else if (LotePeticion == id_documentos.Count)
                            {
                                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
                                {
                                    respuesta_Fe = HGInetFeAPI.Ctl_Factura.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                                }
                                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                                {
                                    respuesta_Fe = HGInetFeAPI.Ctl_NotaCredito.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                                }
                                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode())
                                {
                                    respuesta_Fe = HGInetFeAPI.Ctl_NotaDebito.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                                }
                                _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                                _facturae.Actualizar(respuesta_Fe, transaccion);
                            }
                        }
                        else if (LotePeticion == id_documentos.Count)
                        {
                            if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
                            {
                                respuesta_Fe = HGInetFeAPI.Ctl_Factura.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                            }
                            else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                            {
                                respuesta_Fe = HGInetFeAPI.Ctl_NotaCredito.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                            }
                            else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode())
                            {
                                respuesta_Fe = HGInetFeAPI.Ctl_NotaDebito.Enviar(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, Lista_documentos);
                            }

                            _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                            _facturae.Actualizar(respuesta_Fe, transaccion);
                        }
                    }
                    catch (Exception ex)
                    {
                        //Si se pierde conexion con Plataforma de FE se actualiza los documentos a un estado 94
                        string error_msg = string.Empty;

                        var respuesta = (dynamic)null;

                        foreach (var item_resp in Lista_documentos)
                        {

                            if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
                            {
                                respuesta_Fe = new List<HGInetFeAPI.ServicioFactura.DocumentoRespuesta>();
                                respuesta = new HGInetFeAPI.ServicioFactura.DocumentoRespuesta();
                                respuesta.Documento = item_resp.Documento;
                                respuesta.CodigoRegistro = item_resp.CodigoRegistro;
                                respuesta.IdProceso = 94;
                                respuesta.IdEstado = 0;
                                error_msg = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo";
                            }
                            else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                            {
                                respuesta_Fe = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta>();
                                respuesta = new HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta();
                                respuesta.Documento = item_resp.Documento;
                                respuesta.CodigoRegistro = item_resp.CodigoRegistro;
                                respuesta.IdProceso = 94;
                                respuesta.IdEstado = 0;
                                error_msg = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo";
                            }
                            else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode())
                            {
                                respuesta_Fe = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta>();
                                respuesta = new HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta();
                                respuesta.Documento = item_resp.Documento;
                                respuesta.CodigoRegistro = item_resp.CodigoRegistro;
                                respuesta.IdProceso = 94;
                                respuesta.IdEstado = 0;
                                error_msg = "No fue posible enviar el Documento. Por favor no hacer modificación de este y enviar de nuevo";
                            }

                            respuesta_Fe.Add(respuesta);
                        }

                        _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                        _facturae.Actualizar(respuesta_Fe, transaccion, error_msg);
                    }

                }
                //catch (ExcepcionHgi e)
                //{
                //	_facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                //	_facturae.Actualizar(respuesta_Fe, transaccion, e.MensajeResultado);
                //}
                catch (Exception e)
                {
                    string mensaje_adicional = string.Empty;

                    /*if (string.IsNullOrWhiteSpace(e.MensajeAdicional))
					{
						_facturae = new Ctrl_DocumentosElectronicos(autenticacion);
						_facturae.Actualizar(respuesta_Fe, transaccion, e.Message);
					}
					else
					{
						mensaje_adicional = string.Format("{0}- Detalle: {1}", e.Excepcion.Message, e.MensajeAdicional);
					}*/

                    //if (objeto != null)
                    //	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                    //ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }

            return true;

            //}
            //catch (ExcepcionHgi e)
            //{
            //	string mensaje_adicional = string.Format("No se procesaron los documentos de la Transacción {0}", transaccion.IntIdTransaccion);

            //	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);

            //	return false;
            //	throw excepcion;
            //}
        }


        public dynamic ConvertirFe(Guid id_documento, TblEmpresas empresa, TblTransacciones transaccion, TblTerceros obligado, bool vista_previa = false, bool genera_pdf = false, int formato_FE = 0)
        {

            //Obtener los campos de la tabla TblEmpresasCamposFormato
            Ctrl_EmpresasFormato _empresaFormato = new Ctrl_EmpresasFormato(autenticacion);
            TblEmpresasCamposFormato empresaFormato = _empresaFormato.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            //Obtengo el documento

            /*TblDocumentos documento = (from doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblTerceros").Include("TblFacturaE")
										.Include("TblMonedas")
									   where doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
									   && doc.IdSeguridad == item
									   select doc).FirstOrDefault();*/

            autenticacion.BD_Entidad_Relacion = true;
            TblDocumentos documento = ConsultarPorCodigo(id_documento);

            if (documento == null)
                throw new ApplicationException("No se encontraron datos.");

            if ((documento.TblFacturaE.IntEstado > 100 && documento.TblFacturaE.IntProceso > 2) && vista_previa == false)
                throw new ApplicationException("Documento ya sincronizado");

            var documento_Fe = (dynamic)null;
            documento_Fe = ConvertirFeEncabezado(documento, transaccion, obligado, empresa, empresaFormato, genera_pdf, formato_FE);

            return documento_Fe;
        }




        private dynamic ConvertirFeEncabezado(TblDocumentos documento, TblTransacciones transaccion, TblTerceros Obligado, TblEmpresas empresa, TblEmpresasCamposFormato empresaFormato, bool genera_pdf = false, int formato_FE = 0)
        {

            //Proceso para validar que tipo de documento se va a convertir
            var documento_obj = (dynamic)null;
            var monto_escrito = (dynamic)null;
            var Anexo = (dynamic)null;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            TipoDocumentoElectronico tipo_doc = Cl_Enumeracion.GetEnumObjectByValue<TipoDocumentoElectronico>(transaccion.IntTipoDocumentoElectronico);

            string identificacion_integrador = Cl_InfoConfiguracionServer.ObtenerAppSettings("IdentificacionIntegradorFE");

            if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
            {
                documento_obj = new Factura();
                documento_obj.IdentificacionIntegrador = identificacion_integrador;

                documento_obj.FechaVence = documento.DatVencimiento;
                documento_obj.Plazo = !string.IsNullOrEmpty(documento.StrPlazo) ? Convert.ToInt16(documento.StrPlazo) : 0;
                //Se debe agregar la Forma que el cliente indique la opcion segun listados de la DIAN

                int plazo = 0;
                bool credito = Int32.TryParse(documento.StrPlazo, out plazo);

                if (plazo == 0)
                {
                    documento_obj.FormaPago = 1;
                    documento_obj.TerminoPago = Convert.ToInt16(documento.StrFormaDePagoDian);
                }
                else
                {
                    documento_obj.FormaPago = 2;
                    documento_obj.TerminoPago = Convert.ToInt16(documento.StrFormaDePagoDian);
                }

                documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioFactura.Formato();

                if (!genera_pdf)
                    documento_obj.DocumentoFormato.Codigo = transaccion.IntFormatoPlataformaFE;

                documento_obj.DocumentoFormato.CamposPredeterminados = new List<HGInetFeAPI.ServicioFactura.FormatoCampo>();
                HGInetFeAPI.ServicioFactura.FormatoCampo campo = new HGInetFeAPI.ServicioFactura.FormatoCampo();

                if (empresa.Logo != null)
                {
                    campo.Valor = Convert.ToBase64String(empresa.Logo);
                    campo.Ubicacion = "campo1";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo);
                }

                campo = new HGInetFeAPI.ServicioFactura.FormatoCampo();
                campo.Valor = string.Format("No. RESOLUCIÓN:{0}", transaccion.StrResolucion);
                campo.Ubicacion = "campo2";
                documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo);
                monto_escrito = new HGInetFeAPI.ServicioFactura.FormatoCampo();
                Anexo = new HGInetFeAPI.ServicioFactura.Anexo();

                // Campos agregados en Parámetros Generales pestaña Formatos de la tabla TblEmpresasCamposFormato
                if (empresaFormato != null && !string.IsNullOrEmpty(empresaFormato.StrCampo1))
                {
                    campo = new HGInetFeAPI.ServicioFactura.FormatoCampo();
                    campo.Valor = empresaFormato.StrCampo1;
                    campo.Ubicacion = "campo5";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo);
                }

                if (empresaFormato != null && !string.IsNullOrEmpty(empresaFormato.StrCampo2))
                {
                    campo = new HGInetFeAPI.ServicioFactura.FormatoCampo();
                    campo.Valor = empresaFormato.StrCampo2;
                    campo.Ubicacion = "campo6";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo);
                }

                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode())
                    documento_obj.Trm = new HGInetFeAPI.ServicioFactura.TasaCambio();

                //***Esta validacion cambia de lugar cuando se habilite los demas campos referencia
                if ((transaccion.IntDctoRef == 1 || transaccion.IntDocRefDian.Value == 1) && (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode()))
                {
                    //valida que tenga un concepto asociado
                    if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() && (string.IsNullOrEmpty(documento.StrConceptoDocAdicional) || documento.StrConceptoDocAdicional.Equals("0")))
                        throw new ApplicationException("No se encontró parametrización del concepto de documento adicional para el tipo de documento electónico Contingencia");

                    if ((string.IsNullOrEmpty(documento.StrConceptoDocAdicional) || documento.StrConceptoDocAdicional.Equals("0")) && transaccion.IntDctoRef == 1)
                        throw new ApplicationException("No se encontró parametrización del concepto de documento adicional para el documento referencia");

                    GenerarDocumentoRef(ref documento_obj, documento, TipoDocumentoElectronico.Factura, transaccion);
                }

            }
            else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
            {
                documento_obj = new NotaCredito();
                documento_obj.IdentificacionIntegrador = identificacion_integrador;

                //Consultar documento Auxiliar para obtener CUFE y Fecha de generacion
                TblDocumentos doc_factura = ConsultarPorCodigo(documento.IntTranAux, Convert.ToInt32(documento.IntDocRef));
                if (doc_factura == null)
                {
                    throw new ApplicationException(string.Format("No se encontro documento Referencia -  Transaccion: {0} , Documento {1}", documento.IntTranAux, documento.IntDocRef));
                }

                //Agregar validacion si es un documento no referenciado
                if (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode())
                {
                    documento_obj.DocumentoRef = doc_factura.IntDocRef;
                    documento_obj.CufeFactura = Cl_FuncionesBD.GetDocumentoCampoString(doc_factura.IntTransaccion, doc_factura.IntDocumento, "StrFacturaECufe", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

                    if (doc_factura.TblTransacciones == null)
                    {
                        Ctrl_Transacciones ctrl_transacciones = new Ctrl_Transacciones(autenticacion);
                        TblTransacciones datos_trx_doc = ctrl_transacciones.Consultar(doc_factura.IntTransaccion);
                        documento_obj.PrefijoFactura = datos_trx_doc.StrPrefijo;
                    }
                    else
                        documento_obj.PrefijoFactura = doc_factura.TblTransacciones.StrPrefijo;

                }
                else
                {
                    tipo_doc = Cl_Enumeracion.GetEnumObjectByValue<TipoDocumentoElectronico>(3);
                    documento_obj.TipoOperacion = 22;
                    documento_obj.FechaFinFactura = new DateTime(documento_obj.FechaFactura.Year, documento_obj.FechaFactura.Month, 1).AddMonths(1).AddDays(-1);
                }

                documento_obj.DocumentoRef = documento.IntDocRef.ToString();
                documento_obj.FechaFactura = doc_factura.DatFecha;
                documento_obj.Concepto = documento.IntConceptoNotasDian.ToString();
                documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioNotaCredito.Formato();

                if (!genera_pdf)
                    documento_obj.DocumentoFormato.Codigo = transaccion.IntFormatoPlataformaFE;

                documento_obj.DocumentoFormato.CamposPredeterminados = new List<HGInetFeAPI.ServicioNotaCredito.FormatoCampo>();

                if (empresa.Logo != null)
                {
                    HGInetFeAPI.ServicioNotaCredito.FormatoCampo campo1_v = new HGInetFeAPI.ServicioNotaCredito.FormatoCampo();
                    campo1_v.Valor = Convert.ToBase64String(empresa.Logo);
                    campo1_v.Ubicacion = "campo1";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo1_v);
                }

                if (empresaFormato != null && !string.IsNullOrEmpty(empresaFormato.StrCampo1))
                {
                    HGInetFeAPI.ServicioNotaCredito.FormatoCampo campo1_v = new HGInetFeAPI.ServicioNotaCredito.FormatoCampo();
                    campo1_v = new HGInetFeAPI.ServicioNotaCredito.FormatoCampo();
                    campo1_v.Valor = empresaFormato.StrCampo1;
                    campo1_v.Ubicacion = "campo5";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo1_v);
                }

                if (empresaFormato != null && !string.IsNullOrEmpty(empresaFormato.StrCampo2))
                {
                    HGInetFeAPI.ServicioNotaCredito.FormatoCampo campo1_v = new HGInetFeAPI.ServicioNotaCredito.FormatoCampo();
                    campo1_v = new HGInetFeAPI.ServicioNotaCredito.FormatoCampo();
                    campo1_v.Valor = empresaFormato.StrCampo2;
                    campo1_v.Ubicacion = "campo6";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo1_v);
                }

                monto_escrito = new HGInetFeAPI.ServicioNotaCredito.FormatoCampo();
                Anexo = new HGInetFeAPI.ServicioNotaCredito.Anexo();
            }
            else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode())
            {
                documento_obj = new NotaDebito();
                documento_obj.IdentificacionIntegrador = identificacion_integrador;

                //Consultar documento Auxiliar para obtener CUFE y Fecha de generacion
                TblDocumentos doc_factura = ConsultarPorCodigo(documento.IntTranAux, Convert.ToInt32(documento.IntDocRef));

                if (doc_factura == null)
                {
                    throw new ApplicationException(string.Format("No se encontro documento Referencia -  Transaccion: {0} , Documento {1}", documento.IntTranAux, documento.IntDocRef));
                }

                if (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode())
                {
                    documento_obj.CufeFactura = Cl_FuncionesBD.GetDocumentoCampoString(documento.IntTransaccion, documento.IntDocumento, "StrFacturaECufe", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                    documento_obj.DocumentoRef = documento.IntDocRef.ToString();

                    //755173 - Se agrega el prefijo del documento que se va afectar
                    try
                    {
                        documento_obj.PrefijoFactura = Cl_FuncionesBD.GetTransaccionCampoString(documento.IntTransaccion, "StrPrefijo", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                    }
                    catch (Exception)
                    {
                    }

                }
                else
                {
                    tipo_doc = Cl_Enumeracion.GetEnumObjectByValue<TipoDocumentoElectronico>(2);
                    documento_obj.TipoOperacion = 32;
                }

                documento_obj.FechaFactura = doc_factura.DatFecha;
                documento_obj.Concepto = documento.IntConceptoNotasDian.ToString();
                documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioNotaDebito.Formato();

                if (!genera_pdf)
                    documento_obj.DocumentoFormato.Codigo = transaccion.IntFormatoPlataformaFE;

                documento_obj.DocumentoFormato.CamposPredeterminados = new List<HGInetFeAPI.ServicioNotaDebito.FormatoCampo>();

                if (empresa.Logo != null)
                {
                    HGInetFeAPI.ServicioNotaDebito.FormatoCampo campo1_v = new HGInetFeAPI.ServicioNotaDebito.FormatoCampo();
                    campo1_v.Valor = Convert.ToBase64String(empresa.Logo);
                    campo1_v.Ubicacion = "campo1";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo1_v);
                }

                if (empresaFormato != null && !string.IsNullOrEmpty(empresaFormato.StrCampo1))
                {
                    HGInetFeAPI.ServicioNotaDebito.FormatoCampo campo1_v = new HGInetFeAPI.ServicioNotaDebito.FormatoCampo();
                    campo1_v = new HGInetFeAPI.ServicioNotaDebito.FormatoCampo();
                    campo1_v.Valor = empresaFormato.StrCampo1;
                    campo1_v.Ubicacion = "campo5";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo1_v);
                }

                if (empresaFormato != null && !string.IsNullOrEmpty(empresaFormato.StrCampo2))
                {
                    HGInetFeAPI.ServicioNotaDebito.FormatoCampo campo1_v = new HGInetFeAPI.ServicioNotaDebito.FormatoCampo();
                    campo1_v = new HGInetFeAPI.ServicioNotaDebito.FormatoCampo();
                    campo1_v.Valor = empresaFormato.StrCampo2;
                    campo1_v.Ubicacion = "campo6";
                    documento_obj.DocumentoFormato.CamposPredeterminados.Add(campo1_v);
                }

                monto_escrito = new HGInetFeAPI.ServicioNotaDebito.FormatoCampo();
                Anexo = new HGInetFeAPI.ServicioNotaDebito.Anexo();
            }
            //Factura documento_obj = new Factura();
            //documento_obj.DocumentoFormato = new HGInetFeAPI.ServicioFactura.Formato();

            try
            {
                //Validacion si es contingencia
                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode())
                {
                    //Permite indicar el tipo operación del documento según las opciones (0 - Factura, 1 - Contingencia, 2 - Exportación)
                    tipo_doc = TipoDocumentoElectronico.Factura;

                    //Valida que si este llevando informacion
                    if (transaccion.IntDctoRef == 0 || documento.IntDocRef == "0")
                        throw new ApplicationException("El documento adicional para el tipo de documento electónico Contingencia debe tener informacion");

                    //valida que tenga un concepto asociado
                    if (string.IsNullOrEmpty(documento.StrConceptoDocAdicional) || documento.StrConceptoDocAdicional.Equals("0"))
                        throw new ApplicationException("No se encontró parametrización del concepto de documento adicional para el tipo de documento electónico Contingencia");

                    documento_obj.TipoOperacion = 1;

                    //Se cambia a la fecha actual cuando es contingencia por si se hizo antes,solo para el envio a la DIAN

                    documento.DatVencimiento = documento.DatFecha;

                    GenerarDocumentoRef(ref documento_obj, documento, tipo_doc, transaccion);

                }//poner exportacion y TRM
                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode())
                {
                    tipo_doc = TipoDocumentoElectronico.Factura;

                    documento_obj.TipoOperacion = 2;
                    documento_obj.Trm = new HGInetFeAPI.ServicioFactura.TasaCambio();
                    //documento_obj.Trm.Moneda = "COP";
                    //De donde se toma la Fecha de la TRM
                    Ctrl_MonedasCambio _cambio = new Ctrl_MonedasCambio(autenticacion);

                    documento_obj.Trm.FechaTrm = documento.DatFecha;
                    //De donde se Toma el Valor del TRM
                    TblCambioMonedas cambio_moneda = _cambio.Consultar(documento.StrMoneda, documento.DatFecha);
                    if (cambio_moneda != null)
                    {
                        documento_obj.Trm.Valor = decimal.Round((decimal)cambio_moneda.IntCambio, 6, MidpointRounding.AwayFromZero);
                        documento_obj.Trm.Moneda = !string.IsNullOrEmpty(cambio_moneda.TblMonedas.StrCodigoMonedaIso) ? cambio_moneda.TblMonedas.StrCodigoMonedaIso : "COP";
                    }

                }
                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode())
                {
                    tipo_doc = TipoDocumentoElectronico.Factura;
                    documento_obj.TipoOperacion = 3;
                }
                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode())
                {
                    tipo_doc = TipoDocumentoElectronico.NotaCredito;
                    documento_obj.TipoOperacion = 3;
                }

                documento_obj.CodigoRegistro = documento.IdSeguridad.ToString();
                documento_obj.Documento = documento.IntDocumento;
                documento_obj.NumeroResolucion = transaccion.StrNumResolucion;
                documento_obj.Prefijo = transaccion.StrPrefijo;

                if (genera_pdf)
                    documento_obj.Cufe = Cl_FuncionesBD.GetDocumentoCampoString(documento.IntTransaccion, documento.IntDocumento, "StrFacturaECufe", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                else
                    documento_obj.Cufe = string.Empty;

                documento_obj.Nota = documento.StrObservaciones;
                documento_obj.Moneda = documento.TblMonedas.StrCodigoMonedaIso;

                //Consulta la Version que fue generado el documento
                Ctrl_Registro _registro = new Ctrl_Registro(autenticacion);
                TblRegistro registro = _registro.Consultar().FirstOrDefault();
                documento_obj.VersionAplicativo = string.Format("{0}-Version: {1}", this.autenticacion.App_Edicion_Nombre, registro.IntVersionBd);

                //Fecha del documento
                DateTime hora = documento.DatFechaGra.Value;
                DateTime fecha_doc = new DateTime(documento.DatFecha.Year, documento.DatFecha.Month, documento.DatFecha.Day, hora.Hour, hora.Minute, hora.Second);
                documento_obj.Fecha = fecha_doc;

                //Valores
                documento_obj.Valor = Decimal.Round(documento.IntValor, 6, MidpointRounding.AwayFromZero);
                documento_obj.ValorSubtotal = Decimal.Round(documento.IntSubtotal, 6, MidpointRounding.AwayFromZero);
                documento_obj.ValorIva = Decimal.Round(documento.IntIva, 6, MidpointRounding.AwayFromZero);
                documento_obj.ValorReteIva = Decimal.Round(documento.IntRetIva, 6, MidpointRounding.AwayFromZero);
                documento_obj.ValorImpuestoConsumo = Decimal.Round(documento.IntVrImpuesto1, 6, MidpointRounding.AwayFromZero);
                documento_obj.ValorReteFuente = Decimal.Round(documento.IntRetFte, 6, MidpointRounding.AwayFromZero);
                documento_obj.ValorReteIca = Decimal.Round(documento.IntRetIca, 6);
                documento_obj.Total = Decimal.Round(documento.IntTotal, 6, MidpointRounding.AwayFromZero);
                documento_obj.Neto = Decimal.Round(documento.IntNeto, 6, MidpointRounding.AwayFromZero);

                //Asignacion del Monto escrito
                Ctrl_FuncionesBD monto = new Ctrl_FuncionesBD(autenticacion);
                HGICtrlGeneral.Usuarios.Ctrl_Usuarios ctrl_usuarios = new HGICtrlGeneral.Usuarios.Ctrl_Usuarios(autenticacion);
                TblUsuarios usuario = ctrl_usuarios.Consultar(autenticacion.App_Usuario);
                monto_escrito.Ubicacion = "campo3";
                monto_escrito.Valor = string.Format("SON:{0}", monto.MontoEscrito(documento_obj.Neto, (string.IsNullOrEmpty(usuario.StrMoneda) || usuario.StrMoneda.Equals("null") ? "PESOS" : usuario.StrMoneda)));
                documento_obj.DocumentoFormato.CamposPredeterminados.Add(monto_escrito);

                //Manejo de Anexos
                if (transaccion.IntManejaAnexos == 1)
                {
                    Ctrl_DocumentosAnexos ctrl_anexos = new Ctrl_DocumentosAnexos(autenticacion);
                    List<TblDocumentosAnexos> list_anexos = ctrl_anexos.Consultar(documento.IntTransaccion, documento.IntDocumento);

                    if (list_anexos != null && list_anexos.Count > 0)
                    {
                        //HGInetFeAPI.ServicioFactura.Anexo Anexo = new HGInetFeAPI.ServicioFactura.Anexo();

                        string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaServicios");

                        //Se valida que existan los archivos anexos
                        foreach (var item in list_anexos)
                        {
                            string archivo = string.Format("{0}\\Anexos\\{1}", ruta_fisica, item.StrArchivo);
                            if (!File.Exists(archivo))  // Validar si el archivo existe
                                throw new ApplicationException(string.Format("No se encontró el archivo Anexo {0} en la ruta almacenada, por favor validar y enviar de nuevo a Plataforma", item.StrArchivo));

                        }

                        string archivo_destino = string.Format("Anexo {0}-{1}.zip", documento.IntTransaccion, documento.IntDocumento);

                        //Valida si el documento ya existe
                        Cl_Archivo.Borrar(string.Format("{0}/Anexos/{1}", ruta_fisica, archivo_destino));

                        // genera la compresión del archivo en zip
                        using (ZipArchive archive = ZipFile.Open(string.Format("{0}/Anexos/{1}", ruta_fisica, archivo_destino), ZipArchiveMode.Update))
                        {
                            foreach (var item in list_anexos)
                            {
                                string archivo = string.Format("{0}\\Anexos\\{1}", ruta_fisica, item.StrArchivo);
                                archive.CreateEntryFromFile(archivo, item.StrArchivo);
                            }

                            archive.Dispose();
                        }

                        Anexo.Archivo = Convert.ToBase64String(File.ReadAllBytes(string.Format("{0}/Anexos/{1}", ruta_fisica, archivo_destino)));
                        Anexo.Anotacion = "Documento Anexo";
                        documento_obj.ArchivoAnexos = Anexo;

                    }
                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (documento != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", documento.IntTransaccion, documento.IntDocumento);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            //Llenado del Obligado
            documento_obj.DatosObligado = ConvertirFETerceros(Obligado, tipo_doc);

            //Llenado del Adquiriente
            Ctrl_Terceros _adquiriente = new Ctrl_Terceros(autenticacion);
            TblTerceros Adquiriente = _adquiriente.Consultar(documento.StrTercero);
            if (Adquiriente == null)
                throw new ApplicationException(string.Format("No se encontraron datos del Adquiriente con identificación {0}", documento.StrTercero));
            documento_obj.DatosAdquiriente = ConvertirFETerceros(Adquiriente, tipo_doc);
            documento_obj.IdentificacionProveedor = Adquiriente.StrProvTecnologico;
            documento_obj.LineaNegocio = Adquiriente.StrLineaNegocio;

            //Determina el calculo de los impuestos
            bool excluido = false;
            if (documento_obj.DatosObligado.Responsabilidades.Contains("O-16") == true)
                excluido = true;
            bool excento = false;
            if (Adquiriente.IntRegimen.Equals(3) || (documento_obj.DatosObligado.Responsabilidades.Contains("O-19") == true))
                excento = true;

            int CalculoIva = 0;

            if (excento == true)
                CalculoIva = 1;

            if (excluido == true)
                CalculoIva = 2;

            if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
            {
                documento_obj.TipoOperacion = 5;
                documento_obj.DatosPos = new HGInetFeAPI.ServicioFactura.InformacionPos();
                documento_obj.DatosPos.DatosSoftware = new HGInetFeAPI.ServicioFactura.FabricanteSoftwarePos();
                documento_obj.DatosPos.DatosSoftware.NombreApellido = "HERRAMIENTAS DE GESTION INFORMATICA S.A.S";
                documento_obj.DatosPos.DatosSoftware.RazonSocial = "HERRAMIENTAS DE GESTION INFORMATICA S.A.S";
                documento_obj.DatosPos.DatosSoftware.NombreSoftware = "HGIPOS";

                documento_obj.DatosPos.DatosComprador = new HGInetFeAPI.ServicioFactura.InfoComprador();
                documento_obj.DatosPos.DatosComprador.NombreApellido = Adquiriente.StrNombre;
                documento_obj.DatosPos.DatosComprador.Codigo = Adquiriente.StrIdTercero;
                documento_obj.DatosPos.DatosComprador.Puntos = Adquiriente.InTPuntos.ToString();

                documento_obj.DatosPos.DatosPuntoVenta = new HGInetFeAPI.ServicioFactura.InfoPuntoVenta();
                documento_obj.DatosPos.DatosPuntoVenta.Cajero = documento.StrUsuarioGra;
                documento_obj.DatosPos.DatosPuntoVenta.CodigoVenta = documento.IntDocumento.ToString();

                Ctrl_Cajas ctrl_cajas = new Ctrl_Cajas(autenticacion);
                TblCajas datos_caja = ctrl_cajas.Consultar(documento.IntCaja);

                documento_obj.DatosPos.DatosPuntoVenta.PlacaCaja = datos_caja.StrPlacaCaja;

                try
                {
                    documento_obj.DatosPos.DatosPuntoVenta.SubTotal = Decimal.Round(documento.IntSubtotal, transaccion.IntDecimalesTotales, MidpointRounding.AwayFromZero) + 0.00M;
                }
                catch (Exception) { }

                documento_obj.DatosPos.DatosPuntoVenta.TipoCaja = datos_caja.StrTipoCaja;
                documento_obj.DatosPos.DatosPuntoVenta.UbicacionCaja = datos_caja.StrUbicacionCaja;
            }


            var lista_detalle = (dynamic)null;
            lista_detalle = ConvertirFeDetalle(documento, CalculoIva, transaccion, tipo_doc, empresa);

            documento_obj.DocumentoDetalles = lista_detalle;

            if (genera_pdf && transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.DocumentoSoporte.GetHashCode())
                GenerarPDFDocumento(ref documento_obj, documento, tipo_doc, transaccion, formato_FE);

            return documento_obj;
        }


        private dynamic ConvertirFeDetalle(TblDocumentos documento, int CalculoIva, TblTransacciones transaccion, TipoDocumentoElectronico tipo_doc, TblEmpresas empresa)
        {
            //Proceso para validar que tipo de documento se va a convertir
            var lista_detalle = (dynamic)null;
            var detalle_obj = (dynamic)null;

            if (tipo_doc == TipoDocumentoElectronico.Factura || tipo_doc == TipoDocumentoElectronico.POSelectronico)
            {
                lista_detalle = new List<HGInetFeAPI.ServicioFactura.DocumentoDetalle>();
            }
            else if (tipo_doc == TipoDocumentoElectronico.NotaCredito || tipo_doc == TipoDocumentoElectronico.NotaCreditoNoReferenciada || tipo_doc == TipoDocumentoElectronico.NotaPOSelectronico)
            {
                lista_detalle = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoDetalle>();
            }
            else if (tipo_doc == TipoDocumentoElectronico.NotaDebito)
            {
                lista_detalle = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoDetalle>();
            }

            //List<DocumentoDetalle> lista_detalle = new List<DocumentoDetalle>();
            int id = 1;

            try
            {

                if (documento.TblDetalleDocumentos != null && documento.TblDetalleDocumentos.Count == 0)
                    throw new ApplicationException("No se encontraron datos en el detalle.");

                foreach (TblDetalleDocumentos item in documento.TblDetalleDocumentos.Where(x => x.IdProductoPpal == null).OrderBy(x => x.IntId))
                {
                    if (tipo_doc == TipoDocumentoElectronico.Factura || tipo_doc == TipoDocumentoElectronico.POSelectronico)
                    {
                        detalle_obj = new HGInetFeAPI.ServicioFactura.DocumentoDetalle();
                    }
                    else if (tipo_doc == TipoDocumentoElectronico.NotaCredito || tipo_doc == TipoDocumentoElectronico.NotaCreditoNoReferenciada || tipo_doc == TipoDocumentoElectronico.NotaPOSelectronico)
                    {
                        detalle_obj = new HGInetFeAPI.ServicioNotaCredito.DocumentoDetalle();
                    }
                    else if (tipo_doc == TipoDocumentoElectronico.NotaDebito)
                    {
                        detalle_obj = new HGInetFeAPI.ServicioNotaDebito.DocumentoDetalle();
                    }

                    //DocumentoDetalle detalle_obj = new DocumentoDetalle();


                    detalle_obj.Codigo = id++;
                    detalle_obj.ProductoCodigo = item.StrProducto;
                    detalle_obj.ProductoNombre = item.TblProductos.StrDescripcion;
                    if (item.IntBienCubierto == 0)
                    {
                        detalle_obj.ProductoDescripcion = (!string.IsNullOrEmpty(item.StrDescripcion1)) ? item.StrDescripcion1 : "";
                    }
                    else
                    {
                        detalle_obj.ProductoDescripcion = "Bienes Cubiertos";
                    }

                    detalle_obj.UnidadCodigo = item.TblProductos.TblUnidades.StrCodigoDIAN;

                    detalle_obj.Cantidad = decimal.Round(item.IntCantidadDoc, empresa.IntDecimalesCan);
                    if (transaccion.IntIvaIncluido == 0)
                    {
                        detalle_obj.ValorUnitario = decimal.Round(item.IntValorUnitario, 6, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        detalle_obj.ValorUnitario = decimal.Round((item.IntValorTotal / item.IntCantidad), 6, MidpointRounding.AwayFromZero) + 0.000000M;
                    }


                    if (item.TblProductos.IntAIU == 4 && item.IntValorUnitario == 0)
                    {
                        detalle_obj.ProductoGratis = true;
                        detalle_obj.ProductoGratisPrecioRef = "03";
                    }

                    detalle_obj.Aiu = item.TblProductos.IntAIU;

                    if (item.TblProductos.IntAIU == 2)
                    {
                        detalle_obj.ProductoDescripcion = (!string.IsNullOrEmpty(item.StrDescripcion1)) ? string.Format("Contrato de AIU por concepto de : {0}", item.StrDescripcion1) : "Contrato de AIU por concepto de :";
                    }

                    if (transaccion.IntGratis != 0)
                    {
                        if (item.IntGratis == true)
                        {
                            detalle_obj.ProductoGratis = true;
                            detalle_obj.ProductoGratisPrecioRef = "01";
                            detalle_obj.ValorUnitario = decimal.Round(item.IntVlrBaseImpto, 6, MidpointRounding.AwayFromZero);
                        }
                    }

                    detalle_obj.ValorSubtotal = decimal.Round((item.IntValorTotal - item.IntValorDescuento), 6, MidpointRounding.AwayFromZero);
                    detalle_obj.ImpoConsumoPorcentaje = decimal.Round(((decimal)item.TblProductos.TblImpuesto1.intValor * 100), 2, MidpointRounding.AwayFromZero);
                    detalle_obj.ValorImpuestoConsumo = decimal.Round(item.IntVrImpuesto1, 6, MidpointRounding.AwayFromZero);

                    //**************************************************************************************************************
                    try
                    {

                        Ctrl_TarifasImpto1 _ctrtarfias = new Ctrl_TarifasImpto1(autenticacion);
                        TblImpuesto1 impuesto = _ctrtarfias.Consultar(item.TblProductos.IntImpuesto2);
                        if (impuesto != null)
                        {
                            if (impuesto.intValor > 0)
                            {
                                detalle_obj.ImpoConsumo2Porcentaje = decimal.Round(impuesto.intValor * 100, 2, MidpointRounding.AwayFromZero) + 0;
                            }
                        }


                    }
                    catch (Exception)
                    {
                        detalle_obj.ImpoConsumo2Porcentaje = 0;
                    }

                    try
                    {
                        detalle_obj.ValorImpuestoConsumo2 = decimal.Round(item.IntVrImpuesto2, transaccion.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0;
                    }
                    catch (Exception)
                    {
                        detalle_obj.ValorImpuestoConsumo2 = 0;
                    }

                    //**************************************************************************************************************

                    detalle_obj.IvaValor = decimal.Round(item.IntValorIva, 6, MidpointRounding.AwayFromZero);

                    if (detalle_obj.IvaValor > 0)
                    {
                        detalle_obj.IvaPorcentaje = decimal.Round(((decimal)item.TblProductos.TblIvas.intValor * 100), 2, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        detalle_obj.IvaPorcentaje = decimal.Round(0, 2);
                    }



                    if (documento.IntRetFte > 0)
                    {

                        if (item.IntGratis == false)
                        {
                            detalle_obj.ReteFuentePorcentaje = decimal.Round((item.IntReteFte / detalle_obj.ValorSubtotal) * 100, 2, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            detalle_obj.ReteFuentePorcentaje = decimal.Round((item.IntReteFte / item.IntVlrBaseImpto) * 100, 2, MidpointRounding.AwayFromZero);
                        }

                        detalle_obj.ReteFuenteValor = decimal.Round(item.IntReteFte, 6, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        detalle_obj.ReteFuentePorcentaje = decimal.Round(0, 2);
                        detalle_obj.ReteFuenteValor = decimal.Round(0, 2);
                    }

                    detalle_obj.DescuentoPorcentaje = decimal.Round(item.IntPorDescuento * 100, 6);
                    detalle_obj.DescuentoValor = decimal.Round(item.IntValorDescuento, 6, MidpointRounding.AwayFromZero);
                    detalle_obj.ProductoCodigoEAN = (!string.IsNullOrEmpty(item.TblProductos.Strauxiliar)) ? item.TblProductos.Strauxiliar : string.Empty;


                    //Valida si el producto está excluido
                    if (item.TblProductos.IntProductoExcluido == 1 || CalculoIva == 2)
                        detalle_obj.CalculaIVA = 2;
                    else if (detalle_obj.IvaPorcentaje == 0 || CalculoIva == 1)
                        detalle_obj.CalculaIVA = 1;
                    else
                        detalle_obj.CalculaIVA = 0;

                    detalle_obj.AgrupacionCod = item.TblProductos.TblClases.StrIdClase;
                    detalle_obj.AgrupacionDesc = item.TblProductos.TblClases.StrDescripcion;

                    //Falta agregar -'se valida si la transaccion tiene marcado que maneja mandatario
                    //Falta agregar campos adicionales happgi no tiene esto

                    lista_detalle.Add(detalle_obj);
                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (detalle_obj != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}' - Producto '{2}' - Item '{3}'", documento.IntTransaccion, documento.IntDocumento, detalle_obj.ProductoCodigo, detalle_obj.Codigo);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            //*************Falta agregar -'Se hace validacion si se maneja el Val1 para el calculo de AIU
            return lista_detalle;
        }


        private dynamic ConvertirFETerceros(TblTerceros tercero_bd, TipoDocumentoElectronico tipo_doc)
        {

            //Proceso para validar que tipo de documento se va a convertir
            var Tercero_obj = (dynamic)null;

            if (tipo_doc == TipoDocumentoElectronico.Factura || tipo_doc == TipoDocumentoElectronico.POSelectronico)
            {
                Tercero_obj = new HGInetFeAPI.ServicioFactura.Tercero();
            }
            else if (tipo_doc == TipoDocumentoElectronico.NotaCredito || tipo_doc == TipoDocumentoElectronico.NotaCreditoNoReferenciada || tipo_doc == TipoDocumentoElectronico.NotaPOSelectronico)
            {
                Tercero_obj = new HGInetFeAPI.ServicioNotaCredito.Tercero();
            }
            else if (tipo_doc == TipoDocumentoElectronico.NotaDebito)
            {
                Tercero_obj = new HGInetFeAPI.ServicioNotaDebito.Tercero();
            }

            //HGInetFeAPI.ServicioFactura.Tercero Tercero_obj = new HGInetFeAPI.ServicioFactura.Tercero();

            try
            {
                //Validaciones
                if (tercero_bd.StrTipoId.Equals("CC") || tercero_bd.StrTipoId.Equals("NI"))
                {

                    //valida que la identificacion no contenga caracteres especiales
                    if (Cl_Texto.ValidarExpresion(Cl_Texto.TipoExpresion.Alfanumerico, tercero_bd.StrIdTercero) == false)
                        throw new ApplicationException(string.Format("La identificación {0} no esta bien formado", tercero_bd.StrIdTercero));

                    //valida que no contenga 0 al inicio
                    if (Cl_Texto.ValidarExpresion(Cl_Texto.TipoExpresion.NumeroNotStartZero, tercero_bd.StrIdTercero) == false)
                        throw new ApplicationException(string.Format("La identificación {0} no esta bien formado", tercero_bd.StrIdTercero));

                    if (Cl_Texto.ValidarExpresion(Cl_Texto.TipoExpresion.Numero, tercero_bd.StrIdTercero) == false)
                        throw new ApplicationException(string.Format("La identificación {0} no esta bien formado", tercero_bd.StrIdTercero));

                }

                Tercero_obj.Identificacion = tercero_bd.StrIdTercero;
                Tercero_obj.IdentificacionDv = (int)tercero_bd.IntDv;

                //Obtengo la identificacion completa para obtener el codigo
                string tipo_identificacion = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetValueFromAmbiente<TipoIdentificacion>(tercero_bd.StrTipoId));
                Tercero_obj.TipoIdentificacion = (int)Cl_Enumeracion.GetValueFromDescription<TipoIdentificacion>(tipo_identificacion);

                //Tipo de persona en el ERP 1=Natural 2=Jurido
                //Tipo de persona en Fecturación E - 1=Jurido 2=Natura
                if (tercero_bd.IntTipoPersona == 1)
                {
                    Tercero_obj.TipoPersona = 2;
                }
                else
                {
                    Tercero_obj.TipoPersona = 1;
                }

                //Regimen de IVA para V1: 0 - Simplificado, 2 - Comun
                //Propiedad Regimen en V2 no se usa en el XML

                if (tercero_bd.IntRegimen == 2 || tercero_bd.IntRegimen == 4)
                {
                    Tercero_obj.CodigoTributo = "01";
                }
                else if (tercero_bd.IntRegimen == 7)//51 - Agente retención impoconsumo de bienes inmuebles equivale en tributo a Impuesto Nacional al Consumo en V2
                {
                    Tercero_obj.CodigoTributo = "04";
                }
                else
                {
                    Tercero_obj.CodigoTributo = "ZZ";
                }

                //Se agrega esta validacion para que se muestre si es o no responsable de IVA el Facturador
                if (tercero_bd.IntRegimen == 0 || tercero_bd.IntRegimen == 1 || tercero_bd.IntRegimen == 3 || tercero_bd.IntRegimen == 4)
                {
                    Tercero_obj.RegimenFiscal = "49";
                }
                else
                {
                    Tercero_obj.RegimenFiscal = "48";
                }

                //Responsabilidades
                List<string> ListaResponsabilidades = new List<string>();

                if (tercero_bd.IntGranContribuyente == 1)
                    ListaResponsabilidades.Add("O-13");

                if (tercero_bd.IntAutoRetenedor == 1)
                    ListaResponsabilidades.Add("O-15");

                if (tercero_bd.IntRegimen == 2)
                    ListaResponsabilidades.Add("O-48");

                if (tercero_bd.IntRegimen == 5)
                    ListaResponsabilidades.Add("O-47");

                //****************Validar si no tiene ninguna Responsabilidad

                Tercero_obj.Responsabilidades = ListaResponsabilidades;


                //Ciudad
                if (tercero_bd.TblCiudades.StrCodigoPaisIso.Equals("CO"))
                {
                    Tercero_obj.CodigoDepartamento = tercero_bd.TblCiudades.StrDepartamento;
                    Tercero_obj.Departamento = tercero_bd.TblCiudades.StrDepartamento;//Cl_FuncionesBD.GetCampoTablaString("Tbldepartamento", "strDescripcion", " where stridCodigo = " & CiudadG.StrDepartamento)
                    Tercero_obj.CodigoCiudad = tercero_bd.TblCiudades.StrDivipola;
                    Tercero_obj.Ciudad = tercero_bd.TblCiudades.StrDescripcion;
                }
                else
                {
                    Tercero_obj.CodigoDepartamento = string.Empty;
                    Tercero_obj.Departamento = string.Empty;
                    Tercero_obj.CodigoCiudad = string.Empty;
                    Tercero_obj.Ciudad = string.Empty;
                }

                Tercero_obj.NombreComercial = tercero_bd.StrNombreComercial;
                Tercero_obj.CodigoPostal = tercero_bd.StrCodPostal;
                Tercero_obj.Direccion = tercero_bd.StrDireccion;
                Tercero_obj.Telefono = tercero_bd.StrTelefono;
                Tercero_obj.Email = tercero_bd.StrMailFE;
                Tercero_obj.PaginaWeb = tercero_bd.StrWeb;
                Tercero_obj.CodigoPais = tercero_bd.TblCiudades.StrCodigoPaisIso;
                Tercero_obj.RazonSocial = tercero_bd.StrNombre;
                Tercero_obj.PrimerApellido = tercero_bd.StrApellido1;
                Tercero_obj.SegundoApellido = tercero_bd.StrApellido2;
                Tercero_obj.PrimerNombre = tercero_bd.StrNombre1;
                Tercero_obj.SegundoNombre = tercero_bd.StrNombre2;


                if (tercero_bd.StrActividadEco != null && !tercero_bd.StrActividadEco.Equals("0") && !tercero_bd.StrActividadEco.Equals("01"))
                {
                    Tercero_obj.ActividadEconomica = tercero_bd.StrActividadEco;
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (tercero_bd != null)
                    mensaje_adicional = string.Format("Error al convertir el tercero '{0}' - {1}", tercero_bd.StrIdTercero, e.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return Tercero_obj;
        }


        #region Vista Previa o Impresión

        /// <summary>
        /// Retorna la ruta de la plaforma (valida si esta en prueba o producción)
        /// </summary>
        /// <param name="transaccion">TblTransaccion</param>
        /// <returns>Url de la plataforma de servicios</returns>
        public string ObtenerRutaVistaPrevia(TblTransacciones transaccion)
        {
            //Proceso para Obtener ruta de la plataforma segun el ambiente configurado en la transaccion
            AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(transaccion.IntEstadoFacturaE);

            // obtiene el parámetro de configuración para consultar la URL de Plataforma
            string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

            Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
            return clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);
        }


        /// <summary>
        /// Retorna el objeto documento para la vista previa
        /// </summary>
        /// <param name="id_documento"></param>
        /// <param name="transaccion"></param>
        /// <param name="ruta_plataforma"></param>
        /// <returns></returns>
        public dynamic ObtenerDocumentoVistaPrevia(Guid id_documento, TblTransacciones transaccion, out string ruta_plataforma)
        {


            Ctrl_EmpresasFormato _empresaFormato = new Ctrl_EmpresasFormato(autenticacion);
            TblEmpresasCamposFormato empresaFormato = _empresaFormato.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            bool instanciar = true;
            var Lista_documentos = (dynamic)null;
            var respuesta_Fe = (dynamic)null;
            var respuesta_error = (dynamic)null;

            //Proceso para Obtener ruta de la plataforma segun el ambiente configurado en la transaccion
            AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(transaccion.IntEstadoFacturaE);

            // obtiene el parámetro de configuración para consultar la URL de Plataforma
            string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

            Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
            ruta_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);


            try
            {

                if (id_documento == null)
                    throw new ApplicationException("No se encontraron datos.");



                Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _documento.ConsultarPorCodigo(id_documento);

                try
                {
                    //Si se vizualiza el documento, debe marcar el documento como impreso
                    documento.Impresiones += 1;
                    this.Edit(documento);
                }
                catch (Exception)
                {

                }

                //Obtengo el serial de FE de la empresa
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = _empresa.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);


                //if (empresa == null || string.IsNullOrEmpty(empresa.StrSerialFacturaE))
                //	throw new ApplicationException("No se encontro Serial de FE configurado en la Empresa");

                Ctrl_Terceros _obligado = new Ctrl_Terceros(autenticacion);
                TblTerceros obligado = _obligado.Consultar(empresa.StrNit);

                if (obligado == null)
                    throw new ApplicationException(string.Format("No se encontraron datos del Obligado a facturar con identificación {0}", empresa.StrNit));

                ////se valida si hay que resetear por que ya se sincronizo segun la CantidadEnvioDoc 
                //if (instanciar == true)
                //{

                //Proceso para validar que tipo de documento se va a enviar
                //if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode())
                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode())
                {
                    Lista_documentos = new List<HGInetFeAPI.ServicioFactura.Factura>();
                    respuesta_Fe = new List<HGInetFeAPI.ServicioFactura.DocumentoRespuesta>();
                    //Por si se presenta un error al momento de convertir el documento a objeto FE
                    respuesta_error = new HGInetFeAPI.ServicioFactura.DocumentoRespuesta();
                    respuesta_error.CodigoRegistro = id_documento.ToString();
                    respuesta_Fe.Add(respuesta_error);
                }
                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode())
                {
                    Lista_documentos = new List<HGInetFeAPI.ServicioNotaCredito.NotaCredito>();
                    respuesta_Fe = new List<HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta>();
                    respuesta_error = new HGInetFeAPI.ServicioNotaCredito.DocumentoRespuesta();
                    respuesta_error.CodigoRegistro = id_documento.ToString();
                    respuesta_Fe.Add(respuesta_error);
                }
                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode())
                {
                    Lista_documentos = new List<HGInetFeAPI.ServicioNotaDebito.NotaDebito>();
                    respuesta_Fe = new List<HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta>();
                    respuesta_error = new HGInetFeAPI.ServicioNotaDebito.DocumentoRespuesta();
                    respuesta_error.CodigoRegistro = id_documento.ToString();
                    respuesta_Fe.Add(respuesta_error);
                }



                //	instanciar = false;
                //}

                return ConvertirFeEncabezado(documento, transaccion, obligado, empresa, empresaFormato);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Format("No se procesaron los documentos de la Transacción {0}", transaccion.IntIdTransaccion);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
                //return false;
            }
        }
        #endregion

        /// <summary>
        /// Metodo para llenar los documentos referencia, actualmente solo se hace para la Factura por que happgi solo permite el adicional
        /// </summary>
        /// <param name="documento_obj"></param>
        /// <param name="documento"></param>
        /// <param name="tipo_doc"></param>
        /// <param name="transaccion"></param>
        private void GenerarDocumentoRef(ref dynamic documento_obj, TblDocumentos documento, TipoDocumentoElectronico tipo_doc, TblTransacciones transaccion)
        {

            //Proceso para validar que tipo de documento referencia se va a convertir
            var DocAdicional = (dynamic)null;


            //Por tipo de documento se debe validar que opcion tiene habilitada en la transaccion por el momento happgi solo seria Additional
            if (tipo_doc == TipoDocumentoElectronico.Factura)
            {

                DocRefDian doc_ref_enum = Cl_Enumeracion.GetEnumObjectByValue<DocRefDian>(transaccion.IntDocRefDian.Value);

                switch (doc_ref_enum)
                {
                    case DocRefDian.Referencia1:
                        documento_obj.DocumentoRef = documento.StrReferencia1;
                        break;
                    default:
                        documento_obj.DocumentoRef = documento.IntDocRef.ToString();
                        break;
                }

                //Se valida si tiene docref para llenar el adittional y respetar lo que se tiene
                if (transaccion.IntDctoRef.Equals(1))
                {
                    documento_obj.DocumentosReferencia = new List<HGInetFeAPI.ServicioFactura.ReferenciaAdicional>();

                    DocAdicional = new HGInetFeAPI.ServicioFactura.ReferenciaAdicional();
                    DocAdicional.Documento = documento.IntDocRef.ToString();
                    DocAdicional.CodigoReferencia = documento.StrConceptoDocAdicional;
                    DocAdicional.FechaReferencia = (DateTime)documento.DatFecha;

                    //Se debe validar que Fecha usa de las 4 que se tiene disponibles
                    if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode())
                    {
                        DocAdicional.FechaReferencia = (DateTime)documento.DatFecha1;
                    }

                    documento_obj.DocumentosReferencia.Add(DocAdicional);
                }


            }
            //else if (tipo_doc == TipoDocumentoElectronico.NotaCredito)
            //{
            //	documento_obj.DocumentosReferencia = new NotaCredito().DocumentosReferencia;
            //	DocAdicional = new HGInetFeAPI.ServicioNotaCredito.ReferenciaAdicional();
            //}
            //else if (tipo_doc == TipoDocumentoElectronico.NotaDebito)
            //{
            //	documento_obj.DocumentosReferencia = new NotaDebito().DocumentosReferencia;
            //	DocAdicional = new HGInetFeAPI.ServicioNotaCredito.ReferenciaAdicional();
            //}

            //**** Faltaria proceso para validar segun las opciones que tenga en la transaccion para saber cual lista llenar
        }

        /// <summary>
        /// Genera el PDF de los documentos electrónicos.
        /// </summary>
        /// <param name="documento_obj"></param>
        /// <param name="documento"></param>
        /// <param name="tipo_doc"></param>
        /// <param name="transaccion"></param>
        private void GenerarPDFDocumento(ref dynamic documento_obj, TblDocumentos documento, TipoDocumentoElectronico tipo_doc, TblTransacciones transaccion, int formato_FE = 0)
        {
            try
            {
                XtraReport report = new XtraReport();

                int cod_formato = -1;

                if (formato_FE != 0)
                    cod_formato = formato_FE;
                else if (transaccion != null)
                    cod_formato = (transaccion.IntFormatoFactura != 0) ? transaccion.IntFormatoFactura : -1;
                else
                    throw new ApplicationException("No se encontraron datos para la transacción.");

                if (cod_formato == -1)
                    throw new ApplicationException(string.Format("No se encontró un formato configurado para la transacción {0}.", transaccion.IntIdTransaccion));

                TblFormatosNet datos_formato = null;

                //Obtener diseño de formato.
                if (transaccion.IntTipoDocumentoElectronico > 0)
                {
                    var edicion = autenticacion.App_Edicion_Codigo;
                    string empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
                    string url_central = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_url");

                    Cl_ClienteRest<TblFormatosNet> cliente_rest = new Cl_ClienteRest<TblFormatosNet>(string.Format("{0}/api/FormatosNet/ConsultarFormatosCentralizadoCodigo?codigo_formato={1}", url_central, cod_formato), 1, "");
                    try
                    {
                        datos_formato = cliente_rest.GET();
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    datos_formato = context.TblFormatosNet.Where(x => x.IntIdFormato == cod_formato).FirstOrDefault();
                }

                if (datos_formato != null)
                {
                    if (datos_formato.ByteFormatoWeb == null)
                        throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", cod_formato));

                    MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

                    //asigna el diseño y datos al reporte.
                    report.LoadLayoutFromXml(formato);
                }
                else
                    throw new ApplicationException("No se encontró el formato solicitado.");


                DataSet ds = new DataSet();

                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

                //Obtiene los datos en BD
                DataTable data_documentos = ctrl_erp.GetSqlDocumentos(documento.IntTransaccion, documento.IntDocumento, cod_formato, false, transaccion.IntTipoDocumentoElectronico);
                DataTable data_detalles = ctrl_erp.GetSqlDetalleDocumento(documento.IntTransaccion, documento.IntDocumento, "", cod_formato, false);

                //Copia los datatable para insertar en el dataset
                DataTable copy_documentos = data_documentos.Copy();
                DataTable copy_detalles = data_detalles.Copy();

                //inserta los DT en el DataSet
                ds.Tables.Add(copy_documentos);
                ds.Tables.Add(copy_detalles);

                if (datos_formato.BitImprimeCartera)
                {
                    DataTable data_anexo = ctrl_erp.GetSqlAnexoDoc(datos_formato, documento.IntTransaccion, documento.IntDocumento);
                    DataTable copy_anexo = data_anexo.Copy();
                    ds.Tables.Add(copy_anexo);
                }

                report.DataSource = ds;
                string base64_formato = string.Empty;
                using (MemoryStream ms = new MemoryStream())
                {
                    report.ExportToPdf(ms);

                    byte[] pdfBytes = ms.ToArray();
                    base64_formato = Convert.ToBase64String(pdfBytes);
                }

                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.Factura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.POSelectronico.GetHashCode())
                {
                    if (transaccion.IntTipoDocumentoElectronico != 7)
                    {
                        var formato = new HGInetFeAPI.ServicioFactura.Formato();
                        formato.Codigo = -1;
                        formato.ArchivoPdf = base64_formato;
                        documento_obj.DocumentoFormato = formato;
                    }
                }

                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                {
                    var formato = new HGInetFeAPI.ServicioNotaCredito.Formato();
                    formato.Codigo = -1;
                    formato.ArchivoPdf = base64_formato;
                    documento_obj.DocumentoFormato = formato;
                }

                else if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode() && transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode())
                {
                    var formato = new HGInetFeAPI.ServicioNotaDebito.Formato();
                    formato.Codigo = -1;
                    formato.ArchivoPdf = base64_formato;
                    documento_obj.DocumentoFormato = formato;
                }

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void Adquiriente(int Tipo, DateTime DatFechaI, DateTime DatFechaF, int ProcesadoERP, string StrUrlProvFacturaE)
        {
            string StrSql;
            string NitempresaFE = "";
            string SerialFacturaFE = "";
            //int LotePeticion = 0;
            //string SerialesActualizar = "";
            dynamic ListaFacturaConsulta = null;

            try
            {
                TblEmpresas empresa_info = context.TblEmpresas.Where(x => x.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();
                NitempresaFE = empresa_info.StrNit;
                SerialFacturaFE = empresa_info.StrSerialFacturaE;


                if (string.IsNullOrWhiteSpace(SerialFacturaFE))
                {
                    throw new ApplicationException("La empresa no tiene configurada facturación electrónica");
                }

                if (string.IsNullOrWhiteSpace(StrUrlProvFacturaE))
                {
                    throw new ApplicationException("La empresa no tiene configurada facturación electrónica");
                }

                int diasDiferencia = (DatFechaF - DatFechaI).Days;

                if (diasDiferencia > 31)
                {
                    throw new ApplicationException("Las fechas superan el mes permitido para consulta");
                }

                switch (Tipo)
                {
                    case 1:
                        {
                            // Factura
                            ListaFacturaConsulta = Ctl_Factura.ObtenerFacturaPorAdquiriente(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF, ProcesadoERP);
                            foreach (HGInetFeAPI.ServicioFactura.FacturaConsulta item in ListaFacturaConsulta)
                            {
                                if (item.Error == null & item.Aceptacion != 2)
                                {
                                    StrSql = "SELECT '" + item.CodigoRegistro + "'" + Environment.NewLine;
                                    StrSql += ",'0'" + Environment.NewLine;
                                    StrSql += ",0" + Environment.NewLine;
                                    StrSql += "," + item.Documento + Environment.NewLine;
                                    StrSql += ",'" + item.IdentificacionFacturador + "'" + Environment.NewLine;
                                    StrSql += ",'" + item.DatosFactura.Fecha + "'" + Environment.NewLine;
                                    StrSql += "," + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "," + item.IdProceso + Environment.NewLine;
                                    StrSql += ",'" + item.DescripcionProceso + "'" + Environment.NewLine;
                                    // StrSql += ",'" & item.MotivoRechazo & "'"+ Environment.NewLine;
                                    StrSql += ",'" + item.UrlAcuse + "'" + Environment.NewLine;
                                    StrSql += ",'" + item.UrlXmlUbl + "'" + Environment.NewLine;
                                    StrSql += "," + Tipo + Environment.NewLine;
                                    StrSql += ",0" + Environment.NewLine;
                                    StrSql += "," + item.Aceptacion + Environment.NewLine;
                                    // se valida si se grabo el registro
                                    if (GrabarDocAdquiriente(StrSql))
                                    {
                                        //// se suma una al lote de peticion para enviara a ctualziar
                                        //LotePeticion += 1;
                                        //if (SerialesActualizar == "")
                                        //    SerialesActualizar = item.CodigoRegistro;
                                        //else
                                        //    SerialesActualizar += "," + item.CodigoRegistro;


                                        //// se valida si e lote de peticion es 100
                                        //if (LotePeticion == 100)
                                        //{
                                        //    ActualizarEstadoDocumentos(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar);
                                        //    // se reinician las variables de lotepoeticion y seriales
                                        //    LotePeticion = 0;
                                        //    SerialesActualizar = "";
                                        //}
                                        //else if (item == ListaFacturaConsulta[ListaFacturaConsulta.Count - 1])
                                        //    ActualizarEstadoDocumentos(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar);
                                    }
                                    else
                                    {
                                        ActualizaDocAdquiriente(item.CodigoRegistro, "0", "0", "", 0, item.Aceptacion);
                                        ActualizaCufeCompraelectronica(item.CodigoRegistro, item.DatosFactura.Cufe);
                                    }
                                }
                                else if (item.Aceptacion == 2)
                                {
                                    ActualizaDocAdquiriente(item.CodigoRegistro, "0", "0", "Documento se encuentra rechazado", 1, item.Aceptacion);
                                }
                            }

                            break;
                        }

                    case 2:
                        {
                            // Nota Débito
                            List<NotaDebitoConsulta> ListaNDConsulta = Ctl_NotaDebito.ObtenerNotaDebitoPorAdquiriente(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF);
                            foreach (HGInetFeAPI.ServicioNotaDebito.NotaDebitoConsulta item in ListaNDConsulta)
                            {
                                if (item.Error == null & item.Aceptacion != 2)
                                {
                                    StrSql = "SELECT '" + item.CodigoRegistro + "'" + Environment.NewLine;
                                    StrSql += ",'0'" + Environment.NewLine;
                                    StrSql += ",0" + Environment.NewLine;
                                    StrSql += "," + item.Documento + Environment.NewLine;
                                    StrSql += ",'" + item.IdentificacionFacturador + "'" + Environment.NewLine;
                                    StrSql += ",'" + item.FechaUltimoProceso + "'" + Environment.NewLine;
                                    StrSql += "," + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "," + item.IdProceso + Environment.NewLine;
                                    StrSql += ",'" + item.DescripcionProceso + "'" + Environment.NewLine;
                                    // StrSql += ",'" & item.MotivoRechazo & "'"+ Environment.NewLine;
                                    StrSql += ",'" + item.UrlAcuse + "'" + Environment.NewLine;
                                    StrSql += ",'" + item.UrlXmlUbl + "'" + Environment.NewLine;
                                    StrSql += "," + Tipo + Environment.NewLine;
                                    StrSql += ",0" + Environment.NewLine;
                                    StrSql += "," + item.Aceptacion + Environment.NewLine;
                                    // se valida si se grabo el registro
                                    if (GrabarDocAdquiriente(StrSql))
                                    {
                                        //// se suma una al lote de peticion para enviara a ctualziar
                                        //LotePeticion += 1;
                                        //if (SerialesActualizar == "")
                                        //	SerialesActualizar = item.CodigoRegistro;
                                        //else
                                        //	SerialesActualizar += "," + item.CodigoRegistro;


                                        //// se valida si e lote de peticion es 100
                                        //if (LotePeticion == 100)
                                        //{
                                        //	ActualizarEstadoDocumentos(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar);
                                        //	// se reinician las variables de lotepoeticion y seriales
                                        //	LotePeticion = 0;
                                        //	SerialesActualizar = "";
                                        //}
                                        //else if (item == ListaNDConsulta[ListaNDConsulta.Count - 1])
                                        //	ActualizarEstadoDocumentos(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar);
                                    }
                                    else
                                    {
                                        ActualizaDocAdquiriente(item.CodigoRegistro, "0", "0", "", 0, item.Aceptacion);
                                    }
                                }
                            }

                            break;
                        }

                    case 3:
                        {
                            // Nota Crédito
                            List<NotaCreditoConsulta> ListaNCConsulta = Ctl_NotaCredito.ObtenerNotaCreditoPorAdquiriente(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF);
                            foreach (HGInetFeAPI.ServicioNotaCredito.NotaCreditoConsulta item in ListaNCConsulta)
                            {
                                if (item.Error == null & item.Aceptacion != 2)
                                {
                                    StrSql = "SELECT '" + item.CodigoRegistro + "'" + Environment.NewLine;
                                    StrSql += ",'0'" + Environment.NewLine;
                                    StrSql += ",0" + Environment.NewLine;
                                    StrSql += "," + item.Documento + Environment.NewLine;
                                    StrSql += ",'" + item.IdentificacionFacturador + "'" + Environment.NewLine;
                                    StrSql += ",'" + item.FechaUltimoProceso + "'" + Environment.NewLine;
                                    StrSql += "," + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "," + item.IdProceso + Environment.NewLine;
                                    StrSql += ",'" + item.DescripcionProceso + "'" + Environment.NewLine;
                                    // StrSql += ",'" & item.MotivoRechazo & "'"+ Environment.NewLine;
                                    StrSql += ",'" + item.UrlAcuse + "'" + Environment.NewLine;
                                    StrSql += ",'" + item.UrlXmlUbl + "'" + Environment.NewLine;
                                    StrSql += "," + Tipo + Environment.NewLine;
                                    StrSql += ",0" + Environment.NewLine;
                                    StrSql += "," + item.Aceptacion + Environment.NewLine;
                                    // se valida si se grabo el registro
                                    if (GrabarDocAdquiriente(StrSql))
                                    {
                                        //// se suma una al lote de peticion para enviara a ctualziar
                                        //LotePeticion += 1;
                                        //if (SerialesActualizar == "")
                                        //	SerialesActualizar = item.CodigoRegistro;
                                        //else
                                        //	SerialesActualizar += "," + item.CodigoRegistro;


                                        //// se valida si e lote de peticion es 100
                                        //if (LotePeticion == 100)
                                        //{
                                        //	ActualizarEstadoDocumentos(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar);
                                        //	// se reinician las variables de lotepoeticion y seriales
                                        //	LotePeticion = 0;
                                        //	SerialesActualizar = "";
                                        //}
                                        //else if (item == ListaNCConsulta[ListaNCConsulta.Count - 1])
                                        //	ActualizarEstadoDocumentos(StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar);
                                    }
                                    else
                                    {
                                        ActualizaDocAdquiriente(item.CodigoRegistro, "0", "0", "", 0, item.Aceptacion);
                                    }
                                }
                            }

                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public static void ActualizarEstadoDocumentos(string RutaFacturaE, string SerialFacturaFE, string NitempresaFE, string IdDocumentos)
        {
            try
            {
                Thread TrdActualiza;
                Cl_Version.EstablecerConfiguracionRegional();

                TrdActualiza = new Thread(() => Ctl_Factura.ActualizarEstadoProcesoERP(RutaFacturaE, SerialFacturaFE, NitempresaFE, IdDocumentos));
                TrdActualiza.IsBackground = true;
                TrdActualiza.Start();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void ActualizaCufeCompraelectronica(string IdRegistro, string PstrCufeFactura)
        {
            try
            {
                string StrSql = "";
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                StrSql = "UPDATE D SET D.StrFacturaEcufe = '" + PstrCufeFactura + "'" + Environment.NewLine;
                StrSql += "FROM TblDocumentos D" + Environment.NewLine;
                StrSql += "INNER JOIN TblDocumentosAdquiriente A ON D.intempresa = A.IntEmpresa AND D.IntTransaccion = A.IntTransaccion AND D.IntDocumento = A.IntDocumento" + Environment.NewLine;
                StrSql += "WHERE D.IntEmpresa = " + Cl_VariablesGlobales.EmpresaActual + Environment.NewLine;
                StrSql += "AND A.IntTransaccion <> '0'" + Environment.NewLine;
                StrSql += "AND StrIdRegistro = '" + IdRegistro + "'" + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public bool ActualizaDocAdquiriente(string IdRegistro, string Transaccion, string Documento, string Mensaje = "", byte IntEstado = 1, int IntEstadoAcuse = 100)
        {
            try
            {
                string StrSql;
                string Strmensaje;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                StrSql = "Update TblDocumentosAdquiriente" + Environment.NewLine;
                StrSql += "Set IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                StrSql += ",IntDocumento=" + Documento + Environment.NewLine;
                if (Mensaje == "")
                    StrSql += ",IntEstado=" + IntEstado + Environment.NewLine;
                else
                    // Se valida si el documento esta rechazado en plataforma y ponerlo como procesado
                    if (Mensaje.Contains("se encuentra rechazado"))
                    StrSql += ",IntEstado=  " + IntEstado + Environment.NewLine;

                //se valida si se envia estado
                if (IntEstadoAcuse != 100)
                {
                    StrSql += ", IntEstadoEvento='" + IntEstadoAcuse + "'" + Environment.NewLine;
                }

                StrSql += ",StrMotivoRechazo='" + Mensaje + "'" + Environment.NewLine;
                StrSql += "Where StrIdRegistro='" + IdRegistro + "'" + Environment.NewLine;
                if (IntEstado == 0)
                {
                    StrSql += "And IntTransaccion = '0'" + Environment.NewLine;
                    StrSql += "And IntDocumento = 0" + Environment.NewLine;
                }

                Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);

                if (Strmensaje == "OK")
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public bool GrabarDocAdquiriente(object PStrsql)
        {
            try
            {
                string StrSql;
                string Strmensaje;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                StrSql = "INSERT INTO TblDocumentosAdquiriente(StrIdRegistro,IntTransaccion,IntDocumento,IntDocAdquiriente,StrTercero,DatFecha,IntEmpresa,IntProcesoDian,StrProcesoDes,StrRutaAcuse,StrRutaXML,IntTipo,IntEstado,IntEstadoEvento)" + Environment.NewLine;

                StrSql += PStrsql;
                Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);

                if (Strmensaje == "OK")
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string SqlConsultaDocAdquiriente(int Tipo, DateTime DatFechaI, DateTime DatFechaF, int StrEstado)
        {
            string StrSql = string.Empty;
            var DatFechaIni = DatFechaI.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var DatFechaFin = DatFechaF.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            StrSql = "Select ";
            StrSql += " IntGestion as Eliminar" + Environment.NewLine;
            StrSql += ",StrIdRegistro as IdDocumento" + Environment.NewLine;
            StrSql += ",IntTransaccion as Transaccion" + Environment.NewLine;
            StrSql += ",IntDocumento as Documento" + Environment.NewLine;
            StrSql += ",IntDocAdquiriente as DocAdquiriente" + Environment.NewLine;
            StrSql += ",StrTercero as Tercero" + Environment.NewLine;
            StrSql += ", T.StrNombre NombreTercero " + Environment.NewLine;
            StrSql += ",DatFecha As Fecha" + Environment.NewLine;
            StrSql += ",IntEmpresa As Empresa" + Environment.NewLine;
            StrSql += ",IntProcesoDian ProcesoCod " + Environment.NewLine;
            StrSql += ",IntEstadoEvento As EstadoEvento" + Environment.NewLine;
            StrSql += ",StrMotivoRechazo As Mensaje" + Environment.NewLine;
            StrSql += ",StrRutaAcuse As RutaAcuse" + Environment.NewLine;
            StrSql += ",StrRutaXML As RutaXML" + Environment.NewLine;
            StrSql += ",IntTipo As Tipo" + Environment.NewLine;
            StrSql += ",IntEstado As Estado" + Environment.NewLine;
            StrSql += "From TblDocumentosAdquiriente" + Environment.NewLine;
            StrSql += "LEFT join tblterceros t  On TblDocumentosAdquiriente.StrTercero = T.Stridtercero" + Environment.NewLine;

            switch (StrEstado)
            {
                case 0:
                    {
                        StrSql += "Where IntTipo= " + Tipo + Environment.NewLine;
                        StrSql += "And DatFecha >= '" + DatFechaIni + "'" + Environment.NewLine;
                        StrSql += "And DatFecha <= '" + DatFechaFin + "'" + Environment.NewLine;
                        StrSql += "AND  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        break;
                    }

                case 1:
                    {
                        StrSql += "Where IntTipo= " + Tipo + Environment.NewLine;
                        StrSql += "And IntEstado = 0" + Environment.NewLine;
                        StrSql += "AND  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        break;
                    }

                case 2:
                    {
                        StrSql += "Where IntEstado > 0" + Environment.NewLine;
                        StrSql += "And DatFecha >= '" + DatFechaIni + "'";
                        StrSql += "And DatFecha <= '" + DatFechaFin + "'";
                        StrSql += "AND  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        break;
                    }
            }

            StrSql += "Order By  DatFecha ASC" + Environment.NewLine;

            return StrSql;
        }

        public string SqlConsultaGestionDocAdquiriente(int Tipo, DateTime DatFechaI, DateTime DatFechaF, int StrEstado)
        {
            string StrSql = string.Empty;
            var DatFechaIni = DatFechaI.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var DatFechaFin = DatFechaF.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            StrSql = "Select ";
            StrSql += " IntGestion as Gestion" + Environment.NewLine;
            StrSql += ",StrIdRegistro as IdDocumento" + Environment.NewLine;
            StrSql += ",IntTransaccion as Transaccion" + Environment.NewLine;
            StrSql += ",IntDocumento as Documento" + Environment.NewLine;
            StrSql += ",IntDocAdquiriente as DocAdquiriente" + Environment.NewLine;
            StrSql += ",StrTercero as Tercero" + Environment.NewLine;
            StrSql += ", T.StrNombre NombreTercero " + Environment.NewLine;
            StrSql += ",DatFecha As Fecha" + Environment.NewLine;
            StrSql += ",IntEmpresa As Empresa" + Environment.NewLine;
            StrSql += ",IntProcesoDian ProcesoCod " + Environment.NewLine;
            StrSql += ",StrMotivoRechazo As Mensaje" + Environment.NewLine;
            StrSql += ",StrRutaAcuse As RutaAcuse" + Environment.NewLine;
            StrSql += ",StrRutaXML As RutaXML" + Environment.NewLine;
            StrSql += ",IntTipo As Tipo" + Environment.NewLine;
            StrSql += ",IntEstado As Estado" + Environment.NewLine;
            StrSql += "From TblDocumentosAdquiriente" + Environment.NewLine;
            StrSql += "LEFT join tblterceros t  On TblDocumentosAdquiriente.StrTercero = T.Stridtercero" + Environment.NewLine;

            switch (StrEstado)
            {
                case 0:
                    {
                        StrSql += "Where IntTipo= " + Tipo + Environment.NewLine;
                        StrSql += "And DatFecha >= '" + DatFechaIni + "'" + Environment.NewLine;
                        StrSql += "And DatFecha <= '" + DatFechaFin + "'" + Environment.NewLine;
                        StrSql += "AND  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        break;
                    }

                case 1:
                    {
                        StrSql += "Where IntTipo= " + Tipo + Environment.NewLine;
                        StrSql += "And IntEstado = 0" + Environment.NewLine;
                        StrSql += "AND  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        StrSql += "And IntestadoEvento in (3,4,5)" + Environment.NewLine;
                        break;
                    }

                case 2:
                    {
                        StrSql += "Where IntEstado > 0" + Environment.NewLine;
                        StrSql += "And DatFecha >= '" + DatFechaIni + "'";
                        StrSql += "And DatFecha <= '" + DatFechaFin + "'";
                        StrSql += "AND  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        break;
                    }
            }

            StrSql += "Order By  DatFecha ASC" + Environment.NewLine;

            return StrSql;
        }

        private void CalculoCufe(List<Guid> id_documentos, TblTransacciones PTransaccionG, string Ident_Obligado, bool BolCrearLog = false, TblEmpresas datos_empresa = null, TblTerceros TerceroG = null)
        {
            string StrSql = string.Empty;
            List<HGInetFeAPI.ServicioDocumento.DocumentoCufe> ListaRespuesta = new List<HGInetFeAPI.ServicioDocumento.DocumentoCufe>();
            decimal total;
            int doc = 0;
            string ambiente_Dian;
            int VersionDian = 0;
            string PinSoftware = string.Empty;

            Cl_FuncionesBDErp ctrl_funcionesbd = new Cl_FuncionesBDErp(autenticacion);

            try
            {
                DataTable DtFacturaE = new DataTable();

                string lista_guids = string.Join(",", id_documentos.Select(id => $"'{id}'"));

                StrSql = "Select TblFacturaE.IntEmpresa as Empresa" + Environment.NewLine;
                StrSql += ",TblFacturaE.IntEnviar as Enviar" + Environment.NewLine;
                StrSql += ",TblFacturaE.IntTransaccion as Transaccion" + Environment.NewLine;
                StrSql += ",TblFacturaE.IntDocumento as Documento" + Environment.NewLine;
                StrSql += ",TblDocumentos.DatFecha as Fecha_Doc" + Environment.NewLine;
                StrSql += ",TblTerceros.StrIdTercero as IdentificacionAdquiriente" + Environment.NewLine;
                StrSql += ",TblTerceros.strNombre as NombreAdquiriente" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntNeto as Valor" + Environment.NewLine;
                StrSql += ",TblFacturaE.Strmensaje as Mensaje" + Environment.NewLine;
                StrSql += ",TblFacturaE.IdSeguridad as IdSeguridad" + Environment.NewLine;
                StrSql += ",TblFacturaE.StrRutaPDF as RutaPDF" + Environment.NewLine;
                StrSql += "From TblFacturaE" + Environment.NewLine;
                StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" + Environment.NewLine;
                StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                StrSql += "WHERE TblFacturaE.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                StrSql += "And TblFacturaE.IdSeguridad IN (" + lista_guids + ")" + Environment.NewLine;
                StrSql += "And (TblFacturaE.IntProceso <= 2 or TblFacturaE.IntProceso = 92 or TblFacturaE.IntProceso = 93 or TblFacturaE.IntProceso = 94 or TblFacturaE.IntProceso = 95)" + Environment.NewLine;
                StrSql += "And TblFacturaE.IntEstado = 0" + Environment.NewLine;
                StrSql += "Order By TblFacturaE.IntDocumento Desc";

                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, this.autenticacion.App_Codigo, this.autenticacion.App_Usuario);
                DtFacturaE = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables[0];

                //Proceso para Obtener ruta de la plataforma segun el ambiente configurado en la transaccion
                AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(PTransaccionG.IntEstadoFacturaE);

                // obtiene el parámetro de configuración para consultar la URL de Plataforma
                string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
                string StrUrlProvFacturaE = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);

                //Si la empresa viene null, la consulta, de lo contrario, se queda con los datos que vienen como parametro
                if (datos_empresa == null)
                {
                    Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                    datos_empresa = _empresa.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                }

                HGInetFeAPI.ServicioEmpresas.Empresa datos_empresa_fe = new HGInetFeAPI.ServicioEmpresas.Empresa();
                datos_empresa_fe = Ctl_Empresas.Obtener(StrUrlProvFacturaE, datos_empresa.StrSerialFacturaE, datos_empresa.StrNit);
                VersionDian = datos_empresa_fe.VersionDian;
                PinSoftware = datos_empresa_fe.PinSoftware;

                for (var i = 0; i <= DtFacturaE.Rows.Count - 1; i++)
                {
                    doc = 0;

                    // obtiene la información del Documento
                    TblDocumentos PDocumentoG = ConsultarPorCodigo(new Guid(DtFacturaE.Rows[i]["IdSeguridad"].ToString()));

                    doc = PDocumentoG.IntDocumento;

                    //obtiene la información del Tercero
                    //Si viene null, la consulta, de lo contrario, se queda con los datos que vienen como parametro
                    if (TerceroG == null)
                    {
                        Ctrl_Terceros _obligado = new Ctrl_Terceros(autenticacion);
                        TerceroG = _obligado.Consultar(PDocumentoG.StrTercero);
                    }

                    string TipoId = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetValueFromAmbiente<TipoIdentificacion>(TerceroG.StrTipoId));

                    // Se valida si es del sector salud y tiene Anticipos para que no lo sume al total
                    bool Sector_salud = false;

                    //Proceso para la Extension de Salud
                    if (PTransaccionG.IntExtensionDIAN == 1)
                    {
                        List<TblExtensionesDian> datos_extension = context.TblExtensionesDian.Where(x => x.IntTransaccion == DtFacturaE.Rows[i]["Transaccion"].ToString() && x.IntDocumento == Convert.ToInt32(DtFacturaE.Rows[i]["Documento"])).ToList();

                        if ((datos_extension.Count > 0))
                            Sector_salud = true;
                    }

                    // se hace la validacion si dentro del los parametros existe alguno que sea anticipo
                    if (PTransaccionG.IntAplicaValParametro1 == 1 && PTransaccionG.IntSumValaTotal == 1 && PTransaccionG.IntValParametro1 == 1 && Sector_salud == false)
                        total = decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar1 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00M;

                    else if (PTransaccionG.IntAplicaValParametro2 == 1 && PTransaccionG.IntSumValaTotal == 1 && PTransaccionG.IntValParametro2 == 1 && Sector_salud == false)
                        total = decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar2 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00M;

                    else if (PTransaccionG.IntAplicaValParametro3 == 1 && PTransaccionG.IntSumValaTotal == 1 & PTransaccionG.IntValParametro3 == 1 && Sector_salud == false)
                        total = decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar3 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00M;

                    else if (PTransaccionG.IntAplicaValParametro4 == 1 && PTransaccionG.IntSumValaTotal == 1 && PTransaccionG.IntValParametro4 == 1 && Sector_salud == false)
                        total = decimal.Round((PDocumentoG.IntTotal + (PDocumentoG.IntValorPar4 * -1)), 2, MidpointRounding.AwayFromZero) + 0.00M;
                    else
                        total = decimal.Round(PDocumentoG.IntTotal, 2, MidpointRounding.AwayFromZero) + 0.00M;


                    decimal subtotal = decimal.Round(PDocumentoG.IntSubtotal, 2, MidpointRounding.AwayFromZero) + 0.00M, iva = 0;
                    if (PTransaccionG.IntIva == 1)
                    {
                        iva = ctrl_funcionesbd.GetDocumentoIvaCalc(PTransaccionG.IntIdTransaccion, PDocumentoG.IntDocumento, "0");
                        iva = decimal.Round(iva, 2, MidpointRounding.AwayFromZero) + 0.00M;
                    }
                    else
                        iva = decimal.Round(PDocumentoG.IntIva, 2, MidpointRounding.AwayFromZero) + 0.00M;

                    decimal imp1 = decimal.Round(PDocumentoG.IntVrImpuesto1, 2, MidpointRounding.AwayFromZero) + 0.00M;
                    // Se debe informar es ICA "Impuesto de Industria, Comercio y Aviso" 
                    decimal ica = decimal.Round(0, 2) + 0.00M; // Decimal.Round(PDocumentoG.IntRetIca, 2)
                    string CufeFactura = "";

                    // se hace validacion si es nota  debito o credito para que consulte el cufe de la factura
                    if (PTransaccionG.IntTipoDocumentoElectronico == 2 | PTransaccionG.IntTipoDocumentoElectronico == 3)
                        CufeFactura = PDocumentoG.StrFacturaECufe;

                    if (CufeFactura == "")
                        CufeFactura = "0";
                    if (PTransaccionG.StrClaveTecnicaDIAN == "")
                        PTransaccionG.StrClaveTecnicaDIAN = "0";

                    // Se hace validacion si se maneja el Val1 para el calculo de AIU
                    if (PTransaccionG.IntValParametro1 == 1 & PTransaccionG.IntAplicaValParametro1 == 99 & PTransaccionG.IntSumValaTotal == 1)
                        subtotal += decimal.Round(PDocumentoG.IntValorPar1, 2, MidpointRounding.AwayFromZero);

                    // Valida a que ambiente de la DIAN en V2 se envia el documento y lo determina plataforma FE
                    if (StrUrlProvFacturaE.Contains("app"))
                        ambiente_Dian = "1";
                    else
                        ambiente_Dian = "2";

                    // Enviar los documentos creados
                    if (PTransaccionG.IntTipoDocumentoElectronico == 1 | PTransaccionG.IntTipoDocumentoElectronico == 4 | PTransaccionG.IntTipoDocumentoElectronico == 5)
                    {
                        // Tipo Factura
                        DateTime hora = PDocumentoG.DatFechaGra.Value;
                        DateTime fecha_doc = new DateTime(PDocumentoG.DatFecha.Year, PDocumentoG.DatFecha.Month, PDocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second);

                        // Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
                        CalculoImpconsumoCUFE(ref imp1, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento);

                        string fecha = fecha_doc.ToString(Cl_Fecha.formato_fecha_hginet);
                        string hora_ = fecha_doc.AddHours(5).ToString(Cl_Fecha.formato_hora_zona);
                        string fec_hor = string.Format("{0}{1}", fecha, hora_);

                        HGInetFeAPI.ServicioDocumento.DocumentoCufe documento_cufe = new HGInetFeAPI.ServicioDocumento.DocumentoCufe();
                        documento_cufe.Documento = PDocumentoG.IntDocumento;
                        documento_cufe.Prefijo = PTransaccionG.StrPrefijo;
                        if ((PTransaccionG.IntTipoDocumentoElectronico != 4))
                            documento_cufe.ClaveTecnica = PTransaccionG.StrClaveTecnicaDIAN;
                        else
                            documento_cufe.ClaveTecnica = PinSoftware;

                        documento_cufe.Fecha = fecha_doc;
                        documento_cufe.DocumentoTipo = 1;
                        documento_cufe.IdVersionDian = VersionDian;
                        documento_cufe.IdentificacionAdquiriente = PDocumentoG.StrTercero.Trim();
                        documento_cufe.IdentificacionObligado = Ident_Obligado;
                        documento_cufe.DataKey = getSHA512Hash(datos_empresa.StrSerialFacturaE + datos_empresa.StrNit);
                        documento_cufe.ValorSubtotal = subtotal;
                        documento_cufe.ValorIva = iva;
                        documento_cufe.ValorIca = ica;
                        documento_cufe.ValorImpuestoConsumo = imp1;
                        documento_cufe.Total = total;

                        ListaRespuesta.Add(documento_cufe);
                    }
                    else if (PTransaccionG.IntTipoDocumentoElectronico == 3 | PTransaccionG.IntTipoDocumentoElectronico == 9 | PTransaccionG.IntTipoDocumentoElectronico == 10 | PTransaccionG.IntTipoDocumentoElectronico == 11)
                    {
                        // Tipo Nota Crédito

                        // Falta agregar pin_sw por la clave tecnica
                        DateTime hora = PDocumentoG.DatFechaGra.Value;
                        DateTime fecha_doc = new DateTime(PDocumentoG.DatFecha.Year, PDocumentoG.DatFecha.Month, PDocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second);

                        // Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
                        CalculoImpconsumoCUFE(ref imp1, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento);

                        string fecha = fecha_doc.ToString(Cl_Fecha.formato_fecha_hginet);
                        string hora_ = fecha_doc.AddHours(5).ToString(Cl_Fecha.formato_hora_zona);
                        string fec_hor = string.Format("{0}{1}", fecha, hora_);

                        HGInetFeAPI.ServicioDocumento.DocumentoCufe documento_cufe = new HGInetFeAPI.ServicioDocumento.DocumentoCufe();
                        documento_cufe.Documento = PDocumentoG.IntDocumento;
                        documento_cufe.Prefijo = PTransaccionG.StrPrefijo;
                        documento_cufe.ClaveTecnica = PinSoftware;
                        documento_cufe.Fecha = fecha_doc;
                        documento_cufe.DocumentoTipo = 3; // PTransaccionG.IntTipoDocumentoElectronico
                        documento_cufe.IdVersionDian = VersionDian;
                        documento_cufe.IdentificacionAdquiriente = PDocumentoG.StrTercero;
                        documento_cufe.IdentificacionObligado = Ident_Obligado;
                        documento_cufe.DataKey = getSHA512Hash(datos_empresa.StrSerialFacturaE + datos_empresa.StrNit);
                        documento_cufe.ValorSubtotal = subtotal;
                        documento_cufe.ValorIva = iva;
                        documento_cufe.ValorIca = ica;
                        documento_cufe.ValorImpuestoConsumo = imp1;
                        documento_cufe.Total = total;

                        ListaRespuesta.Add(documento_cufe);
                    }
                    else if (PTransaccionG.IntTipoDocumentoElectronico == 2 || PTransaccionG.IntTipoDocumentoElectronico == 12)
                    {
                        // Tipo Nota Débito
                        // Falta agregar pin_sw por la clave tecnica
                        DateTime hora = PDocumentoG.DatFechaGra.Value;
                        DateTime fecha_doc = new DateTime(PDocumentoG.DatFecha.Year, PDocumentoG.DatFecha.Month, PDocumentoG.DatFecha.Day, hora.Hour, hora.Minute, hora.Second);

                        // Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
                        CalculoImpconsumoCUFE(ref imp1, PDocumentoG.IntTransaccion, PDocumentoG.IntDocumento);

                        string fecha = fecha_doc.ToString(Cl_Fecha.formato_fecha_hginet);
                        string hora_ = fecha_doc.AddHours(5).ToString(Cl_Fecha.formato_fecha_hginet);
                        string fec_hor = string.Format("{0}{1}", fecha, hora_);

                        HGInetFeAPI.ServicioDocumento.DocumentoCufe documento_cufe = new HGInetFeAPI.ServicioDocumento.DocumentoCufe();
                        documento_cufe.Documento = PDocumentoG.IntDocumento;
                        documento_cufe.Prefijo = PTransaccionG.StrPrefijo;
                        documento_cufe.ClaveTecnica = PinSoftware;
                        documento_cufe.Fecha = fecha_doc;
                        documento_cufe.DocumentoTipo = (PTransaccionG.IntTipoDocumentoElectronico == 12) ? 2 : PTransaccionG.IntTipoDocumentoElectronico;
                        documento_cufe.IdVersionDian = VersionDian;
                        documento_cufe.IdentificacionAdquiriente = PDocumentoG.StrTercero;
                        documento_cufe.IdentificacionObligado = Ident_Obligado;
                        documento_cufe.DataKey = getSHA512Hash(datos_empresa.StrSerialFacturaE + datos_empresa.StrNit);
                        documento_cufe.ValorSubtotal = subtotal;
                        documento_cufe.ValorIva = iva;
                        documento_cufe.ValorIca = ica;
                        documento_cufe.ValorImpuestoConsumo = imp1;
                        documento_cufe.Total = total;

                        ListaRespuesta.Add(documento_cufe);
                    }
                }

                try
                {
                    if (BolCrearLog)
                    {
                        string mensaje_log = string.Format("Se Envia a plataforma para calculo de cufe Ruta: {0}", Cl_VariablesGlobales.StrUrlProvFacturaE);
                        Utilitario.Almacenar(mensaje_log, autenticacion.Empresa_Identificacion, "ENVIO_DIAN");
                    }

                    ListaRespuesta = HGInetFeAPI.Ctl_Documentos.CalcularCufe(StrUrlProvFacturaE, datos_empresa.StrSerialFacturaE, datos_empresa.StrNit, ListaRespuesta);
                }
                catch (Exception ex)
                {
                    // Codigo unico del mensaje de error
                    switch (System.Runtime.InteropServices.Marshal.GetHRForException(ex))
                    {
                        case -2146233083:
                            {
                                throw new ApplicationException("No fue posible la generacion del CUFE, por favor intentar luego.");
                            }
                        default:
                            {
                                throw ex;
                            }
                    }
                }

                foreach (HGInetFeAPI.ServicioDocumento.DocumentoCufe item in ListaRespuesta)
                {
                    if (item.Error == null && !string.IsNullOrWhiteSpace(item.Cufe))
                    {
                        ctrl_funcionesbd.ActualizaDocumentoCampoString(PTransaccionG.IntIdTransaccion, item.Documento, "StrFacturaECufe", item.Cufe);
                        ctrl_funcionesbd.ActualizaFacturaECampo(PTransaccionG.IntIdTransaccion, item.Documento, "StrCodigoQR", item.QR);
                    }
                    else
                    {
                        if (BolCrearLog)
                        {
                            string mensaje_log = string.Format("Se presentó inconsistencia generando el CUFE del documento: {0},{1}", item.Documento, item.Error.Mensaje);
                            Utilitario.Almacenar(mensaje_log, autenticacion.Empresa_Identificacion, "ENVIO_DIAN");
                        }

                        throw new Exception(string.Format("Se presentó inconsistencia generando el CUFE del documento: {0},{1}", item.Documento, item.Error.Mensaje));
                    }
                }
                if (BolCrearLog)
                {
                    string mensaje_log = "Se actualizan Qr y Cufe en TblDocumentos";
                    Utilitario.Almacenar(mensaje_log, autenticacion.Empresa_Identificacion, "ENVIO_DIAN");
                }
            }
            catch (Exception exception)
            {
                string mensaje_log = string.Format("{0} {1}", exception.Message, ((exception.InnerException != null) ? exception.InnerException.Message : string.Empty));
                Utilitario.Almacenar(mensaje_log, autenticacion.Empresa_Identificacion, "ENVIO_DIAN");

                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        public void CalculoImpconsumoCUFE(ref decimal imp1, string transaccion, int documento)
        {
            try
            {
                string StrSql = string.Empty;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                // Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
                StrSql = "SELECT  sum(d.IntVrImpuesto1) AS Imp_Bolsa" + Environment.NewLine;
                StrSql += "FROM   TblDetalleDocumentos d" + Environment.NewLine;
                StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" + Environment.NewLine;
                StrSql += "Where d.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                StrSql += "And (d.IntTransaccion = '" + transaccion + "')" + Environment.NewLine;
                StrSql += " AND (d.IntDocumento = " + documento + ")" + Environment.NewLine;
                StrSql += " AND (p.IntAIU = " + 4 + ")" + Environment.NewLine;
                StrSql += " And (p.IntImpConsumo > " + 0 + ")" + Environment.NewLine;
                StrSql += " And (p.IntImpuesto1 = " + 0 + ")" + Environment.NewLine;
                // strsql += "Group by d.StrProducto" & vbCrLf

                decimal Bolsa = 0;

                try
                {
                    Bolsa = decimal.Round(Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true)), 2);
                }
                catch (Exception ex)
                {
                    Bolsa = 0;
                }

                if (Bolsa > 0)
                    imp1 = imp1 - Bolsa;

                StrSql = "SELECT  sum(d.IntVrImpuesto1) AS Imp_Bolsa" + Environment.NewLine;
                StrSql += "FROM   TblDetalleDocumentos d" + Environment.NewLine;
                StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" + Environment.NewLine;
                StrSql += "Where d.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                StrSql += "And (d.IntTransaccion = '" + transaccion + "')" + Environment.NewLine;
                StrSql += " AND (d.IntDocumento = " + documento + ")" + Environment.NewLine;
                StrSql += " AND (p.IntAIU <> " + 4 + ")" + Environment.NewLine;
                StrSql += " And (p.IntImpConsumo > " + 0 + ")" + Environment.NewLine;
                StrSql += " And (p.IntImpuesto1 = " + 0 + ")" + Environment.NewLine;
                // strsql += "Group by d.StrProducto" & vbCrLf

                decimal Imp_consumo_nominal = 0;
                try
                {
                    Imp_consumo_nominal = decimal.Round(Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true)), 2);
                }
                catch (Exception ex)
                {
                    Imp_consumo_nominal = 0;
                }

                if (Imp_consumo_nominal > 0)
                    imp1 = imp1 - Imp_consumo_nominal;

                StrSql = "SELECT  sum(d.IntVrImpuesto2) AS Imp_Consumo2" + Environment.NewLine;
                StrSql += "FROM   TblDetalleDocumentos d" + Environment.NewLine;
                StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" + Environment.NewLine;
                StrSql += "Where d.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                StrSql += "And (d.IntTransaccion = '" + transaccion + "')" + Environment.NewLine;
                StrSql += " AND (d.IntDocumento = " + documento + ")" + Environment.NewLine;
                StrSql += " AND (p.IntAIU <> " + 5 + ")" + Environment.NewLine;
                // StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
                StrSql += " And (p.IntImpuesto2 > " + 0 + ")" + Environment.NewLine;
                // strsql += "Group by d.StrProducto" & vbCrLf

                decimal Imp_consumo2 = 0;
                try
                {
                    Imp_consumo2 = decimal.Round(Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true)), 2);
                }
                catch (Exception ex)
                {
                    Imp_consumo2 = 0;
                }

                if (Imp_consumo2 > 0)
                    imp1 = imp1 - Imp_consumo2;


                StrSql = "SELECT  sum(d.IntVrImpuesto2) AS Imp_Consumo2" + Environment.NewLine;
                StrSql += "FROM   TblDetalleDocumentos d" + Environment.NewLine;
                StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" + Environment.NewLine;
                StrSql += "Where d.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                StrSql += "And (d.IntTransaccion = '" + transaccion + "')" + Environment.NewLine;
                StrSql += " AND (d.IntDocumento = " + documento + ")" + Environment.NewLine;
                StrSql += " AND (p.IntAIU = " + 5 + ")" + Environment.NewLine;
                StrSql += " And (p.IntImpConsumo > " + 0 + ")" + Environment.NewLine;
                StrSql += " And (p.IntImpuesto2 = " + 0 + ")" + Environment.NewLine;
                // strsql += "Group by d.StrProducto" & vbCrLf

                decimal Imp_consumo2_nominal = 0;
                try
                {
                    Imp_consumo2_nominal = decimal.Round(Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true)), 2);
                }
                catch (Exception ex)
                {
                    Imp_consumo2_nominal = 0;
                }

                if (Imp_consumo2_nominal > 0)
                    imp1 = imp1 - Imp_consumo2_nominal;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        /// <summary>
        /// Encripta el serial de la empresa en SHA512
        /// </summary>
        /// <param name="strSerial">Serial de la empresa mas el nit de la compañia</param>
        /// <returns></returns>
        public static string getSHA512Hash(string strSerial)
        {
            System.Security.Cryptography.SHA512CryptoServiceProvider sha512Obj = new System.Security.Cryptography.SHA512CryptoServiceProvider();
            byte[] bytesToHash = System.Text.Encoding.ASCII.GetBytes(strSerial);

            bytesToHash = sha512Obj.ComputeHash(bytesToHash);

            string strResult = "";

            foreach (byte b in bytesToHash)
                strResult += b.ToString("x2");

            return strResult;
        }

    }
}
