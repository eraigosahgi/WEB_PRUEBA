using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlGeneral;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Terceros;
using HGICtrlContable.Movimientos;
using HGICtrlGeneral.Usuarios;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.ImpuestosUnidades;
using FworkHgi;
using System.Data;
using System.Data.SqlClient;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb;
using HGInetControladores;
using Newtonsoft.Json;
using HGICtrlAdministrativo.SeguimientoGPS;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using System.Reflection;
using TblDocumentosModelo = HGIData.Modelo.TblDocumentos;
using TblDocumentosConexion = ConexionDatosHGInet.TblDocumentos;
using System.IO;
using HGICtrlGeneral.Correos;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using System.Data.Entity.SqlServer;

namespace HGICtrlAdministrativo.Movimientos
{
    public partial class Ctrl_Documentos : BaseObject<TblDocumentos>
    {
        #region Constructores 

        public Ctrl_Documentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar		

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDocumentos Insertar(TblDocumentos objeto, bool valida_pv = false, bool new_doc_temp = false)
        {
            TblDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);

                TblDocumentos documento = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);
                if (documento != null)
                {
                    if (documento.IntDocumento > 0 && valida_pv == false)
                    {
                        throw new ApplicationException("Documento ya Existe.");
                    }
                    else
                    {
                        objeto_retorno = this.Actualizar(objeto);
                        return objeto_retorno;
                    }
                }

                //Si maneja tercero referencia, se asigna el tercero auxiliar por defecto
                if (transaccion.IntTerceroRfcia == 1)
                {
                    // objeto.StrTerceroAux = (!string.IsNullOrWhiteSpace(objeto.StrTerceroAux)) ? objeto.StrTerceroAux : transaccion.StrTerceroAuxDef;
                    if (string.IsNullOrEmpty(objeto.StrTerceroAux))
                    {
                        objeto.StrTerceroAux = transaccion.StrTerceroAuxDef;
                    }
                }

                if (transaccion.IntRevCartera == 1)
                {
                    if (string.IsNullOrEmpty(objeto.IntTranAux))
                    {
                        objeto.IntTranAux = transaccion.StrTransaccionDef;
                    }
                }

                objeto = Convertir(objeto, valida_pv);

                if (Validaciones_documento(objeto, objeto.IntTransaccion, 0, 1, new_doc_temp) == true)
                {
                    objeto_retorno = this.Add(objeto);

                    if (transaccion.IntTipoDocumentoElectronico != 0)
                    {
                        Ctrl_DocumentosElectronicos _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                        TblFacturaE doc_facturae = _facturae.Insertar(objeto_retorno);
                    }
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
                {
                    if (objeto != null)
                        mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.MensajeAdicional, e.Excepcion.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", mensaje_adicional, e.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        public TblDocumentos GuardarDocumentoDesdePago(TblDocumentos objeto)
        {

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (autenticacion.App_Parametros != null)
                    objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                else
                    objeto.IntEmpresa = 1;

                if (string.IsNullOrWhiteSpace(objeto.IntBodega))
                    objeto.IntBodega = "0";

                objeto.IntVinculado = (!string.IsNullOrWhiteSpace(objeto.IntVinculado)) ? objeto.IntVinculado : "0";
                objeto.StrTerceroAux = (!string.IsNullOrWhiteSpace(objeto.StrTerceroAux)) ? objeto.StrTerceroAux : "0";
                objeto.StrProductoP = "0";
                objeto.StrLoteP = "0";
                objeto.StrUsuarioGra = this.autenticacion.App_Usuario;
                objeto.StrTipoCartera = "0";
                objeto.DatFechaGra = Cl_Fecha.GetFecha();
                objeto.DatFeclDescuentoFin = objeto.DatFecha;
                objeto.StrOportunidad = "0";

                if (string.IsNullOrWhiteSpace(objeto.StrDVendedor))
                    objeto.StrDVendedor = "0";

                objeto.StrTransportador = "0";

                if (string.IsNullOrWhiteSpace(objeto.IntBodegaDes))
                    objeto.IntBodegaDes = "0";
                objeto.IntCaja = "0";
                objeto.StrCCosto = "0";// (!string.IsNullOrWhiteSpace(objeto.StrCCosto) || !objeto.StrCCosto.Equals("0")) ? objeto.StrCCosto : "0";
                objeto.StrSubCCosto = "0";//(!string.IsNullOrWhiteSpace(objeto.StrSubCCosto) || !objeto.StrSubCCosto.Equals("0")) ? objeto.StrSubCCosto : "0";
                objeto.StrSucursal = "0";// (!string.IsNullOrWhiteSpace(objeto.StrSucursal) || !objeto.StrSucursal.Equals("0")) ? objeto.StrSucursal : "0";
                objeto.StrCampo1 = "0";
                objeto.StrClase = "0";
                objeto.StrLocal = "0";
                objeto.StrFacturaECufe = "0";
                objeto.IntPasoCupo = 0;

                objeto.StrFormaDePagoDian = (!string.IsNullOrWhiteSpace(objeto.StrFormaDePagoDian)) ? objeto.StrFormaDePagoDian
                    : (objeto.TblTransacciones != null) ? objeto.TblTransacciones.StrFormaDePagoDef : "0";

                objeto.StrConceptoDocAdicional = (!string.IsNullOrWhiteSpace(objeto.StrConceptoDocAdicional)) ? objeto.StrConceptoDocAdicional
                    : (objeto.TblTransacciones != null) ? objeto.TblTransacciones.StrConceptoDocAdicionalDef : "0";

                objeto.StrParametroDoc = "0";
                objeto.StrTipoEvento = "0";
                objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;
                objeto.IntAnoCartera = objeto.IntAno;
                objeto.IntPeriodoCartera = objeto.IntPeriodo;
                objeto.IdSeguridad = Guid.NewGuid();

                objeto.IntTranAux = "0";
                //objeto.DatFecha = Cl_Fecha.GetFecha();
                //objeto.DatVencimiento = objeto.DatFecha;
                objeto.DatFecha1 = Cl_Fecha.GetFecha();
                objeto.DatFecha2 = Cl_Fecha.GetFecha();
                objeto.DatFecha3 = Cl_Fecha.GetFecha();
                objeto.DatFecha4 = Cl_Fecha.GetFecha();
                objeto.DatFechaGra = Cl_Fecha.GetFecha();
                objeto.DatVencimientoPuntos = Cl_Fecha.GetFecha();
                objeto.DatFeclDescuentoFin = Cl_Fecha.GetFecha();
                //objeto.IntConceptoNotasDian = 0;
                objeto.StrReferencia = "0";


                Ctrl_Transacciones ctrl_T = new Ctrl_Transacciones(autenticacion);


                //Se valida si debe mostrar las observaciones que tiene el tercero segun la parametrizacion de la transaccion.
                int observacion_tercero = ctrl_T.Consultar(objeto.IntTransaccion).IntObservacionTercero;

                if (observacion_tercero == 1)
                {
                    Ctrl_Terceros ctrl_tercero = new Ctrl_Terceros(autenticacion);
                    objeto.StrObservaciones = ctrl_tercero.Consultar(objeto.StrTercero).StrOtrosDatos;
                }

                objeto.StrMoneda = "0";
                objeto.StrReferencia1 = "0";
                objeto.StrReferencia2 = "0";
                objeto.StrReferencia3 = "0";
                objeto.StrPlazo = "0";
                objeto.IntCartera = 1;
                objeto.IntCuotas = 1;
                objeto.IntIntervaloCuotas = 1;
                objeto.IntCaja = "1";
                objeto.IntDependenciaAux = "0";

                //Validaciones
                //**Periodo
                Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
                var datos_calendario = _calendario.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);
                if (objeto.DatFecha < datos_calendario.DatFechaInicial || objeto.DatFecha > datos_calendario.DatFechaFinal)
                {
                    throw new ApplicationException("Fecha no pertenece al Periodo");
                }
                //Consecutivo
                int maneja_consecutivo = ctrl_T.Consultar(objeto.IntTransaccion).IntManConsecutivo;

                //Si la transaccion maneja consecutivo
                if (maneja_consecutivo == 1)
                {
                    //Numero del consecutivo
                    var numero_consecutivo = ConsultarDocumentoConsecutivo(objeto.IntTransaccion) + 1;
                    //Validamos si es diferente al que corresponde
                    if (objeto.IntDocumento != numero_consecutivo)
                    {
                        //Error indicando que el consecutivo no corresponde a la transacción
                        throw new ApplicationException(string.Format("El consecutivo: {0} de la Transacción: {1} es Invalido", objeto.IntDocumento, objeto.IntTransaccion));
                    }
                }

                objeto.StrTranCostos = (!string.IsNullOrWhiteSpace(objeto.StrTranCostos)) ? objeto.StrTranCostos : "0";
                objeto.StrDocCostos = (!string.IsNullOrWhiteSpace(objeto.StrDocCostos)) ? objeto.StrDocCostos : "0";

                ///Guarda el documento
                objeto = this.Add(objeto);

            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto;
        }

        #endregion

        #region Convertir

        public TblDocumentos Convertir(TblDocumentos objeto, bool valida_pv = false)
        {

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (autenticacion.App_Parametros != null)
                    objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                else
                    objeto.IntEmpresa = 1;

                if (string.IsNullOrWhiteSpace(objeto.IntBodega))
                    objeto.IntBodega = "0";

                objeto.IntVinculado = (!string.IsNullOrWhiteSpace(objeto.IntVinculado)) ? objeto.IntVinculado : "0";
                objeto.StrTerceroAux = (!string.IsNullOrWhiteSpace(objeto.StrTerceroAux)) ? objeto.StrTerceroAux : "0";
                objeto.StrProductoP = "0";
                objeto.StrLoteP = "0";
                objeto.StrUsuarioGra = this.autenticacion.App_Usuario;
                objeto.StrTipoCartera = "0";
                objeto.DatFechaGra = Cl_Fecha.GetFecha();
                objeto.DatFeclDescuentoFin = objeto.DatFecha;
                objeto.StrOportunidad = "0";

                if (string.IsNullOrWhiteSpace(objeto.StrDVendedor))
                    objeto.StrDVendedor = "0";

                objeto.StrTransportador = "0";

                if (string.IsNullOrWhiteSpace(objeto.IntBodegaDes))
                    objeto.IntBodegaDes = "0";
                //objeto.IntCaja = "0";
                objeto.StrCCosto = (!string.IsNullOrWhiteSpace(objeto.StrCCosto)) ? objeto.StrCCosto : "0";
                objeto.StrSubCCosto = (!string.IsNullOrWhiteSpace(objeto.StrSubCCosto)) ? objeto.StrSubCCosto : "0";
                objeto.StrSucursal = (!string.IsNullOrWhiteSpace(objeto.StrSucursal)) ? objeto.StrSucursal : "0";
                objeto.StrCampo1 = "0";
                objeto.StrClase = (!string.IsNullOrWhiteSpace(objeto.StrClase)) ? objeto.StrClase : "0";
                objeto.StrLocal = "0";
                objeto.StrFacturaECufe = "0";
                objeto.IntPasoCupo = 0;

                objeto.StrFormaDePagoDian = (!string.IsNullOrWhiteSpace(objeto.StrFormaDePagoDian)) ? objeto.StrFormaDePagoDian
                    : (objeto.TblTransacciones != null) ? objeto.TblTransacciones.StrFormaDePagoDef : "0";

                objeto.StrConceptoDocAdicional = (!string.IsNullOrWhiteSpace(objeto.StrConceptoDocAdicional)) ? objeto.StrConceptoDocAdicional
                    : (objeto.TblTransacciones != null) ? objeto.TblTransacciones.StrConceptoDocAdicionalDef : "0";

                if (string.IsNullOrWhiteSpace(objeto.StrParametroDoc))
                    objeto.StrParametroDoc = "0";
                //{
                //    objeto.StrParametroDoc = objeto.StrParametroDoc;
                //}
                //else
                //{

                //}			
                objeto.StrTipoEvento = "0";
                objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;
                objeto.IntAnoCartera = objeto.IntAno;
                objeto.IntPeriodoCartera = objeto.IntPeriodo;
                objeto.IdSeguridad = Guid.NewGuid();

                objeto.IntTranAux = (string.IsNullOrEmpty(objeto.IntTranAux)) ? "0" : objeto.IntTranAux;
                objeto.StrMoneda = (string.IsNullOrEmpty(objeto.StrMoneda)) ? "0" : objeto.StrMoneda;
                //objeto.DatVencimiento = objeto.DatFecha;
                //objeto.IntConceptoNotasDian = 0;
                objeto.StrReferencia = "0";
                objeto.IntDependenciaAux = "0";
                objeto.StrTranCostos = "0";
                objeto.StrDocCostos = "0";

                objeto.DatFecha1 = (objeto.DatFecha1 != null) ? objeto.DatFecha1 : DateTime.Today;
                objeto.DatFecha2 = (objeto.DatFecha2 != null) ? objeto.DatFecha2 : DateTime.Today;
                objeto.DatFecha3 = (objeto.DatFecha3 != null) ? objeto.DatFecha3 : DateTime.Today;
                objeto.DatFecha4 = (objeto.DatFecha4 != null) ? objeto.DatFecha4 : DateTime.Today;

                objeto.DatVencimientoPuntos = (objeto.DatVencimientoPuntos != DateTime.MinValue) ? objeto.DatVencimientoPuntos : DateTime.Today;

                Ctrl_Transacciones ctrl_T = new Ctrl_Transacciones(autenticacion);

                //Se agrega nueva validacion ya que si el documento es el temporal, no puede buscar el ultimo, debe respetar el temporal
                Ctrl_Empresas _ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = _ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                TblTransacciones transaacion = ctrl_T.Consultar(objeto.IntTransaccion);

                if (transaacion.IntPuntoVenta != 1 || !empresa.IntTempxUsuario || valida_pv == false)
                {
                    int maneja_consecutivo = transaacion.IntManConsecutivo;

                    if (maneja_consecutivo == 1 || objeto.IntDocumento == 0)
                    {
                        objeto.IntDocumento = ConsultarDocumentoConsecutivo(objeto.IntTransaccion) + 1;
                    }
                }
                else
                {
                    // agregar validacion de documento por documento del token
                    if (transaacion.IntPuntoVenta == 1 && valida_pv == true)
                    {
                        Ctrl_UsuariosTemporales _temp = new Ctrl_UsuariosTemporales(autenticacion);
                        TblUsuariosTemporales temp = _temp.ConsultarXTemporal(objeto.IntDocumento.ToString());
                        if (temp == null)
                        {
                            throw new ApplicationException("Documento temporal no es valido");
                        }

                        objeto.StrTercero = (string.IsNullOrEmpty(objeto.StrTercero)) ? transaacion.StrTerceroDef : objeto.StrTercero;
                        objeto.IntDocRef = (!string.IsNullOrEmpty(objeto.IntDocRef)) ? objeto.IntDocRef : "0";

                    }
                }

                //Se valida si debe mostrar las observaciones que tiene el tercero segun la parametrizacion de la transaccion.
                int observacion_tercero = ctrl_T.Consultar(objeto.IntTransaccion).IntObservacionTercero;

                if (observacion_tercero == 1)
                {
                    Ctrl_Terceros ctrl_tercero = new Ctrl_Terceros(autenticacion);
                    objeto.StrObservaciones = ctrl_tercero.Consultar(objeto.StrTercero).StrOtrosDatos;
                }


            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto;
        }
        /// <summary>
        /// Proceso para convertir documento temporal en el consecutivo
        /// </summary>
        /// <param name="documento"></param>
        /// <returns></returns>
        public TblDocumentos ConvertirTempAConsecutivo(TblDocumentos documento)
        {

            try
            {
                Ctrl_Empresas _ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = _ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                string transaccion = documento.IntTransaccion;
                int doc = documento.IntDocumento;
                Guid doc_idSeguridad = documento.IdSeguridad;

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones trans = _transaccion.Consultar(transaccion);

                Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
                TblDocumentos doc_consecutivo = documento;

                Ctrl_Pendientes _pendientes = new Ctrl_Pendientes(autenticacion);
                var esTemporal = _pendientes.ConsultarDocumento(documento.IntDocumento);

                if (empresa.IntTempxUsuario && esTemporal)
                {
                    #region Documento
                    int documento_temporal = documento.IntDocumento;

                    doc_idSeguridad = Guid.NewGuid();

                    context.Detach(doc_consecutivo);

                    doc_consecutivo.IntDocumento = ConsultarDocumentoConsecutivo(documento.IntTransaccion) + 1;

                    if (doc_consecutivo.IntDocumento <= 0)
                    {
                        if (trans.IntTipoDocumentoElectronico > 0)
                        {
                            doc_consecutivo.IntDocumento = trans.IntDocI;
                        }
                        else
                        {
                            doc_consecutivo.IntDocumento = 1;
                        }
                    }


                    doc_consecutivo.IdSeguridad = doc_idSeguridad;

                    //doc_consecutivo = Insertar(doc_consecutivo);
                    if (Validaciones_documento(doc_consecutivo, doc_consecutivo.IntTransaccion, 0, 1) == true)
                    {
                        //doc_consecutivo = this.Add(doc_consecutivo);

                        string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                        try
                        {
                            int documento_electronico = 0;
                            if (trans.IntTipoDocumentoElectronico != 0)
                            {
                                documento_electronico = 1;
                            }

                            string transaccion_revcar;
                            if (trans.IntRevCartera == 1)
                            {
                                transaccion_revcar = trans.IntIdTransaccion;
                            }
                            else
                            {
                                transaccion_revcar = trans.IntTipoReciboPago;
                            }

                            //Se agrega para cuando un documento no genere tr auxiliar o no menaje pagos a domicilio envie en 0 la tr auxiliar
                            string transaccion_aux;
                            if ((trans.IntDocumentoAuxTerceroAux == 1 && trans.IntGenDocumentoCar == 1) || trans.IntGenDocumento == 1)
                            {
                                transaccion_aux = trans.IntTransaccionGenDocumento;
                            }
                            else
                            {
                                transaccion_aux = "0";
                            }

                            string sql_sp = string.Format("exec sp_TemporalADocumentoReal {0},'{1}',{2},{3},'{4}',{5}, '{6}', '{7}'", autenticacion.App_Parametros.UsuarioCodigoEmpresa, trans.IntIdTransaccion, documento_temporal, doc_consecutivo.IntDocumento, doc_idSeguridad, documento_electronico, transaccion_revcar, transaccion_aux);
                            HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(sql_sp, 1, conexion_sql);
                        }
                        catch (Exception)
                        {
                        }

                        //if (trans.IntTipoDocumentoElectronico != 0)
                        //{
                        //    Ctrl_DocumentosElectronicos _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                        //    TblFacturaE doc_facturae = _facturae.Insertar(doc_consecutivo);
                        //}                        
                    }

                    #endregion

                    //#region Detalle Documento
                    //Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(autenticacion);
                    //List<TblDetalleDocumentos> lista_detalle = new List<TblDetalleDocumentos>();
                    //lista_detalle = _detalle.Consultar(transaccion, doc);


                    //foreach (TblDetalleDocumentos item in lista_detalle)
                    //{
                    //    TblDetalleDocumentos det_consecutivo = new TblDetalleDocumentos();


                    //    det_consecutivo.DatFecha1 = item.DatFecha1;
                    //    det_consecutivo.DatFecha2 = item.DatFecha2;
                    //    det_consecutivo.IdSeguridad = Guid.NewGuid();
                    //    det_consecutivo.IntBienCubierto = item.IntBienCubierto;
                    //    det_consecutivo.IntBodega = item.IntBodega;
                    //    det_consecutivo.IntCantidad = item.IntCantidad;
                    //    det_consecutivo.IntCantidadDoc = item.IntCantidadDoc;
                    //    det_consecutivo.IntCostoAgregado = item.IntCostoAgregado;
                    //    det_consecutivo.IntDocRefD = item.IntDocRefD;
                    //    //
                    //    det_consecutivo.IntDocumento = doc_consecutivo.IntDocumento;
                    //    //
                    //    det_consecutivo.IntEmpresa = item.IntEmpresa;
                    //    det_consecutivo.IntFactor = item.IntFactor;

                    //    det_consecutivo.IntGratis = item.IntGratis;
                    //    det_consecutivo.IntId = item.IntId;

                    //    det_consecutivo.IntImpresion = item.IntImpresion;
                    //    det_consecutivo.IntPorDescuento = item.IntPorDescuento;
                    //    det_consecutivo.IntRegistroTransporte = item.IntRegistroTransporte;

                    //    det_consecutivo.IntReteFte = item.IntReteFte;
                    //    det_consecutivo.IntSaldoF = item.IntSaldoF;
                    //    det_consecutivo.IntSaldoI = item.IntSaldoI;
                    //    det_consecutivo.IntTipo = item.IntTipo;

                    //    det_consecutivo.IntTransaccion = item.IntTransaccion;
                    //    det_consecutivo.IntValorCosto = item.IntValorCosto;
                    //    det_consecutivo.IntValorDescuento = item.IntValorDescuento;
                    //    det_consecutivo.IntValorImpPlastico = item.IntValorImpPlastico;
                    //    det_consecutivo.IntValorIva = item.IntValorIva;
                    //    det_consecutivo.IntValorTotal = item.IntValorTotal;
                    //    det_consecutivo.IntValorUnitario = item.IntValorUnitario;
                    //    det_consecutivo.IntValorUnitarioW = item.IntValorUnitarioW;
                    //    det_consecutivo.IntVlrBaseImpto = item.IntVlrBaseImpto;
                    //    det_consecutivo.IntVrImpuesto1 = item.IntVrImpuesto1;
                    //    det_consecutivo.IntVrImpuesto2 = item.IntVrImpuesto2;
                    //    det_consecutivo.IntVUSaldoF = item.IntVUSaldoF;
                    //    det_consecutivo.IntVUSaldoI = item.IntVUSaldoI;
                    //    det_consecutivo.StrActivoFijo = item.StrActivoFijo;
                    //    det_consecutivo.StrCCosto = item.StrCCosto;
                    //    det_consecutivo.StrColor = item.StrColor;
                    //    det_consecutivo.StrDescripcion1 = item.StrDescripcion1;
                    //    det_consecutivo.StrLote = item.StrLote;
                    //    det_consecutivo.StrProducto = item.StrProducto;
                    //    det_consecutivo.StrSerie = item.StrSerie;
                    //    det_consecutivo.StrSerie1 = item.StrSerie1;
                    //    det_consecutivo.StrSerie2 = item.StrSerie2;
                    //    det_consecutivo.StrSerie3 = item.StrSerie3;
                    //    det_consecutivo.StrSubCCosto = item.StrSubCCosto;
                    //    det_consecutivo.StrSucursal = item.StrSucursal;
                    //    det_consecutivo.StrTalla = item.StrTalla;
                    //    det_consecutivo.StrTercero = item.StrTercero;
                    //    det_consecutivo.StrUbicacion = item.StrUbicacion;
                    //    det_consecutivo.StrUnidad = item.StrUnidad;
                    //    det_consecutivo.StrVendedor = item.StrVendedor;
                    //    det_consecutivo.StrVinculado = item.StrVinculado;

                    //    _detalle.Add(det_consecutivo);

                    //}

                    //#endregion

                    //#region Pagos 
                    //Ctrl_DocumentosPago _pago = new Ctrl_DocumentosPago(autenticacion);
                    //List<TblDocumentosPago> lista_pagos = new List<TblDocumentosPago>();
                    //lista_pagos = _pago.ConsultarPagosPos(transaccion, doc);

                    //foreach (TblDocumentosPago item in lista_pagos)
                    //{

                    //    TblDocumentosPago pago_consecutivo = new TblDocumentosPago();

                    //    pago_consecutivo.IdSeguridad = Guid.NewGuid();
                    //    pago_consecutivo.IdRegistro = item.IdRegistro;
                    //    pago_consecutivo.IntCant = item.IntCant;
                    //    pago_consecutivo.IntDenominacion = item.IntDenominacion;
                    //    //
                    //    pago_consecutivo.IntDocumento = doc_consecutivo.IntDocumento;
                    //    //
                    //    pago_consecutivo.IntEmpresa = item.IntEmpresa;
                    //    pago_consecutivo.IntForPago = item.IntForPago;
                    //    pago_consecutivo.IntPuntos = item.IntPuntos;
                    //    pago_consecutivo.IntTransaccion = item.IntTransaccion;
                    //    pago_consecutivo.IntValor = item.IntValor;
                    //    pago_consecutivo.IntValorUni = item.IntValorUni;
                    //    pago_consecutivo.StrBanco = item.StrBanco;
                    //    pago_consecutivo.StrDocref = item.StrDocref;
                    //    pago_consecutivo.StrObservaciones = item.StrObservaciones;
                    //    pago_consecutivo.StrTransref = item.StrTransref;


                    //    _pago.Add(pago_consecutivo);
                    //}

                    //#endregion

                    //#region Proceso para eliminar el documento Temporal
                    //foreach (TblDocumentosPago item in lista_pagos)
                    //{
                    //    _pago.Delete(item);
                    //}

                    //foreach (TblDetalleDocumentos item in lista_detalle)
                    //{
                    //    _detalle.Delete(item);
                    //}

                    //TblDocumentos documento_temporal = new TblDocumentos();

                    //documento_temporal = _documento.ConsultarPorCodigo(transaccion, doc);

                    //documento_temporal.StrTercero = documento_temporal.TblTransacciones.StrTerceroDef.ToString();

                    //documento_temporal.IntPago = 0;
                    //documento_temporal.IntCambio = 0;
                    //documento_temporal.Impresiones = 0;

                    //_documento.TotalesDocumento(ref documento_temporal);
                    //#endregion
                }
                else
                {
                    if (Validaciones_documento(doc_consecutivo, doc_consecutivo.IntTransaccion, 0, 1) == true)
                    {

                        if (trans.IntTipoDocumentoElectronico != 0)
                        {
                            try
                            {
                                Ctrl_DocumentosElectronicos _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                                TblFacturaE doc_facturae = _facturae.Insertar(doc_consecutivo);
                            }
                            catch (Exception)
                            {

                            }

                        }
                    }
                }
                //Se debe actualizar el documento con los parametros generales y valores por defecto


                if (trans.IntTipoDocumentoElectronico != 0)
                {
                    List<Guid> list_id_documento = new List<Guid>();
                    list_id_documento.Add(doc_idSeguridad);
                    Ctrl_Documentos Enviar_documentos = new Ctrl_Documentos(autenticacion);
                    Ctrl_DocumentosElectronicos _ctrl_doce = new Ctrl_DocumentosElectronicos(autenticacion);

                    string mensaje_dian = string.Empty;
                    try
                    {
                        _ctrl_doce.Enviar_FE(list_id_documento, trans.IntIdTransaccion, false, 0, trans, empresa);

                        TblFacturaE objeto_retorno_FE = _ctrl_doce.ConsultarPorCodigo(doc_idSeguridad);

                        mensaje_dian = objeto_retorno_FE.Strmensaje;

                    }
                    catch (ExcepcionHgi ex)
                    {
                        mensaje_dian = ex.MensajeAdicional;
                    }

                    //Ctrl_DocumentosElectronicos _facturae2 = new Ctrl_DocumentosElectronicos(autenticacion);
                    //result = _facturae2.ConsultarPorCodigo(list_id_documento.FirstOrDefault());
                    TblDocumentos documento_fe = ConsultarPorCodigoDoc(doc_consecutivo.IntTransaccion, doc_consecutivo.IntDocumento);
                    documento_fe.TblFacturaE.Strmensaje = mensaje_dian;
                    return documento_fe;
                }

                return doc_consecutivo;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        #endregion

        #region Actualizar

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDocumentos Actualizar(TblDocumentos objeto)
        {

            TblDocumentos objeto_bd = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_bd = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                objeto.IntEmpresa = objeto_bd.IntEmpresa;

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validaciones_documento(objeto, objeto.IntTransaccion, 1, 1) == true)
                {
                    objeto_bd.StrTercero = objeto.StrTercero;
                    objeto_bd.IntVinculado = string.IsNullOrEmpty(objeto.IntVinculado) ? "0" : objeto.IntVinculado;
                    objeto_bd.StrTerceroAux = objeto.StrTerceroAux != null ? objeto.StrTerceroAux : "";
                    objeto_bd.IntTranAux = objeto.IntTranAux;
                    objeto_bd.IntDocRef = objeto.IntDocRef;
                    objeto_bd.DatFecha = objeto.DatFecha;
                    objeto_bd.DatVencimiento = objeto.DatVencimiento;
                    objeto_bd.StrPlazo = objeto.StrPlazo;
                    objeto_bd.StrFormaDePagoDian = objeto.StrFormaDePagoDian;
                    objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
                    objeto_bd.StrMoneda = objeto.StrMoneda;
                    objeto_bd.IntConceptoNotasDian = objeto.IntConceptoNotasDian;
                    objeto_bd.StrConceptoDocAdicional = (objeto.StrConceptoDocAdicional == "") ? "0" : objeto.StrConceptoDocAdicional;
                    objeto_bd.DatFecha1 = objeto.DatFecha1;
                    objeto_bd.DatFecha2 = objeto.DatFecha2;
                    objeto_bd.DatFecha3 = objeto.DatFecha3;
                    objeto_bd.DatFecha4 = objeto.DatFecha4;
                    objeto_bd.StrObservaciones = objeto.StrObservaciones;
                    objeto_bd.intPorIntereses = objeto.intPorIntereses;
                    objeto_bd.IntVrImpuesto1 = objeto.IntVrImpuesto1;
                    objeto_bd.StrReferencia1 = objeto.StrReferencia1;
                    objeto_bd.IntBodega = objeto.IntBodega;
                    objeto_bd.IntBodegaDes = objeto.IntBodegaDes;
                    objeto_bd.IntPedido = objeto.IntPedido;
                    objeto_bd.IntCartera = objeto.IntCartera;
                    objeto_bd.IntAnoCartera = (objeto_bd.IntAnoCartera == 0 && objeto_bd.IntAno != 0) ? objeto_bd.IntAno : objeto_bd.IntAnoCartera;
                    objeto_bd.IntPeriodoCartera = (objeto_bd.IntPeriodoCartera == 1 && objeto_bd.IntPeriodo != 0) ? objeto_bd.IntPeriodo : objeto_bd.IntPeriodoCartera;
                    objeto_bd.StrSucursal = objeto.StrSucursal;
                    objeto_bd.StrCCosto = objeto.StrCCosto;
                    objeto_bd.StrSubCCosto = objeto.StrSubCCosto;
                    objeto_bd.IntCuotas = objeto.IntCuotas;
                    objeto_bd.IntIntervaloCuotas = objeto.IntIntervaloCuotas;
                    objeto_bd.IntRetFte = (objeto.IntRetFte > 0 && objeto.IntTotalesManual == 1) ? objeto.IntRetFte : 0;
                    objeto_bd.IntRetIva = (objeto.IntRetIva > 0 && objeto.IntTotalesManual == 1) ? objeto.IntRetIva : 0;
                    objeto_bd.IntTotalesManual = objeto.IntTotalesManual;
                    objeto_bd.StrDVendedor = objeto.StrDVendedor;
                    objeto_bd.StrParametroDoc = (objeto.StrParametroDoc == null) ? "0" : objeto.StrParametroDoc;
                    objeto_bd.StrClase = (objeto.StrClase == "") ? "0" : objeto.StrClase;
                    objeto_bd.IntPuntos = objeto.IntPuntos;

                    RecalcularValores(objeto_bd);

                    //objeto_bd = this.Edit(objeto_bd);

                }

                //Enviar_FE(objeto_bd);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                if (e.InnerException != null && e.InnerException.Message != null)
                {
                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                }

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            TblDocumentos objeto_bd2 = ConsultarPorCodigo(objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

            List<TblDetalleDocumentos> detalle = new List<TblDetalleDocumentos>();
            Ctrl_DocumentosDetalle ctrl_detalle = new Ctrl_DocumentosDetalle(autenticacion);
            detalle = ctrl_detalle.Consultar(objeto_bd.IntTransaccion, objeto_bd.IntDocumento);

            objeto_bd2.TblDetalleDocumentos = detalle;
            return objeto_bd2;
        }


        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDocumentos ActualizarPagoPuntoVenta(TblDocumentos objeto)
        {
            TblDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Edit(objeto);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Actualiza el codigo de gestión a 2 para indicar que el documento esta contabilizado
        /// </summary>
        /// <param name="lista_documentos">Lista de Guid de los documentos</param>
        /// <returns>Lista de documentos</returns>
        public List<Guid> ActualizarContabilizados(List<Guid> lista_documentos)
        {

            List<Guid> lista_de_documentos = new List<Guid>();
            TblDocumentos Doc = new TblDocumentos();

            foreach (Guid documento in lista_documentos)
            {
                try
                {
                    Doc = ConsultarPorCodigo(documento);
                    if (Doc != null)
                    {
                        Doc.IntGestion = 2;
                        this.Edit(Doc);
                        lista_de_documentos.Add(Doc.IdSeguridad);
                    }
                }
                catch (Exception e)
                {
                    string mensaje_adicional = string.Empty;

                    if (Doc != null)
                        mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", Doc.IntTransaccion, Doc.IntDocumento);

                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", Doc.IntTransaccion, Doc.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                }
            }

            return lista_de_documentos;
        }

        #endregion

        //Public Shared Sub GetTotalesDocumento(ByVal PTransaccion As TblTransacciones, ByVal PDocumento As Long, ByVal PStrTercero As String, ByVal PstrTerceroAux As String, ByVal PStrTransportador As String, ByVal PstrSucursal As String, ByVal PDatFechaDoc As Date, ByVal PDatFechaVen As Date, ByVal PCuotas As Integer, ByVal PIntervaloCuotas As Byte, ByVal PEncabezado As Byte, ByRef PValor As Double, ByRef PDescuento As Double, ByRef PSubtotal As Double, ByRef PIva As Double, ByRef PImpuesto1 As Double, ByRef PFletes As Double, ByRef PValInteres As Long, ByRef PTotal As Double, ByRef PPorDesFin As Double, ByRef PValDesFin As Long, ByVal PTotalesManual As Integer, ByRef PRetFte As Double, ByRef PRetCree As Double, ByRef PRetIva As Double, ByRef PRetIca As Double, ByRef PNeto As Double, ByRef PCosto As Double, ByRef PValorPar1 As Double, ByRef PValorPar2 As Double, ByRef PValorPar3 As Double, ByRef PValorPar4 As Double, ByRef PPlazo As String, ByRef PRegistros As Integer, ByVal PTasaDoc As Double, Optional ByVal PGintAjuste As Byte = 0)
        /*public void TotalesDocumento(TblTransacciones transaccion, int documento, string codigo_tercero, string codigo_terceroAux, string codigo_transportador,string codigo_sucursal, DateTime fecha_doc, DateTime fecha_vence_doc, int cuotas, byte intervalo_cuotas, byte encabezado,ref double valor,ref double valor_descuento,ref double valor_subtotal,ref double valor_iva,ref double valor_impconsumo,ref double fletes,ref long valor_intereses,ref double valor_total,ref double por_desc_financiero,ref double valor_desc_financiero, int totales_manuales,ref double valor_retefuente,ref double valor_retecree,ref double valor_reteiva,ref double valor_reteica,ref double valor_neto,ref double valor_costo_agregado,ref double valor_par1,ref double valor_par2, ref double valor_par3, ref double valor_par4, ref string plazo, ref int registros, double valor_tasa_doc, byte permite_ajuste = 0, bool erp = false)
		{
		}*/

        #region Consultar

        public decimal GetTasa(decimal tasaDoc, int origenTasa, int manejaInteres, int cuotas, int intervaloCuotas)
        {
            decimal tasaInteres = 0;
            int periodosPorAno = 1;

            switch (origenTasa)
            {
                case 1:
                    tasaInteres = GetInteresRengoTasa(intervaloCuotas, cuotas);
                    break;
                case 2:
                    tasaInteres = tasaDoc;
                    break;
            }

            switch (manejaInteres)
            {
                case 3:
                    switch (intervaloCuotas)
                    {
                        case 0:
                            periodosPorAno = 52;
                            break;
                        case 1:
                            periodosPorAno = 26;
                            break;
                        case 2:
                            periodosPorAno = 24;
                            break;
                        case 4:
                            periodosPorAno = 24;
                            break;
                        case 3:
                            periodosPorAno = 12;
                            break;
                        default:
                            periodosPorAno = 1;
                            break;
                    }
                    break;
                case 4:
                    switch (intervaloCuotas)
                    {
                        case 0:
                            periodosPorAno = 52;
                            break;
                        case 1:
                            periodosPorAno = 26;
                            break;
                        case 2:
                            periodosPorAno = 24;
                            break;
                        case 4:
                            periodosPorAno = 24;
                            break;
                        case 3:
                            periodosPorAno = 12;
                            break;
                        default:
                            periodosPorAno = 1;
                            break;
                    }
                    break;
                default:
                    periodosPorAno = 1;
                    break;
            }

            return (tasaInteres / periodosPorAno);
        }


        public decimal GetInteresRengoTasa(int PIntervalo, int PCuotas)
        {
            try
            {
                var interes = context.TblInteresesRangos
                    .Where(x => x.IntIntervalo == PIntervalo && x.IntCuota == PCuotas)
                    .Select(x => x.IntPorcentaje)
                    .FirstOrDefault();

                return interes != 0 ? interes : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblDocumentos> Consultar(string codigo_transaccion)
        {
            var datos = (from item in context.TblDocumentos
                        .Include("TblDetalleDocumentos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && item.IntTransaccion.Equals(codigo_transaccion)
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene documentos pendientes con detalle
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblDetalleDocumentos> ConsultarDocPendientes(string caja_documento)
        {
            //var datos = (from item in context.TblDocumentos
            //             where context.TblPendientes
            //                        .Where(p => p.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
            //                        .Select(p => p.IntDocumento)
            //                        .Contains(item.IntDocumento)
            //                    && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
            //                    && item.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
            //                    && item.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
            //                    && context.TblDetalleDocumentos
            //                        .Where(dd => dd.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
            //                        .Select(dd => dd.IntDocumento)
            //                        .Contains(item.IntDocumento)
            //                    && item.IntCaja == caja_documento
            //             select item).Distinct().ToList();

            var documentosEnPendientes = context.TblPendientes
                .Where(p => p.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                .Select(p => p.IntDocumento)
                .ToList();

            var datos_Documentos = (from item in context.TblDocumentos
                                    where documentosEnPendientes.Contains(item.IntDocumento)
                                       && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                       && item.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
                                       && item.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
                                       && item.IntCaja == caja_documento
                                    select new
                                    {
                                        item.IntDocumento
                                    }).ToList();

            var idsDocumentos = datos_Documentos.Select(d => d.IntDocumento).ToList();

            var datos_detalle = (from detalle in context.TblDetalleDocumentos
                                 where idsDocumentos.Contains(detalle.IntDocumento)
                                    && detalle.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                 group detalle by new { detalle.IntDocumento, detalle.IntTransaccion } into grupo
                                 select grupo.FirstOrDefault()).ToList();

            return datos_detalle;
        }


        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public bool ConsultarDocTempSinDetalle(string caja_documento, string codigo_transaccion, int codigo_documento)
        {
            var documentoEnPendientes = context.TblPendientes
                                        .Any(p => p.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                        && p.IntDocumento == codigo_documento);

            if (documentoEnPendientes)
            {
                // Verificar si el documento existe en TblDocumentos
                var documento = context.TblDocumentos
                              .FirstOrDefault(d => d.IntDocumento == codigo_documento
                              && d.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                              && d.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo
                              && d.IntPeriodo == this.autenticacion.App_Parametros.UsuarioPeriodo
                              && d.IntTransaccion == codigo_transaccion
                              && d.IntCaja == caja_documento);

                if (documento != null)
                {
                    // Verificar si el documento tiene detalles en TblDetalleDocumentos
                    var documentoSinDetalles = !context.TblDetalleDocumentos
                        .Any(detalle => detalle.IntDocumento == codigo_documento
                                        && detalle.IntTransaccion == codigo_transaccion
                                        && detalle.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    if (documentoSinDetalles)
                    {
                        // Eliminar el documento de TblDocumentos
                        context.TblDocumentos.Remove(documento);
                        context.SaveChanges();

                        return true;
                    }
                }
            }

            return false;
        }


        /// <summary>
        /// Consulta los documentos que no son de tipo Causacion
        /// </summary>
        /// <param name="codigo_transaccion"></param>
        /// <param name="fecha_inicial"></param>
        /// <param name="fecha_final"></param>
        /// <param name="numero_documento"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public List<TblDocumentos> ConsultarGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero)
        {

            long num_doc = -1;
            long.TryParse(numero_documento, out num_doc);
            List<string> Lstcodigo_transaccion = null;

            if (num_doc > 0)
            {

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(1);

                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();

                Lstcodigo_transaccion = transaccionesPermitidas
                    .Select(e => e.IntIdTransaccion.ToString())
                    .ToList();

                fecha_inicial = fecha_inicial.Date;

                fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

                if (string.IsNullOrEmpty(tercero))
                {
                    tercero = "*";
                }

                if (autenticacion.App_Codigo == 26)
                {
                    var datos = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblDocumentosPago")
                                 where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                  && Doc.IntDocumento == num_doc
                                  && Doc.TblTransacciones.IntCausacion != 3
                                  && Doc.TblTransacciones.IntPuntoVenta == 0
                                  && (Lstcodigo_transaccion.Contains(Doc.IntTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                                 select Doc).ToList();

                    return datos;
                }
                else
                {
                    var datos = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblDocumentosPago")
                                 where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                  && Doc.IntDocumento == num_doc
                                  && Doc.TblTransacciones.IntCausacion != 3
                                  && (Lstcodigo_transaccion.Contains(Doc.IntTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                                 select Doc).ToList();

                    return datos;
                }
            }

            if (string.IsNullOrEmpty(codigo_transaccion))
            {

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(1);

                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();

                Lstcodigo_transaccion = transaccionesPermitidas
                    .Select(e => e.IntIdTransaccion.ToString())
                    .ToList();
            }
            else
            {
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

            if (string.IsNullOrEmpty(tercero))
            {
                tercero = "*";
            }

            if (autenticacion.App_Codigo == 26)
            {
                var datos = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblDocumentosPago")
                             where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                             && (Lstcodigo_transaccion.Contains(Doc.IntTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                             && ((Doc.StrTercero.Equals(tercero)) || tercero.Equals("*"))
                             && Doc.TblTransacciones.IntCausacion != 3
                             && Doc.TblTransacciones.IntPuntoVenta == 0
                             select Doc).ToList();

                return datos;
            }
            else
            {
                var datos = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblDocumentosPago")
                             where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                             && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                             && (Lstcodigo_transaccion.Contains(Doc.IntTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                             && ((Doc.StrTercero.Equals(tercero)) || tercero.Equals("*"))
                              && Doc.TblTransacciones.IntCausacion != 3
                             select Doc).ToList();

                return datos;
            }
        }


        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool temp_activos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (temp_activos)
                    {
                        var usuarios_temp = context.TblUsuariosTemporales
                            .Where(p => p.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                            .Select(p => p.StrTemporal);

                        resultado = DataSourceLoader.Load(context.TblDocumentos.Where(x => usuarios_temp.Contains(SqlFunctions.StringConvert((double)x.IntDocumento).Trim()) && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa), loadOptions);
                        return resultado;
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblDocumentos, loadOptions);
                        return resultado;
                    }

                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Consultar Todas las causaciones
        /// </summary>
        /// <param name="codigo_transaccion"></param>
        /// <param name="fecha_inicial"></param>
        /// <param name="fecha_final"></param>
        /// <param name="numero_documento"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public List<TblDocumentos> ConsultarCausacionesGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero, bool incluye_sincronizado = true)
        {

            long num_doc = -1;
            long.TryParse(numero_documento, out num_doc);
            List<string> Lstcodigo_transaccion = null;

            if (num_doc > 0)
            {
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(3);

                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();


                Lstcodigo_transaccion = transaccionesPermitidas
                    .Select(e => e.IntIdTransaccion.ToString())
                    .ToList();

                fecha_inicial = fecha_inicial.Date;

                fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

                if (string.IsNullOrEmpty(tercero))
                {
                    tercero = "*";
                }

                var datos_Documento = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentosGastos")
                                       where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                       && Doc.TblTransacciones.IntCausacion == 3
                                       && Doc.IntDocumento == num_doc
                                       && (Lstcodigo_transaccion.Contains(Doc.TblTransacciones.IntIdTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                                       select Doc).ToList();

                return datos_Documento;
            }

            if (string.IsNullOrEmpty(codigo_transaccion))
            {
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(3);

                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();

                Lstcodigo_transaccion = transaccionesPermitidas
                    .Select(e => e.IntIdTransaccion.ToString())
                    .ToList();
            }
            else
            {
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);


            int contabilizado = 0;

            if (incluye_sincronizado == true)
            {
                contabilizado = 2;
            }

            if (string.IsNullOrEmpty(tercero))
            {
                tercero = "*";
            }

            var datos = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentosGastos")
                         where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                         && (Lstcodigo_transaccion.Contains(Doc.IntTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                         && ((Doc.StrTercero.Equals(tercero)) || tercero.Equals("*"))
                         && (Doc.IntGestion <= contabilizado)
                         && Doc.TblTransacciones.IntCausacion == 3
                         select Doc).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene los documentos para el proceso de contabilizacion
        /// </summary>
        /// <param name="codigo_transaccion">numero de la transaccion</param>
        /// <param name="fecha_inicial">rango de fecha incial</param>
        /// <param name="fecha_final">rango de fecha final</param>
        /// <param name="numero_documento">numero del documento</param>
        /// <param name="incluye_sincronizado">Indica si incluye los documentos que ya fueron sinconronizados a contabilidad</param>
        /// <returns></returns>
        public List<TblDocumentos> ConsultarContabilizar(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, bool incluye_sincronizado)
        {

            long num_doc = -1;
            long.TryParse(numero_documento, out num_doc);

            if (num_doc > 0)
            {
                var datos_Documento = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblDocumentosPago")
                                       where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                             && Doc.IntDocumento == num_doc
                                             && Doc.TblDetalleDocumentos.Count > 0
                                       select Doc).ToList();

                return datos_Documento;
            }

            List<string> Lstcodigo_transaccion = null;
            if (string.IsNullOrEmpty(codigo_transaccion))
            {
                codigo_transaccion = "*";
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }
            else
            {
                Lstcodigo_transaccion = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);


            int contabilizado = 0;

            if (incluye_sincronizado == true)
            {
                contabilizado = 2;
            }

            var datos = (from Doc in context.TblDocumentos.Include("TblDetalleDocumentos").Include("TblDocumentosPago")
                         where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                               && (Lstcodigo_transaccion.Contains(Doc.IntTransaccion.ToString()) || codigo_transaccion.Equals("*"))
                               && (!Doc.IntTransaccion.Equals("0"))
                               && (Doc.IntGestion <= contabilizado)
                               && (Doc.TblDetalleDocumentos.Count > 0)
                         select Doc).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblDocumentos ConsultarPorCodigo(string codigo_transaccion, int documento)
        {
            var datos = (from item in context.TblDocumentos.Include("TblTerceros")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == documento
                         select item).FirstOrDefault();

            return datos;
        }

        public TblDocumentos ConsultarPorCodigoDoc(string codigo_transaccion, int documento)
        {
            var datos = (from item in context.TblDocumentos.Include("TblTerceros").Include("TblFacturaE")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == documento
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblDocumentos ConsultarPorCodigoEcommerce(string codigo_transaccion, int documento, bool lazy_loading)
        {
            context.Configuration.LazyLoadingEnabled = lazy_loading;
            var datos = (from item in context.TblDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == documento
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene un documento por guid de seguridad
        /// </summary>
        /// <param name="id_seguridad">Guid de seguridad</param>
        /// <returns>TblDocumentos</returns>
        public TblDocumentos ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblDocumentos.Include("TblTerceros").Include("TblMonedas")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        //public int ConsultarDocumentoConsecutivo(string codigo_transaccion)
        //{

        //    var datos = (from item in context.TblDocumentos
        //                 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
        //                       && item.IntTransaccion.Equals(codigo_transaccion)
        //                 select item).OrderByDescending(x => x.IntDocumento).Take(1).FirstOrDefault();

        //    if (datos != null)
        //    {
        //        return datos.IntDocumento;
        //    }
        //    else
        //    {
        //        return 0;
        //    }
        //}

        public int ConsultarDocumentoConsecutivo(string codigo_transaccion)
        {
            int empresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            return context.TblDocumentos
                .Where(item => item.IntEmpresa == empresa
                            && item.IntTransaccion == codigo_transaccion)
                .Max(item => (int?)item.IntDocumento) ?? 0;
        }

        /// <summary>
        /// Obtiene Documentos que esten relacionados en transaccion auxiliar y doc ref
        /// </summary>
        /// <param name="codigo_transaccion_aux">Codigo transaccion auxiliar</param>
        /// <param name="documento_ref">Documento referencia</param>
        /// <returns></returns>
        public List<TblDocumentos> ConsultarPorTransAux(string codigo_transaccion_aux, string documento_ref)
        {
            var datos = (from item in context.TblDocumentos
                             //.Include("TblDetalleDocumentos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTranAux.Equals(codigo_transaccion_aux)
                               && item.IntDocRef == documento_ref
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene los pagos de un turno en especifico
        /// </summary>
        /// <param name="turno"></param>
        /// <returns></returns>
        public decimal ObtenerVentas(int turno)
        {
            try
            {
                decimal ventas = context.TblDocumentos.Where(x => x.IntTurno == turno).Sum(x => (x.IntPago - x.IntCambio));

                return ventas;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// Obtiene la información de los puntos Acumulados de un tercero
        /// </summary>
        /// <param name="tercero">Tercero a consultar</param>
        /// <returns>TblDocumentos</returns>
        public List<TblDocumentos> ConsultarPuntosAcum(string tercero)
        {
            var datos = (from item in context.TblDocumentos
                         where item.IntEmpresa == 1
                               && item.StrTercero == tercero
                               && item.IntPuntos != 0
                               && !context.TblPendientes.Any(p => p.IntDocumento == item.IntDocumento)
                         orderby item.DatFecha descending
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene los puntos del documento
        /// </summary>
        /// <param name="tercero">tercero a consultar</param>
        /// <returns>Objeto con datos de los puntos redimidos</returns>
        public decimal ConsultarPuntosDoc(string transaccion, int documento)
        {
            var datos = (from doc in context.TblDocumentos
                         where doc.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && doc.IntTransaccion == transaccion
                         && doc.IntDocumento == documento
                         select doc.IntPuntos).FirstOrDefault();

            return datos;
        }

        #endregion

        #region FE

        public TblFacturaE Enviar_FE(List<Guid> list_id_documento, string idtransaccion)
        {
            TblFacturaE objeto_retorno = null;

            try
            {
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = _transaccion.Consultar(idtransaccion);


                Fe_Enviar(list_id_documento, transaccion);

                Ctrl_DocumentosElectronicos _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                objeto_retorno = _facturae.ConsultarPorCodigo(list_id_documento.FirstOrDefault());


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto_retorno != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto_retorno.IntTransaccion, objeto_retorno.IntDocumento);

                try
                {
                    Cl_RegistroLog.Guardar(string.Format(list_id_documento.FirstOrDefault().ToString()), "documentos", e.Message, e.InnerException.Message);
                }
                catch (Exception)
                { }
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Validaciones Documento

        /// <summary>
        /// Valida que el documento pueda tener modificaciones.
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="transaccion"></param>
        /// <param name="operacion">Proceso que se va hacer: 0 - Insertar, 1 - Editar, 2 - Eliminar</param>
        /// <param name="seccion">1 - Encabezado, 2 - Detalle</param>
        /// <returns></returns>
        public bool Validaciones_documento(TblDocumentos documento, string transaccion_doc, int operacion, int seccion, bool nuevo_doc_temp = false)
        {

            try
            {
                if (string.IsNullOrEmpty(transaccion_doc))
                    throw new ApplicationException("Transaccion invalida");

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = _transaccion.Consultar(documento.IntTransaccion);

                if (transaccion == null)
                    throw new ApplicationException(string.Format("Transaccion '{0}' - no encontrada", transaccion_doc));

                //Se debe validar si se puede usar este metodo para las validaciones del documento aun cuando es causacion
                //if (transaccion.IntCausacion != 1)
                //	throw new ApplicationException(string.Format("Transaccion '{0}' - no es tipo documento", transaccion_doc));


                if (documento.DatFecha.Month != this.autenticacion.App_Parametros.UsuarioPeriodo)
                {
                    throw new ApplicationException("Fecha del documento no pertenece al periodo");
                }

                //valida si el periodo esta guardado
                Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(autenticacion);
                TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Codigo);
                if (calendarioestado != null)
                {
                    if (calendarioestado.IntCerrado == 1)
                        throw new ApplicationException("El periodo se encuentra cerrado");
                }

                if (transaccion.IntManConsecutivo == 1 && seccion == 1 && transaccion.IntPuntoVenta != 1)
                {
                    int consecutivo = ConsultarDocumentoConsecutivo(documento.IntTransaccion);
                    if (consecutivo + 1 != documento.IntDocumento && operacion == 0)
                    {
                        throw new ApplicationException("Consecutivo Invalido");
                    }

                    if (consecutivo != documento.IntDocumento && operacion == 2)
                    {
                        throw new ApplicationException("Accion no permitida con el documento por el control del consecutivo");
                    }

                }

                //Si es una compra electronica y van a eliminar un detalle no se permite
                if (transaccion.IntTipoDocumentoElectronico == 6 && seccion == 2 && operacion == 2)
                {
                    throw new ApplicationException("Acción no permitida con el documento por integridad con el documento electrónico original");
                }

                //Si es punto de venta y va eliminar el documento se elimina el pago
                if (transaccion.IntPuntoVenta == 1 && seccion == 1 && operacion == 2)
                {
                    Ctrl_DocPagos _pago = new Ctrl_DocPagos(autenticacion);
                    _pago.ElimniarPago(documento.IntTransaccion, documento.IntDocumento);
                }

                //valida si la transaccion tiene activo control documento referencia
                if (transaccion.IntValidaDocRef == 1)
                {
                    Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    long doc_ref = proceso_admin.ValidaDocumentoReferencia(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.IntDocRef);

                    if (doc_ref > 0)
                        throw new ApplicationException(string.Format("El Documento Referencia {0} ya existe para este tercero en el documento {1}.", documento.IntDocRef, doc_ref));

                }

                //Validacion de sincronizacion y afectacion de notas credito
                if (transaccion.IntTipoDocumentoElectronico > 0)
                {
                    Ctrl_DocumentosElectronicos _facturae = new Ctrl_DocumentosElectronicos(autenticacion);
                    TblFacturaE doc_facturae = _facturae.ConsultarPorCodigo((Guid)documento.IdSeguridad);
                    if (doc_facturae != null && ((doc_facturae.IntProceso > 6 && doc_facturae.IntProceso < 92) || doc_facturae.IntProceso == 99))
                        throw new ApplicationException("El documento ya fue sincronizado a Facturación Electrónica.");
                    else if (doc_facturae != null && doc_facturae.IntProceso == 94)
                        throw new ApplicationException("El documento se envio a la DIAN sin obtener respueta, por favor no modifique el documento y haga de nuevo el envio.");
                    else if (doc_facturae != null && doc_facturae.IntProceso == 95)
                        throw new ApplicationException("El documento se encuentra en estado pendiente de sincronización a la DIAN por contingencia declarada en sus servicios. Por favor enviarlo de nuevo a nuestra plataforma pasada la contingencia de la DIAN");
                    else if (doc_facturae == null && (operacion == 1 || seccion == 2))
                    {
                        try
                        {
                            _facturae.Insertar(documento);
                        }
                        catch (Exception)
                        {
                            //Validar porque el error ocurre cuando el documento es nuevo ya que no existe el documento, porque aun no se ha creado
                        }
                    }

                    //Validacion de la Factura
                    if (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaCredito.GetHashCode() && transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaDebito.GetHashCode() && transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() && transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                    {
                        //Valida que si se va eliminar no tenga una nota credito o debito asociada
                        if (seccion == 1 && operacion == 2)
                        {
                            List<TblDocumentos> list_doc_auxiliar = ConsultarPorTransAux(documento.IntTransaccion, documento.IntDocumento.ToString());
                            string lista_doc = string.Empty;
                            if (list_doc_auxiliar != null && list_doc_auxiliar.Count > 0)
                            {
                                foreach (TblDocumentos item in list_doc_auxiliar)
                                {
                                    if (string.IsNullOrEmpty(lista_doc))
                                    {
                                        lista_doc = string.Format("Tran:{0} - Doc:{1}", item.IntTransaccion, item.IntDocumento);
                                    }
                                    else
                                    {
                                        lista_doc = string.Format("{0},Tran:{1} - Doc:{2}", lista_doc, item.IntTransaccion, item.IntDocumento);
                                    }

                                }
                                throw new ApplicationException(String.Format("Acción no permitida, el documento se encuentra asociado en {0}", lista_doc));
                            }

                        }

                    }

                    if (!nuevo_doc_temp)
                    {
                        if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode() && transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() && transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode())
                        {
                            //Si va eliminar el documento se elimina el pago cuando sea un nota
                            if (seccion == 1 && operacion == 2)
                            {
                                Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                                Task cartera_nota = proceso_admin.ProcesoReversaCartera(documento, true);
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(documento.IntTranAux) || documento.IntTranAux.Equals("0"))
                                    throw new ApplicationException(string.Format("Transacción {0} no valida", documento.IntTranAux));

                                TblDocumentos doc_auxiliar = ConsultarPorCodigo(documento.IntTranAux, Convert.ToInt32(documento.IntDocRef));

                                if (doc_auxiliar == null)
                                    throw new ApplicationException(string.Format("El documento {0} no existe", documento.IntDocRef));

                                if (!documento.StrTercero.Equals(doc_auxiliar.StrTercero))
                                    throw new ApplicationException(string.Format("El documento {0} no corresponde al tercero", documento.IntDocRef));
                            }

                        }
                    }

                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return true;

            /*
			 Pendientes en estas validaciones para versiones diferentes a happgi

			 'validacion si la transaccion controla fecha y bloquea fecha
			 'valida el estado de la transaccion  si esta inactivo no graba la transaccion.
			 'valida si la transaccion tiene activo control documento referencia
			 'CupoCreditoExcede
			 'PresupuestoExcede
			 'DocRefCrear
			 'ContabilizaError
			 'ListaChequeoImagenRequeridos
			 'CuotasGenerarError
			 'CuotasGrabarError
			 'CambiosDocumentoOriginal
			 'DocumentoNoTieneCartera
			 'DocumentoSuperaValor1
			 'Validación para elaborar una cita segun paramatrisación del producto

			 */

        }

        public string ValidaDocRef(string transaccion_ref, int documento_ref, string transaccion, int tipoDoc, bool reversaCartera, string tercero)
        {
            try
            {
                if (reversaCartera)
                {
                    if (documento_ref < 0)
                    {
                        return "El Documento Referencia no puede ser un documento temporal o negativo";
                    }

                    TblDocumentos documento = this.ConsultarPorCodigo(transaccion_ref, documento_ref);

                    if (documento == null)
                    {
                        return "No existe";
                    }

                    var terceroDocRef = documento.StrTercero;

                    if (tipoDoc == 2 || tipoDoc == 3 || tipoDoc == 8 || tipoDoc == 9 || tipoDoc == 11)
                    {

                        if (transaccion_ref == "0" && documento_ref != 0)
                        {
                            return "La Transacción referencia para una Nota no puede ser 0";
                        }
                    }

                    if (terceroDocRef != tercero)
                    {
                        return "El Documento Referencia no pertenece al tercero";
                    }
                }
                else
                {
                    return "No reversa";
                }

                return "OK";

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }
        #endregion

        #region Eliminar

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void Eliminar(TblDocumentos objeto, out string mensaje)
        {
            mensaje = "";
            //TblDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validaciones_documento(objeto, objeto.IntTransaccion, 2, 1) == true)
                {
                    this.Delete(objeto);

                    Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                    TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);

                    //Interfaz Contable
                    try
                    {
                        //Si tiene Interfaz contable, debe eliminar el documento contable.
                        Ctrl_Empresas empresa = new Ctrl_Empresas(autenticacion);
                        var datos = empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                        //Si maneja interfaz en linea
                        if (datos.IntInterfazLinea == 1)
                        {
                            Ctrl_ConDocumentos ctrlcondocumentos = new Ctrl_ConDocumentos(autenticacion);
                            //Consultamos el documento contable
                            TblConDocumentos condocumentos = ctrlcondocumentos.ConsultarPorCodigo(transaccion.StrComprobante, objeto.IntDocumento);
                            //Si el documento existe
                            if (condocumentos != null)
                            {
                                //Se elimina, solo si estan en el mismo periodo
                                if (objeto.IntPeriodo == condocumentos.IntPeriodo)
                                {
                                    //Eliminamos el documento
                                    ctrlcondocumentos.Eliminar(condocumentos);
                                }
                                else
                                {
                                    mensaje = "Documento contable no pertenece al periodo";
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "Eliminando documento contable", e.Message, e.InnerException.Message);
                    }

                    //Valida si el documento genera documento Auxiliar
                    if (transaccion.IntGenDocumento == 1)
                    {
                        //Proceso Inventario
                        Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                        try
                        {
                            TblDocumentos documento_aux = ConsultarPorCodigo(transaccion.IntTransaccionGenDocumento, objeto.IntDocumento);

                            if (documento_aux != null)
                            {
                                this.Delete(documento_aux);

                                //Proceso Inventario
                                Task envio = proceso_admin.ProcesosInventario("procesobtnhgi", documento_aux);
                            }
                        }
                        catch (Exception e)
                        {
                            Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "Eliminando documento auxiliar", e.Message, e.InnerException.Message);
                        }

                    }

                    //Cuando se tiene manejo de documento Aux. para cartera de domicilios se elimina el documento auxiliar.
                    if (transaccion.IntDocumentoAuxTerceroAux == 1 && transaccion.IntGenDocumentoCar == 1 && transaccion.IntGenDocumento == 0)
                    {
                        Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                        try
                        {
                            TblDocumentos documento_aux = ConsultarPorCodigo(transaccion.IntTransaccionGenDocumento, objeto.IntDocumento);

                            if (documento_aux != null)
                            {
                                this.Delete(documento_aux);
                            }
                        }
                        catch (Exception e)
                        {
                            Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "Eliminando documento auxiliar", e.Message, e.InnerException.Message);
                        }
                    }

                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", mensaje_adicional, e.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            //return objeto_retorno;
        }


        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void EliminarTemporal(TblDocumentos objeto, out string mensaje)
        {
            mensaje = "";
            //TblDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

                TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);

                //Interfaz Contable
                try
                {
                    //Si tiene Interfaz contable, debe eliminar el documento contable.
                    Ctrl_Empresas empresa = new Ctrl_Empresas(autenticacion);
                    var datos = empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                    //Si maneja interfaz en linea
                    if (datos.IntInterfazLinea == 1)
                    {
                        Ctrl_ConDocumentos ctrlcondocumentos = new Ctrl_ConDocumentos(autenticacion);
                        //Consultamos el documento contable
                        TblConDocumentos condocumentos = ctrlcondocumentos.ConsultarPorCodigo(transaccion.StrComprobante, objeto.IntDocumento);
                        //Si el documento existe
                        if (condocumentos != null)
                        {
                            //Eliminamos el documento
                            ctrlcondocumentos.Eliminar(condocumentos);
                        }
                    }
                }
                catch (Exception e)
                {
                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "Eliminando documento contable", e.Message, e.InnerException.Message);
                }

                //Valida si el documento genera documento Auxiliar
                if (transaccion.IntGenDocumento == 1)
                {
                    //Proceso Inventario
                    Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    try
                    {
                        TblDocumentos documento_aux = ConsultarPorCodigo(transaccion.IntTransaccionGenDocumento, objeto.IntDocumento);

                        if (documento_aux != null)
                        {
                            this.Delete(documento_aux);

                            //Proceso Inventario
                            Task envio = proceso_admin.ProcesosInventario("procesobtnhgi", documento_aux);
                        }
                    }
                    catch (Exception e)
                    {
                        Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "Eliminando documento auxiliar", e.Message, e.InnerException.Message);
                    }

                }

                //Cuando se tiene manejo de documento Aux. para cartera de domicilios se elimina el documento auxiliar.
                if (transaccion.IntDocumentoAuxTerceroAux == 1 && transaccion.IntGenDocumentoCar == 1 && transaccion.IntGenDocumento == 0)
                {
                    Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    try
                    {
                        TblDocumentos documento_aux = ConsultarPorCodigo(transaccion.IntTransaccionGenDocumento, objeto.IntDocumento);

                        if (documento_aux != null)
                        {
                            this.Delete(documento_aux);
                        }
                    }
                    catch (Exception e)
                    {
                        Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "Eliminando documento auxiliar", e.Message, e.InnerException.Message);
                    }
                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", mensaje_adicional, e.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
        }
        #endregion

        #region CalculosValores

        public void TotalesDocumento(ref TblDocumentos documento)
        {
            try
            {
                Cl_FuncionesBDErp _ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

                TblDocumentos objeto = documento;

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);

                Ctrl_Empresas _ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = _ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                int decimales_totales = transaccion.IntDecimalesTotales;
                int decimales_cartera = transaccion.IntDecimalesCartera;

                //Ctrl_Empresas _empresas = new Ctrl_Empresas(autenticacion);
                //TblEmpresas empresas = _empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                //int decimales_detalle_valor = empresas.IntDecimalesAdm;
                //int decimales_detalle_valorD = empresas.IntDecimalesAdmD;
                //int decimales_detalle_precio = empresas.IntDecimalesPrecio;
                //int decimales_detalle_cantidad = empresas.IntDecimalesCan;
                //int decimales_detalle_porcentaje = empresas.IntDecimalesPorcentaje;

                //int decimales_totales = transaccion.IntDecimalesTotales;
                //int decimales_cartera = transaccion.IntDecimalesCartera;

                context.Configuration.LazyLoadingEnabled = true;

                //Obtengo los detalles que se tienen del documento para generar los calculos de los totales
                List<TblDetalleDocumentos> detalles = (from item in context.TblDetalleDocumentos where item.IntTransaccion.Equals(objeto.IntTransaccion) && item.IntEmpresa.Equals(objeto.IntEmpresa) && item.IntDocumento.Equals(objeto.IntDocumento) select item).ToList();

                //Si no es una compra electronica no debe hacer ninguna modificacion a todos estos valores
                if (transaccion.IntTipoDocumentoElectronico != 6)
                {
                    documento.IntValor = decimal.Round(detalles.Sum(v => v.IntValorTotal), decimales_totales, MidpointRounding.AwayFromZero);
                    documento.IntDDescuento = decimal.Round(detalles.Sum(v => v.IntValorDescuento), decimales_totales, MidpointRounding.AwayFromZero);
                    documento.IntSubtotal = decimal.Round(detalles.Sum(v => v.IntVlrBaseImpto), decimales_totales, MidpointRounding.AwayFromZero);
                    if ((documento.IntValor - documento.IntDDescuento) != documento.IntSubtotal)
                        documento.IntSubtotal = documento.IntValor - documento.IntDDescuento;

                    if (transaccion.IntIva == 2)
                    {
                        Ctrl_TarifasIva _tarifasiva = new Ctrl_TarifasIva(autenticacion);
                        TblIvas iva = _tarifasiva.Consultar(empresa.StrIvaGeneral);
                        decimal valor_iva = Convert.ToDecimal(iva.intValor);

                        documento.IntIva = decimal.Round((documento.IntSubtotal * valor_iva), decimales_totales, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        documento.IntIva = decimal.Round(detalles.Sum(v => v.IntValorIva), decimales_totales, MidpointRounding.AwayFromZero);
                    }
                    documento.IntVrImpuesto1 = decimal.Round(detalles.Sum(v => v.IntVrImpuesto1), decimales_totales, MidpointRounding.AwayFromZero) + decimal.Round(detalles.Sum(v => v.IntVrImpuesto2), decimales_totales, MidpointRounding.AwayFromZero);
                    documento.IntTotal = documento.IntSubtotal + documento.IntIva + documento.IntVrImpuesto1 + documento.IntIntereses;
                    documento.IntTotal = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);
                }

                if (documento.IntTotalesManual != 1)
                {
                    #region Calculo Retención
                    //Falta por agregar las demas validaciones con respecto al calculo de la Rete Fte
                    decimal rete_fte_calculada = CalculaRetFte(transaccion, documento, detalles, documento.TblTerceros);
                    documento.IntRetFte = decimal.Round(rete_fte_calculada, decimales_totales, MidpointRounding.AwayFromZero);

                    #endregion


                    #region Calculo ReteIVA

                    decimal rete_iva_calculada = CalculaReteIva(transaccion, documento, detalles, documento.TblTerceros);
                    documento.IntRetIva = decimal.Round(rete_iva_calculada, decimales_totales, MidpointRounding.AwayFromZero);

                    #endregion
                }

                try
                {
                    documento.IntRetIca = _ctrl_erp.GetRetenciondeIca(documento.IntTransaccion, documento.IntDocumento, documento.IntSubtotal, 0, documento.StrSucursal, documento.StrTercero);

                    //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                    //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                    //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                    //documento.IntRetIca = Convert.ToDecimal(FworkHgi.Cl_FuncionesBD.GetRetenciondeIca(documento.IntTransaccion, documento.IntDocumento, Convert.ToDouble(documento.IntSubtotal), 0, documento.StrSucursal, documento.StrTercero, ref obj_variables_globales));

                }
                catch (Exception ex)
                {
                }

                #region Calculo Autorete

                decimal auto_retencion_calculada = CalculaAutoRetencion(transaccion, documento, detalles);
                documento.IntRetCree = decimal.Round(auto_retencion_calculada, decimales_totales, MidpointRounding.AwayFromZero);
                #endregion

                #region Calcula el Neto

                documento.IntNeto = documento.IntTotal;

                Ctrl_RetRegimen _perfil = new Ctrl_RetRegimen(autenticacion);

                TblTerceros tercero_regimen = new TblTerceros();
                if (documento.TblTerceros == null)
                {
                    Ctrl_Terceros ctrl_tercero = new Ctrl_Terceros(autenticacion);
                    tercero_regimen = ctrl_tercero.Consultar(documento.StrTercero);
                }

                TblRetRegimen perfil_tributario = _perfil.ObtenerImptosTransacion(transaccion, (documento.TblTerceros == null) ? tercero_regimen : documento.TblTerceros);

                if (perfil_tributario != null)
                {
                    //Valida si resta la retefte al total
                    if (perfil_tributario.IntRestaRetFte == true)
                    {
                        documento.IntNeto = documento.IntTotal - documento.IntRetFte;
                    }

                    //Valida si resta la reteiva al total
                    if (perfil_tributario.IntRestaRetIva == true)
                    {
                        documento.IntNeto = documento.IntNeto - documento.IntRetIva;
                    }

                    //Valida si resta la reteica al total
                    if (perfil_tributario.IntRestaRetIca == true)
                    {
                        documento.IntNeto = documento.IntNeto - documento.IntRetIca;
                    }

                }
                documento.IntNeto = decimal.Round(documento.IntNeto, decimales_cartera, MidpointRounding.AwayFromZero);

                #endregion

                //Si un detalle tiene marcado producto cubierto el encabezado queda marcado tambien
                if (detalles.Exists(x => x.IntBienCubierto == 1))
                {
                    if (documento.IntBienCubierto == 0)
                        documento.IntBienCubierto = 1;
                }
                else if (documento.IntBienCubierto == 1)
                {
                    documento.IntBienCubierto = 0;
                }


                //Proceso para calcular cuotas
                if (transaccion.IntPuntoVenta == 0 && transaccion.IntDefaultCartera == 1 && autenticacion.App_Edicion_Codigo > 1)
                {
                    //if ((transaccion.IntCxC == 1 && empresa.IntCalculaCartera == 1) || (transaccion.IntCxP == 1 && empresa.IntFormaCarteraCXP == 1))
                    //{

                    DateTime MdatFecha;
                    DateTime MdatVencimiento;
                    decimal MintValDoc;
                    decimal MintValCuota;
                    decimal MintValCapital;
                    decimal MintValInteres;
                    decimal MintValSaldo;
                    decimal IntTasaInteres;
                    int MintCuotas;
                    decimal MintPorcentaje;
                    int IntIntervaloCuotas;
                    int intManejaInteres;
                    int intOrigenTasa;
                    decimal IntTasaDoc;
                    decimal ValorPago;
                    decimal SaldoCartera = 0;


                    intManejaInteres = transaccion.IntManInteres;
                    intOrigenTasa = transaccion.IntCapPorIntereses;
                    IntTasaDoc = documento.intPorIntereses;
                    MdatVencimiento = documento.DatVencimiento;
                    MdatFecha = MdatVencimiento;

                    Ctrl_DocumentosPago _ctrl_pagos = new Ctrl_DocumentosPago(autenticacion);
                    Ctrl_DocumentosCuotas _ctrl_cuotas = new Ctrl_DocumentosCuotas(autenticacion);


                    //se valida si la cartera esta al neto o al total
                    if (transaccion.IntSoloNeto == 1)
                    {
                        //se  obtiene el valor del documento restando los intereses que se pudieran haber calculado
                        MintValDoc = documento.IntNeto - documento.IntIntereses;

                        //se valida si se maneja cuotas y cartera esta activo
                        if (transaccion.IntManCuotas == 1 && documento.IntCartera == 1)
                        {
                            //se obtiene el valor del pago en el caso que tenga forma de pago
                            ValorPago = _ctrl_pagos.ConsultarTotalDetallePagoDocumentoPos(objeto.IntTransaccion, objeto.IntDocumento);

                            //se obtiene el valor real para realizar las cuotas
                            MintValDoc = MintValDoc - ValorPago;

                            //si el valor es negativo  se deja en cero ya que indica que en el pos tenia cambio
                            if (MintValDoc < 0)
                            {
                                MintValDoc = 0;
                            }
                        }
                    }
                    else
                    {
                        //se  obtiene el valor del documento restando los intereses que se pudieran haber calculado
                        MintValDoc = documento.IntTotal - documento.IntIntereses;

                        //se valida si se maneja cuotas y cartera esta activo
                        if (transaccion.IntManCuotas == 1 && documento.IntCartera == 1)
                        {
                            //se obtiene el valor del pago en el caso que tenga forma de pago
                            ValorPago = _ctrl_pagos.ConsultarTotalDetallePagoDocumentoPos(objeto.IntTransaccion, objeto.IntDocumento);

                            //se obtiene el valor real para realizar las cuotas
                            MintValDoc = MintValDoc - ValorPago;
                        }
                    }

                    MintCuotas = documento.IntCuotas;

                    if (MintCuotas == 0)
                    {
                        MintCuotas = 1;
                    }

                    var valorCuotasDoc = _ctrl_cuotas.GetDocumentoValorCuotas(objeto.IntTransaccion, objeto.IntDocumento, 0);
                    var numCuotas = _ctrl_cuotas.GetDocumentoValorCuotas(objeto.IntTransaccion, objeto.IntDocumento, 1);
                    var valorCampoDate = _ctrl_cuotas.GetDocumentoCuotasCampoDate(objeto.IntTransaccion, objeto.IntDocumento);

                    if (valorCuotasDoc == MintValDoc && numCuotas == MintCuotas && valorCampoDate == MdatFecha)
                    {
                        //return;  SE COMENTA PARA VALIDAR SI ESTO ES NECESARIO
                    }

                    _ctrl_cuotas.EliminarAll(documento.IntTransaccion, documento.IntDocumento);

                    if (transaccion.IntRevCartera == 1)
                    {
                        Ctrl_DocPagos _ctrl_docpagos = new Ctrl_DocPagos(autenticacion);
                        _ctrl_docpagos.ElimniarPago(documento.IntTransaccion, documento.IntDocumento);
                    }

                    /*HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
					ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
					obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");*/

                    if (transaccion.IntRevCartera == 1)
                    {
                        try
                        {
                            SaldoCartera = Convert.ToDecimal(_ctrl_erp.GetCarteraDocumento(documento.IntTranAux, Convert.ToInt32(documento.IntDocRef)));
                        }
                        catch (Exception)
                        { }
                    }

                    if (transaccion.IntRevCartera == 1 && transaccion.IntManInteres == 0 && SaldoCartera > 0 && MintValDoc != 0 && empresa.IntCalculaCartera == 1)
                    {
                        if (MintValDoc == SaldoCartera)
                        {
                            try
                            {
                                //Cl_FuncionesBD.GrabaCuotaDocumentoSegunSaldoCartera(documento.IntTransaccion, documento.IntDocumento, documento.IntTranAux, Convert.ToInt32(documento.IntDocRef), ref obj_variables_globales);
                                _ctrl_cuotas.GrabaCuotaDocumentoSegunSaldoCartera(objeto.IntTransaccion, objeto.IntDocumento, objeto.IntTranAux, Convert.ToInt32(objeto.IntDocRef));
                            }
                            catch (Exception)
                            { }
                        }
                        else
                        {
                            try
                            {
                                //Cl_FuncionesBD.GeneraCuotasNotaCredito(documento, Convert.ToDouble(MintValDoc), ref obj_variables_globales);
                                _ctrl_cuotas.GeneraCuotasNotaCredito(documento, MintValDoc);
                            }
                            catch (Exception)
                            { }
                        }
                    }
                    else
                    {
                        IntIntervaloCuotas = documento.IntIntervaloCuotas;
                        IntTasaInteres = GetTasa(IntTasaDoc, intOrigenTasa, intManejaInteres, MintCuotas, IntIntervaloCuotas);

                        switch (intManejaInteres)
                        {
                            case 3:
                                try
                                {
                                    MintValCuota = (IntTasaInteres * MintValDoc) / Convert.ToDecimal(1 - Math.Pow((1 + Convert.ToDouble(IntTasaInteres)), MintCuotas * -1));
                                }
                                catch (Exception)
                                {
                                    MintValCuota = (MintValDoc / MintCuotas);
                                }
                                break;

                            default:
                                MintValCuota = (MintValDoc / MintCuotas);
                                break;
                        }

                        MintValCuota = decimal.Round(MintValCuota, 0, MidpointRounding.AwayFromZero);
                        MintValCapital = MintValCuota;
                        MintValSaldo = MintValDoc;

                        decimal intereses_doc = 0;
                        DateTime fecha_quincenal = Convert.ToDateTime(documento.DatVencimiento);

                        for (int MintCuota = 1; MintCuota <= MintCuotas; MintCuota++)
                        {
                            switch (intManejaInteres)
                            {
                                case 3:
                                    MintValInteres = MintValSaldo * IntTasaInteres;
                                    break;
                                case 4:
                                    MintValInteres = MintValSaldo * IntTasaInteres;
                                    break;
                                default:
                                    MintValInteres = 0;
                                    break;
                            }

                            MintValInteres = decimal.Round(MintValInteres, 0, MidpointRounding.AwayFromZero);
                            intereses_doc = intereses_doc + MintValInteres;

                            switch (intManejaInteres)
                            {
                                case 3:
                                    MintValCapital = MintValCuota - MintValInteres;
                                    break;
                                case 4:
                                    MintValCuota = MintValCapital + MintValInteres;
                                    break;
                                default:
                                    MintValCapital = MintValCuota - MintValInteres;
                                    break;
                            }

                            MintValSaldo = MintValSaldo - MintValCapital;

                            if (MintCuota == MintCuotas)
                            {
                                MintValCapital = MintValCapital + MintValSaldo;
                                MintValCuota = MintValCuota + MintValSaldo;
                                if (transaccion.IntManInteres == 1 || transaccion.IntManInteres == 0)
                                {
                                    documento.IntIntereses = 0;
                                }
                                else if (transaccion.IntManInteres == 2)
                                {
                                    if (transaccion.IntCapPorIntereses != 1)
                                    {
                                        intereses_doc = documento.IntIntereses;
                                        documento.IntIntereses = (documento.IntSubtotal + documento.IntIva) * documento.intPorIntereses;

                                        if (documento.IntIntereses == intereses_doc)
                                        {
                                            documento.IntIntereses = (documento.IntSubtotal + documento.IntIva) * documento.intPorIntereses;
                                        }
                                        else
                                        {
                                            documento.IntIntereses = (documento.IntSubtotal + documento.IntIva) * documento.intPorIntereses;
                                            TotalesDocumento(ref documento);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        intereses_doc = documento.IntIntereses;
                                        documento.IntIntereses = (documento.IntSubtotal + documento.IntIva) * IntTasaInteres;

                                        if (documento.IntIntereses == intereses_doc)
                                        {
                                            documento.IntIntereses = (documento.IntSubtotal + documento.IntIva) * IntTasaInteres;
                                        }
                                        else
                                        {
                                            documento.IntIntereses = (documento.IntSubtotal + documento.IntIva) * IntTasaInteres;
                                            TotalesDocumento(ref documento);
                                            break;
                                        }
                                    }


                                }
                                else
                                {
                                    if (documento.IntIntereses == intereses_doc)
                                    {
                                        documento.IntIntereses = intereses_doc;
                                    }
                                    else
                                    {
                                        documento.IntIntereses = intereses_doc;
                                        TotalesDocumento(ref documento);
                                        break;
                                    }

                                }
                            }

                            try
                            {
                                MintPorcentaje = MintValCapital / MintValDoc;
                            }
                            catch (Exception)
                            {
                                MintPorcentaje = 0;
                            }

                            TblDocumentosCuotas nuevaCuota;

                            switch (documento.IntIntervaloCuotas)
                            {
                                //Semanal
                                case 0:
                                    nuevaCuota = new TblDocumentosCuotas
                                    {
                                        IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                                        IntTransaccion = documento.IntTransaccion,
                                        IntDocumento = documento.IntDocumento,
                                        DatVencimiento = MdatFecha.AddDays((MintCuota - 1) * 7),
                                        IntCuota = Convert.ToInt16(MintCuota),
                                        IntPorcentaje = MintPorcentaje,
                                        IntValor = MintValCuota,
                                        IntCapital = MintValCapital,
                                        IntInteres = MintValInteres,
                                    };

                                    _ctrl_cuotas.Insertar(nuevaCuota);
                                    break;

                                //Catorcenal
                                case 1:
                                    nuevaCuota = new TblDocumentosCuotas
                                    {
                                        IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                                        IntTransaccion = documento.IntTransaccion,
                                        IntDocumento = documento.IntDocumento,
                                        DatVencimiento = MdatFecha.AddDays((MintCuota - 1) * 14),
                                        IntCuota = Convert.ToInt16(MintCuota),
                                        IntPorcentaje = MintPorcentaje,
                                        IntValor = MintValCuota,
                                        IntCapital = MintValCapital,
                                        IntInteres = MintValInteres,
                                    };

                                    _ctrl_cuotas.Insertar(nuevaCuota);
                                    break;

                                //Quincenal
                                case 2:

                                    if (MintCuota == 1)
                                    {
                                        fecha_quincenal = documento.DatVencimiento;
                                    }
                                    else if (MintCuota == 2)
                                    {
                                        if (Convert.ToDateTime(documento.DatVencimiento).Day > 15)
                                        {
                                            documento.DatVencimiento = documento.DatVencimiento.AddMonths(1);
                                            fecha_quincenal = new DateTime(Convert.ToDateTime(documento.DatVencimiento).Year, Convert.ToDateTime(documento.DatVencimiento).Month, 15);
                                        }
                                        else
                                        {
                                            if (Convert.ToDateTime(documento.DatVencimiento).Month == 2)
                                            {
                                                int ultimoDia = DateTime.DaysInMonth(Convert.ToDateTime(documento.DatVencimiento).Year, Convert.ToDateTime(documento.DatVencimiento).Month);
                                                fecha_quincenal = new DateTime(Convert.ToDateTime(documento.DatVencimiento).Year, Convert.ToDateTime(documento.DatVencimiento).Month, ultimoDia);
                                            }
                                            else
                                            {
                                                fecha_quincenal = new DateTime(Convert.ToDateTime(documento.DatVencimiento).Year, Convert.ToDateTime(documento.DatVencimiento).Month, 30);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fecha_quincenal = fecha_quincenal.AddDays(15);
                                        if (Convert.ToDateTime(fecha_quincenal).Day > 15)
                                        {
                                            fecha_quincenal = new DateTime(Convert.ToDateTime(fecha_quincenal).Year, Convert.ToDateTime(fecha_quincenal).Month, 30);
                                        }
                                        else
                                        {
                                            fecha_quincenal = new DateTime(Convert.ToDateTime(fecha_quincenal).Year, Convert.ToDateTime(fecha_quincenal).Month, 15);
                                        }
                                    }

                                    nuevaCuota = new TblDocumentosCuotas
                                    {
                                        IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                                        IntTransaccion = documento.IntTransaccion,
                                        IntDocumento = documento.IntDocumento,
                                        DatVencimiento = fecha_quincenal,
                                        IntCuota = Convert.ToInt16(MintCuota),
                                        IntPorcentaje = MintPorcentaje,
                                        IntValor = MintValCuota,
                                        IntCapital = MintValCapital,
                                        IntInteres = MintValInteres,
                                    };

                                    _ctrl_cuotas.Insertar(nuevaCuota);
                                    break;

                                //Mensual
                                case 3:
                                    nuevaCuota = new TblDocumentosCuotas
                                    {
                                        IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                                        IntTransaccion = documento.IntTransaccion,
                                        IntDocumento = documento.IntDocumento,
                                        DatVencimiento = MdatFecha.AddMonths((MintCuota - 1)),
                                        IntCuota = Convert.ToInt16(MintCuota),
                                        IntPorcentaje = MintPorcentaje,
                                        IntValor = MintValCuota,
                                        IntCapital = MintValCapital,
                                        IntInteres = MintValInteres,
                                    };

                                    _ctrl_cuotas.Insertar(nuevaCuota);
                                    break;

                                //Quince dia
                                case 4:
                                    nuevaCuota = new TblDocumentosCuotas
                                    {
                                        IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                                        IntTransaccion = documento.IntTransaccion,
                                        IntDocumento = documento.IntDocumento,
                                        DatVencimiento = MdatFecha.AddDays((MintCuota - 1) * 15),
                                        IntCuota = Convert.ToInt16(MintCuota),
                                        IntPorcentaje = MintPorcentaje,
                                        IntValor = MintValCuota,
                                        IntCapital = MintValCapital,
                                        IntInteres = MintValInteres,
                                    };

                                    _ctrl_cuotas.Insertar(nuevaCuota);
                                    break;

                                default:
                                    break;
                            }

                        }

                    }
                    //}


                }
                else
                {
                    documento.IntIntereses = 0;
                    documento.IntTotal = documento.IntSubtotal + documento.IntIva + documento.IntVrImpuesto1 + documento.IntIntereses;
                    documento.IntTotal = decimal.Round(documento.IntTotal, decimales_cartera, MidpointRounding.AwayFromZero);

                    #region Calcula el Neto

                    documento.IntNeto = documento.IntTotal;


                    if (documento.TblTerceros == null)
                    {
                        Ctrl_Terceros ctrl_tercero = new Ctrl_Terceros(autenticacion);
                        tercero_regimen = ctrl_tercero.Consultar(documento.StrTercero);
                    }

                    perfil_tributario = _perfil.ObtenerImptosTransacion(transaccion, (documento.TblTerceros == null) ? tercero_regimen : documento.TblTerceros);

                    if (perfil_tributario != null)
                    {
                        //Valida si resta la retefte al total
                        if (perfil_tributario.IntRestaRetFte == true)
                        {
                            documento.IntNeto = documento.IntTotal - documento.IntRetFte;
                        }

                        //Valida si resta la reteiva al total
                        if (perfil_tributario.IntRestaRetIva == true)
                        {
                            documento.IntNeto = documento.IntNeto - documento.IntRetIva;
                        }

                        //Valida si resta la reteica al total
                        if (perfil_tributario.IntRestaRetIca == true)
                        {
                            documento.IntNeto = documento.IntNeto - documento.IntRetIca;
                        }

                    }
                    documento.IntNeto = decimal.Round(documento.IntNeto, decimales_cartera, MidpointRounding.AwayFromZero);

                    #endregion
                }

                //Calculo puntos
                if (transaccion.IntManejaPuntos == 1 || transaccion.IntManejaPuntos == 2)
                {
                    documento.IntPuntos = CalcularPuntos(transaccion, documento, detalles);
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Format("Se presentó inconvenientes totalizando el documento. Detalle: {0}", e.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            this.Edit(documento);

        }

        /// <summary>
        /// Proceso para calcular ReteFte de los totales
        /// </summary>
        /// <param name="transaccion"></param>
        /// <param name="producto"></param>
        /// <param name="detalle"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public decimal CalculaRetFte(TblTransacciones transaccion, TblDocumentos documento, List<TblDetalleDocumentos> detalles, TblTerceros tercero)
        {
            decimal retefte = 0;

            try
            {
                Ctrl_RetRegimen _perfil = new Ctrl_RetRegimen(autenticacion);
                TblRetRegimen perfil_trib_retefte = _perfil.ObtenerImptosTransacion(transaccion, tercero);

                if (perfil_trib_retefte != null)
                {
                    if (perfil_trib_retefte.BolRetFuente == true)
                    {

                        //Obtengo del detalle la retefte con mayor base
                        var det = detalles.Where(r => (r.TblProductos.TblRetencionFte.IntPorcentaje >= 0 || r.TblProductos.TblRetencionFte.IntPorcentajePn > 0) && (r.TblProductos.TblRetencionFte.IntBase >= 0)).OrderBy(x => x.TblProductos.TblRetencionFte.IntBase).FirstOrDefault();

                        //Indica Tipo transaccion: 1 - Documento, 2 - Pagos,  3 - Causaciones
                        if (transaccion.IntCausacion == 1)
                        {
                            if (tercero.IntNoManejaBases == 0)
                            {
                                if (det != null)
                                {
                                    if (documento.IntSubtotal > det.TblProductos.TblRetencionFte.IntBase || documento.IntTotalesManual == 2)
                                        retefte = detalles.Sum(v => v.IntReteFte);

                                }
                            }
                            else if (transaccion.IntBaseReteFteXTercero == 1)
                            {
                                if (det != null)
                                {
                                    retefte = detalles.Sum(v => v.IntReteFte);
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Format("Se presentó inconvenientes calculando la ReteFte. Detalle: {0}", e.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }



            return retefte;
        }

        /// <summary>
        /// Proceso para calcular ReteFte de los totales
        /// </summary>
        /// <param name="transaccion"></param>
        /// <param name="producto"></param>
        /// <param name="detalle"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public decimal CalculaReteIva(TblTransacciones transaccion, TblDocumentos documento, List<TblDetalleDocumentos> detalles, TblTerceros tercero)
        {
            decimal reteiva = 0;
            bool calcular_reteiva = false;

            try
            {
                Ctrl_RetRegimen _perfil = new Ctrl_RetRegimen(autenticacion);
                TblRetRegimen perfil_trib_reteiva = _perfil.ObtenerImptosTransacion(transaccion, tercero);

                //Se valida si esta parametrizado el perfil tributario en la transaccion
                if (perfil_trib_reteiva != null)
                {
                    //Obtengo del detalle la retefte con mayor base
                    var det = detalles.Where(r => (r.TblProductos.TblRetencionFte.IntPorcentaje > 0 || r.TblProductos.TblRetencionFte.IntPorcentajePn > 0) && (r.TblProductos.TblRetencionFte.IntBase > 0)).OrderByDescending(x => x.TblProductos.TblRetencionFte.IntBase).FirstOrDefault();

                    if (det != null)
                    {
                        if (transaccion.IntBaseReteIvaXTercero == 0)
                        {
                            if (documento.IntSubtotal > det.TblProductos.TblRetencionFte.IntBase)
                            {
                                calcular_reteiva = true;
                            }
                            else if (documento.IntRetFte > 0)
                            {
                                calcular_reteiva = true;
                            }
                        }
                        else
                        {
                            if (tercero.IntNoManejaBasesReteIva == 1)
                            {
                                calcular_reteiva = true;
                            }
                            else if (documento.IntSubtotal > det.TblProductos.TblRetencionFte.IntBase)
                            {
                                calcular_reteiva = true;
                            }
                            else if (documento.IntRetFte > 0)
                            {
                                calcular_reteiva = true;
                            }
                        }

                    }
                    else
                    {
                        calcular_reteiva = true;
                    }

                    if (calcular_reteiva == true)
                    {
                        if (perfil_trib_reteiva.IntRetIva > 0 && documento.IntIva > 0)
                        {
                            reteiva = (decimal)(documento.IntIva * perfil_trib_reteiva.IntRetIva);
                        }
                        else if (perfil_trib_reteiva.IntRetIvaSubTotal > 0)
                        {
                            reteiva = (decimal)(documento.IntSubtotal * perfil_trib_reteiva.IntRetIvaSubTotal);
                        }
                    }

                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Format("Se presentó inconvenientes calculando el ReteIva. Detalle: {0}", e.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }



            return reteiva;
        }


        /// <summary>
        /// Proceso para calcular Autoretencion(Retecree) de los totales
        /// </summary>
        /// <param name="transaccion"></param>
        /// <param name="producto"></param>
        /// <param name="detalle"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public decimal CalculaAutoRetencion(TblTransacciones transaccion, TblDocumentos documento, List<TblDetalleDocumentos> detalles)
        {
            decimal autoret = 0;
            decimal baseautoret = 0;
            int basextercero = 0;

            try
            {
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas empresa = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                TblActividadEco actividad = null;

                if (empresa.IntResp35 == 1)
                {
                    Ctrl_ActividadesEconomicas _actividad = new Ctrl_ActividadesEconomicas(autenticacion);
                    actividad = _actividad.Consultar(empresa.StrActividad);

                }

                if (actividad != null && !actividad.StrIdActividadEco.Equals("0"))
                {

                    if (transaccion.IntBaseReteCreeAIU.Equals(1))
                    {
                        baseautoret = detalles.Where(v => v.TblProductos.IntAIU == 1).Sum(x => (x.IntValorTotal - x.IntValorDescuento));
                    }
                    else
                    {
                        baseautoret = documento.IntSubtotal;
                    }

                    //en el momento este proceso es para la empresa con la autoretencion
                    basextercero = empresa.IntNoManejaBasesReteIva;


                    #region Proceso para validar si se toma de la empresa o del tercero
                    /*
							if (transaccion.IntBaseReteIvaXTercero.Equals(1))
							{
								basextercero = (int)tercero.IntNoManejaBasesReteIva;
							}
							else
							{
								basextercero = empresa.IntNoManejaBasesReteIva;
							}*/
                    #endregion

                    if (baseautoret > 0 || basextercero == 1 || transaccion.IntCausacion == 1)
                    {

                        if ((transaccion.IntFactura == 1 || transaccion.IntFactura == 2) && empresa.IntResp35 == 1)
                        {
                            autoret = baseautoret * (decimal)actividad.TblTarifasCree.IntPorTar;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Format("Se presentó inconvenientes calculando la Autoretencion. Detalle: {0}", e.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }



            return autoret;
        }


        /// <summary>
        /// Recalcula los valores del detalle y totales del documento
        /// </summary>
        /// <param name="objeto"></param>
        public void RecalcularValores(TblDocumentos objeto, bool procesa_inv = true)
        {
            if (objeto == null)
                throw new ApplicationException("No se encontraron datos.");

            Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(autenticacion);
            Cl_FuncionesBDErp BdErp_obj = new Cl_FuncionesBDErp(autenticacion);


            if (objeto.TblDetalleDocumentos == null)
            {
                objeto.TblDetalleDocumentos = _detalle.Consultar(objeto.IntTransaccion, objeto.IntDocumento);
            }

            //Se agrega orden al proceso de actualización ya que se pierde el orden real[601757]
            //foreach (TblDetalleDocumentos item in objeto.TblDetalleDocumentos.OrderBy(x => x.IntId))
            //{
            //    _detalle.Actualizar(item);
            //}
            Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);

            //Proceso Inventario
            if (procesa_inv)
            {
                Task envio = proceso_admin.ProcesosInventario("procesobtnhgi", objeto); 
            }

            //Proceso que hace ERP
            TotalesDocumento(ref objeto);

            //Cuando el documento ya tiene pago no se vuelve a generar el proceso de cartera
            var valorPagos = Convert.ToDecimal(BdErp_obj.GetSqlTotalDetallePagoDocumentoPos(objeto.IntTransaccion, Convert.ToInt32(objeto.IntDocumento), false, 0));

            if (valorPagos == 0)
            {
                //Proceso Cartera Notas
                Task cartera_nota = proceso_admin.ProcesoReversaCartera(objeto, false);
            }
        }

        /// <summary>
        ///Genera el ajuste del documento cuando se hace el proceso e informe de Toma Fisica
        /// </summary>
        /// <param name="objeto"></param>
        public void AjusteDocumento(TblDocumentos objeto)
        {
            if (objeto == null)
                throw new ApplicationException("No se encontraron datos.");

            Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
            TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);

            if (objeto.TblDetalleDocumentos != null && objeto.TblDetalleDocumentos.Count > 0)
            {

                Ctrl_DocumentosDetalle _detalle = new Ctrl_DocumentosDetalle(autenticacion);
                List<TblDetalleDocumentos> detalles_documento = _detalle.Consultar(objeto.IntTransaccion, objeto.IntDocumento);

                //Se elimina los detalles que tenga el documento para ingresar de nuevo la informacion
                foreach (TblDetalleDocumentos item in detalles_documento)
                {
                    _detalle.Eliminar(item);
                }
            }

            //Proceso Inventario
            Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
            Ctrl_DocumentosDetalle _ctrl = new Ctrl_DocumentosDetalle(autenticacion);

            _ctrl.CreaDetalleDocumentosAjuste(objeto.IntTransaccion, objeto.IntDocumento, objeto.IntBodega, transaccion.IntTipoTransaccion);
            //proceso_admin.InsertarAjusteDetalle(objeto.IntTransaccion, objeto.IntDocumento, objeto.IntBodega, transaccion.IntTipoTransaccion);

            Task envio = proceso_admin.ProcesosInventario("procesobtnhgi", objeto);

            //Proceso happgi
            TotalesDocumento(ref objeto);
        }


        public bool TotalizaDocumentoGastos(string PStrTransaccion, long PIntDocumento, string PstrTercero, string PstrClase, string PstrDocRef, DateTime PDatFecha, DateTime PDatVence, string PstrObservaciones, string PStrParametroDoc, byte PTotalesManual, string PstrSucursal, string PstrCCosto, string PstrSubCCosto, ref decimal PValorPar1, ref decimal PValorPar2, TblDocumentos PDocumento = null)
        {
            string Strsql;
            decimal SubTotal = 0;
            decimal Iva;
            decimal RetFte;
            decimal RetIva;
            decimal RetCree;
            decimal PRetIca;
            decimal Total;
            decimal Neto;
            decimal Base;
            decimal PorValor1;
            decimal PorValor2;
            bool BolAsignaConsecutivo = false;

            try
            {
                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                // Establecer la configuración regional
                Cl_Versiones.EstablecerConfiguracionRegional();

                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                short AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                short PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                string Usuario = autenticacion.App_Usuario;
                int DecimalesValorAdmTot = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).Select(x => x.IntDecimalesAdm).FirstOrDefault();
                TblTransacciones transaccion_info = context.TblTransacciones.Where(x => x.IntEmpresa == EmpresaActual && x.IntIdTransaccion == PStrTransaccion).FirstOrDefault();
                TblDetalleDocumentosGastos detalledoc_gastos_info = context.TblDetalleDocumentosGastos.Where(x => x.IntTransaccion == PStrTransaccion && x.IntDocumento == PIntDocumento && x.IntEmpresa == EmpresaActual).FirstOrDefault();
                int IntReteIcaDetalle = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault().IntReteIcaDetalle;

                Ctrl_DocPagos _ctrl_docpagos = new Ctrl_DocPagos(autenticacion);
                Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(autenticacion);

                if (transaccion_info.IntManConsecutivo == 1 && transaccion_info.IntActualizaConsecutivo == 0)
                {
                    BolAsignaConsecutivo = true;
                }

                // Se capturan los porcentajes del valor 1 y 2 de la transaccion
                PorValor1 = transaccion_info.IntPorValParametro1;
                PorValor2 = transaccion_info.IntPorValParametro2;

                if (PorValor1 != 0)
                    PValorPar1 = Math.Round(SubTotal * PorValor2, DecimalesValorAdmTot);

                if (PorValor2 != 0)
                    PValorPar2 = Math.Round(SubTotal * PorValor2, DecimalesValorAdmTot);

                // Asigna consecutivo cuando es 0
                if (BolAsignaConsecutivo && PIntDocumento == 0)
                    PIntDocumento = _ctrl_funcionesBDErp.GetDocumentoConsecutivo(PStrTransaccion) + 1;

                if (PDocumento != null)
                    PDocumento.IntDocumento = Convert.ToInt32(PIntDocumento);

                //** Inicio Subtotal **//
                byte naturaleza = _ctrl_docpagos.GetTransaccionNaturaleza(PStrTransaccion, true);

                var valorD = (from detalle in context.TblDetalleDocumentosGastos
                              where detalle.IntEmpresa == EmpresaActual
                                    && detalle.IntTransaccion == PStrTransaccion
                                    && detalle.IntDocumento == PIntDocumento
                                    && detalle.IntNaturaleza == 1
                              group detalle by new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento } into grouped
                              select new
                              {
                                  SumaDeIntValor = grouped.Sum(x => x.IntValor)
                              }).FirstOrDefault();

                decimal PintValorD = Math.Round(valorD?.SumaDeIntValor ?? 0, DecimalesValorAdmTot);

                var valorC = (from detalle in context.TblDetalleDocumentosGastos
                              where detalle.IntEmpresa == EmpresaActual
                                    && detalle.IntTransaccion == PStrTransaccion
                                    && detalle.IntDocumento == PIntDocumento
                                    && detalle.IntNaturaleza == 2
                              group detalle by new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento } into grouped
                              select new
                              {
                                  SumaDeIntValor = grouped.Sum(x => x.IntValor)
                              }).FirstOrDefault();

                decimal PintValorC = Math.Round(valorC?.SumaDeIntValor ?? 0, DecimalesValorAdmTot);

                if (naturaleza == 1)
                {
                    SubTotal = Math.Round(PintValorD - PintValorC, DecimalesValorAdmTot);

                }
                else
                {
                    SubTotal = Math.Round(PintValorC - PintValorD, DecimalesValorAdmTot);
                }
                //** Fin Subtotal **//

                //** Inicio Iva **//
                var valorIva = (from detalle in context.TblDetalleDocumentosGastos
                                where detalle.IntEmpresa == EmpresaActual
                                      && detalle.IntTransaccion == PStrTransaccion
                                      && detalle.IntDocumento == PIntDocumento
                                group detalle by new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento } into grouped
                                select new
                                {
                                    IntValor = grouped.Sum(x => x.IntVrIva)
                                }).FirstOrDefault();

                Iva = Math.Round(valorIva?.IntValor ?? 0, DecimalesValorAdmTot);
                //** Fin Iva**//

                //** Inicio RetFte **//
                var valorRetFte = (from detalle in context.TblDetalleDocumentosGastos
                                   where detalle.IntEmpresa == EmpresaActual
                                         && detalle.IntTransaccion == PStrTransaccion
                                         && detalle.IntDocumento == PIntDocumento
                                   group detalle by new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento } into grouped
                                   select new
                                   {
                                       IntValor = grouped.Sum(x => x.IntVrRet)
                                   }).FirstOrDefault();

                RetFte = Math.Round(valorRetFte?.IntValor ?? 0, DecimalesValorAdmTot);
                //** Fin RetFte**//

                //** Inicio RetIva **//
                var valorRetIva = (from detalle in context.TblDetalleDocumentosGastos
                                   where detalle.IntEmpresa == EmpresaActual
                                         && detalle.IntTransaccion == PStrTransaccion
                                         && detalle.IntDocumento == PIntDocumento
                                   group detalle by new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento } into grouped
                                   select new
                                   {
                                       IntValor = grouped.Sum(x => x.IntVrRIva)
                                   }).FirstOrDefault();

                RetIva = Math.Round(valorRetIva?.IntValor ?? 0, DecimalesValorAdmTot);
                //** Fin RetIva**//

                //** Inicio BaseCalc **//
                List<TblDetalleDocumentosGastos> datos_p = (from detalle in context.TblDetalleDocumentosGastos
                                                            where detalle.IntEmpresa == EmpresaActual
                                                                  && detalle.IntTransaccion == PStrTransaccion
                                                                  && detalle.IntDocumento == PIntDocumento
                                                                  && detalle.IntTRet != "0"
                                                            select detalle).ToList();

                Base = Math.Round(datos_p.Sum(x => x.IntValor), DecimalesValorAdmTot);
                //** Fin BaseCalc**//

                RetCree = _ctrl_funcionesBDErp.GetRetencionCree(PStrTransaccion, PIntDocumento, 1, "", Base, 0, PstrTercero);
                RetCree = Math.Round(RetCree, DecimalesValorAdmTot);

                if (IntReteIcaDetalle == 1)
                {
                    var query = from detalle in context.TblDetalleDocumentosGastos
                                where detalle.IntEmpresa == EmpresaActual
                                      && detalle.IntTransaccion == PStrTransaccion
                                      && detalle.IntDocumento == PIntDocumento
                                group detalle by new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento } into grouped
                                select new
                                {
                                    IntValor = grouped.Sum(x => x.IntVrRIca)
                                };

                    PRetIca = query.FirstOrDefault().IntValor;
                }
                else
                {
                    PRetIca = _ctrl_funcionesBDErp.GetRetenciondeIca(PStrTransaccion, PIntDocumento, SubTotal, PTotalesManual, PstrSucursal, PstrTercero);
                }

                PRetIca = Math.Round(PRetIca, DecimalesValorAdmTot);

                Strsql = "Insert into TblDocumentos(IntEmpresa,IntTransaccion,IntDocumento,IntAno,IntPeriodo, IntAnoCartera, IntPeriodoCartera,DatFecha,StrTercero,StrParametroDoc,StrUsuarioGra)" + Environment.NewLine;
                Strsql += "Select " + EmpresaActual + Environment.NewLine;
                Strsql += ",'" + PStrTransaccion + "'" + Environment.NewLine;
                Strsql += "," + PIntDocumento + Environment.NewLine;
                Strsql += "," + AgnoActual + Environment.NewLine;
                Strsql += "," + PeriodoActual + Environment.NewLine;
                Strsql += "," + AgnoActual + Environment.NewLine;
                Strsql += "," + PeriodoActual + Environment.NewLine;
                Strsql += ",'" + PDatFecha + "'" + Environment.NewLine + Environment.NewLine;
                Strsql += ",'" + PstrTercero + "'" + Environment.NewLine;
                Strsql += ",'" + PStrParametroDoc + "'" + Environment.NewLine;
                Strsql += ",'" + Usuario + "'" + Environment.NewLine;


                try
                {
                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
                catch (Exception)
                {
                }

                // Cálculos de Totales
                Total = SubTotal + Iva;
                if (transaccion_info.IntSumValaTotal == 1)
                    Total += PValorPar1 + PValorPar2;

                Neto = Total;

                TblTerceros tercero_info = context.TblTerceros.Where(x => x.StrIdTercero == PstrTercero).FirstOrDefault();

                short PIntTerceroReg = tercero_info.IntRegimen;
                bool PIntTerceroRes07 = Convert.ToBoolean(tercero_info.IntResp07);
                bool PIntTerceroRes09 = Convert.ToBoolean(tercero_info.IntResp09);
                bool PIntTerceroGC = Convert.ToBoolean(tercero_info.IntGranContribuyente);
                bool PintTerceroAR = Convert.ToBoolean(tercero_info.IntAutoRetenedor);

                var RetRegimen = (from regimen in context.TblRetRegimen
                                  where regimen.IntEmpresa == EmpresaActual
                                        && regimen.IntTransaccion == PStrTransaccion
                                        && regimen.IntTerceroReg == PIntTerceroReg
                                        && regimen.IntTerceroResp07 == PIntTerceroRes07
                                        && regimen.IntTerceroResp09 == PIntTerceroRes09
                                        && regimen.IntTerceroGranC == PIntTerceroGC
                                        && regimen.IntTerceroAutoR == PintTerceroAR
                                  select regimen).FirstOrDefault();


                if (RetRegimen != null)
                {
                    if (RetRegimen.IntRestaRetFte.Value)
                        Neto -= RetFte;

                    if (RetRegimen.IntRestaRetIva.Value)
                        Neto -= RetIva;

                    if (RetRegimen.IntRestaRetIca.Value)
                        Neto -= PRetIca;
                }

                Strsql = "update TblDocumentos" + Environment.NewLine;
                Strsql += "Set IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += ",IntPeriodo = " + PeriodoActual + Environment.NewLine;
                Strsql += ",IntAnoCartera = " + AgnoActual + Environment.NewLine;
                Strsql += ",IntPeriodoCartera = " + PeriodoActual + Environment.NewLine;

                Strsql += ",StrTercero = '" + PstrTercero + "'" + Environment.NewLine;
                Strsql += ",DatFecha = '" + PDatFecha + "'" + Environment.NewLine;
                Strsql += ",DatVencimiento = '" + PDatVence + "'" + Environment.NewLine;
                Strsql += ",IntDocRef = '" + PstrDocRef + "'" + Environment.NewLine;
                Strsql += ",StrParametroDoc = '" + PStrParametroDoc + "'" + Environment.NewLine;
                Strsql += ",StrSucursal = '" + PstrSucursal + "'" + Environment.NewLine;
                Strsql += ",StrCCosto = '" + PstrCCosto + "'" + Environment.NewLine;
                Strsql += ",StrSubCCosto = '" + PstrSubCCosto + "'" + Environment.NewLine;

                Strsql += ",StrClase = '" + PstrClase + "'" + Environment.NewLine;
                Strsql += ",IntValor = " + SubTotal + Environment.NewLine;
                Strsql += ",IntSubTotal = " + SubTotal + Environment.NewLine;
                Strsql += ",IntIva = " + Iva + Environment.NewLine;
                Strsql += ",IntTotal = " + Total + Environment.NewLine;
                Strsql += ",IntRetFte = " + RetFte + Environment.NewLine;
                Strsql += ",IntRetIva = " + RetIva + Environment.NewLine;
                Strsql += ",IntRetIca = " + PRetIca + Environment.NewLine;
                Strsql += ",IntRetCree = " + RetCree + Environment.NewLine;
                Strsql += ",IntNeto = " + Neto + Environment.NewLine;
                Strsql += ",IntValorPar1 = " + PValorPar1 + Environment.NewLine;
                Strsql += ",IntValorPar2 = " + PValorPar2 + Environment.NewLine;
                Strsql += ",IntOtrosCobros = " + Base + Environment.NewLine;
                Strsql += ",StrObservaciones = '" + PstrObservaciones + "'" + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And IntTransaccion = '" + PStrTransaccion + "'" + Environment.NewLine;
                Strsql += "And IntDocumento = " + PIntDocumento + Environment.NewLine;

                try
                {
                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
                catch (Exception)
                {
                }

                return true;
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }
        /// <summary>
        /// Calcula los puntos asociados a un documento según los productos del detalle.
        /// </summary>
        /// <param name="Ptransaccion"> Objeto de tipo <c>TblTransacciones</c> que representa la transacción actual.</param>
        /// <param name="Pdocumento"> Objeto de tipo <c>TblDocumentos</c> que representa el documento al cual se le calcularan los puntos.</param>
        /// <param name="detalles">Lista de objetos <c>TblDetalleDocumentos</c> que contienen la información de los productos incluidos en el documento. </param>
        /// <returns>
        /// Retorna el total de puntos calculados como un <c>decimal</c>. El valor puede ser positivo (acumulación) o negativo (descuento), dependiendo del tipo de manejo configurado en la transacción.
        /// </returns>
        /// <remarks>
        /// El cálculo de puntos se basa en una parametrización definida por producto y otros valores internos del sistema.
        /// También se actualiza el campo <c>DatVencimientoPuntos</c> del documento en la base de datos, y se registra la actualización del periodo de puntos correspondiente al tercero.
        /// </remarks>
        public decimal CalcularPuntos(TblTransacciones Ptransaccion, TblDocumentos Pdocumento, List<TblDetalleDocumentos> detalles)
        {
            double cantidadPuntos = 0;
            double valorXPuntos = 0;
            double puntos;
            double IntBase;
            double valorTotal;
            int tipoCalculo;
            decimal acumuladoPuntos = 0;
            DateTime fechaVence;
            string StrSql;

            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Cl_FuncionesBDErp _ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
            Ctrl_DocumentosPago _ctrl_pago = new Ctrl_DocumentosPago(autenticacion);

            DataTable dtPuntos = new DataTable();

            if (detalles.Count > 0)
            {
                for (int j = 0; j < detalles.Count; j++)
                {
                    //Configuración de puntos por producto
                    dtPuntos = _ctrl_erp.GetPuntosXProducto(detalles[j].StrProducto, Ptransaccion.IntIdTransaccion);

                    if (dtPuntos.Rows.Count > 0)
                    {
                        cantidadPuntos = Convert.ToDouble(dtPuntos.Rows[0]["Puntos"]);
                        valorXPuntos = Convert.ToDouble(dtPuntos.Rows[0]["Valor"]);
                    }

                    valorTotal = Convert.ToDouble(detalles[j].IntValorTotal - detalles[j].IntValorDescuento + detalles[j].IntValorIva);

                    // Obtiene los puntos según la parametrización
                    try
                    {
                        puntos = _ctrl_erp.GetPuntosProductoCampo(1, valorTotal, Convert.ToDouble(detalles[j].IntCantidad), detalles[j].StrProducto);
                        if (puntos == 0)
                        {
                            puntos = _ctrl_erp.GetPuntosProductoCampo(2, valorTotal, Convert.ToDouble(detalles[j].IntCantidad), detalles[j].StrProducto);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new ApplicationException(ex.Message, ex.InnerException);
                    }

                    if (puntos > 0)
                    {
                        // Obtiene el valor base para el cálculo de los puntos
                        IntBase = valorXPuntos;
                        tipoCalculo = (IntBase == 0) ? 2 : 1;

                        switch (tipoCalculo)
                        {
                            case 1:
                                puntos = (valorTotal * puntos) / IntBase;
                                break;
                            default:
                                if (cantidadPuntos == 0)
                                {
                                    puntos = 0;
                                }
                                else
                                {
                                    puntos = (Convert.ToDouble(detalles[j].IntCantidad) * puntos) / cantidadPuntos;
                                }
                                break;
                        }

                        puntos = Math.Round(puntos, 0, MidpointRounding.AwayFromZero);
                        acumuladoPuntos += Convert.ToDecimal(puntos);
                    }
                }

                fechaVence = Convert.ToDateTime(Ptransaccion.DatVencePuntos);

                StrSql = "UPDATE TblDocumentos " + Environment.NewLine;
                StrSql += "SET DatVencimientoPuntos = '" + fechaVence.ToString("yyyy-MM-dd") + "'" + Environment.NewLine;
                StrSql += "WHERE IntTransaccion = '" + Ptransaccion.IntIdTransaccion + "' " + Environment.NewLine;
                StrSql += "And Intempresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + " " + Environment.NewLine;
                StrSql += "And IntDocumento = " + Pdocumento.IntDocumento;

                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);

                // Obtiene los acumulados por forma de pago
                StrSql = "SELECT * FROM TblDocumentosPago" + Environment.NewLine;
                StrSql += "WHERE IntEmpresa = '" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + "'" + Environment.NewLine;
                StrSql += "AND IntTransaccion = '" + Ptransaccion.IntIdTransaccion + "' " + Environment.NewLine;
                StrSql += "AND IntDocumento = " + Pdocumento.IntDocumento + Environment.NewLine;
                StrSql += "AND IntForPago IN (SELECT IntFormaPago FROM TblPuntosXFPago WHERE IntTipo = 0)";

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];

                Converter converter = new Converter();
                List<TblDocumentosPago> lista_pago = converter.ConvertDataTableToList<TblDocumentosPago>(dt);

                decimal acumulado_pagos = _ctrl_pago.CalcularPuntosFpagoList(lista_pago, Ptransaccion.IntIdTransaccion, Pdocumento.IntDocumento);

                acumuladoPuntos += acumulado_pagos;

                _ctrl_erp.ActualizaPuntosPeriodo(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, Pdocumento.StrTercero);

                if (Ptransaccion.IntManejaPuntos == 1) // Suma puntos
                {
                    return acumuladoPuntos;
                }
                else if (Ptransaccion.IntManejaPuntos == 2) // Resta puntos
                {
                    return (acumuladoPuntos * -1);
                }
            }

            return 0;

        }

        #endregion

        #region Causaciones
        /// <summary>
        /// Crear Documento de Causacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDocumentos InsertarCausacion(TblDocumentos objeto)
        {
            TblDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);

                TblDocumentos documento = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);
                if (documento != null)
                {
                    if (documento.IntDocumento > 0)
                    {
                        throw new ApplicationException("Documento ya Existe.");
                    }
                }

                objeto.DatVencimientoPuntos = (objeto.DatVencimientoPuntos == DateTime.MinValue) ? DateTime.Now : objeto.DatVencimientoPuntos;

                objeto = Convertir(objeto);

                //Si la transaccion maneja cartera, entonces el documento tiene que estar en 1
                objeto.IntCartera = transaccion.IntDefaultCartera;

                if (Validaciones_documento(objeto, objeto.IntTransaccion, 0, 1) == true)
                {
                    objeto_retorno = this.Add(objeto);
                }

                ////Proceso que hace ERP
                try
                {
                    decimal valor1 = 0;
                    decimal valor2 = 0;
                    //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                    //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                    //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                    //FworkHgi.Cl_FuncionesBD.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", documento.IntTotalesManual, documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null, ref obj_variables_globales);

                    TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", Convert.ToByte(documento.IntTotalesManual), documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null);

                    //Consultamos nuevamente el documento despues de calcular los valores
                    documento = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);
                }
                catch (Exception)
                {

                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.MensajeAdicional, e.Excepcion.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", mensaje_adicional, e.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        public TblDocumentos ActualizarCausacion(TblDocumentos objeto)
        {

            TblDocumentos objeto_bd = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_bd = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validaciones_documento(objeto, objeto.IntTransaccion, 1, 1) == true)
                {
                    HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(autenticacion);
                    TblTransacciones transaccion = _transaccion.Consultar(objeto.IntTransaccion);
                    objeto_bd.IntCartera = transaccion.IntDefaultCartera;

                    objeto_bd.StrTercero = objeto.StrTercero;
                    //objeto_bd.IntTranAux = objeto.IntTranAux;
                    objeto_bd.IntDocRef = objeto.IntDocRef;
                    objeto_bd.DatFecha = objeto.DatFecha;
                    objeto_bd.DatVencimiento = objeto.DatVencimiento;
                    //objeto_bd.StrPlazo = objeto.StrPlazo;
                    //objeto_bd.StrFormaDePagoDian = objeto.StrFormaDePagoDian;
                    //objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
                    //objeto_bd.StrMoneda = objeto.StrMoneda;
                    //objeto_bd.IntConceptoNotasDian = objeto.IntConceptoNotasDian;
                    //objeto_bd.StrConceptoDocAdicional = (objeto.StrConceptoDocAdicional == "") ? "0" : objeto.StrConceptoDocAdicional;
                    //objeto_bd.DatFecha1 = objeto.DatFecha1;
                    //objeto_bd.DatFecha2 = objeto.DatFecha2;
                    //objeto_bd.DatFecha3 = objeto.DatFecha3;
                    //objeto_bd.DatFecha4 = objeto.DatFecha4;
                    objeto_bd.StrObservaciones = objeto.StrObservaciones;
                    objeto_bd.intPorIntereses = objeto.intPorIntereses;
                    //objeto_bd.IntVrImpuesto1 = objeto.IntVrImpuesto1;
                    //objeto_bd.StrReferencia1 = objeto.StrReferencia1;
                    //objeto_bd.IntBodega = objeto.IntBodega;
                    //objeto_bd.IntBodegaDes = objeto.IntBodegaDes;
                    //objeto_bd.IntPedido = objeto.IntPedido;

                    //objeto_bd.IntAnoCartera = (objeto_bd.IntAnoCartera == 0 && objeto_bd.IntAno != 0) ? objeto_bd.IntAno : objeto_bd.IntAnoCartera;
                    //objeto_bd.IntPeriodoCartera = (objeto_bd.IntPeriodoCartera == 1 && objeto_bd.IntPeriodo != 0) ? objeto_bd.IntPeriodo : objeto_bd.IntPeriodoCartera;
                    objeto_bd.StrSucursal = objeto.StrSucursal;
                    objeto_bd.StrCCosto = objeto.StrCCosto;
                    objeto_bd.StrSubCCosto = objeto.StrSubCCosto;
                    //objeto_bd.IntRetFte = (objeto.IntRetFte > 0 && objeto.IntTotalesManual == 1) ? objeto.IntRetFte : 0;
                    //objeto_bd.IntRetIva = (objeto.IntRetIva > 0 && objeto.IntTotalesManual == 1) ? objeto.IntRetIva : 0;
                    //objeto_bd.IntTotalesManual = objeto.IntTotalesManual;
                    //objeto_bd.StrDVendedor = objeto.StrDVendedor;

                    objeto_bd = this.Edit(objeto_bd);

                }

                try
                {
                    //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                    //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                    //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                    decimal valor1 = 0;
                    decimal valor2 = 0;
                    //FworkHgi.Cl_FuncionesBD.TotalizaDocumentoGastos(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrTercero, objeto.StrClase, objeto.IntDocRef, objeto.DatFecha, objeto.DatVencimiento, objeto.StrObservaciones, "0", objeto.IntTotalesManual, objeto.StrSucursal, objeto.StrCCosto, objeto.StrSubCCosto, ref valor1, ref valor2, null, ref obj_variables_globales);
                    TotalizaDocumentoGastos(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrTercero, objeto.StrClase, objeto.IntDocRef, objeto.DatFecha, objeto.DatVencimiento, objeto.StrObservaciones, "0", Convert.ToByte(objeto.IntTotalesManual), objeto.StrSucursal, objeto.StrCCosto, objeto.StrSubCCosto, ref valor1, ref valor2, null);

                }
                catch (Exception)
                {

                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Excepcion.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Excepcion.Message;
				}*/

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", mensaje_adicional, e.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
            objeto_bd = ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);
            return objeto_bd;
        }
        #endregion

        #region WMS
        public DataTable ObtenerPedidosPendientesParaDescargar(ObjFiltrosPedidosHappgi obj)
        {

            string sql = string.Format(@"SELECT CONVERT(bit, 0 ) as Autorizar
                                                                ,TblPedidos.IntTransaccion as Transaccion
                                                                , TblPedidos.IntDocumento as Documento
                                                                , TblVendedores.StrNombre as Vendedor
					                                            , TblPedidos.Strtercero as  Proveedor
					                                            ,TblTerceros.StrNombre as Nombre
                                                                ,TblPedidos.DatFecha Fecha
                                                                ,TblPedidos.DatVence Vence
                                                                ,max(doc.IntTotal) as VrDocumento
					                                            ,Tr.IntTransaccionPedido
                                                                ,doc.StrParametroDoc
                                                                FROM QrySaldoPedidos TblPedidos
                                                                INNER JOIN tblterceros On  TblPedidos.StrTercero = TblTerceros.StrIdTercero
                                                                INNER JOIN TblDocumentos doc ON TblPedidos.intEmpresa = doc.IntEmpresa and TblPedidos.IntTransaccion = doc.IntTransaccion
													            and TblPedidos.IntDocumento = doc.IntDocumento
                                                                INNER JOIN TblTransacciones Tr ON doc.IntEmpresa = Tr.IntEmpresa and doc.IntTransaccion = Tr.IntIdTransaccion 
                                                                INNER JOIN TblVendedores on TblVendedores.StrIdvendedor = doc.StrDVendedor
					                                            WHERE TblPedidos.IntEmpresa = {0}
					                                             and TblPedidos.IntAno = {1}
					                                             and TblPedidos.IntPeriodo = {2}
					                                             and Tr.IntIdTransaccion in  (select IntTransaccionPedido from TblTransacciones where IntIdTransaccion='{3}')
					                                             And IntSaldoFinal > 0
					                                             And doc.IntGestion= {4}
					                                             group by TblPedidos.IntTransaccion  
			                                            , TblPedidos.IntDocumento 
			                                            , TblPedidos.Strtercero 
			                                            ,TblTerceros.StrNombre 
			                                            ,TblPedidos.DatFecha
			                                            ,TblPedidos.DatVence
                                                        , TblVendedores.StrNombre
			                                            ,Tr.IntTransaccionPedido
                                                        ,doc.StrParametroDoc", autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, obj.transaccion, obj.proceso);

            DataTable dt = new DataTable();

            SqlDataAdapter da = new SqlDataAdapter(sql, context.Database.Connection.ConnectionString);
            da.Fill(dt);

            return dt;

        }

        /// <summary>
        /// Esta  la  consulta que Obtiene documentos en la gestion de  terceros
        /// </summary>
        /// <param name="codigo_transaccion"></param>
        /// <returns></returns>
        public List<TblDocumentos> ConsultarDocumentosGTercero(string codigo_Tercero, short factura)
        {
            try
            {
                List<TblDocumentos> datos;

                datos = (from item in context.TblDocumentos
                         join transaccion in context.TblTransacciones
                                     on new { item.IntEmpresa, IntTransaccion = item.IntTransaccion }
                                     equals new { transaccion.IntEmpresa, IntTransaccion = transaccion.IntIdTransaccion }
                         where item.StrTercero.Equals(codigo_Tercero)
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && ((factura == 1) ? transaccion.IntFactura == 1 : item.IntTransaccion != null)
                         orderby item.DatFecha descending
                         select item).ToList();

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public class ObjFiltrosPedidosHappgi
        {
            public string transaccion { get; set; }
            public string bodega { get; set; }
            public string parametrodoc1 { get; set; }
            public string tercero { get; set; }
            public int proceso { get; set; }
        }

        #endregion

        #region Pedidos

        public void Pedido_Compartido_KeyDown(bool CboPedido_ReadOnly, string TransaccionG_IntTransaccionPedido, long Pedido, string KeyCode, short TransaccionG_IntTipoPedido, string Transaccion, int Documento, string Tercero, bool TransaccionFacturaE, string Bodega)
        {
            try
            {
                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
                Cl_FuncionesDocErp ctrl_func_doc = new Cl_FuncionesDocErp(autenticacion);

                bool ValidacionDocumento = false;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int IdAplicativo = autenticacion.App_Codigo;

                TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                bool PedidosSoloTercero = Convert.ToBoolean(datos_empresa.IntPedidosSoloTercero);

                if (CboPedido_ReadOnly == false)
                {
                    TblTransacciones TransaccionG = context.TblTransacciones.Where(t => t.IntEmpresa == EmpresaActual && t.IntIdTransaccion == Transaccion).FirstOrDefault();
                    TblDocumentos DocumentoG = context.TblDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion == Transaccion && t.IntDocumento == Documento).FirstOrDefault();

                    //AMTRTblTercero.TxtClave.Text = Tercero;
                    //AMTRTblTransaccion.TxtClave.Text = Transaccion;
                    //AMTRCboPedido.Text = Pedido;
                    //AMTRTblBodega.TxtClave.Text = Bodega;
                    //AMTRTxtDocumento.Text = Documento;

                    // se valida si el documento ya fue sincronizado a la Dian
                    if (ctrl_erp.ValidaModificarDocumento(Transaccion, Documento))
                    {
                        switch (KeyCode)
                        {
                            case "119":
                                {

                                    // Valida si la transaccion de pedidos tiene el parametro de gestion
                                    if (TransaccionG.IntGestionPedidos == 1)
                                    {
                                        // se valida si el pedido tiene gestion en 1, esta activo el parametro de gestion y el tipo de pedido es descarga o cancelacion.
                                        // para poder descargar el pedido.
                                        if (ValidarPedido(TransaccionG_IntTransaccionPedido, Pedido) == 1 & (TransaccionG_IntTipoPedido == 3 | TransaccionG_IntTipoPedido == 2))
                                            ValidacionDocumento = true;
                                        else
                                            throw new ApplicationException("El Pedido aun no ha sido gestionado");
                                    }
                                    else
                                        ValidacionDocumento = true;

                                    if (ValidacionDocumento == true)
                                    {
                                        // se valida si el parametro esta activo que controla descargar pedidos por tercero.
                                        if (PedidosSoloTercero)
                                        {
                                            // Se valida que el tercero del pedido sea igual al tercero de documento
                                            if (DocumentoG.StrTercero == Tercero)
                                            {
                                                CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 0, Pedido, Tercero, Bodega);

                                                // asigna el valor 1 en el campo impresiones de la transacción de pedidos
                                                DocumentoG.Impresiones = DocumentoG.Impresiones + 1;
                                                Actualizar(DocumentoG);
                                            }
                                            else
                                                throw new ApplicationException("El Pedido no pertenece al tercero.");
                                        }
                                        else
                                        {
                                            CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 0, Pedido, Tercero, Bodega);
                                            // asigna el valor 1 en el campo impresiones de la transacción de pedidos

                                            DocumentoG.Impresiones = DocumentoG.Impresiones + 1;
                                            Actualizar(DocumentoG);

                                            // actualiza los valores del detalle con el recalculo segun la paramatrizacion de la transaccion
                                            if (TransaccionFacturaE)
                                            {
                                            }
                                            // se valida si es happgi para que no realice este proceso
                                            /*AMTR if (IdAplicativo != 23)
												CtrlForma.LeerDetalle(Transaccion, Documento, true);*/
                                        }
                                    }

                                    break;
                                }

                                //case object _ when Keys.F9:
                                //	             {
                                //		CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 1, Pedido, Tercero,Bodega);
                                //		// se valida si es happgi para que no realice este proceso
                                //		/*AMTRif (IdAplicativo != 23)
                                //			CtrlForma.LeerDetalle(Transaccion, Documento, true);*/
                                //		break;
                                //	}

                                //case object _ when Keys.F10:
                                //	             {
                                //		CargarDetallePedido(Transaccion, Documento, TransaccionG_IntTransaccionPedido, 2, Pedido, Tercero, Bodega);
                                //		// se valida si es happgi para que no realice este proceso
                                //		/*AMTRifif (IdAplicativo != 23)
                                //			CtrlForma.LeerDetalle(Transaccion, Documento, true);*/
                                //		break;
                                //	}

                                //case object _ when Keys.F11:
                                //	             {
                                //		ActualizarDocumentoPedidoDetalle();
                                //		// se valida si es happgi para que no realice este proceso
                                //		/*AMTRif (IdAplicativo != 23)
                                //			CtrlForma.LeerDetalle(Transaccion, Documento, true);*/
                                //		break;
                                //	}
                        }
                    }
                    else if (IdAplicativo != 23)
                        throw new ApplicationException("El documento ya fue sincronizado a la DIAN");
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public short ValidarPedido(string BTransaccion, long BDocumento)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                short resultado = 0;
                int J;
                J = 0;

                TblDocumentos datos_documento = context.TblDocumentos.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntTransaccion == BTransaccion && t.IntDocumento == BDocumento).FirstOrDefault();

                if (datos_documento != null)
                {
                    try
                    {
                        resultado = datos_documento.IntGestion;
                    }
                    catch (Exception ex)
                    {
                        resultado = 0;
                    }
                }

                return resultado;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        private void CargarDetallePedido(string PTransaccion, long PDocumento, string PTransaccionPed, byte PTipo, long Pedido, string Tercero, string Bodega)
        {
            long PStrPedido;
            byte PintTotalizaPedido1;
            string PrStrTercero;
            string StrProducto;
            string StrLote;
            string StrTalla;
            string StrColor;
            string StrLoteInv;
            string StrTallaInv;
            string StrColorInv;
            string StrBodega;
            string StrBodegaInv = "0";
            decimal PrIntCantidad;
            decimal PrIntvalorU;
            double PrPorDescuento;
            // Dim Registro As Integer
            decimal PrStrSerie;
            decimal PrStrSerie1;
            decimal PrStrSerie2;
            decimal PrStrSerie3;
            decimal IntFactor;
            DateTime PDatFecha1;
            DateTime PDatFecha2;
            // Dim PDatFecha1 As Nullable(Of DateTime)
            // Dim PDatFecha2 As Nullable(Of DateTime)
            bool PbolInserta;
            string a = "";
            string PstrTransaccion;
            long PintDocumento;
            string PstrSucursal;
            string PstrCCosto;
            string PstrSubCCosto;
            string PstrSucursalDet;
            string PstrCCostoDet;
            string PstrSubCCostoDet;
            decimal PintSaldo;
            string Vinculado;
            string StrVendedor;
            string StrDescripcion1;
            string StrSql;
            string Msg = "";
            string StrMonedaProd;
            string StrUnidad;
            decimal IntCantidadInv;
            bool PbolProductoGratis;
            double PintBase;
            decimal IntVrCosto = 0;
            string StrUbicacion;

            Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
            Cl_FuncionesDocErp ctrl_func_doc = new Cl_FuncionesDocErp(autenticacion);

            try
            {
                string BProducto;
                BProducto = "";
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int IdAplicativo = autenticacion.App_Codigo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;

                TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                TblTransacciones TransaccionG = context.TblTransacciones.Where(t => t.IntEmpresa == EmpresaActual && t.IntIdTransaccion == PTransaccion).FirstOrDefault();
                TblDocumentos DocumentoG = context.TblDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion == PTransaccion && t.IntDocumento == PDocumento).FirstOrDefault();

                short PedidoXLote = datos_empresa.IntPedidosXLote;
                short PedidoParcial = datos_empresa.IntPedidoParcial;
                short PedidoXColor = datos_empresa.IntPedidosXColor;
                short PedidoXTalla = datos_empresa.IntPedidosXTalla;
                short PedidoXSerie1 = datos_empresa.IntPedidosXSerie1;
                short PedidoXSerie = datos_empresa.IntPedidosXSerie;
                short PedidoXVinculado = datos_empresa.IntPedidosXVinculado;
                int IntKardexAutomatico = datos_empresa.IntKardexAut;
                short PedidoSoloSaldo = datos_empresa.IntPedidosSoloSaldo;
                short PedidoXBodega = datos_empresa.IntPedidosXBodega;
                DateTime FechaNula = new DateTime(1900, 01, 01);
                short PedidoCargaCeros = datos_empresa.IntPedidoCargaCeros;

                // PintTotalizaPedido1 = Cl_FuncionesBD.GetEmpresaCampoByte("IntTotalizaPedido")
                PintTotalizaPedido1 = 1;

                // Se pode id a los pedidos para poner el orden
                // Validación del control de Periodo
                if (TransaccionG.IntControlPeriodo == 1)
                {
                    // Actualiza los pedidos
                    int i;
                    DateTime FechaFinal;

                    TblDocumentos DocumentoP = context.TblDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion == PTransaccionPed && t.IntDocumento == Pedido).FirstOrDefault();
                    FechaFinal = DocumentoP.DatFecha;

                    var mes = int.Parse(FechaFinal.Month.ToString("D2")) - 1;

                    for (i = mes; i <= PeriodoActual; i++)
                    {
                        ctrl_erp.GeneraSaldosPedido("0", AgnoActual, i, 0, 0, true);
                    }
                }

                PStrPedido = Pedido;
                StrSql = "SELECT TblSaldoPedidos.IntTransaccion as Transaccion" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrTercero as TerceroEnca" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrProducto as Producto" + Environment.NewLine;
                // StrSql += ",TblDetalleDocumentos.IntId as IntId" & vbCrLf

                if (PedidoXLote == 1)
                    StrSql += ",TblSaldoPedidos.StrLote As Lote" + Environment.NewLine;
                else
                    StrSql += ", TblDetalleDocumentos.StrLote as Lote" + Environment.NewLine;

                StrSql += ",TblSaldoPedidos.StrTalla As Talla" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrColor As Color" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrUbicacion as Ubicacion" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntValor As Valor" + Environment.NewLine;
                // StrSql += ",Sum(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf

                // Se agrega para que cuando se descargue pedidos desde Happgi o WMS Happgi, la cantidad que se inserte sea la de IntCantidadDoc del detalle
                /* AMTR if (IsNothing(obj_variables_globales))
					StrSql += ",(TblSaldoPedidos.IntSaldoFinal) As Saldo" + Environment.NewLine;
				else*/
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc As Saldo" + Environment.NewLine;

                StrSql += ",TblDetalleDocumentos.IntPorDescuento As PorDescuento" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrSerie As Serie" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntDocumento As Documento" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntBodega As Bodega" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrVinculado As Vinculado" + Environment.NewLine;
                // StrSql += ",TblSaldoPedidos.StrDVendedor As Vendedor" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrVendedor As Vendedor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrTercero As Tercero" + Environment.NewLine;

                if (PedidoXSerie1 == 1)
                    StrSql += ",TblDetalleDocumentos.StrSerie1 As Serie1" + Environment.NewLine;

                /*AMTR if (CtrlForma.MbytManejaSerie2 == 1)
					StrSql += ",TblDetalleDocumentos.StrSerie2 As Serie2" + Environment.NewLine;

				if (CtrlForma.MbytManejaSerie3 == 1)
					StrSql += ",TblDetalleDocumentos.StrSerie3 As Serie3" + Environment.NewLine;*/

                StrSql += ",TblDetalleDocumentos.IntFactor As Factor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha1 As Fecha1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha2 As Fecha2" + Environment.NewLine;

                StrSql += ",min(TblDetalleDocumentos.IntId) As IntId" + Environment.NewLine;
                // StrSql += ",isnull(TblDetalleDocumentos.StrDescripcion1,'') as Descripcion1" & vbCrLf
                StrSql += ",Min(TblDetalleDocumentos.StrDescripcion1) as Descripcion1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSucursal as Sucursal" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrCCosto as CCosto" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSubCCosto as SubCCosto" + Environment.NewLine;

                StrSql += ",TblDetalleDocumentos.IntGratis as Gratis" + Environment.NewLine;
                StrSql += ",SUM (TblDetalleDocumentos.IntVlrBaseImpto) as VlrBaseImpto" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos. StrUnidad as Unidad " + Environment.NewLine;

                StrSql += "From QrySaldoPedidos As TblSaldoPedidos" + Environment.NewLine;
                StrSql += "Left Join TblDetalleDocumentos On TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDetalleDocumentos.IntDocumento And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" + Environment.NewLine;

                if (PedidoXSerie == 1)
                    StrSql += "And TblSaldoPedidos.StrSerie = TblDetalleDocumentos.StrSerie" + Environment.NewLine;

                if (PedidoXLote == 1)
                    StrSql += "And TblSaldoPedidos.Strlote = TblDetalleDocumentos.StrLote" + Environment.NewLine;

                if (PedidoXColor == 1)
                    StrSql += "And TblSaldoPedidos.StrColor = TblDetalleDocumentos.StrColor" + Environment.NewLine;

                if (PedidoXTalla == 1)
                    StrSql += "And TblSaldoPedidos.StrTalla = TblDetalleDocumentos.StrTalla" + Environment.NewLine;

                if (PedidoXVinculado == 1)
                    StrSql += "And TblSaldoPedidos.StrVinculado = TblDetalleDocumentos.StrVinculado" + Environment.NewLine;

                StrSql += "Where TblSaldoPedidos.IntEmpresa = " + EmpresaActual + Environment.NewLine;

                switch (PTipo)
                {
                    case 0:
                        {
                            StrSql += "And TblSaldoPedidos.IntDocumento = " + System.Convert.ToString(Pedido) + Environment.NewLine;
                            break;
                        }
                    case 1:
                        {
                            StrSql += "And TblSaldoPedidos.StrTercero = '" + Tercero + "'" + Environment.NewLine;
                            break;
                        }
                    case 2:
                        {
                            StrSql += "And TblSaldoPedidos.StrTercero = '" + Tercero + "'" + Environment.NewLine;
                            StrSql += "And TblSaldoPedidos.StrProducto = '" + BProducto + "'" + Environment.NewLine;
                            break;
                        }
                }

                StrSql += "And TblSaldoPedidos.IntTransaccion = '" + PTransaccionPed + "'" + Environment.NewLine;

                if (PedidoCargaCeros == 1)
                    StrSql += "And (TblSaldoPedidos.IntSaldoFinal > 0 or (TblSaldoPedidos.IntSaldoFinal = 0 and TblSaldoPedidos.IntSaldoAnterior = 0))" + Environment.NewLine;
                else
                    StrSql += "And TblSaldoPedidos.IntSaldoFinal > 0 " + Environment.NewLine;

                StrSql += "And TblSaldoPedidos.IntAno = " + AgnoActual + Environment.NewLine;
                StrSql += "And TblSaldoPedidos.Intperiodo = " + PeriodoActual + Environment.NewLine;
                StrSql += "GROUP BY TblSaldoPedidos.IntTransaccion" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrTercero" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrProducto" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrLote" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrTalla" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrColor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrUbicacion" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntValor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntPorDescuento" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrSerie" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntDocumento" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntBodega" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.StrVinculado" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc" + Environment.NewLine;
                StrSql += ",TblSaldoPedidos.IntSaldoFinal" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrVendedor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrTercero" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntFactor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha2" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSucursal" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrCCosto" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSubCCosto" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntGratis " + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos. StrUnidad  " + Environment.NewLine;

                if (PedidoXSerie1 == 1)
                    StrSql += ",TblDetalleDocumentos.StrSerie1" + Environment.NewLine;

                if (PedidoXLote == 0)
                    StrSql += ", TblDetalleDocumentos.StrLote " + Environment.NewLine;

                /*AMTR if (CtrlForma.MbytManejaSerie2 == 1)
					StrSql += ",TblDetalleDocumentos.StrSerie2" + Environment.NewLine;

				if (CtrlForma.MbytManejaSerie3 == 1)
					StrSql += ",TblDetalleDocumentos.StrSerie3" + Environment.NewLine;*/


                // StrSql += "ORDER BY TblDetalleDocumentos.IntId" & vbCrLf

                StrSql += "ORDER BY Min(TblDetalleDocumentos.IntId)" + Environment.NewLine;

                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];

                if (dt.Rows.Count == 0)
                {
                    throw new ApplicationException("No hay Pedidos Pendientes");
                }

                // Cl_Funciones.IniciarBarrarProgreso("Insertando " & Lector.Rows.Count & " registros", True, False)

                for (int j = 0; j <= dt.Rows.Count - 1; j++)
                {
                    try
                    {
                        // se inicia la variable en cero para cada ciclo
                        PrIntvalorU = 0;

                        PstrTransaccion = dt.Rows[j]["Transaccion"].ToString();
                        try
                        {
                            PrStrTercero = dt.Rows[j]["Tercero"].ToString();
                        }
                        catch (Exception ex)
                        {
                            PrStrTercero = "0";
                        }

                        StrProducto = dt.Rows[j]["Producto"].ToString();

                        try
                        {
                            StrBodega = dt.Rows[j]["Bodega"].ToString();
                        }
                        catch (Exception ex)
                        {
                            StrBodega = "0";
                        }

                        try
                        {
                            StrLote = dt.Rows[j]["lote"].ToString();
                        }
                        catch (Exception ex)
                        {
                            StrLote = "0";
                        }

                        try
                        {
                            StrTalla = dt.Rows[j]["Talla"].ToString();
                        }
                        catch (Exception ex)
                        {
                            StrTalla = "0";
                        }

                        try
                        {
                            StrColor = dt.Rows[j]["Color"].ToString();
                        }
                        catch (Exception ex)
                        {
                            StrColor = "0";
                        }

                        try
                        {
                            StrUbicacion = dt.Rows[j]["Ubicacion"].ToString();
                        }
                        catch (Exception ex)
                        {
                            StrUbicacion = "0";
                        }

                        try
                        {
                            IntFactor = Convert.ToDecimal(dt.Rows[j]["Factor"]);
                        }
                        catch (Exception ex)
                        {
                            IntFactor = 1;
                        }

                        PDatFecha1 = (DateTime.TryParse(dt.Rows[j]["Fecha1"].ToString(), out PDatFecha1)) ? Convert.ToDateTime(dt.Rows[j]["Fecha1"]) : FechaNula;
                        PDatFecha2 = (DateTime.TryParse(dt.Rows[j]["Fecha2"].ToString(), out PDatFecha1)) ? Convert.ToDateTime(dt.Rows[j]["Fecha2"]) : FechaNula;
                        PintDocumento = (long)Convert.ToDouble(dt.Rows[j]["Documento"]);
                        PrIntCantidad = Convert.ToDecimal(dt.Rows[j]["Saldo"]);

                        try
                        {
                            PrPorDescuento = Convert.ToDouble(dt.Rows[j]["PorDescuento"]);
                        }
                        catch (Exception ex)
                        {
                            PrPorDescuento = 0;
                        }

                        PrStrSerie = Convert.ToDecimal(j);

                        if (PedidoXSerie == 1)
                            PrStrSerie = Convert.ToDecimal(dt.Rows[j]["Serie"]);
                        // IntValorUnitarioTr = Cl_FuncionesBD.GetTransaccionCampoByte(StrTransaccion, "IntPrecioUnitario")

                        bool Valida = true;

                        if (TransaccionG.IntGestionPedidos == 1)
                        {
                            if (ValidarPedido(PTransaccionPed, PintDocumento) == 1 && (TransaccionG.IntTipoPedido) == 3 | (TransaccionG.IntTipoPedido == 2))
                                Valida = true;
                            else
                            {
                                throw new ApplicationException("El Pedido " + PintDocumento + " no ha sido gestionado");
                                Valida = false;
                            }
                        }

                        if (Valida)
                        {
                            PrStrSerie1 = Convert.ToDecimal(PintDocumento);

                            if (PedidoXSerie1 == 1)
                                PrStrSerie1 = Convert.ToDecimal(dt.Rows[j]["Serie1"]);

                            /*AMTR if (CtrlForma.MbytManejaSerie2 == 1)
								PrStrSerie2 = Lector.Rows(J)("Serie2");
							else*/
                            PrStrSerie2 = 0;

                            /*AMTR if (CtrlForma.MbytManejaSerie3 == 1)
								PrStrSerie3 = Lector.Rows(J)("Serie3");
							else*/
                            PrStrSerie3 = 0;

                            Vinculado = dt.Rows[j]["Vinculado"].ToString();
                            try
                            {
                                StrVendedor = dt.Rows[j]["Vendedor"].ToString();
                            }
                            catch (Exception ex)
                            {
                                StrVendedor = "0";
                            }

                            try
                            {
                                StrDescripcion1 = dt.Rows[j]["Descripcion1"].ToString();
                            }
                            catch (Exception ex)
                            {
                                StrDescripcion1 = "";
                            }

                            PbolInserta = true;
                            if (PedidoXBodega == 1)
                                StrBodegaInv = StrBodega;
                            else
                                StrBodegaInv = Bodega;

                            if (PedidoSoloSaldo == 1 & (TransaccionG.IntTipoTransaccion == 20 | TransaccionG.IntTipoTransaccion == 4))
                            {
                                if (PedidoXLote == 1)
                                    StrLoteInv = StrLote;
                                else
                                    StrLoteInv = "0";

                                if (PedidoXTalla == 1)
                                    StrTallaInv = StrTalla;
                                else
                                    StrTallaInv = "0";

                                if (PedidoXColor == 1)
                                    StrColorInv = StrColor;
                                else
                                    StrColorInv = "0";

                                PintSaldo = ctrl_erp.GetInventarioSaldo(StrProducto, StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, StrUbicacion, PedidoXLote, PedidoXTalla, PedidoXColor, true);

                                // 
                                if ((TransaccionG.IntControlExistencias == 3))
                                {
                                    int Respuesta = 0;
                                    string Pmensaje = "";

                                    ObjValidaCantidad datos_valida_cantidad = ctrl_func_doc.ValidaCantidad(PTransaccion, TransaccionG.IntMensajeMAx, TransaccionG.IntMensajeMin, TransaccionG.IntTipoTransaccion, TransaccionG.IntControlExistencias, TransaccionG.IntManEnsamble, StrProducto, dt.Rows[j]["Unidad"].ToString(), StrLoteInv, StrTallaInv, StrColorInv, StrBodegaInv, ref Respuesta, ref Pmensaje, ref PrIntCantidad, Convert.ToDouble(TransaccionG.IntCantidadMinima), "0");

                                    Pmensaje = (datos_valida_cantidad != null) ? datos_valida_cantidad.Mensaje : string.Empty;

                                    if (!Respuesta.Equals("0"))
                                        throw new ApplicationException(Pmensaje);
                                }

                                TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(StrProducto)).FirstOrDefault();

                                // 787276 - Se añade condición Or dado que se estaba validando inventario cuando la transacción no tenía  este manejo pero el producto tenia manejo de kardex.
                                if (Producto.IntKardex == 0 | TransaccionG.IntControlExistencias == 0)
                                    PintSaldo = PrIntCantidad;

                                if (PintSaldo < PrIntCantidad)
                                {
                                    if (PedidoParcial == 1 & PintSaldo > 0)
                                        PrIntCantidad = PintSaldo;
                                    else
                                    {
                                        // Cl_Funciones.PararBarraProgreso()
                                        a = "Saldo Inexistente para el pedido" + Environment.NewLine;
                                        a = a + "Producto: " + StrProducto + " - " + Producto.StrDescripcion + Environment.NewLine;
                                        a = a + "Saldo:    " + PintSaldo + Environment.NewLine;
                                        a = a + "Pedido:   " + PrIntCantidad + Environment.NewLine;
                                        throw new ApplicationException(a);

                                        //AMTR PbolInserta = false;
                                        // [755097] Se agrega esta línea para finalizar la iteración actual si el producto no tiene saldo.
                                        // Cl_Funciones.IniciarBarrarProgreso("Insertando " & Lector.Rows.Count & " registros", True, False)
                                        //AMTR continue;
                                    }
                                }
                            }

                            if (TransaccionG.IntControlFechaLote == 1 & StrLote != "0")
                            {
                                TblLotes LoteP = context.TblLotes.Where(t => t.StrProducto.Equals(StrProducto) && t.StrLote.Equals(StrLote)).FirstOrDefault();

                                if (LoteP.DatVencimiento < DocumentoG.DatFecha)
                                {
                                    a = "Lote Vencido para :" + Environment.NewLine;
                                    a = a + "Producto " + StrProducto + Environment.NewLine;
                                    a = a + "Lote    " + StrLote + Environment.NewLine;
                                    throw new ApplicationException(a);
                                    //AMTR PbolInserta = false;
                                }
                            }

                            TblDocumentos DocumentoItem = context.TblDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion.Equals(PstrTransaccion) && t.IntDocumento == PintDocumento).FirstOrDefault();

                            PstrSucursal = DocumentoItem.StrSucursal.Trim();
                            PstrCCosto = DocumentoItem.StrCCosto.Trim();
                            PstrSubCCosto = DocumentoItem.StrSubCCosto.Trim();

                            try
                            {
                                PstrSucursalDet = dt.Rows[j]["Sucursal"].ToString();
                            }
                            catch (Exception ex)
                            {
                                PstrSucursalDet = "0";
                            }

                            try
                            {
                                PstrCCostoDet = dt.Rows[j]["CCosto"].ToString();
                            }
                            catch (Exception ex)
                            {
                                PstrCCostoDet = "0";
                            }

                            try
                            {
                                PstrSubCCostoDet = dt.Rows[j]["SubCCosto"].ToString();
                            }
                            catch (Exception ex)
                            {
                                PstrSubCCostoDet = "0";
                            }

                            try
                            {
                                StrUnidad = dt.Rows[j]["Unidad"].ToString();
                            }
                            catch (Exception ex)
                            {
                                TblDetalleDocumentos DetalleDoc = context.TblDetalleDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion.Equals(PstrTransaccion) && t.IntDocumento == PintDocumento && t.StrProducto.Equals(StrProducto)).FirstOrDefault();

                                StrUnidad = DetalleDoc.StrUnidad;
                            }

                            TblPresentacion tblPresentacion = context.TblPresentacion.Where(t => t.StrProducto.Equals(StrProducto) && t.StrUnidad.Equals(StrUnidad)).FirstOrDefault();

                            IntCantidadInv = PrIntCantidad * tblPresentacion.IntCantidad;

                            try
                            {
                                PbolProductoGratis = Convert.ToBoolean(dt.Rows[j]["Gratis"]);
                            }
                            catch (Exception ex)
                            {
                                PbolProductoGratis = false;
                            }

                            try
                            {
                                PintBase = Convert.ToDouble(dt.Rows[j]["VlrBaseImpto"]);
                            }
                            catch (Exception ex)
                            {
                                PintBase = 0;
                            }

                            /*AMTR if (CtrlForma.GBytCantidadHoras == 1)
								PrStrSerie = Cl_FuncionesFecha.CantidadHoras(PrIntCantidad);*/

                            if (PbolInserta == true)
                            {
                                // se valida si tiene el producto es gratis
                                if (PbolProductoGratis)
                                    IntVrCosto = 0;
                                else if (IntKardexAutomatico == 1)
                                {

                                    // se valida el tipo costeo de la transaccion
                                    switch (TransaccionG.IntTipoCosteo)
                                    {
                                        case 3:
                                            {
                                                if (IntVrCosto == 0)
                                                {
                                                    IntVrCosto = ctrl_erp.GetInventarioCosto(StrProducto, StrLote, StrBodegaInv, PstrTransaccion, false) * PrIntCantidad;
                                                }
                                                break;
                                            }

                                        case 4:
                                            {
                                                try
                                                {
                                                    IntVrCosto = ctrl_erp.GetProductoCostoDocumento(DocumentoG.IntTranAux, Convert.ToInt64(DocumentoG.IntDocRef), StrProducto) * PrIntCantidad;
                                                }
                                                catch (Exception ex)
                                                {
                                                }
                                                break;
                                            }
                                        default:
                                            {
                                                IntVrCosto = ctrl_erp.GetInventarioCosto(StrProducto, StrLote, StrBodegaInv, TransaccionG.IntIdTransaccion, false) * PrIntCantidad;
                                                break;
                                            }
                                    }

                                    // se redondea el valor segun los decimales de la transaccion
                                    IntVrCosto = decimal.Round(IntVrCosto, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
                                }

                                /*AMTR if (CtrlForma.IntValorUnitarioTr == 7)
									PrIntvalorU = Cl_FuncionesBD.GetInventarioCostoProducto(StrProducto, StrLote, TblBodega.TxtClave.Text, obj_variables_globales);
								else*/

                                TblDetalleDocumentos DetalleDocumento = context.TblDetalleDocumentos.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntTransaccion.Equals(PTransaccion) && t.IntDocumento == PDocumento && t.StrProducto.Equals(StrProducto) && t.IntId == Convert.ToInt32(dt.Rows[j]["IntId"])).FirstOrDefault();

                                PrIntvalorU = DetalleDocumento.IntValorUnitario;

                                // Si aplicativo es diferente de happgi
                                /*AMTRif (IdAplicativo == 1 | IdAplicativo == 4)
								{
									precioMaestro = ctrl_func_doc.ProductoVrUnitario(DocumentoG.IntBodega, DocumentoG.StrTercero, DocumentoG.IntVinculado, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, 0, DocumentoG.DatFecha, TransaccionG.IntCapturaTotal, TransaccionG.IntPrecioUnitario, TransaccionG.IntIvaIncluido, PTransaccionPed);

									MensajeAlerta = "DIFERENCIA EN PRECIOS." + Environment.NewLine + Environment.NewLine + "Producto: " + StrProducto + " - " + Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrDescripcion", obj_variables_globales) + Environment.NewLine;
									MensajeAlerta += "Vr Unitario en Pedido: " + PrIntvalorU + Environment.NewLine + "Precio Producto: " + precioMaestro + Environment.NewLine + Environment.NewLine;
									MensajeAlerta += "¿Desea actualizar el Vr Unitario por Precio del producto?";

									if (precioMaestro != PrIntvalorU & Cl_FuncionesBD.GetTransaccionCampoInteger(TransaccionG.IntIdTransaccion, "IntAlertaDiferenciaPrecio", obj_variables_globales) == 1)
									{
										// Cl_Funciones.PararBarraProgreso()
										if (Cl_FuncionesForms.MensajeInterrogacion(MensajeAlerta, false) == Constants.vbYes)
											PrIntvalorU = precioMaestro;
									}
								}*/

                                /*AMTRifif (CtrlForma.GBytMoneda == 1)
								{
									StrMonedaProd = Cl_FuncionesBD.GetProductoCampoString(StrProducto, "StrMoneda", obj_variables_globales);
									if (StrMonedaProd != "01")
										PrIntvalorU = PrIntvalorU * Cl_FuncionesBD.GetMonedaCambio(StrMonedaProd, DatFecha.DateTime.Date, true, true, obj_variables_globales);
								}*/

                                // Insertar detalle 
                                bool insertar = true;

                                // Se agrega ciclo para ingresar detalles si se maneja lotes segun la cantidad pedida y disponibilidad de inv en lotes.
                                /*while (insertar == true)
									ctrl_func_doc.CreaDetalleDocumentos(PTransaccion, PDocumento, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, PintDocumento.ToString(), PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodegaInv, false, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, IntVrCosto, StrDescripcion1, false, 1, ref Msg, true, PbolProductoGratis, PintBase, 0, "0", false, 1);*/

                                //insertar = Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, PintDocumento, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodegaInv, false, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, IntVrCosto, StrDescripcion1, false, 1, Msg, true, PbolProductoGratis, PintBase, 0, "0", false, 1, null/* TODO Change to default(_) if this is not a reference type */, false, obj_variables_globales); 
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Cl_Funciones.PararBarraProgreso()
                        // Cl_Funciones.DesplegarError(ex)
                        throw new ApplicationException(ex.Message, ex.InnerException);
                    }
                }

                // Si es happgi no debe entrar por aqui
                //if (IdAplicativo != 23)
                //{
                //	Cl_Funciones.PararBarraProgreso();

                //	// [755097] Se agrega validación para que no realice estos procesos cuando el documento no tiene registros en el detalle.
                //	if (Cl_FuncionesBD.GetDetalledocumentosRegistros(TransaccionG.IntIdTransaccion, DocumentoG.IntDocumento, "", obj_variables_globales) == 0)
                //		return;

                //	CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, true, obj_variables_globales);

                //	Cl_FuncionesBD.ActualizaDetalleDocumento(PTransaccion, PDocumento, false, CtrlForma.GBolIvaIncluido1, obj_variables_globales);
                //	// MBytPedido = 1
                //	if (PintTotalizaPedido1 == 1)
                //	{
                //		CtrlForma.LoadObjetos(DocumentoG, TransaccionG, obj_variables_globales);
                //		if (CtrlForma.ValidacionGrabar(Cl_FuncionesGenerales.Grabar(true, false, CtrlForma.PProductoAnt, DocumentoG, TransaccionG, CambioValor, CtrlForma.BolExiste, RgTotalesManual.EditValue, CtrlForma.CmdDet, CtrlForma.CmdCuotas, false, CtrlForma.IntFormato, this, TransaccionFacturaE, obj_variables_globales), false, obj_variables_globales))
                //		{
                //		}
                //	}
                //	// Actualiza el saldo de inventario para los productos descargados.

                //	CtrlForma.CalculaValores(obj_variables_globales);
                //	CboPedido.Text = PStrPedido;
                //}

            }
            catch (Exception ex)
            {
                // Cl_Funciones.DesplegarError(ex)
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Insertar los documentos en la base de datos
        /// </summary>
        /// <param name="documentos"></param>
        /// <returns>Datos de los documentos creados</returns>
        public List<Documento> Agregar(List<Documento> documentos)
        {
            Documento _documento = new Documento();
            List<Documento> docs_retorno = new List<Documento>();
            try
            {
                foreach (var item in documentos)
                {
                    Cl_RegistroLog.EscribirLog(new ApplicationException("Proceso documento: -EnviarDIAN: " + item.EnviarDIAN + " -EnvioDianAsincrono: " + item.EnvioDianAsincrono), MensajeCategoria.Auditoria, MensajeTipo.Ninguno, MensajeAccion.ninguna);

                    bool agrego_documento = false;

                    try
                    {
                        _documento = item;

                        TblDocumentos tmp_documento = null;

                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();
                        else
                        {
                            //tmp_documento = Obtener<TblDocumentos>("IdSeguridad", item.IdSeguridad);
                            tmp_documento = ObtenerIdSeguridad(item.IdSeguridad);

                            //if (tmp_documento != null)
                            //    tmp_documento.GenericDetach<TblDocumentos>();
                        }

                        //valida si el documento existe y lo agrega 
                        if (tmp_documento == null)
                            // agrega el encabezado del documento
                            tmp_documento = Agregar(item);
                        else
                        {
                            //Valida si el objeto enviado es igual al que se tiene en la BD
                            if (!tmp_documento.IntTransaccion.Equals(item.Transaccion))
                                throw new ApplicationException("El documento no coincide con la transacción enviada");
                            else if (tmp_documento.IntEmpresa != item.Empresa)
                                throw new ApplicationException("El documento no coincide con la empresa enviada");

                            //Asigna el numero del documento de BD al enviado
                            item.Numero = tmp_documento.IntDocumento;

                            //valida si el documento ya se encuentra sincronizado a la dian.
                            ValidarEstadoDian(tmp_documento.IntTransaccion, tmp_documento.IntDocumento, tmp_documento.IntAno, tmp_documento.IntPeriodo);

                            //Se actualiza la demas informacion segun objeto enviado
                            tmp_documento = Actualizar(item);

                            //Elimino detalle que tengo para ingresar informacion del objeto enviado
                            Ctrl_DocumentosDetalle _detalle_documento = new Ctrl_DocumentosDetalle(autenticacion);

                            _detalle_documento.Eliminar(tmp_documento.IntEmpresa, tmp_documento.IntTransaccion, tmp_documento.IntDocumento, "*");

                        }

                        agrego_documento = true;

                        Ctrl_Transacciones transaccion = new Ctrl_Transacciones(autenticacion);

                        TblTransacciones tran_doc = transaccion.ConsultarTransaccion(item.Empresa, item.Transaccion);

                        if (tran_doc != null)
                        {
                            if (tran_doc.IntManCuotas == 1)
                            {
                                Ctrl_DocumentosCuotas cuotas = new Ctrl_DocumentosCuotas(autenticacion);
                                item.CuotasDocumento = cuotas.CuotasDocumento(item);
                            }

                            // actualiza el número consecutivo del documento
                            item.Numero = tmp_documento.IntDocumento;

                            // agrega los detalles del documento
                            if (item.DocumentoDetalle != null && item.DocumentoDetalle.Any())
                            {
                                Ctrl_DocumentosDetalle _detalle_documento = new Ctrl_DocumentosDetalle(autenticacion);

                                // agrega los detalles del documento
                                item.DocumentoDetalle = _detalle_documento.Agregar(item.Numero, item.DocumentoDetalle, tran_doc, item.Tercero, Convert.ToDouble(item.PorcentajeDescuento), true, _documento.Vinculado);
                            }

                            //agrega las formas de pago del documento una vez se halla procesado.
                            if (item.FormaPago != null && item.FormaPago.Any())
                            {
                                Ctrl_DocumentoDetallePago _forma_pago = new Ctrl_DocumentoDetallePago(autenticacion);
                                //Valida si la transacción es de tipo punto de venta y agrega las formas de pago del documento
                                if (tran_doc.IntPuntoVenta == 1)
                                {
                                    item.FormaPago = _forma_pago.Agregar(tmp_documento.IntTransaccion, tmp_documento.IntDocumento, item.FormaPago);
                                }
                            }

                            TblDocumentos doc_procesado = new TblDocumentos();

                            //Totaliza y realiza los procesos auxiliares del documento, envia email.
                            doc_procesado = ProcesoDocumento(tmp_documento, agrego_documento, _documento.EnviaEmail, tran_doc, item.EnviarDIAN, item.EnvioDianAsincrono);

                            //Añade el documento procesado a la lista de retorno
                            Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(autenticacion);
                            Documento doc_retorno = ctrl_Documentos.ConvertirWS(doc_procesado);

                            if (doc_retorno.DocumentoDetalle == null)
                            {
                                doc_retorno.DocumentoDetalle = item.DocumentoDetalle;
                            }


                            if (doc_retorno.FormaPago == null)
                            {
                                doc_retorno.FormaPago = item.FormaPago;
                            }

                            //Valida si el documento trae trazas de seguimiento y las almacena en base de datos
                            try
                            {
                                if (item.TrazasGPS != null)
                                {
                                    if (item.TrazasGPS.Count > 0)
                                    {
                                        Ctrl_SeguimientoGps clase_gps = new Ctrl_SeguimientoGps(autenticacion);

                                        for (int i = 0; i < item.TrazasGPS.Count; i++)
                                        {
                                            item.TrazasGPS[i].Transaccion = doc_retorno.Transaccion;
                                            item.TrazasGPS[i].Documento = doc_retorno.Numero;
                                        }

                                        doc_retorno.TrazasGPS = clase_gps.Crear(item.TrazasGPS);
                                    }
                                }
                            }
                            catch (Exception) { }

                            docs_retorno.Add(doc_retorno);
                        }

                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;

                        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.creacion);

                        context = null;
                        // proceso para eliminar la informacion del documento si presenta error después de agregar encabezado
                        try
                        {
                            if (agrego_documento)
                                RollBackDocumento(_documento);
                        }
                        catch (Exception excepcion_roll)
                        {
                            error.Mensaje = string.Format("{0}  Error al realizar RollBack del Documento: {1}", error.Mensaje, excepcion_roll.Message);
                            throw;
                        }

                        // agrega el error en los detalles del documento de pago
                        if (item.DocumentoDetalle != null && item.DocumentoDetalle.Any())
                        {
                            // agrega el error cuando no se genera el encabezado del documento
                            if (!agrego_documento)
                            {
                                ApplicationException error_encabezado = new ApplicationException("No se generó el documento");
                                Error error_det = new Error(Error.CodigoError.ERROR_AGREGAR, error_encabezado);

                                foreach (var itemDetalle in item.DocumentoDetalle)
                                {
                                    itemDetalle.Error = error_det;
                                }
                            }
                        }

                        //agrega el error a las formas de pago del documento si presenta error después de agregar encabezado
                        if (item.FormaPago != null && item.FormaPago.Any())
                        {
                            // agrega el error cuando no se genera el encabezado del documento
                            if (!agrego_documento)
                            {
                                ApplicationException error_encabezado = new ApplicationException("No se generó el documento");
                                Error error_det = new Error(Error.CodigoError.ERROR_AGREGAR, error_encabezado);

                                foreach (var itemFormaPago in item.FormaPago)
                                {
                                    itemFormaPago.Error = error_det;
                                }
                            }
                        }
                        docs_retorno.Add(item);
                    }
                }

                if (docs_retorno.Count() > 0)
                    return docs_retorno;
                else
                    return documentos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Insertar el documento en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns>datos del documento de pago creado</returns>     
        public TblDocumentos Agregar(Documento documento)
        {
            try
            {
                //    DatosDataContext nuevo_modelo = this.Model_db;
                //    Model_db = null;
                //Ctrl_DocumentoBD clase_documento = new DocumentoBD();
                //clase_documento.Model_db = nuevo_modelo;

                // valida que el objeto no contenga error
                if (documento.Error != null)
                    return ConvertirWS(documento);

                // valida los datos del documento
                documento = Validar(documento, Crud.Insertar);

                // convertir el objeto a base de datos
                TblDocumentos doc = ConvertirWS(documento);

                // inserta el documento de pago en la base de datos
                var flag_datos = doc;
                this.Add(doc);

                return doc;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Encabezado Documento - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el documento en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns>Documento actualizado</returns>
        public TblDocumentos Actualizar(Documento documento)
        {
            try
            {
                // valida que el objeto no contenga error
                if (documento.Error != null)
                    return ConvertirWS(documento);

                // valida los datos del documento
                documento = Validar(documento, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblDocumentos doc = ConvertirWS(documento);

                // actualiza el documento en la base de datos
                this.Edit(doc);
                return doc;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los documentos en la base de datos
        /// </summary>
        /// <param name="documentos">documentos</param>
        /// <returns>Datos de los documentos actualizados</returns>      
        public List<Documento> Actualizar(List<Documento> documentos)
        {
            try
            {
                foreach (var item in documentos)
                {
                    try
                    {
                        //valida si el documento ya se encuentra sincronizado a la dian.
                        ValidarEstadoDian(item.Transaccion, item.Numero, item.Ano, item.Periodo);

                        // actualiza el encabezado del documento
                        TblDocumentos tmp_documento = Actualizar(item);

                        // actualiza el número consecutivo del documento
                        item.Numero = tmp_documento.IntDocumento;

                        // actualiza los detalles del documento
                        if (item.DocumentoDetalle != null && item.DocumentoDetalle.Any())
                        {
                            Ctrl_DocumentosDetalle ctrl_DocumentosDetalle = new Ctrl_DocumentosDetalle(autenticacion);

                            // actualiza el número de los detalles
                            item.DocumentoDetalle = ctrl_DocumentosDetalle.ActualizarNumeroDetalles(item.Numero, item.DocumentoDetalle);

                            // actualiza los detalles del documento
                            item.DocumentoDetalle = ctrl_DocumentosDetalle.Actualizar(item.DocumentoDetalle);
                        }

                        // actualiza las formas de pago del documento.
                        if (item.FormaPago != null && item.FormaPago.Any())
                        {
                            // actualiza las formas de pago
                            Ctrl_DocumentoDetallePago ctrl_DocumentoDetallePago = new Ctrl_DocumentoDetallePago(autenticacion);
                            item.FormaPago = ctrl_DocumentoDetallePago.Actualizar(item.FormaPago);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;

                        // agrega el error en los detalles del documento
                        if (item.DocumentoDetalle != null && item.DocumentoDetalle.Any())
                        {
                            foreach (var itemDetalle in item.DocumentoDetalle)
                            {
                                itemDetalle.Error = error;
                            }
                        }
                    }
                }

                return documentos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el id de pago los documentos en el campo StrReferencia3 y el valor de pago en StrReferencia2 en la base de datos
        /// </summary>
        /// <param name="documentos">documentos</param>
        /// <returns>Datos de los documentos actualizados</returns>
        public List<Documento> ActualizarIdPago(List<Documento> documentos)
        {
            try
            {
                List<Documento> documentos_procesados = new List<Documento>();

                foreach (var item in documentos)
                {
                    try
                    {
                        // obtiene los datos del documento actual
                        Documento documento_actual = ConvertirWS(ObtenerDocumento(item.Transaccion, item.Numero.ToString()));

                        // valida que el documento exista
                        if (documento_actual != null)
                        {
                            //asigna el id de pago
                            documento_actual.Referencia1 = item.Referencia1;

                            // asigna el valor de pago en el campo StrReferencia2
                            documento_actual.Referencia2 = item.Referencia2;

                            // asigna el id de pago en el campo StrReferencia3
                            documento_actual.Referencia3 = item.Referencia3;

                            // actualiza el encabezado del documento
                            TblDocumentos tmp_documento = Actualizar(documento_actual);

                            documentos_procesados.Add(ConvertirWS(tmp_documento));
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return documentos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina el el encabezado del documento.
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns></returns>
        public TblDocumentos EliminarEncabezado(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                TblDocumentos obj = (from documento in context.TblDocumentos
                                     where (documento.IntDocumento == numero_documento)
                                     && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                     && (documento.IntEmpresa == empresa)
                                     select documento).FirstOrDefault();

                if (obj != null)
                {
                    try
                    {
                        ValidarEstadoDian(obj.IntTransaccion, obj.IntDocumento, obj.IntAno, obj.IntPeriodo);

                        var flag_datos = obj;
                        //this.Delete(obj); 
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_ELIMINAR, excepcion);
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", numero_documento));

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene un documento por id de seguridad.
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <returns>Documento por id de seguridad</returns>
        public TblDocumentos ObtenerIdSeguridad(Guid id_seguridad)
        {
            try
            {
                short tipoTransaccion = 1;

                TblDocumentos info_documento = (from documento in context.TblDocumentos
                                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                                where documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                && (documento.IdSeguridad.Equals(id_seguridad))
                                                && (transaccion.IntCausacion == tipoTransaccion)
                                                orderby documento.IntTransaccion, documento.IntDocumento
                                                select documento).FirstOrDefault();

                return info_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos por filtro
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Documentos por filtro</returns>
        public List<TblDocumentos> Obtener(string codigo_transaccion, string numero_documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                int id_documento = -1;
                int.TryParse(numero_documento, out id_documento);
                char separador = ',';

                // TblTransacciones.IntCausacion
                short tipoTransaccion = 1;

                List<string> vendedores = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);

                var _informe = (from documento in context.TblDocumentos
                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                where (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                 && (documento.IntDocumento == id_documento || numero_documento.Equals("*"))
                                 && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                 && (documento.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                 && (vendedores.Contains(documento.StrDVendedor) || codigo_vendedor.Equals("*"))
                                 && (documento.StrLocal.Equals(codigo_local) || codigo_local.Equals("*"))
                                 && (documento.DatFecha >= fecha_inicial.Date && documento.DatFecha <= fecha_final.Date)
                                 && (transaccion.IntCausacion == tipoTransaccion)
                                orderby documento.IntTransaccion, documento.IntDocumento
                                select documento).Distinct().ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <returns>Documentos</returns>
        public TblDocumentos ObtenerDocumento(int codigo_empresa, string codigo_transaccion, int documento)
        {
            try
            {
                short empresaShort = (short)codigo_empresa;
                // TblTransacciones.IntCausacion
                short tipoTransaccion = 1;

                var _informe = from doc in context.TblDocumentos
                               where doc.IntEmpresa == empresaShort
                               && (doc.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                               && doc.IntDocumento == documento
                               && doc.TblTransacciones.IntCausacion == tipoTransaccion
                               orderby doc.IntTransaccion
                               select doc;

                return _informe.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns></returns>
        public List<TblDocumentos> ObtenerDocumentos(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                short tipoTransaccion = 1;

                var _informe = (from documento in context.TblDocumentos
                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                where (documento.IntDocumento == numero_documento)
                                && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (transaccion.IntCausacion == tipoTransaccion)
                                && (documento.IntEmpresa == empresa)
                                select documento).Distinct().ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene un Documento
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Documento</returns>
        public TblDocumentos ObtenerDocumento(string codigo_transaccion, string numero_documento)
        {
            try
            {
                int id_documento = -1;
                int.TryParse(numero_documento, out id_documento);

                short tipoTransaccion = 1;

                var datos_informe = (from documento in context.TblDocumentos
                                     join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                     where (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                     && (documento.IntDocumento == id_documento || numero_documento.Equals("*"))
                                     && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                     && (transaccion.IntCausacion == tipoTransaccion)
                                     orderby documento.IntTransaccion, documento.IntDocumento

                                     select documento).FirstOrDefault();

                return datos_informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos por id de pago campo StrReferencia3
        /// </summary>
        /// <param name="id_pago">id_pago</param>
        /// <returns>Documentos por id de pago campo StrReferencia3</returns>
        public List<TblDocumentos> ObtenerPorIdPago(string id_pago)
        {
            try
            {
                var _informe = (from documento in context.TblDocumentos
                                where (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                && (documento.StrReferencia3.Equals(id_pago))
                                orderby documento.IntTransaccion, documento.IntDocumento
                                select documento).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el próximo consecutivo del documento
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <returns>Consecutivo del documento</returns>
        public int ObtenerConsecutivo(int codigo_empresa, string codigo_transaccion)
        {
            try
            {
                short tipoTransaccion = 1;

                var _informe = from documento in context.TblDocumentos
                               where documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && documento.IntTransaccion.Equals(codigo_transaccion)
                               && documento.TblTransacciones.IntCausacion == tipoTransaccion
                               orderby documento.IntDocumento descending
                               select documento;

                if (_informe.Any())
                {
                    int consecutivo = Convert.ToInt32(_informe.First().IntDocumento);

                    return Convert.ToInt32(consecutivo + 1);
                }
                else
                    return 1;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene una lista de documentos detalle para reporte
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="tipo_documento">tipo_documento</param>
        /// <returns>Lista de documentos detalle para reporte</returns>
        public List<DocumentoDetalleReporte> ConsultarListaReporte(string codigo_empresa, string codigo_transaccion, string documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final, string codigo_producto, string tipo_documento)
        {
            try
            {
                short id_empresa = -1;
                short.TryParse(codigo_empresa, out id_empresa);

                int id_documento = -1;
                int.TryParse(documento, out id_documento);

                short doc_ventas = -1;
                short.TryParse(tipo_documento, out doc_ventas);

                short tipoTransaccion = 1;

                DateTime fechaInicio = fecha_inicial.Date;
                DateTime fechaFin = fecha_final.Date.AddDays(1);

                List<DocumentoDetalleReporte> _informe = (from det in context.TblDetalleDocumentos
                                                          join prod in context.TblProductos on det.StrProducto equals prod.StrIdProducto into producto
                                                          from data in producto.DefaultIfEmpty()
                                                          join doc in context.TblDocumentos on new { det.IntTransaccion, det.IntDocumento, det.IntEmpresa } equals new { doc.IntTransaccion, doc.IntDocumento, doc.IntEmpresa }
                                                          join vend in context.TblVendedores on doc.StrDVendedor equals vend.StrIdVendedor
                                                          join linea in context.TblLineas on data.StrLinea equals linea.StrIdLinea
                                                          join grupo in context.TblGrupos on data.StrGrupo equals grupo.StrIdGrupo
                                                          join und in context.TblUnidades on data.StrUnidad equals und.StrIdUnidad
                                                          join ter in context.TblTerceros on doc.StrTercero equals ter.StrIdTercero
                                                          join bod in context.TblBodegas on det.IntBodega equals bod.IntIdBodega
                                                          join ter_prov in context.TblTerceros on data.StrProveedor equals ter_prov.StrIdTercero
                                                          join ciu_prov in context.TblCiudades on ter_prov.StrCiudad equals ciu_prov.StrIdCiudad
                                                          join prod_param1 in context.TblProdParametro1 on data.StrPParametro1 equals prod_param1.StrIdPParametro1
                                                          join ciu in context.TblCiudades on ter.StrCiudad equals ciu.StrIdCiudad
                                                          join zona_ter in context.TblZonas on ciu.StrZona equals zona_ter.StrIdZona
                                                          join subc_costo in context.TblSubCCosto on doc.StrSubCCosto equals subc_costo.StrIdSubCCosto
                                                          join trans in context.TblTransacciones on new { tra = det.IntTransaccion, emp = det.IntEmpresa } equals new { tra = trans.IntIdTransaccion, emp = trans.IntEmpresa }
                                                          //La solución estaba en poner nombre a las propiedades de las clases anónimas que usamos para las claves compuestas
                                                          join lote in context.TblLotes on new { lot = det.StrLote, pro = data.StrIdProducto } equals new { lot = lote.StrLote, pro = lote.StrProducto }

                                                          where (codigo_empresa.Equals("*") || det.IntEmpresa == id_empresa)
                                                          && (det.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                                          && (documento.Equals("*") || det.IntDocumento == id_documento)
                                                          && (doc.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                                          && (doc.StrDVendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                                                          && (doc.StrLocal.Equals(codigo_local) || codigo_local.Equals("*"))
                                                          && (det.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                                          && (doc.DatFecha >= fechaInicio && doc.DatFecha < fechaFin)
                                                          && doc.TblTransacciones.IntCausacion == tipoTransaccion
                                                          && (doc.TblTransacciones.IntFactura == doc_ventas || tipo_documento.Equals("*"))
                                                          orderby doc.DatFecha descending

                                                          select new DocumentoDetalleReporte
                                                          {
                                                              Anyo = doc.IntAno,
                                                              Mes = doc.IntPeriodo,
                                                              Dia = doc.DatFecha.Day,
                                                              Fecha = doc.DatFecha,
                                                              FechaVencimiento = doc.DatVencimiento,
                                                              CodigoTransaccion = det.IntTransaccion,
                                                              NombreTransaccion = trans.StrDescripcion,
                                                              ValorTotal = doc.IntTotal,

                                                              CodigoProducto = det.StrProducto,
                                                              NombreProducto = data.StrDescripcion,
                                                              CodigoEAN = data.Strauxiliar,
                                                              NombreVendedor = vend.StrNombre,
                                                              CodigoLinea = data.StrLinea,
                                                              NombreLinea = linea.StrDescripcion,
                                                              CodigoGrupo = data.StrGrupo,
                                                              NombreGrupo = grupo.StrDescripcion,
                                                              CodigoParametro1Producto = data.StrPParametro1,
                                                              NombreParametro1Producto = prod_param1.StrDescripcion,
                                                              CodigoAlterno = data.StrCodAlterno,
                                                              CodigoUnidadMedida = data.StrUnidad,
                                                              NombreUnidadMedida = und.StrDescripcion,
                                                              NumeroDocumento = doc.IntDocumento,
                                                              CodigoBodega = det.IntBodega,
                                                              NombreBodega = bod.StrBodega,
                                                              Lote = det.StrLote,
                                                              CodigoSubcentroCosto = doc.StrSubCCosto,
                                                              NombreSubcentroCosto = subc_costo.StrDescripcion,
                                                              Dato3Producto = data.StrParam3,

                                                              NitProveedor = data.StrProveedor,
                                                              NombreProveedor = ter_prov.StrNombre,
                                                              NombreCiudadProveedor = ciu_prov.StrDescripcion,

                                                              NombreTercero = ter.StrNombre,
                                                              NitTercero = doc.StrTercero,
                                                              NombreZonaTercero = zona_ter.StrDescripcion,
                                                              DireccionTercero = ter.StrDireccion,
                                                              TelefonoTercero = ter.StrTelefono,
                                                              NombreCiudadTercero = ciu.StrDescripcion,
                                                              //Valida la transacción que tipo de operación realiza el documento suma=1,resta=-1 y ninguno=0
                                                              ValorUnitario = (trans.IntOperacionDoc == 1) ? det.IntValorUnitario : (-1 * det.IntValorUnitario),
                                                              CantidadDocumento = (trans.IntOperacionDoc == 1) ? det.IntCantidadDoc : (-1 * det.IntCantidadDoc),
                                                              ValorTotalDetalle = (trans.IntOperacionDoc == 1) ? det.IntValorTotal : (-1 * det.IntValorTotal),
                                                              ValorNeto = (trans.IntOperacionDoc == 1) ? doc.IntNeto : (-1 * doc.IntNeto),
                                                              CostoUnitario = det.IntValorUnitarioW,
                                                              CostoTotal = det.IntValorCosto,
                                                              IvaUnitario = (trans.IntOperacionDoc == 1) ? det.IntValorIva : (-1 * det.IntValorIva),
                                                              IvaTotal = (trans.IntOperacionDoc == 1) ? doc.IntIva : (-1 * doc.IntIva),
                                                              ValorDescuentoDetalle = (trans.IntOperacionDoc == 1) ? det.IntValorDescuento : (-1 * det.IntValorDescuento),
                                                              ValorDescuentoTotal = (trans.IntOperacionDoc == 1) ? doc.IntDDescuento : (-1 * doc.IntDDescuento),
                                                              MargenUtilidad = (det.IntValorTotal - det.IntValorCosto),

                                                              Id = det.IntId,
                                                              FechaVencimientoLote = lote.DatVencimiento,
                                                              NumeroPedido = det.IntDocRefD,
                                                              TipoEvento = (doc.StrTipoEvento != null) ? doc.StrTipoEvento : string.Empty,
                                                              DescripcionTipoEvento = (doc.StrTipoEvento != null) ? doc.TblTiposEvento.StrDescripcion : string.Empty
                                                          }).ToList();

                return _informe.ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos para el reporte de pedidos pendientes
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="fecha_documento">fecha_documento</param>
        /// <returns>Lista de datos para el reporte de pedidos pendientes</returns>
        public List<PedidoPendienteReporte> ObtenerPedidosPendientesReporte(string codigo_empresa, string codigo_transaccion, string documento, string codigo_tercero, string codigo_vendedor, DateTime fecha_documento)
        {
            try
            {
                short id_empresa = -1;
                short.TryParse(codigo_empresa, out id_empresa);

                short id_documento = -1;
                short.TryParse(documento, out id_documento);

                short tipoTransaccion = 1;

                List<PedidoPendienteReporte> _informe =
                    (
                    from ped in context.QrySaldoPedidos
                    join doc in context.TblDocumentos on new { ped.IntDocumento, ped.IntTransaccion }
                        equals new { doc.IntDocumento, doc.IntTransaccion }
                    join ter in context.TblTerceros on ped.StrTercero equals ter.StrIdTercero
                    join ciu in context.TblCiudades on ter.StrCiudad equals ciu.StrIdCiudad
                    join zona in context.TblZonas on ciu.StrZona equals zona.StrIdZona
                    join vend in context.TblVendedores on ped.StrDVendedor equals vend.StrIdVendedor
                    join suc in context.TblSucursales on doc.StrSucursal equals suc.StrIdSucursal into sucu
                    from dataSuc in sucu.DefaultIfEmpty()
                    join tran in context.TblTransacciones on ped.IntTransaccion equals tran.IntIdTransaccion
                    join refe in context.TblReferencias on doc.StrReferencia equals refe.StrIdReferencia
                    join evento in context.TblTiposEvento on doc.StrTipoEvento equals evento.StrIdTipo

                    where (codigo_empresa.Equals("*") || ped.intEmpresa == id_empresa)
                    && (ped.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                    && (ped.intEmpresa == doc.IntEmpresa)
                    && (ped.intEmpresa == tran.IntEmpresa)
                    && (documento.Equals("*") || ped.IntDocumento == id_documento)
                    && (ped.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                    && (ped.StrDVendedor.Equals(codigo_vendedor) || codigo_vendedor.Equals("*"))
                    && (ped.IntAno == fecha_documento.Year)
                    && (ped.IntPeriodo == fecha_documento.Month)
                    && doc.TblTransacciones.IntCausacion == tipoTransaccion
                    && ped.IntSaldoFinal != 0

                    select new PedidoPendienteReporte
                    {
                        Empresa = ped.intEmpresa,
                        Ano = ped.IntAno,
                        Periodo = ped.IntPeriodo,
                        CodigoProducto = ped.StrProducto,
                        NitTercero = ped.StrTercero,
                        NombreTercero = ter.StrNombre,
                        CodigoZona = ciu.StrZona,
                        NombreZona = zona.StrDescripcion,
                        OtrosDatosTercero = ter.StrOtrosDatos,
                        CodigoSucursal = doc.StrSucursal,
                        NombreSucursal = dataSuc.StrDescripcion,
                        CodigoVendedor = ped.StrDVendedor,
                        NombreVendedor = vend.StrNombre,
                        FechaDocumento = ped.DatFecha,
                        CodigoTransaccion = ped.IntTransaccion,
                        NombreTransaccion = tran.StrDescripcion,
                        NumeroDocumento = ped.IntDocumento,
                        DocumentoReferencia = doc.IntDocRef,
                        ValorUnitario = ped.IntValor,
                        ValorTotalDetalle = (ped.IntSaldoFinal * ped.IntValor),
                        CantidadDocumento = (ped.IntPedido + ped.IntSaldoAnterior),
                        Despachado = ped.IntDespachado,
                        Cancelado = ped.IntCancelado,
                        SaldoFinal = ped.IntSaldoFinal,
                        CodigoBodega = ped.IntBodega,
                        CodigoReferencia = doc.StrReferencia,
                        NombreReferencia = refe.StrDescripcion,
                        Id = ped.IntId,
                        Observacion = doc.StrObservaciones,
                        TipoEvento = evento.StrIdTipo,
                        DescripcionEvento = evento.StrDescripcion

                    }).OrderBy(x => x.FechaDocumento).ToList();

                foreach (PedidoPendienteReporte item in _informe)
                {
                    if (item.Cancelado != 0)
                        item.Estado = "Cancelado";
                    else if (item.SaldoFinal > 0 && item.CantidadDocumento > item.SaldoFinal)
                        item.Estado = "Parcial";
                    else if (item.SaldoFinal == 0)
                        item.Estado = "Despachado";
                    else
                        item.Estado = "Pendiente";
                }

                return _informe;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los detalles del documento, incluyendo la imagen del producto
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="tipo_documento">tipo_documento</param>
        /// <param name="ruta_WS">ruta_WS</param>
        /// <param name="nit">nit</param>
        /// <returns>Lista de los detalles del documento, incluyendo la imagen del producto</returns>
        public List<DocumentoDetalleReporte> ObtenerDetalles(string codigo_empresa, string codigo_transaccion, string documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final, string codigo_producto, string tipo_documento, string ruta_WS = "", string nit = "")
        {
            try
            {
                Ctrl_ProductoImagen _imagen = new Ctrl_ProductoImagen(autenticacion);
                Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);

                List<DocumentoDetalleReporte> datos = ConsultarListaReporte(codigo_empresa, codigo_transaccion, documento, codigo_tercero, codigo_vendedor, codigo_local, fecha_inicial, fecha_final, codigo_producto, tipo_documento);

                foreach (var item in datos)
                {
                    //List<TblImagenes> imagenes = _imagen.ObtenerProductoImagen(item.CodigoProducto);
                    //List<TblImagenes> imagenes_producto = imagenes.Where(_img => _img.StrIdCodigo.Equals(item.CodigoProducto)).ToList();

                    //TblProductos producto = _producto.ObtenerProductos(item.CodigoProducto, "*", "*", "*", "*").FirstOrDefault();
                    //Producto datos_producto = _producto.Convertir(producto, imagenes_producto, true, ruta_WS, nit);
                    //item.FotoProducto = datos_producto.FotoEcommerce;
                    //item.ActualizaFoto = datos_producto.Actualiza;

                    List<TblImagenes> imagenes = _imagen.ObtenerProductoImagen(item.CodigoProducto);
                    List<ProductoImagenUrl> lista_imagenes = _imagen.GestionImagenes(imagenes.ToList(), item.CodigoProducto, ruta_WS, nit, false);

                    if (lista_imagenes.Count > 0)
                        item.FotoProducto = lista_imagenes.FirstOrDefault().Url;

                    item.ActualizaFoto = false;
                }

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos por transacción y tercero.
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <returns>Lista de los documentos por transacción y tercero.</returns>
        public List<TblDocumentos> ObtenerDocumentos(string codigo_transaccion, string codigo_tercero)
        {
            try
            {
                var _informe = (from documento in context.TblDocumentos
                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                where (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (documento.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                orderby documento.IntTransaccion, documento.IntDocumento
                                select documento).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos por tercero y rango de fechas
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de los documentos por tercero y rango de fechas</returns>
        public List<Documento> ObtenerDocumentos(string tercero, DateTime fecha_inicial, DateTime fecha_final)
        {
            var objDocPagos = (from doc in context.TblDocumentos
                               join vendedor in context.TblVendedores on doc.StrDVendedor equals vendedor.StrIdVendedor
                               where (doc.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                               && doc.StrTercero.Equals(tercero)
                               && (doc.DatFecha >= fecha_inicial.Date && doc.DatFecha <= fecha_final.Date)
                               select new Documento
                               {
                                   Fecha = doc.DatFecha,
                                   Transaccion = doc.IntTransaccion,
                                   Numero = doc.IntDocumento,
                                   Sucursal = doc.StrSucursal,
                                   Bodega = doc.IntBodega,
                                   Vendedor = doc.StrDVendedor,
                                   Vencimiento = doc.DatVencimiento,
                                   Valor = doc.IntValor,
                                   Subtotal = doc.IntSubtotal,
                                   PorcentajeDescuento = doc.IntDDescuento,
                                   Iva = doc.IntIva,
                                   Total = doc.IntTotal,
                                   Neto = doc.IntNeto,
                                   DescuentoTotalDocumento = doc.IntDDescuento,
                                   NombreVendedor = vendedor.StrNombre
                               }).ToList();

            return objDocPagos;

        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cantidad de compras por rango de fechas.
        /// </summary>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>Cantidad de compras tipo integer</returns>
        public decimal CantidadCompras(string codigo_tercero, string codigo_producto, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                decimal numero_compras = 0;
                numero_compras = (from detalle in context.TblDetalleDocumentos
                                  join documento in context.TblDocumentos on new { detalle.IntEmpresa, detalle.IntDocumento, detalle.IntTransaccion } equals new { documento.IntEmpresa, documento.IntDocumento, documento.IntTransaccion }
                                  join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                  where (documento.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                  && (detalle.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                  && (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                  && (transaccion.IntTipoTransaccion == 1 || transaccion.IntCxP == 1)
                                  && (documento.DatFechaGra >= fecha_inicio && documento.DatFechaGra <= fecha_fin)
                                  select detalle).ToList().Distinct().Sum(x => x.IntCantidad);

                return numero_compras;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Envía un documento por correo electrónico
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="asunto">asunto</param>
        /// <param name="correos_destino">correos_destino</param>
        /// <param name="correos_copia">correos_copia</param>
        /// <returns>documento_ws</returns>
        public Documento Enviar(string codigo_transaccion, string numero_documento, string asunto, List<HGICtrlUtilidades.DestinatarioEmail> correos_destino, List<HGICtrlUtilidades.DestinatarioEmail> correos_copia)
        {
            try
            {
                string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_documento.html");

                // obtener documento
                TblDocumentos documento = ObtenerDocumento(codigo_transaccion, numero_documento);

                if (documento != null)
                {
                    Documento documento_ws = ConvertirWS(documento);

                    // plantilla Html
                    if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
                    {
                        FileInfo file = new FileInfo(ruta_plantilla_html);

                        string mensaje = file.OpenText().ReadToEnd();

                        // html para el detalle
                        string detalle = "<tr style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;\">";
                        detalle = detalle + "<td style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;padding: 15px 20px;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;line-height: 1.5384616;vertical-align: middle;border-top: 1px solid #ddd;white-space: nowrap;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;background-color: #fff!important;\">{DetalleCodigo}</td>";
                        detalle = detalle + "<td style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;padding: 15px 20px;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;line-height: 1.5384616;vertical-align: middle;border-top: 1px solid #ddd;white-space: nowrap;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;background-color: #fff!important;\">";
                        detalle = detalle + "<h6 class=\"no-margin\" style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;font-family: inherit;font-weight: 400;line-height: 1.5384616;color: #000!important;margin-top: 10px;margin-bottom: 10px;font-size: 13px;letter-spacing: -.015em;background: 0 0!important;box-shadow: none!important;text-shadow: none!important;margin: 0!important;\">{DetalleDescripcion}</h6>";
                        detalle = detalle + "</td>";
                        detalle = detalle + "<td style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;padding: 15px 20px;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;line-height: 1.5384616;vertical-align: middle;border-top: 1px solid #ddd;white-space: nowrap;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;background-color: #fff!important;\">{DetalleCantidad}</td>";
                        detalle = detalle + "<td style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;padding: 15px 20px;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;line-height: 1.5384616;vertical-align: middle;border-top: 1px solid #ddd;white-space: nowrap;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;background-color: #fff!important;\">{DetallePrecioUnitario}</td>";
                        detalle = detalle + "<td style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;padding: 15px 20px;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;line-height: 1.5384616;vertical-align: middle;border-top: 1px solid #ddd;white-space: nowrap;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;background-color: #fff!important;\">{DetalleValorTotal}</td>";
                        detalle = detalle + "<td style=\"-webkit-box-sizing: border-box;-moz-box-sizing: border-box;box-sizing: border-box;padding: 15px 20px;-webkit-transition: background-color ease-in-out .15s;-o-transition: background-color ease-in-out .15s;transition: background-color ease-in-out .15s;line-height: 1.5384616;vertical-align: middle;border-top: 1px solid #ddd;white-space: nowrap;background: 0 0!important;color: #000!important;box-shadow: none!important;text-shadow: none!important;background-color: #fff!important;\">{DetalleValorIva}</td>";
                        detalle = detalle + "</tr>";

                        if (file != null)
                        {
                            // Encabezado Documento
                            mensaje = mensaje.Replace("{DocumentoTipo}", documento.TblTransacciones.StrDescripcion);
                            mensaje = mensaje.Replace("{DocumentoTransaccion}", documento.IntTransaccion);
                            mensaje = mensaje.Replace("{DocumentoNumero}", documento.IntDocumento.ToString());
                            mensaje = mensaje.Replace("{DocumentoFecha}", documento.DatFecha.ToString(Cl_Fecha.formato_fecha_hginet));
                            mensaje = mensaje.Replace("{DocumentoObservacion}", documento.StrObservaciones);

                            // Datos del Tercero
                            mensaje = mensaje.Replace("{TerceroNombre}", documento.TblTerceros.StrNombre);
                            mensaje = mensaje.Replace("{TerceroNombreComercial}", documento.TblTerceros.StrNombreComercial);
                            mensaje = mensaje.Replace("{TerceroTipoIdentificacion}", documento.TblTerceros.StrTipoId);
                            mensaje = mensaje.Replace("{TerceroIdentificacion}", documento.TblTerceros.IntIdentificacion);
                            mensaje = mensaje.Replace("{TerceroDireccion}", documento.TblTerceros.StrDireccion);
                            mensaje = mensaje.Replace("{TerceroTelefono}", documento.TblTerceros.StrTelefono);
                            mensaje = mensaje.Replace("{TerceroCelular}", documento.TblTerceros.StrCelular);
                            mensaje = mensaje.Replace("{TerceroCorreo}", documento.TblTerceros.StrMail);

                            // Datos del vendedor
                            mensaje = mensaje.Replace("{VendedorNombre}", documento.TblVendedores.StrNombre);
                            mensaje = mensaje.Replace("{VendedorCodigo}", documento.TblVendedores.StrIdVendedor);

                            // Detalles del Documento
                            string detalles_html = "";

                            foreach (TblDetalleDocumentos item in documento.TblDetalleDocumentos)
                            {
                                string detalle_documento = detalle;

                                detalle_documento = detalle_documento.Replace("{DetalleCodigo}", item.StrProducto);
                                detalle_documento = detalle_documento.Replace("{DetalleDescripcion}", item.StrDescripcion1);
                                detalle_documento = detalle_documento.Replace("{DetalleCantidad}", String.Format("{0:###,##0.}", item.IntCantidad));
                                detalle_documento = detalle_documento.Replace("{DetallePrecioUnitario}", String.Format("{0:###,##0.}", item.IntValorUnitario));
                                detalle_documento = detalle_documento.Replace("{DetalleValorTotal}", String.Format("{0:###,##0.}", item.IntValorTotal));
                                detalle_documento = detalle_documento.Replace("{DetalleValorIva}", String.Format("{0:###,##0.}", item.IntValorIva));

                                detalles_html = detalles_html + detalle_documento;
                            }

                            mensaje = mensaje.Replace("{DocumentoDetalles}", detalles_html);

                            mensaje = mensaje.Replace("{DocumentoSubtotal}", String.Format("{0:###,##0.}", documento.IntSubtotal));
                            mensaje = mensaje.Replace("{DocumentoDescuento}", String.Format("{0:###,##0.}", documento.IntDDescuento));
                            mensaje = mensaje.Replace("{DocumentoIva}", String.Format("{0:###,##0.}", documento.IntIva));
                            mensaje = mensaje.Replace("{DocumentoTotal}", String.Format("{0:###,##0.}", documento.IntTotal));

                            // envía el correo electrónico
                            Ctrl_Mail _mail = new Ctrl_Mail(autenticacion);
                            _mail.EnviarEmails(false, mensaje, asunto, true, correos_destino, correos_copia);
                        }
                    }

                    return documento_ws;
                }
                else
                    throw new ApplicationException(string.Format("No se encontró transacción {0} con número {1}", codigo_transaccion, numero_documento));
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        ///Api Api/Documentos/ObtenerPorPermisos en DocumentosApiController
        //public List<Documento> ObtenerPorPermisos(string codigo_tercero, DateTime fecha_inicial, DateTime fecha_final)
        //{
        //    try
        //    {
        //        Ctrl_OpcionesExtrasPorUsuario trx_extra = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);

        //        /// Revisar el metodo ObtenerPorUsuario lo agrege en Ctrl_OpcionesExtrasPorUsuario no se si va ahí 
        //        List<TransaccionOpcionExtra> lista_trx_usuario = trx_extra.ObtenerPorUsuario(autenticacion.App_Usuario, autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString());
        //        List<string> transacciones_usuario = new List<string>();

        //        if (lista_trx_usuario != null)
        //            transacciones_usuario = lista_trx_usuario.Select(x => x.Codigo).ToList();

        //        var lista_documentos = (from doc in context.TblDocumentos
        //                                join vendedor in context.TblVendedores on doc.StrDVendedor equals vendedor.StrIdVendedor
        //                                where (doc.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
        //                                && doc.StrTercero.Equals(codigo_tercero)
        //                                && (transacciones_usuario.Contains(doc.IntTransaccion))
        //                                && (doc.DatFecha >= fecha_inicial.Date && doc.DatFecha <= fecha_final.Date)
        //                                select new Documento
        //                                {
        //                                    Fecha = doc.DatFecha,
        //                                    Transaccion = doc.IntTransaccion,
        //                                    Numero = doc.IntDocumento,
        //                                    Sucursal = doc.StrSucursal,
        //                                    Bodega = doc.IntBodega,
        //                                    Vendedor = doc.StrDVendedor,
        //                                    Vencimiento = doc.DatVencimiento,
        //                                    Valor = doc.IntValor,
        //                                    Subtotal = doc.IntSubtotal,
        //                                    PorcentajeDescuento = doc.IntDDescuento,
        //                                    Iva = doc.IntIva,
        //                                    Total = doc.IntTotal,
        //                                    Neto = doc.IntNeto,
        //                                    DescuentoTotalDocumento = doc.IntDDescuento,
        //                                    NombreVendedor = vendedor.StrNombre
        //                                }).ToList();

        //        return lista_documentos;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }
        //}

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos con transacción de tipo pedido
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="codigo_local">codigo_local</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de los documentos con transacción de tipo pedido</returns>
        public List<TblDocumentos> ObtenerDocumentosPedido(string codigo_transaccion, string numero_documento, string codigo_tercero, string codigo_vendedor, string codigo_local, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                int id_documento = -1;
                int.TryParse(numero_documento, out id_documento);

                DateTime fechaLimite = fecha_final.Date.AddDays(1);

                char separador = ',';

                List<string> vendedores = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);

                var _informe = (from documento in context.TblDocumentos
                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                where (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                 && (documento.IntDocumento == id_documento || numero_documento.Equals("*"))
                                 && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                 && (documento.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                 && (vendedores.Contains(documento.StrDVendedor) || codigo_vendedor.Equals("*"))
                                 && (documento.StrLocal.Equals(codigo_local) || codigo_local.Equals("*"))
                                 && (documento.DatFecha >= fecha_inicial.Date && documento.DatFecha < fechaLimite)
                                 && (transaccion.IntTipoPedido == 1)
                                select documento)
                                .Distinct()
                                .OrderBy(d => d.IntTransaccion)
                                .ThenBy(d => d.IntDocumento)
                                .ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos pendientes por pagar
        /// </summary>
        /// <param name="tercero">tercero</param>
        /// <returns>Lista de los documentos pendientes por pagar</returns>
        public List<Documento> ObtenerDocumentosPendientePago(string tercero)
        {
            try
            {
                Ctrl_Transacciones transaccion = new Ctrl_Transacciones(autenticacion);
                Ctrl_Empresas empresa_bd = new Ctrl_Empresas(autenticacion);

                TblEmpresas datos_empresa = empresa_bd.ConsultarEmpresa();

                if (string.IsNullOrWhiteSpace(datos_empresa.StrTransaccionDocCRM))
                    throw new ApplicationException("No se encontró una transacción configurada el los parámetros de la compañía");

                TblTransacciones datos_transaccion = transaccion.ConsultarTransaccion(datos_empresa.IntIdEmpresa, datos_empresa.StrTransaccionDocCRM);
                List<TblDocumentos> documentos_pendientes = new List<TblDocumentos>();

                if (datos_transaccion != null && datos_transaccion.IntPuntoVenta == 1)
                    documentos_pendientes = ObtenerDocumentos(datos_empresa.StrTransaccionDocCRM, tercero).Where(datos => datos.IntPago == 0 && datos.IntValor != 0).ToList();

                return (from doc_pendiente in documentos_pendientes select ConvertirWS(doc_pendiente)).ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las ventas acumuladas del vendedor por rango de fechas
        /// </summary>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de las ventas acumuladas del vendedor por rango de fechas</returns>
        public List<ResumenVentasVendedor> ObtenerVentasVendedor(string codigo_vendedor, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                char separador = ',';
                short tipoTransaccion = 1;

                List<string> vendedores = Cl_Coleccion.ConvertirLista(codigo_vendedor, separador);

                List<ResumenVentasVendedor> resumen = (from documento in context.TblDocumentos
                                                       join vendedor in context.TblVendedores on documento.StrDVendedor equals vendedor.StrIdVendedor
                                                       join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                                       where (vendedores.Contains(documento.StrDVendedor) || codigo_vendedor.Equals("*"))
                                                       && (documento.DatFecha >= fecha_inicial && documento.DatFecha <= fecha_final)
                                                       && (transaccion.IntCausacion == tipoTransaccion)
                                                       group new { documento, vendedor } by new { documento.StrDVendedor } into datos
                                                       select new ResumenVentasVendedor
                                                       {
                                                           CodigoVendedor = datos.FirstOrDefault().documento.StrDVendedor,
                                                           NombreVendedor = datos.FirstOrDefault().vendedor.StrNombre,
                                                           CantidadDocumentos = datos.Select(x => x.documento).Distinct().Count(),
                                                           SubtotalVentasAcumuladas = datos.Sum(x => x.documento.IntSubtotal),
                                                           DescuentoVentasAcumuladas = datos.Sum(x => x.documento.IntDDescuento),
                                                           IvaVentasAcumuladas = datos.Sum(x => x.documento.IntIva),
                                                           TotalVentasAcumuladas = datos.Sum(x => x.documento.IntTotal)
                                                       }).OrderBy(x => x.CodigoVendedor).ToList();
                return resumen;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Envía el PDF del documento
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="correo_destino">correo_destino</param>
        /// <returns></returns>
        public string EnviarMailDocumento(string codigo_transaccion, int numero_documento, string correo_destino)
        {
            try
            {
                ObjVariablesGlobales obj_var_globales = new ObjVariablesGlobales();
                obj_var_globales.RutaDocumentos = obj_var_globales.RutaDocumentos;
                var datos_flag = obj_var_globales.RutaDocumentos;

                // Obtiene transacción
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                short tipoTransaccion = 1;

                // Valida la transacción de tipo documento
                TblTransacciones tbl_transaccion = _transaccion.Validar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, codigo_transaccion, tipoTransaccion);

                // Obtiene documento desde tu modelo
                TblDocumentos tbl_documento = ObtenerDocumento(autenticacion.App_Parametros.UsuarioCodigoEmpresa, codigo_transaccion, numero_documento);
                if (tbl_documento == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el Documento", numero_documento));

                // Configuración adicional
                HGICtrlGeneral.Cl_VariablesGlobales.RutaDocumentos = Cl_Dms.ObtenerCarpeta(
                    datos_flag,
                    autenticacion.Empresa_Identificacion,
                    autenticacion.Codigo_Cia,
                    autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                    Cl_Dms.DmsTipo.Documento,
                    true);

                var documento_conexion = MapByReflection<TblDocumentos, ConexionDatosHGInet.TblDocumentos>(tbl_documento);
                var transaccion_conexion = MapByReflection<TblTransacciones, ConexionDatosHGInet.TblTransacciones>(tbl_transaccion);

                // Invoca el método de envío
                obj_var_globales.EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                obj_var_globales.IdAplicativo = autenticacion.App_Codigo;
                obj_var_globales.IdEdicion = autenticacion.App_Edicion_Codigo;
                obj_var_globales.AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                obj_var_globales.PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                obj_var_globales.MesActual = DateTime.Now.Month;
                obj_var_globales.NombreAplicacion = Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(autenticacion.App_Codigo));
                obj_var_globales.BaseDatosSql = autenticacion.BD_Nombre;
                obj_var_globales.servidor_sql = autenticacion.BD_Servidor;
                obj_var_globales.base_datos = autenticacion.BD_Nombre;
                obj_var_globales.usuario_bd = autenticacion.BD_Usuario;
                obj_var_globales.clave_bd = autenticacion.BD_Clave;
                obj_var_globales.RutaDocumentos = HGICtrlGeneral.Cl_VariablesGlobales.RutaDocumentos;


                Cl_FuncionesGenerales.EnviarMailDocumento(
                    documento_conexion,
                    transaccion_conexion,
                    correo_destino,
                    ref obj_var_globales);

                return correo_destino;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la cantidad de ventas por rango de fechas.
        /// </summary>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_producto">codigo_producto</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>Cantidad de ventas tipo integer</returns>
        public decimal CantidadVentas(string codigo_tercero, string codigo_producto, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                decimal numero_venta = 0;
                numero_venta = (from detalle in context.TblDetalleDocumentos
                                join documento in context.TblDocumentos on new { detalle.IntTransaccion, detalle.IntDocumento, detalle.IntEmpresa } equals new { documento.IntTransaccion, documento.IntDocumento, documento.IntEmpresa }
                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                where (documento.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
                                && (detalle.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
                                && (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                && (transaccion.IntFactura == 1)
                                && (documento.DatFechaGra >= fecha_inicio && documento.DatFechaGra <= fecha_fin)
                                select detalle).ToList().Distinct().Sum(x => x.IntCantidad);

                return numero_venta;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los datos de una transacción
        /// </summary>
        /// <param name="identificacion_tercero">identificacion_tercero</param>
        /// <param name="codigo_vinculado">codigo_vinculado</param>
        /// <returns>Datos de la transacción</returns>
        public List<PedidoPendienteEncabezado> ObtenerPedidosPendientesReporte(string identificacion_tercero, string codigo_vinculado)
        {
            try
            {
                DateTime fecha_actual = Cl_Fecha.GetFecha();
                short tipoTransaccion = 1;

                List<PedidoPendienteEncabezado> pedidos_pendientes =
                            (
                            from pedido in context.QrySaldoPedidos
                            join documento in context.TblDocumentos on new { pedido.IntDocumento, pedido.IntTransaccion } equals new { documento.IntDocumento, documento.IntTransaccion }
                            join tercero in context.TblTerceros on pedido.StrTercero equals tercero.StrIdTercero

                            join producto in context.TblProductos on pedido.StrProducto equals producto.StrIdProducto

                            where (pedido.intEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && (pedido.StrTercero.Equals(identificacion_tercero) || identificacion_tercero.Equals("*"))
                            && (documento.IntVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*"))
                            && (pedido.IntAno == fecha_actual.Year)
                            && (pedido.IntPeriodo == fecha_actual.Month)
                            && documento.TblTransacciones.IntCausacion == tipoTransaccion)
                            group new { pedido, documento, tercero, producto }
                            by new { pedido.IntTransaccion, pedido.IntDocumento }
                            into retorno

                            select new PedidoPendienteEncabezado
                            {
                                Empresa = retorno.FirstOrDefault().pedido.intEmpresa,
                                Anyo = retorno.FirstOrDefault().pedido.IntAno,
                                Periodo = retorno.FirstOrDefault().pedido.IntPeriodo,
                                FechaDocumento = retorno.FirstOrDefault().pedido.DatFecha,
                                CodigoTransaccion = retorno.FirstOrDefault().pedido.IntTransaccion,
                                NumeroDocumento = retorno.FirstOrDefault().pedido.IntDocumento,
                                NitTercero = retorno.FirstOrDefault().tercero.IntIdentificacion,
                                NombreTercero = retorno.FirstOrDefault().tercero.StrNombre,
                                Gestion = retorno.FirstOrDefault().pedido.IntGestion,
                                DetallesPedido = (retorno.Select(x => new PedidoPendienteReporte
                                {
                                    Empresa = x.pedido.intEmpresa,
                                    Ano = x.pedido.IntAno,
                                    Periodo = x.pedido.IntPeriodo,
                                    CodigoProducto = x.pedido.StrProducto,
                                    DescripcionProducto = x.producto.StrDescripcion,
                                    NitTercero = x.pedido.StrTercero,
                                    NombreTercero = x.tercero.StrNombre,
                                    OtrosDatosTercero = x.tercero.StrOtrosDatos,
                                    CodigoSucursal = x.documento.StrSucursal,
                                    CodigoVendedor = x.pedido.StrDVendedor,
                                    FechaDocumento = x.pedido.DatFecha,
                                    CodigoTransaccion = x.pedido.IntTransaccion,
                                    NumeroDocumento = x.pedido.IntDocumento,
                                    DocumentoReferencia = x.documento.IntDocRef,
                                    ValorUnitario = x.pedido.IntValor,
                                    ValorTotalDetalle = (x.pedido.IntSaldoFinal * x.pedido.IntValor),
                                    CantidadDocumento = x.pedido.IntPedido,
                                    Despachado = x.pedido.IntDespachado,
                                    Cancelado = x.pedido.IntCancelado,
                                    SaldoFinal = x.pedido.IntSaldoFinal,
                                    CodigoBodega = x.pedido.IntBodega,
                                    CodigoReferencia = x.documento.StrReferencia,
                                    Id = x.pedido.IntId,
                                    Observacion = x.documento.StrObservaciones,
                                }).ToList())
                            }).ToList();

                Ctrl_Transacciones transacciones_bd = new Ctrl_Transacciones(autenticacion);

                foreach (var item in pedidos_pendientes)
                {
                    List<string> productos_pedido = item.DetallesPedido.Select(x => x.CodigoProducto).Distinct().ToList();

                    List<PedidoPendienteReporte> nuevos_detalles = new List<PedidoPendienteReporte>();

                    foreach (var producto in productos_pedido)
                    {
                        PedidoPendienteReporte nuevo_item = new PedidoPendienteReporte();
                        List<PedidoPendienteReporte> producto_detalle = item.DetallesPedido.Where(x => x.CodigoProducto.Equals(producto)).ToList();

                        nuevo_item.Empresa = producto_detalle.FirstOrDefault().Empresa;
                        nuevo_item.Ano = producto_detalle.FirstOrDefault().Ano;
                        nuevo_item.Periodo = producto_detalle.FirstOrDefault().Periodo;
                        nuevo_item.CodigoProducto = producto_detalle.FirstOrDefault().CodigoProducto;
                        nuevo_item.DescripcionProducto = producto_detalle.FirstOrDefault().DescripcionProducto;
                        nuevo_item.NitTercero = producto_detalle.FirstOrDefault().NitTercero;
                        nuevo_item.NombreTercero = producto_detalle.FirstOrDefault().NombreTercero;
                        nuevo_item.OtrosDatosTercero = producto_detalle.FirstOrDefault().OtrosDatosTercero;
                        nuevo_item.CodigoSucursal = producto_detalle.FirstOrDefault().CodigoSucursal;
                        nuevo_item.CodigoVendedor = producto_detalle.FirstOrDefault().CodigoVendedor;
                        nuevo_item.FechaDocumento = producto_detalle.FirstOrDefault().FechaDocumento;
                        nuevo_item.CodigoTransaccion = producto_detalle.FirstOrDefault().CodigoTransaccion;
                        nuevo_item.NombreTransaccion = producto_detalle.FirstOrDefault().NombreTransaccion;
                        nuevo_item.NumeroDocumento = producto_detalle.FirstOrDefault().NumeroDocumento;
                        nuevo_item.DocumentoReferencia = producto_detalle.FirstOrDefault().DocumentoReferencia;
                        nuevo_item.ValorUnitario = producto_detalle.FirstOrDefault().ValorUnitario;
                        nuevo_item.CantidadDocumento = producto_detalle.Sum(x => x.CantidadDocumento);
                        nuevo_item.Despachado = producto_detalle.Sum(x => x.Despachado);
                        nuevo_item.Cancelado = producto_detalle.Sum(x => x.Cancelado);
                        nuevo_item.SaldoFinal = producto_detalle.Sum(x => x.SaldoFinal);
                        nuevo_item.CodigoBodega = producto_detalle.FirstOrDefault().CodigoBodega;
                        nuevo_item.CodigoReferencia = producto_detalle.FirstOrDefault().CodigoReferencia;
                        nuevo_item.Id = producto_detalle.FirstOrDefault().Id;
                        nuevo_item.Observacion = producto_detalle.FirstOrDefault().Observacion;
                        nuevo_item.ValorTotalDetalle = (nuevo_item.SaldoFinal * nuevo_item.ValorUnitario);
                        nuevos_detalles.Add(nuevo_item);
                    }

                    item.DetallesPedido = new List<PedidoPendienteReporte>();
                    item.DetallesPedido = nuevos_detalles;

                    TblTransacciones datos_transaccion = transacciones_bd.ConsultarTransaccion(autenticacion.App_Parametros.UsuarioCodigoEmpresa, item.CodigoTransaccion);

                    if (datos_transaccion != null)
                        item.NombreTransaccion = datos_transaccion.StrDescripcion;
                }

                return pedidos_pendientes;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Indicadores
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los indicadores de los clientes por mes
        /// </summary>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <param name="usuario">usuario</param>
        /// <returns>Indicadores de los clientes por mes</returns>
        public Crecimiento Indicadores(DateTime fecha_inicial, DateTime fecha_final, string usuario)
        {
            try
            {
                Crecimiento indicador = new Crecimiento();
                indicador.Nombre = "Clientes con Ventas";

                List<CrecimientoValores> clientes = (from _documento in context.TblDocumentos
                                                     join transaccion in context.TblTransacciones on _documento.IntTransaccion equals transaccion.IntIdTransaccion
                                                     where (_documento.DatFecha >= fecha_inicial && _documento.DatFecha <= fecha_final)
                                                     && (_documento.StrUsuarioGra.Equals(usuario) || usuario.Equals("*"))
                                                     && (transaccion.IntFactura == 1)
                                                     orderby _documento.DatFecha ascending
                                                     group _documento by new { _documento.DatFecha.Month, _documento.DatFecha.Year } into reporte
                                                     select reporte).AsEnumerable().Select(indi => new CrecimientoValores
                                                     {
                                                         Anyo = indi.FirstOrDefault().DatFecha.Year,
                                                         Mes = indi.FirstOrDefault().DatFecha.Month,
                                                         NombreMes = Cl_Fecha.MesLetras(indi.FirstOrDefault().DatFecha.Month),
                                                         Valor = indi.Select(x => x.StrTercero).Distinct().Count(),
                                                         CrecimientoIndicador = 0,
                                                         CrecimientoPorcentual = 0,
                                                         NombreCrecimiento = "Igual"
                                                     }).ToList();

                clientes = clientes.OrderBy(a => a.Anyo).ThenBy(m => m.Mes).ToList();

                indicador.Valores = new List<CrecimientoValores>();

                long diferencia_mes = Cl_Fecha.Diferencia(fecha_inicial, fecha_final, Cl_Fecha.DateInterval.Month) + 1;

                DateTime fecha_temp = fecha_inicial;

                for (int i = 0; i < diferencia_mes; i++)
                {
                    if (i >= 1)
                    {
                        fecha_temp = fecha_temp.AddMonths(1);
                    }

                    indicador.Valores.Add(new CrecimientoValores() { NombreCrecimiento = "Igual", CrecimientoIndicador = 0, CrecimientoPorcentual = 0, Valor = 0, Anyo = fecha_temp.Year, Mes = fecha_temp.Month, NombreMes = Cl_Fecha.MesLetras(fecha_temp.Month) });
                }

                CrecimientoValores indicador_anterior = null;

                if (clientes.Count() > 0)
                {
                    foreach (var item in indicador.Valores)
                    {
                        CrecimientoValores indicador_qry = clientes.Where(ind => ind.Anyo == item.Anyo && ind.Mes == item.Mes).FirstOrDefault();

                        //El indicador no es el primer item y el valor existe en el qry
                        if (indicador_anterior != null && indicador_qry != null)
                        {
                            item.CrecimientoIndicador = (indicador_anterior.Valor > 0) ? ((indicador_qry.Valor - indicador_anterior.Valor) / indicador_anterior.Valor) : 0;
                            item.Valor = indicador_qry.Valor;
                        }
                        else if (indicador_anterior != null && indicador_qry == null)
                        {
                            item.CrecimientoIndicador = (indicador_anterior.Valor > 0) ? ((item.Valor - indicador_anterior.Valor) / indicador_anterior.Valor) : 0;
                        }
                        else if (indicador_anterior == null && indicador_qry == null)
                        {
                            item.CrecimientoIndicador = 0;
                        }
                        else
                        {
                            if (indicador_qry.Valor == 0)
                                item.CrecimientoIndicador = 0;
                            else
                                item.CrecimientoIndicador = 1;

                            item.Valor = indicador_qry.Valor;
                        }

                        //Calcula el porcentaje de crecimiento
                        item.CrecimientoPorcentual = item.CrecimientoIndicador * 100;

                        if (item.CrecimientoIndicador < 0)
                            item.NombreCrecimiento = "Decrecimiento";
                        else if (item.CrecimientoIndicador > 0)
                            item.NombreCrecimiento = "Crecimiento";

                        indicador_anterior = indicador_qry;
                    }
                }

                indicador.Valores = indicador.Valores.OrderByDescending(a => a.Anyo).ThenByDescending(m => m.Mes).ToList();

                return indicador;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Totaliza y realiza los procesos auxiliares del documento y envía email.
        /// </summary>
        /// <param name="documento">documento</param>
        /// <param name="agrego_documento">agrego_documento</param>
        /// <param name="envia_email">envia_email</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>TblDocumentos</returns>
        public TblDocumentos ProcesoDocumento(TblDocumentos documento, bool agrego_documento, short envia_email, TblTransacciones transaccion = null, bool enviar_dian = false, bool enviar_dian_asincrono = false)
        {
            try
            {
                // establecer conexión
                // Cl_Conexion.Establecer(this.IdAplicativo, this.Conexion.EmpresaNit, this.CodigoEmpresa, documento.IntAno, documento.IntPeriodo, this.Usuario, this.Conexion.EmpresaServidor, this.Conexion.EmpresaBaseDatos, this.Conexion.UsuarioBaseDatos, this.Conexion.ClaveBaseDatos, this.Conexion.ModoAutenticacion.ToString());
                ObjVariablesGlobales obj_var_globales = new ObjVariablesGlobales();
                // valida si la transacción es nula y la obtiene
                if (transaccion == null)
                {
                    // obtiene la información de la transacción

                    DataTable Transacciones = Cl_FuncionesBD.GetTabla("TblTransacciones", documento.IntTransaccion, 0, ref obj_var_globales);

                    // convierte el DataTable al objeto
                    transaccion = ConexionDatosHGInet.Convertir.DataTableToList2<TblTransacciones>(Transacciones).FirstOrDefault();
                }

                //Si la variable envia_email y el parametro IntEmailAuto se encuentran true se envia el email, de lo contrario el email no será enviado.
                bool envio_email_doc = false;

                if (envia_email == 1 && transaccion.IntEmailAuto == 1)
                    envio_email_doc = true;

                var datos_flag = obj_var_globales.RutaDocumentos;

                HGICtrlGeneral.Cl_VariablesGlobales.RutaDocumentos = Cl_Dms.ObtenerCarpeta(HGICtrlGeneral.Cl_VariablesGlobales.RutaDocumentos, autenticacion.Empresa_Identificacion, autenticacion.Codigo_Cia, autenticacion.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Documento, true);
                HGICtrlGeneral.Cl_VariablesGlobales.MostrarBarraEstado = false;

                Cl_FuncionesGenerales.CodRespuesta = new List<string>();

                //REPARAR EL PARAMETRO FORM()
                ////Totaliza y realiza los procesos auxiliares del documento, envía email.
                ObjVariablesGlobales obj_variables_globales = null;
                //Respuesta respuesta_procesos = Cl_FuncionesGenerales.GrabarProcesosDocumento(ref documento, ref transaccion, 0, false, false, true, ref agrego_documento, envio_email_doc, transaccion.IntFormatoFactura, new Form(), false, enviar_dian, enviar_dian_asincrono, ref obj_variables_globales);

                //Cl_RegistroLog.EscribirLog(new ApplicationException("Respuesta GrabarProcesosDocumento " + documento.IntTransaccion + "-" + documento.IntDocumento + ": " + respuesta_procesos.Mensaje), MensajeCategoria.Auditoria, MensajeTipo.Ninguno, MensajeAccion.ninguna);

                //bool carga_excepcion = ValidarRespuesta(respuesta_procesos.IdRespuesta);

                //// si se genera error en el proceso lanza la excepción
                //if (carga_excepcion && !string.IsNullOrWhiteSpace(respuesta_procesos.Mensaje))
                //    throw new ApplicationException(respuesta_procesos.Mensaje, respuesta_procesos.Excepcion);

                //TblDocumentos tmp_documento = new TblDocumentos();
                ////tmp_documento.GenericDetach<TblDocumentos>();
                //tmp_documento = ObtenerIdSeguridad(documento.IdSeguridad);

                TblDocumentosModelo documentoModelo = ObtenerIdSeguridad(documento.IdSeguridad);
                TblDocumentosConexion tmp_documento = MapByReflection<TblDocumentosModelo, TblDocumentosConexion>(documentoModelo);

                //Valida si la transacción es de tipo documento electrónico y si no se realiza el envio automatico a la dian desde WS para crear el registro en TblFacturaE
                try
                {
                    if (enviar_dian == false && transaccion.IntTipoDocumentoElectronico != 0)
                    {
                        Cl_FuncionesGenerales.CreaDatosFacturaElectronica(tmp_documento, ref obj_variables_globales);
                    }
                }
                catch (Exception excepcion)
                {
                    Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.Servicio, MensajeTipo.Error, MensajeAccion.creacion);
                }

                HGIData.Modelo.TblDocumentos tmp_documento_modelo = MapByReflection<TblDocumentosConexion, TblDocumentosModelo>(tmp_documento);

                return tmp_documento_modelo;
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
        /// Valida estado documento DIAN
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="anyo">anyo</param>
        /// <param name="periodo">periodo</param>
        public void ValidarEstadoDian(string codigo_transaccion, int numero_documento, int anyo, int periodo)
        {
            try
            {
                // establecer conexión
                //Cl_Conexion.Establecer(this.IdAplicativo, this.Conexion.EmpresaNit, this.CodigoEmpresa, anyo, periodo, this.Usuario, this.Conexion.EmpresaServidor, this.Conexion.EmpresaBaseDatos, this.Conexion.UsuarioBaseDatos, this.Conexion.ClaveBaseDatos, this.Conexion.ModoAutenticacion.ToString());

                ObjVariablesGlobales obj_var_globales = new ObjVariablesGlobales();

                obj_var_globales.EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                obj_var_globales.IdAplicativo = autenticacion.App_Codigo;
                obj_var_globales.IdEdicion = autenticacion.App_Edicion_Codigo;
                obj_var_globales.AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                obj_var_globales.PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                obj_var_globales.MesActual = DateTime.Now.Month;
                obj_var_globales.NombreAplicacion = Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(autenticacion.App_Codigo));
                obj_var_globales.BaseDatosSql = autenticacion.BD_Nombre;
                obj_var_globales.servidor_sql = autenticacion.BD_Servidor;
                obj_var_globales.base_datos = autenticacion.BD_Nombre;
                obj_var_globales.usuario_bd = autenticacion.BD_Usuario;
                obj_var_globales.clave_bd = autenticacion.BD_Clave;

                if (Cl_FuncionesBD.ValidaModificarDocumento(codigo_transaccion, numero_documento, ref obj_var_globales) == false)
                {
                    throw new ApplicationException(string.Format("El documento {0}  de la transacción {1}, se encuentra sincronizado a la Dian", numero_documento, codigo_transaccion));
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la información del documento
        /// </summary>
        /// <param name="documento">documento</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Documento validado</returns>
        public Documento Validar(Documento documento, Crud operacion)
        {
            #region Datos 1
            short tipoTransaccion = 1;

            // valida objeto recibido
            if (documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "documento", "Documento"));

            // validar el número del documento
            if (documento.Numero < 0)
                throw new ApplicationException(string.Format("El número consecutivo del documento {0} debe ser mayor a cero.", documento.Numero));

            // valida periodo (año y mes)
            if (documento.Fecha.Month != documento.Periodo || documento.Fecha.Year != documento.Ano)
                throw new ArgumentException(string.Format("La fecha no corresponde con el periodo indicado."));

            // valida la empresa del documento con respecto a la empresa de autenticación
            if (documento.Empresa != autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                throw new ArgumentException(string.Format("La empresa del documento no corresponde con la empresa de autenticación."));


            //VALIDA LOS CAMPOS EN BLANCO.
            #region ValidacionesDatosNull

            if (documento.Ano == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Ano", "Short"));

            if (documento.Periodo == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Periodo", "Short"));

            if (string.IsNullOrWhiteSpace(documento.Transaccion))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Transaccion", "String"));

            if (string.IsNullOrWhiteSpace(documento.Tercero))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Tercero", "String"));

            if (string.IsNullOrWhiteSpace(documento.Vinculado))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Vinculado", "String"));

            if (string.IsNullOrWhiteSpace(documento.TerceroAuxiliar))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "TerceroAuxiliar", "String"));

            if (string.IsNullOrWhiteSpace(documento.Bodega))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Bodega", "String"));

            if (string.IsNullOrWhiteSpace(documento.BodegaDestino))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "BodegaDestino", "String"));

            if (string.IsNullOrWhiteSpace(documento.Referencia))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Referencia", "String"));

            if (string.IsNullOrWhiteSpace(documento.Local))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Local", "String"));

            if (string.IsNullOrWhiteSpace(documento.Transportador))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "Transportador", "String"));

            #endregion

            // valida que el período del documento esté abierto (0)
            Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
            if (_calendario.PeriodoGuardado(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Ano, documento.Periodo, (short)ConexionDatosHGInet.HGInet.Version.ObtenerIdAplicacion("HGInet Administrativo")))
                throw new ApplicationException(string.Format("El periodo {0} de {1} se encuentra guardado; el documento no se creó.", documento.Periodo, documento.Ano));

            // obtener la transacción del documento
            Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);

            // valida la transacción de tipo documento
            TblTransacciones transaccion = _transaccion.Validar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Transaccion, tipoTransaccion);

            Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);

            //valida la existencia y estado del tercero
            TblTerceros tercero = _tercero.ConsultarPorCodigo(documento.Tercero);

            if (tercero == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el tercero", documento.Tercero));

            if (tercero.IntTEstado == 0)
                throw new ApplicationException(string.Format("El tercero {0}, se encuentra inactivo.", documento.Tercero));

            //valida si el tercero tiene dcto comercial asociado
            if (tercero.IntDescuento > 0)
                documento.PorcentajeDescuento = tercero.IntDescuento;

            // valida la existencia del vinculado asociado al tercero
            Ctrl_Vinculados _vinculado = new Ctrl_Vinculados(autenticacion);

            TblVinculados tbl_vinculado = _vinculado.Obtener(documento.Vinculado, documento.Tercero);
            if (tbl_vinculado == null)
                throw new ApplicationException(string.Format("El Vinculado {0}, no se encuentra configurado para el Tercero {1}.", documento.Vinculado, documento.Tercero));

            // valida la existencia del vendedor
            Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
            TblVendedores tbl_vendedor = _vendedor.ConsultarCodigo(documento.Vendedor).FirstOrDefault();
            if (tbl_vendedor == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Vendedor", documento.Vendedor));

            TblTerceros tercero_auxiliar = _tercero.ConsultarPorCodigo(documento.Tercero);

            if (tercero_auxiliar == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el tercero auxiliar", documento.TerceroAuxiliar));

            if (tercero_auxiliar.IntTEstado == 0)
                throw new ApplicationException(string.Format("El tercero auxiliar {0}, se encuentra inactivo.", documento.Tercero));

            /*Si la bodega del vinculado es diferente de cero, la asigna al encabezado del documento*/
            if (!tbl_vinculado.StrBodega.Equals("0"))
                documento.Bodega = tbl_vinculado.StrBodega;

            // valida la existencia de la bodega
            Ctrl_Bodegas _bodega = new Ctrl_Bodegas(autenticacion);

            if (string.IsNullOrWhiteSpace(documento.BodegaDestino) || documento.BodegaDestino.Equals("0") || documento.BodegaDestino.Equals(documento.Bodega))
                documento.BodegaDestino = transaccion.StrBodegaDDef.ToString();

            TblBodegas tbl_bodega = _bodega.Consultar(documento.Bodega);
            if (tbl_bodega == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Bodega", documento.Bodega));

            // valida la existencia de la bodega de destino (aplica para transacciones de traslados)
            TblBodegas tbl_bodega_aux = _bodega.Consultar(documento.BodegaDestino);
            if (tbl_bodega_aux == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Bodega Auxiliar", documento.BodegaDestino));

            // valida la existencia de la referencia
            Ctrl_Referencias _referencia = new Ctrl_Referencias(autenticacion);

            TblReferencias tbl_referencia = _referencia.Consultar(documento.Referencia);
            if (tbl_referencia == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Referencia", documento.Referencia));

            Ctrl_ProductosClase _clase = new Ctrl_ProductosClase(autenticacion);

            //valida si la clase viene null o en cero y le asigna la clase defecto de la transacción.
            if (string.IsNullOrWhiteSpace(documento.Clase) || documento.Clase.Equals("0"))
                documento.Clase = transaccion.StrClaseDef;
            else
            {   // valida la existencia de la clase
                TblClases tbl_clase = _clase.Consultar(documento.Clase);
                if (tbl_clase == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Clase", documento.Clase));
            }

            // valida la existencia del inmueble
            Ctrl_Locales _local = new Ctrl_Locales(autenticacion);

            TblLocales tbl_local = _local.Consultar(documento.Local);
            if (tbl_local == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Local", documento.Local));

            // validar cantidad máxima de caracteres en observaciones
            if (documento.Observaciones != null && documento.Observaciones.Length > 1000)
                throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Observaciones", 1000));

            int dias_plazo = 0;

            if (documento.Vencimiento == DateTime.MinValue)
                documento.Vencimiento = documento.Fecha.Date;

            // valida que la fecha de vencimiento sea mayor que la fecha del documento
            //Se comenta validación según caso 732217
            /*if (documento.Vencimiento.Date < documento.Fecha.Date)
			{
				throw new ApplicationException(string.Format("La fecha de vencimiento {0} debe ser mayor a la del documento {1}.", documento.Vencimiento.ToString(Fecha.formato_fecha_hginet), documento.Fecha.ToString(Fecha.formato_fecha_hginet)));
			}*/
            // valida si la fecha de vencimiento es igual a la fecha del documento
            if (documento.Vencimiento.Date == documento.Fecha.Date)
            {
                documento.Vencimiento = documento.Fecha.AddDays(Convert.ToInt32(tercero.IntPlazo));
            }

            switch (transaccion.IntPlazoDoc)
            {
                //Plazo del Tercero
                case 0:
                    dias_plazo = Convert.ToInt32(tercero.IntPlazo);
                    break;

                //Plazo del Documento
                case 1:
                    TimeSpan ts = documento.Vencimiento - documento.Fecha;
                    dias_plazo = ts.Days;
                    break;

                //Sin plazo
                case 2:
                    dias_plazo = 0;
                    break;

                //Defecto - captura el valor recibido en el objeto del documento
                default:
                    bool esDiasPlazo = Int32.TryParse(documento.Plazo, out dias_plazo);

                    if (esDiasPlazo)
                        dias_plazo = Convert.ToInt32(documento.Plazo);
                    break;
            }

            documento.Plazo = dias_plazo.ToString();

            // valida que el valor ingresado del descuento sea en el rango de 0 - 100
            if (documento.PorcentajeDescuento < 0 || documento.PorcentajeDescuento > 100)
                throw new ApplicationException(string.Format("El valor del descuento no puede ser " + documento.PorcentajeDescuento) + "%.");

            // valida el código de la transacción de los detalles del documento y del encabezado
            if (documento.DocumentoDetalle != null && documento.DocumentoDetalle.Any())
            {
                // obtiene los detalles con transacción diferente del encabezado
                List<DocumentoDetalle> detalles_error = documento.DocumentoDetalle.Where(_detalle => !_detalle.Transaccion.Equals(documento.Transaccion)).ToList();

                foreach (DocumentoDetalle item in detalles_error)
                {
                    ApplicationException excepcion_detalle = new ApplicationException(string.Format("La transacción {0} del encabezado no corresponde con la transacción {1} del detalle.", documento.Transaccion, item.Transaccion));

                    item.Error = new Error(Error.CodigoError.VALIDACION, excepcion_detalle);
                }

                if (detalles_error.Any())
                    throw new ApplicationException("El código de la transacción en los detalles del documento, no corresponde con el código de la transacción del encabezado.");

            }

            // obtiene el documento
            TblDocumentos doc = ObtenerDocumento(documento.Empresa, documento.Transaccion, documento.Numero);

            if (operacion == Crud.Insertar)
            {
                if (documento.Numero == 0)
                {
                    // obtiene el próximo consecutivo si el número de documento es 0
                    documento.Numero = ObtenerConsecutivo(documento.Empresa, documento.Transaccion);
                }
                else
                {
                    //valida si la transacción controla consecutivo
                    if (transaccion.IntManConsecutivo == 1)
                    {   // obtiene el próximo consecutivo
                        documento.Numero = ObtenerConsecutivo(documento.Empresa, documento.Transaccion);
                    }
                    else if (transaccion.IntManConsecutivo == 0)
                    {
                        // valida la existencia del documento
                        if (doc != null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectExistError, "el documento", documento.Numero));
                    }
                }
            }
            else if (operacion == Crud.Actualizar && doc == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", documento.Numero));

            // almacena la fecha del documento sin hora
            documento.Fecha = documento.Fecha.Date;
            documento.FechaGraba = Cl_Fecha.GetFecha();

            // cartera predeterminada
            if (transaccion.IntDefaultCartera == 1)
                documento.Cartera = 1;

            //valida si el año cartera viene en cero y le asigna el año del documento.
            if (documento.AnyoCartera == 0 || documento.AnyoCartera == null)
                documento.AnyoCartera = documento.Ano;
            //valida si el periodo cartera viene en cero y le asigna el periodo del documento.
            if (documento.PeriodoCartera == 0 || documento.PeriodoCartera == null)
                documento.PeriodoCartera = documento.Periodo;

            #endregion

            #region Datos 2

            // valida la existencia de la sucursal
            Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(autenticacion);

            TblSucursales tbl_sucursales = _sucursal.Consultar(documento.Sucursal);
            if (tbl_sucursales == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Sucursal", documento.Sucursal));

            if (string.IsNullOrWhiteSpace(documento.CentroCosto) || documento.CentroCosto.Equals("0"))
                documento.CentroCosto = transaccion.StrCCostoDef;

            if (string.IsNullOrWhiteSpace(documento.SubcentroCosto) || documento.SubcentroCosto.Equals("0"))
                documento.SubcentroCosto = transaccion.StrSubCCostoDef;

            // valida la existencia del centro de costo
            Ctrl_CentrosCostos _ccosto = new Ctrl_CentrosCostos(autenticacion);

            TblCCosto tbl_costo = _ccosto.Consultar(documento.CentroCosto);
            if (tbl_costo == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el CentroCosto", documento.CentroCosto));

            // valida la existencia del subcentro de costo
            Ctrl_SubcentrosCostos _subcentro_costo = new Ctrl_SubcentrosCostos(autenticacion);

            TblSubCCosto tbl_subcosto = _subcentro_costo.Consultar(documento.SubcentroCosto);
            if (tbl_subcosto == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el SubcentroCosto", documento.SubcentroCosto));

            // valida la existencia del tipo de evento
            TblTiposEvento tbl_tipo_evento = (from _evento in context.TblTiposEvento
                                              where _evento.StrIdTipo.Equals(documento.TipoEvento)
                                              select _evento).FirstOrDefault();

            if (tbl_tipo_evento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el TipoEvento", documento.TipoEvento));

            // valida la existencia de la moneda
            Ctrl_Monedas _moneda = new Ctrl_Monedas(autenticacion);
            TblMonedas tbl_moneda = _moneda.Consultar(documento.Moneda);

            if (tbl_moneda == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Moneda", documento.Moneda));

            // valida la existencia del producto principal
            Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
            TblProductos tbl_producto = _producto.Consultar(documento.ProductoP);

            if (tbl_producto == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el ProductoP", documento.ProductoP));

            // valida la existencia del transportador
            Ctrl_Transportadores _transportador = new Ctrl_Transportadores(autenticacion);
            TblTransportadores tbl_transportador = _transportador.Consultar(documento.Transportador);

            if (tbl_transportador == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Transportador", documento.Transportador));

            // valida si cuotas es número no negativo
            if (documento.Cuotas < 0)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Cuotas", documento.Cuotas));

            // valida los valores que toma el intervalo de cuotas			
            if ((documento.IntervaloCuotas != IntervaloCuotas.SEMANAL.GetHashCode()) &&
                (documento.IntervaloCuotas != IntervaloCuotas.CATORCENAL.GetHashCode()) &&
                (documento.IntervaloCuotas != IntervaloCuotas.QUINCENAL.GetHashCode()) &&
                (documento.IntervaloCuotas != IntervaloCuotas.MENSUAL.GetHashCode()) &&
                (documento.IntervaloCuotas != IntervaloCuotas.QUINCE_DIAS.GetHashCode()))
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el intervalo de cuotas", documento.IntervaloCuotas));

            // valida si la transacción permite descuento financiero
            if (transaccion.IntDescuentoFin == 1)
            {
                if (!documento.FechaDescuentoFinanciero.HasValue)
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "FechaDescuentoFinanciero", "DateTime"));
                else if (documento.Fecha > documento.FechaDescuentoFinanciero.Value)
                    throw new ApplicationException(string.Format("La fecha de descuento financiero {0} debe ser mayor a la del documento {1}." + documento.FechaDescuentoFinanciero.Value.ToString(Cl_Fecha.formato_fecha_hginet), documento.Fecha.ToString(Cl_Fecha.formato_fecha_hginet)));

                // valida que el valor ingresado del descuento financiero sea en el rango de 0 - 100
                if (documento.PorcentajeDescuentoFinanciero < 0 || documento.PorcentajeDescuentoFinanciero > 100)
                    throw new ApplicationException(string.Format("El valor del descuento financiero no puede ser " + documento.PorcentajeDescuentoFinanciero) + "%.");
            }
            else
            {
                if (documento.PorcentajeDescuentoFinanciero > 0)
                    throw new ApplicationException(string.Format("La transacción {0} no permite descuento financiero.", transaccion.IntIdTransaccion));
            }

            #endregion

            #region Validar dato cero en maestros

            // obtener los parámetros de configuración general
            Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);

            General parametros_general = _empresa.ObtenerParametrosGeneral();

            // validar que el objeto no permita datos en cero
            if (parametros_general.IntPermiteDatoCero == 0)
                ValidarDatosCero(documento, transaccion);

            #endregion

            #region Valores

            #endregion

            return documento;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos que no pueden estar con valor cero
        /// </summary>
        /// <param name="documento">documento</param>
        public void ValidarDatosCero(Documento documento, TblTransacciones transaccion)
        {

            if (transaccion.IntVendedor == 1)
            {
                if (documento.Vendedor.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "vendedor", documento.Vendedor));
            }

            if (transaccion.IntBodega == 1)
            {
                if (documento.Bodega.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "bodega", documento.Bodega));
            }

            if (transaccion.IntManReferencia == 1)
            {
                if (documento.Referencia.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "referencia", documento.Referencia));
            }

            if (transaccion.IntManClase == 1)
            {
                if (documento.Clase.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "clase", documento.Clase));
            }


            if (transaccion.IntLocalEnc == 1)
            {
                if (documento.Local.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "local", documento.Local));
            }

            if (transaccion.IntManSucursal == 1)
            {
                if (documento.Sucursal.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "sucursal", documento.Sucursal));
            }

            if (transaccion.IntManCCosto == 1)
            {
                if (documento.CentroCosto.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "centro de costo", documento.CentroCosto));
            }

            if (transaccion.IntManSubCCosto == 1)
            {
                if (documento.SubcentroCosto.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "subcentro de costo", documento.SubcentroCosto));
            }

            if (transaccion.IntManEvento == 1)
            {
                if (documento.TipoEvento.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "tipo de evento", documento.TipoEvento));
            }

            if (transaccion.IntManMoneda == 1)
            {
                if (documento.Moneda.Equals("0"))
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "moneda", documento.Moneda));
            }
        }

        /// <summary>
        /// Indica si debe o no retornar la excepción con el mensaje de la respuesta.
        /// </summary>
        /// <param name="id_respuesta"></param>
        /// <returns>Bool</returns>
        public bool ValidarRespuesta(List<string> id_respuesta)
        {
            try
            {
                foreach (string item in id_respuesta)
                {
                    if (!item.Equals("1"))
                        return true;
                }

                return false;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        #endregion

        #region Convertir HGI Servicios web 
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="tbl_documentos" type="TblDocumentos">objeto de base de datos</param>
        /// <returns type="Documento">objeto de servicios</returns>
        public Documento ConvertirWS(TblDocumentos objeto_bd)
        {
            try
            {
                Documento retorno = new Documento();
                DocumentoDetallePago documentoDetallePago = new DocumentoDetallePago();
                Oportunidades oportunidades = new Oportunidades();
                DocumentoDetalle documentoDetalle = new DocumentoDetalle();

                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
                Ctrl_FuncionesBD ctrl_FuncionesBD = new Ctrl_FuncionesBD(autenticacion);

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, " objeto_bd", "TblDocumentos"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                retorno.Numero = objeto_bd.IntDocumento;
                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Vencimiento = objeto_bd.DatVencimiento;
                retorno.Tercero = (objeto_bd.StrTercero != null) ? objeto_bd.StrTercero : "0";
                retorno.Vinculado = objeto_bd.IntVinculado;
                retorno.TerceroAuxiliar = objeto_bd.StrTerceroAux;
                retorno.Vendedor = objeto_bd.StrDVendedor;
                retorno.Transportador = objeto_bd.StrTransportador;
                retorno.BodegaDestino = objeto_bd.IntBodegaDes;
                retorno.Bodega = objeto_bd.IntBodega;
                retorno.Clase = objeto_bd.StrClase;
                retorno.Moneda = objeto_bd.StrMoneda;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.DocumentoReferencia = objeto_bd.IntDocRef;
                retorno.ProductoP = objeto_bd.StrProductoP;
                retorno.CantidadP = objeto_bd.IntCantidadP;
                retorno.BaseP = objeto_bd.IntBaseP;
                retorno.TipoEvento = objeto_bd.StrTipoEvento;
                retorno.TransaccionAuxiliar = objeto_bd.IntTranAux;
                retorno.Local = objeto_bd.StrLocal;
                retorno.Referencia = objeto_bd.StrReferencia;
                retorno.Referencia1 = objeto_bd.StrReferencia1;
                retorno.Referencia2 = objeto_bd.StrReferencia2;
                retorno.Referencia3 = objeto_bd.StrReferencia3;
                retorno.Plazo = objeto_bd.StrPlazo;
                retorno.TipoDocumento = objeto_bd.IntTipoDoc;
                retorno.Valor = objeto_bd.IntValor;
                retorno.Subtotal = objeto_bd.IntSubtotal;
                retorno.DescuentoTotalDocumento = objeto_bd.IntDDescuento;
                retorno.Iva = objeto_bd.IntIva;
                retorno.ValorImpuesto1 = objeto_bd.IntVrImpuesto1;
                retorno.Fletes = objeto_bd.IntFletes;
                retorno.Intereses = objeto_bd.IntIntereses;
                retorno.OtrosCobros = objeto_bd.IntOtrosCobros;
                retorno.Total = objeto_bd.IntTotal;
                retorno.ReteFte = objeto_bd.IntRetFte;
                retorno.ReteCREE = objeto_bd.IntRetCree;
                retorno.ReteIVA = objeto_bd.IntRetIva;
                retorno.ReteICA = objeto_bd.IntRetIca;
                retorno.Neto = objeto_bd.IntNeto;
                retorno.CostoAgregado = objeto_bd.IntCostoAgregado;
                retorno.Pago = objeto_bd.IntPago;
                retorno.Cambio = objeto_bd.IntCambio;
                retorno.Observaciones = objeto_bd.StrObservaciones.FormatString();
                retorno.PasoCupo = objeto_bd.IntPasoCupo;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Gestion = objeto_bd.IntGestion;
                retorno.TotalesManual = objeto_bd.IntTotalesManual;
                retorno.Impresiones = objeto_bd.Impresiones;
                retorno.Pedido = objeto_bd.IntPedido;
                retorno.PorcentajeDescuento = objeto_bd.IntPorDescuento;
                retorno.PorcentajeDescuentoFinanciero = objeto_bd.IntPorDescuentoFin;
                retorno.ValorDescuentoFinanciero = objeto_bd.IntValDescuentoFin;
                retorno.FechaDescuentoFinanciero = objeto_bd.DatFeclDescuentoFin;
                retorno.Registros = objeto_bd.IntRegistros;
                retorno.Cartera = objeto_bd.IntCartera;
                retorno.Cuotas = objeto_bd.IntCuotas;
                retorno.IntervaloCuotas = objeto_bd.IntIntervaloCuotas;
                retorno.Puntos = objeto_bd.IntPuntos;
                retorno.Caja = objeto_bd.IntCaja;
                retorno.Turno = objeto_bd.IntTurno;
                retorno.TCantidad = objeto_bd.IntTCantidad;
                retorno.Valor1 = objeto_bd.IntValor1;
                retorno.Valor2 = objeto_bd.IntValor2;
                retorno.Valor3 = objeto_bd.IntValor3;
                retorno.Valor4 = objeto_bd.IntValor4;
                retorno.Fecha1 = objeto_bd.DatFecha1;
                retorno.Fecha2 = objeto_bd.DatFecha2;
                retorno.Fecha3 = objeto_bd.DatFecha3;
                retorno.Fecha4 = objeto_bd.DatFecha4;
                retorno.ValorParametro1 = objeto_bd.IntValorPar1;
                retorno.ValorParametro2 = objeto_bd.IntValorPar2;
                retorno.ValorParametro3 = objeto_bd.IntValorPar3;
                retorno.ValorParametro4 = objeto_bd.IntValorPar4;
                retorno.FechaGraba = objeto_bd.DatFechaGra;
                retorno.UsuarioGraba = objeto_bd.StrUsuarioGra;
                retorno.PorIntereses = objeto_bd.intPorIntereses;
                retorno.NombreVendedor = (objeto_bd.TblVendedores != null) ? objeto_bd.TblVendedores.StrNombre : "";
                retorno.NombreTercero = (objeto_bd.TblTerceros != null) ? objeto_bd.TblTerceros.StrNombre : "";
                retorno.DatosTercero = (objeto_bd.TblTerceros != null) ? ctrl_Terceros.ConvertirWS(objeto_bd.TblTerceros) : null;
                retorno.ParametroDocumento = objeto_bd.StrParametroDoc;
                retorno.MontoEscrito = ctrl_FuncionesBD.MontoEscrito(retorno.Neto, "PESOS");
                retorno.PeriodoCartera = objeto_bd.IntPeriodoCartera;
                retorno.AnyoCartera = objeto_bd.IntAnoCartera;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.ConceptoDocAdicional = (!string.IsNullOrWhiteSpace(objeto_bd.StrConceptoDocAdicional)) ? objeto_bd.StrConceptoDocAdicional : "0";
                retorno.FormaPagoDIAN = (!string.IsNullOrWhiteSpace(objeto_bd.StrFormaDePagoDian)) ? objeto_bd.StrFormaDePagoDian : "1";
                retorno.TipoCartera = objeto_bd.StrFormaDePagoDian;
                retorno.CodigoOportunidad = (objeto_bd.StrOportunidad != null) ? objeto_bd.StrOportunidad : "0";
                retorno.DatosOportunidad = (objeto_bd.TblOportunidades != null) ? oportunidades.Convertir(objeto_bd.TblOportunidades) : null;
                retorno.DependenciaAuxiliar = (!string.IsNullOrWhiteSpace(objeto_bd.IntDependenciaAux)) ? objeto_bd.IntDependenciaAux : "0";
                retorno.TransaccionCostos = (!string.IsNullOrWhiteSpace(objeto_bd.StrTranCostos)) ? objeto_bd.StrTranCostos : "0";
                retorno.DocumentoCostos = (!string.IsNullOrWhiteSpace(objeto_bd.StrDocCostos)) ? objeto_bd.StrDocCostos : "0";

                if (string.IsNullOrWhiteSpace(objeto_bd.StrLoteP))
                    retorno.LoteP = "0";
                else
                    retorno.LoteP = objeto_bd.StrLoteP;

                if (objeto_bd.TblDetalleDocumentos.Any())
                    retorno.DocumentoDetalle = (from documento_detalle in objeto_bd.TblDetalleDocumentos select documentoDetalle.Convertir(documento_detalle)).ToList();

                if (objeto_bd.TblDocumentosPago.Any())
                    retorno.FormaPago = (from forma_pago in objeto_bd.TblDocumentosPago select documentoDetallePago.Convertir(forma_pago)).ToList();

                return retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="Documento">objeto de servicios</param>
        /// <returns type="TblDocumentos">objeto de base de datos</returns>
        public TblDocumentos ConvertirWS(Documento objeto_ws)
        {
            try
            {
                TblDocumentos retorno = new TblDocumentos();

                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Documento"));

                // objeto_ws.Validar();

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                retorno.IntDocumento = objeto_ws.Numero;
                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.DatVencimiento = objeto_ws.Vencimiento;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.IntVinculado = objeto_ws.Vinculado;
                retorno.StrTerceroAux = objeto_ws.TerceroAuxiliar;
                retorno.StrDVendedor = objeto_ws.Vendedor;
                retorno.StrTransportador = objeto_ws.Transportador;
                retorno.IntBodegaDes = objeto_ws.BodegaDestino;
                retorno.IntBodega = objeto_ws.Bodega;
                retorno.StrClase = objeto_ws.Clase;
                retorno.StrMoneda = objeto_ws.Moneda;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.IntDocRef = (!string.IsNullOrWhiteSpace(objeto_ws.DocumentoReferencia)) ? objeto_ws.DocumentoReferencia : "0";
                retorno.StrProductoP = objeto_ws.ProductoP;
                retorno.IntCantidadP = objeto_ws.CantidadP;
                retorno.IntBaseP = objeto_ws.BaseP;
                retorno.StrTipoEvento = objeto_ws.TipoEvento;
                retorno.IntTranAux = objeto_ws.TransaccionAuxiliar;
                retorno.StrLocal = objeto_ws.Local;
                retorno.StrReferencia = objeto_ws.Referencia;
                retorno.StrReferencia1 = objeto_ws.Referencia1;
                retorno.StrReferencia2 = objeto_ws.Referencia2;
                retorno.StrReferencia3 = objeto_ws.Referencia3;
                retorno.StrPlazo = objeto_ws.Plazo.ToString();
                retorno.IntTipoDoc = (objeto_ws.TipoDocumento.HasValue) ? objeto_ws.TipoDocumento.Value : (short)0;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntSubtotal = objeto_ws.Subtotal;
                retorno.IntDDescuento = objeto_ws.DescuentoTotalDocumento;
                retorno.IntIva = objeto_ws.Iva;
                retorno.IntVrImpuesto1 = objeto_ws.ValorImpuesto1;
                retorno.IntFletes = objeto_ws.Fletes;
                retorno.IntIntereses = objeto_ws.Intereses;
                retorno.IntOtrosCobros = objeto_ws.OtrosCobros;
                retorno.IntTotal = objeto_ws.Total;
                retorno.IntRetFte = objeto_ws.ReteFte;
                retorno.IntRetCree = objeto_ws.ReteCREE;
                retorno.IntRetIva = objeto_ws.ReteIVA;
                retorno.IntRetIca = objeto_ws.ReteICA;
                retorno.IntNeto = objeto_ws.Neto;
                retorno.IntCostoAgregado = objeto_ws.CostoAgregado;
                retorno.IntPago = objeto_ws.Pago;
                retorno.IntCambio = objeto_ws.Cambio;
                retorno.StrObservaciones = objeto_ws.Observaciones.FormatString();
                retorno.IntPasoCupo = objeto_ws.PasoCupo;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntGestion = objeto_ws.Gestion;
                retorno.IntTotalesManual = objeto_ws.TotalesManual;
                retorno.Impresiones = objeto_ws.Impresiones;
                retorno.IntPedido = objeto_ws.Pedido;
                retorno.IntPorDescuento = objeto_ws.PorcentajeDescuento;
                retorno.IntPorDescuentoFin = objeto_ws.PorcentajeDescuentoFinanciero;
                retorno.IntValDescuentoFin = objeto_ws.ValorDescuentoFinanciero;
                retorno.DatFeclDescuentoFin = objeto_ws.FechaDescuentoFinanciero;
                retorno.IntRegistros = objeto_ws.Registros;
                retorno.IntCartera = objeto_ws.Cartera;
                retorno.IntCuotas = objeto_ws.Cuotas;
                retorno.IntIntervaloCuotas = objeto_ws.IntervaloCuotas;
                retorno.IntPuntos = objeto_ws.Puntos;
                retorno.IntCaja = objeto_ws.Caja;
                retorno.IntTurno = Convert.ToInt16(objeto_ws.Turno);
                retorno.IntTCantidad = objeto_ws.TCantidad;
                retorno.IntValor1 = objeto_ws.Valor1;
                retorno.IntValor2 = objeto_ws.Valor2;
                retorno.IntValor3 = objeto_ws.Valor3;
                retorno.IntValor4 = objeto_ws.Valor4;
                retorno.DatFecha1 = objeto_ws.Fecha1;
                retorno.DatFecha2 = objeto_ws.Fecha2;
                retorno.DatFecha3 = objeto_ws.Fecha3;
                retorno.DatFecha4 = objeto_ws.Fecha4;
                retorno.IntValorPar1 = objeto_ws.ValorParametro1;
                retorno.IntValorPar2 = objeto_ws.ValorParametro2;
                retorno.IntValorPar3 = objeto_ws.ValorParametro3;
                retorno.IntValorPar4 = objeto_ws.ValorParametro4;
                retorno.DatFechaGra = objeto_ws.FechaGraba;
                retorno.StrUsuarioGra = objeto_ws.UsuarioGraba;
                retorno.intPorIntereses = objeto_ws.PorIntereses;
                retorno.StrParametroDoc = objeto_ws.ParametroDocumento;
                retorno.IntPeriodoCartera = objeto_ws.PeriodoCartera;
                retorno.IntAnoCartera = objeto_ws.AnyoCartera;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.StrParametroDoc = "0";
                retorno.StrConceptoDocAdicional = (!string.IsNullOrWhiteSpace(objeto_ws.ConceptoDocAdicional)) ? objeto_ws.ConceptoDocAdicional : "0";
                retorno.StrFormaDePagoDian = (!string.IsNullOrWhiteSpace(objeto_ws.FormaPagoDIAN)) ? objeto_ws.FormaPagoDIAN : "1";
                retorno.StrTipoCartera = (!string.IsNullOrWhiteSpace(objeto_ws.TipoCartera)) ? objeto_ws.TipoCartera : string.Empty;
                retorno.StrOportunidad = (!string.IsNullOrWhiteSpace(objeto_ws.CodigoOportunidad)) ? objeto_ws.CodigoOportunidad : "0";
                retorno.IntCosto1 = (objeto_ws.Costo1 < 0) ? objeto_ws.Costo1 : 0;
                retorno.IntDependenciaAux = (!string.IsNullOrWhiteSpace(objeto_ws.DependenciaAuxiliar)) ? objeto_ws.DependenciaAuxiliar : "0";
                retorno.StrTranCostos = (!string.IsNullOrWhiteSpace(objeto_ws.TransaccionCostos)) ? objeto_ws.TransaccionCostos : "0";
                retorno.StrDocCostos = (!string.IsNullOrWhiteSpace(objeto_ws.DocumentoCostos)) ? objeto_ws.DocumentoCostos : "0";


                if (string.IsNullOrWhiteSpace(retorno.StrLoteP))
                    retorno.StrLoteP = "0";
                else
                    retorno.StrLoteP = retorno.StrLoteP;

                DocumentoDetalle documento_detalles = new DocumentoDetalle();

                if (objeto_ws.DocumentoDetalle.Any())
                {
                    foreach (var documento_detalle in objeto_ws.DocumentoDetalle)
                    {
                        retorno.TblDetalleDocumentos.Add(documento_detalles.Convertir(documento_detalle));
                    }
                }

                return retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Convierte una instancia de HGIData.Modelo.TblTransacciones a ConexionDatosHGInet.TblTransacciones.
        /// Realiza un mapeo explícito propiedad por propiedad.
        /// </summary>
        /// <param name="source">La instancia de HGIData.Modelo.TblTransacciones a convertir.</param>
        /// <returns>Una nueva instancia de ConexionDatosHGInet.TblTransacciones con los datos mapeados, o null si la fuente es null.</returns>
        public ConexionDatosHGInet.TblTransacciones ConvertToConexionDatosHGInet(
            HGIData.Modelo.TblTransacciones source)
        {
            if (source == null)
            {
                return null;
            }

            ConexionDatosHGInet.TblTransacciones destination = new ConexionDatosHGInet.TblTransacciones();

            destination.IntEmpresa = source.IntEmpresa;
            destination.IntIdTransaccion = source.IntIdTransaccion;
            destination.StrDescripcion = source.StrDescripcion;
            destination.IntTipoTransaccion = source.IntTipoTransaccion;
            destination.IntOperacionDoc = source.IntOperacionDoc;
            destination.IntFacturaE = source.IntFacturaE;
            destination.IntFactura = source.IntFactura;
            destination.IntPuntoVenta = source.IntPuntoVenta;
            destination.IntTipoDocumentoElectronico = source.IntTipoDocumentoElectronico;
            destination.IntPagoF3 = source.IntPagoF3;
            destination.IntIva = source.IntIva;
            destination.IntIvaIncluido = source.IntIvaIncluido;
            destination.IntIvaMonofasico = source.IntIvaMonofasico;
            destination.IntManImpuesto1 = source.IntManImpuesto1;
            destination.IntBaseReteFteXTercero = source.IntBaseReteFteXTercero;
            destination.IntBaseReteIvaXTercero = source.IntBaseReteIvaXTercero;
            destination.IntBaseReteCreeAIU = source.IntBaseReteCreeAIU;
            destination.IntActividadCreetercero = source.IntActividadCreetercero;
            destination.IntPrecioUnitario = source.IntPrecioUnitario;
            destination.IntCxC = source.IntCxC;
            destination.IntCxP = source.IntCxP;
            destination.IntRevCartera = source.IntRevCartera;
            destination.IntCarteraOtroPeriodo = source.IntCarteraOtroPeriodo;
            destination.IntSoloNeto = source.IntSoloNeto;
            destination.IntManCuotas = source.IntManCuotas;
            destination.IntIntervaloCuotas = source.IntIntervaloCuotas;
            destination.IntManInteres = source.IntManInteres;
            destination.IntCapPorIntereses = source.IntCapPorIntereses;
            destination.IntCapCartera = source.IntCapCartera;
            destination.IntDefaultCartera = source.IntDefaultCartera;
            destination.IntDctoRef = source.IntDctoRef;
            destination.IntValidaDocRef = source.IntValidaDocRef;
            destination.IntBodega = source.IntBodega;
            destination.IntBodegaDestino = source.IntBodegaDestino;
            destination.IntBodegaAux = source.IntBodegaAux;
            destination.IntVendedor = source.IntVendedor;
            destination.IntVendedorUsuario = source.IntVendedorUsuario;
            destination.IntPedido = source.IntPedido;
            destination.IntGestionPedidos = source.IntGestionPedidos;
            destination.IntVinculado = source.IntVinculado;
            destination.IntImagenes = source.IntImagenes;
            destination.IntCasos = source.IntCasos;
            destination.IntResumen = source.IntResumen;
            destination.IntValidaEstado = source.IntValidaEstado;
            destination.IntImpresionLote = source.IntImpresionLote;
            destination.IntEmailAuto = source.IntEmailAuto;
            destination.IntEmailDependencia = source.IntEmailDependencia;
            destination.IntParametro1 = source.IntParametro1;
            destination.IntOpControlReferencia = source.IntOpControlReferencia;
            destination.IntControlReferencia = source.IntControlReferencia;
            destination.IntPagos = source.IntPagos;
            destination.IntForPagoDIAN = source.IntForPagoDIAN;
            destination.IntConceptoDocAdicional = source.IntConceptoDocAdicional;
            destination.IntGratis = source.IntGratis;
            destination.IntVlrBaseImpto = source.IntVlrBaseImpto;
            destination.IntTalla = source.IntTalla;
            destination.IntColor = source.IntColor;
            destination.IntLote = source.IntLote;
            destination.IntManReferencia = source.IntManReferencia;
            destination.StrTextoReferencia = source.StrTextoReferencia;
            destination.IntValReferencia = source.IntValReferencia;
            destination.IntCapturaTotal = source.IntCapturaTotal;
            destination.IntAjuste = source.IntAjuste;
            destination.IntAjusteValor = source.IntAjusteValor;
            destination.IntDescuento = source.IntDescuento;
            destination.IntCampoProdDet = source.IntCampoProdDet;
            destination.IntBaseImptoDet = source.IntBaseImptoDet;
            destination.IntCapturaDescuento = source.IntCapturaDescuento;
            destination.IntCapPorDescuento = source.IntCapPorDescuento;
            destination.IntDescuentoPrioridad1 = source.IntDescuentoPrioridad1;
            destination.IntDescuentoPrioridad2 = source.IntDescuentoPrioridad2;
            destination.IntDescuentoPrioridad3 = source.IntDescuentoPrioridad3;
            destination.IntDescMaxPrioridad1 = source.IntDescMaxPrioridad1;
            destination.IntDescMaxPrioridad2 = source.IntDescMaxPrioridad2;
            destination.IntDescMaxPrioridad3 = source.IntDescMaxPrioridad3;
            destination.IntDescMaxPrioridad4 = source.IntDescMaxPrioridad4;
            destination.IntDescuentoAplicacion = source.IntDescuentoAplicacion;
            destination.IntValidaPorDescuento = source.IntValidaPorDescuento;
            destination.IntDescuentoFin = source.IntDescuentoFin;
            destination.IntDescuentoFinProd = source.IntDescuentoFinProd;
            destination.IntTipoCosteo = source.IntTipoCosteo;
            destination.IntMuestraCosto = source.IntMuestraCosto;
            destination.IntMuestraExistencias = source.IntMuestraExistencias;
            destination.IntCapturaCosto = source.IntCapturaCosto;
            destination.IntIvaenCosto = source.IntIvaenCosto;
            destination.IntMuestra = source.IntMuestra;
            destination.StrPrefijo = source.StrPrefijo;
            destination.StrResolucion = source.StrResolucion;
            destination.DatFechaAprob = source.DatFechaAprob;
            destination.DatFechaResol = source.DatFechaResol;
            destination.DatFechaIniResol = source.DatFechaIniResol;
            destination.IntDocI = source.IntDocI;
            destination.IntDocF = source.IntDocF;
            destination.StrNumResolucion = source.StrNumResolucion;
            destination.StrIdSetDian = source.StrIdSetDian;
            destination.StrClaveTecnicaDIAN = source.StrClaveTecnicaDIAN;
            destination.IntControlRangos = source.IntControlRangos;
            destination.IntAvisoRango = source.IntAvisoRango;
            destination.IntAvisoRangoDias = source.IntAvisoRangoDias;
            destination.IntMandatario = source.IntMandatario;
            destination.IntManejaAnexos = source.IntManejaAnexos;
            destination.IntVersionFe = source.IntVersionFe;
            destination.IntEstadoFacturaE = source.IntEstadoFacturaE;
            destination.IntDocRefDian = source.IntDocRefDian;
            destination.InDespatchReference = source.InDespatchReference;
            destination.IntAdditionalReference = source.IntAdditionalReference;
            destination.IntFechaAdditionalReference = source.IntFechaAdditionalReference;
            destination.IntReceiptDocument = source.IntReceiptDocument;
            destination.IntAgrupaDetalle = source.IntAgrupaDetalle;
            destination.StrObservaciones = source.StrObservaciones;
            destination.IntObservacionTercero = source.IntObservacionTercero;
            destination.IntManConsecutivo = source.IntManConsecutivo;
            destination.IntControlCambios = source.IntControlCambios;
            destination.IntManLista = source.IntManLista;
            destination.IntCantidadUno = source.IntCantidadUno;
            destination.IntCantidadMinima = source.IntCantidadMinima;
            destination.IntMuestraCantidad = source.IntMuestraCantidad;
            destination.IntManFactor = source.IntManFactor;
            destination.IntCalculoFactor = source.IntCalculoFactor;
            destination.StrFactorTexto = source.StrFactorTexto;
            destination.IntNoCantidadFactor = source.IntNoCantidadFactor;
            destination.IntFactorFactor = source.IntFactorFactor;
            destination.IntTotalCantidadXFactor = source.IntTotalCantidadXFactor;
            destination.IntValidaCantidadFactor = source.IntValidaCantidadFactor;
            destination.IntAsignaFactor = source.IntAsignaFactor;
            destination.IntControlExistencias = source.IntControlExistencias;
            destination.IntManEvento = source.IntManEvento;
            destination.IntManSerie = source.IntManSerie;
            destination.IntIncrementaSerie = source.IntIncrementaSerie;
            destination.IntManSerie1 = source.IntManSerie1;
            destination.IntManSerie2 = source.IntManSerie2;
            destination.IntManSerie3 = source.IntManSerie3;
            destination.IntManDocRefD = source.IntManDocRefD;
            destination.IntManEnsamble = source.IntManEnsamble;
            destination.IntTrEnsamble = source.IntTrEnsamble;
            destination.IntTipoEnsamble = source.IntTipoEnsamble;
            destination.IntEnsamblexBodega = source.IntEnsamblexBodega;
            destination.IntManMenudeo = source.IntManMenudeo;
            destination.IntPermiteAjuste = source.IntPermiteAjuste;
            destination.IntTransaccionPedido = source.IntTransaccionPedido;
            destination.IntTipoComprobante = source.IntTipoComprobante;
            destination.IntVisible = source.IntVisible;
            destination.IntProductoProduccion = source.IntProductoProduccion;
            destination.IntCantidadProduccion = source.IntCantidadProduccion;
            destination.IntVrUnitarioProduccion = source.IntVrUnitarioProduccion;
            destination.IntPermitePago = source.IntPermitePago;
            destination.IntTipoReciboPago = source.IntTipoReciboPago;
            destination.StrConceptoPago = source.StrConceptoPago;
            destination.StrTipoCarteraDiferencia = source.StrTipoCarteraDiferencia;
            destination.IntBloqueaPagoNoTercero = source.IntBloqueaPagoNoTercero;
            destination.IntIncluyeProductoEnsamble = source.IntIncluyeProductoEnsamble;
            destination.IntActualizaIvaIncluido = source.IntActualizaIvaIncluido;
            destination.IntActualizaConsecutivo = source.IntActualizaConsecutivo;
            destination.IntPlazoDoc = source.IntPlazoDoc;
            destination.IntTotalesManual = source.IntTotalesManual;
            destination.IntTipoPedido = source.IntTipoPedido;
            destination.IntCausacion = source.IntCausacion;
            destination.IntTerceroRfcia = source.IntTerceroRfcia;
            destination.StrNombreTerceroRef = source.StrNombreTerceroRef;
            destination.StrTipoTerceroRef = source.StrTipoTerceroRef;
            destination.IntBasesTerceroReferencia = source.IntBasesTerceroReferencia;
            destination.IntGenDocumento = source.IntGenDocumento;
            destination.IntGenDocumentoCar = source.IntGenDocumentoCar;
            destination.IntTransaccionGenDocumento = source.IntTransaccionGenDocumento;
            destination.IntPorcentajeGen = source.IntPorcentajeGen;
            destination.IntDocumentoAuxTerceroAux = source.IntDocumentoAuxTerceroAux;
            destination.StrMonedaDocAux = source.StrMonedaDocAux;
            destination.IntFecha1 = source.IntFecha1;
            destination.IntFecha2 = source.IntFecha2;
            destination.IntFormatoFecha = source.IntFormatoFecha;
            destination.IntManReferencia2 = source.IntManReferencia2;
            destination.StrTextoReferencia2 = source.StrTextoReferencia2;
            destination.IntManReferencia3 = source.IntManReferencia3;
            destination.StrTextoReferencia3 = source.StrTextoReferencia3;
            destination.IntReferenciaDatosLote = source.IntReferenciaDatosLote;
            destination.IntSmartPdfAdjunto = source.IntSmartPdfAdjunto;
            destination.StrCampania = source.StrCampania;
            destination.IntFletes = source.IntFletes;
            destination.IntFleteNoBases = source.IntFleteNoBases;
            destination.IntFleteXCiudad = source.IntFleteXCiudad;
            destination.IntManejaPuntos = source.IntManejaPuntos;
            destination.DatVencePuntos = source.DatVencePuntos;
            destination.IntMuestraTexto1 = source.IntMuestraTexto1;
            destination.IntAnchoRef1 = source.IntAnchoRef1;
            destination.IntUtilidad = source.IntUtilidad;
            destination.IntCapturaEncabezado = source.IntCapturaEncabezado;
            destination.IntManClase = source.IntManClase;
            destination.IntLocalEnc = source.IntLocalEnc;
            destination.IntInicial = source.IntInicial;
            destination.StrBodegaDef = source.StrBodegaDef;
            destination.StrBodegaDDef = source.StrBodegaDDef;
            destination.StrTerceroDef = source.StrTerceroDef;
            destination.StrClaseDef = source.StrClaseDef;
            destination.StrFPAnticiposDef = source.StrFPAnticiposDef;
            destination.StrCCostoDef = source.StrCCostoDef;
            destination.StrSubCCostoDef = source.StrSubCCostoDef;
            destination.StrSucursalesDef = source.StrSucursalesDef;
            destination.StrTransaccionDef = source.StrTransaccionDef;
            destination.StrFormaDePagoDef = source.StrFormaDePagoDef;
            destination.StrConceptoDocAdicionalDef = source.StrConceptoDocAdicionalDef;
            destination.StrTipoCarteraDef = source.StrTipoCarteraDef;
            destination.IntFinal = source.IntFinal;
            destination.IntDiferencia = source.IntDiferencia;
            destination.IntValidaPrecio1 = source.IntValidaPrecio1;
            destination.IntManSucursal = source.IntManSucursal;
            destination.IntManCCosto = source.IntManCCosto;
            destination.IntManSubCCosto = source.IntManSubCCosto;
            destination.IntContFecha = source.IntContFecha;
            destination.IntFechas = source.IntFechas;
            destination.StrFecha1 = source.StrFecha1;
            destination.StrFecha2 = source.StrFecha2;
            destination.StrFecha3 = source.StrFecha3;
            destination.StrFecha4 = source.StrFecha4;
            destination.StrFechaDif = source.StrFechaDif;
            destination.IntBloqueaPrecioMenorCosto = source.IntBloqueaPrecioMenorCosto;
            destination.IntListaPreciosMinimo = source.IntListaPreciosMinimo;
            destination.IntCantidadHoras = source.IntCantidadHoras;
            destination.IntTipoEvento = source.IntTipoEvento;
            destination.IntMoneda = source.IntMoneda;
            destination.IntCargarF8 = source.IntCargarF8;
            destination.IntCCostoDet = source.IntCCostoDet;
            destination.IntImportar = source.IntImportar;
            destination.IntCostoAlImportar = source.IntCostoAlImportar;
            destination.IntManMoneda = source.IntManMoneda;
            destination.IntSucursalDet = source.IntSucursalDet;
            destination.IntSubCCostoDet = source.IntSubCCostoDet;
            destination.IntVendedorDet = source.IntVendedorDet;
            destination.IntTerceroDet = source.IntTerceroDet;
            destination.IntVinculadoDet = source.IntVinculadoDet;
            destination.IntAlfaRef2 = source.IntAlfaRef2;
            destination.IntAlfaRef3 = source.IntAlfaRef3;
            destination.IntCuadre = source.IntCuadre;
            destination.IntValParametro1 = source.IntValParametro1;
            destination.IntValParametro2 = source.IntValParametro2;
            destination.IntValParametro3 = source.IntValParametro3;
            destination.IntValParametro4 = source.IntValParametro4;
            destination.StrValParametro1 = source.StrValParametro1;
            destination.StrValParametro2 = source.StrValParametro2;
            destination.StrValParametro3 = source.StrValParametro3;
            destination.StrValParametro4 = source.StrValParametro4;
            destination.IntPorValParametro1 = source.IntPorValParametro1;
            destination.IntPorValParametro2 = source.IntPorValParametro2;
            destination.IntPorValParametro3 = source.IntPorValParametro3;
            destination.IntPorValParametro4 = source.IntPorValParametro4;
            destination.IntAplicaValParametro1 = source.IntAplicaValParametro1;
            destination.IntAplicaValParametro2 = source.IntAplicaValParametro2;
            destination.IntAplicaValParametro3 = source.IntAplicaValParametro3;
            destination.IntAplicaValParametro4 = source.IntAplicaValParametro4;
            destination.StrDescDianVal1 = source.StrDescDianVal1;
            destination.StrDescDianVal2 = source.StrDescDianVal2;
            destination.StrDescDianVal3 = source.StrDescDianVal3;
            destination.StrDescDianVal4 = source.StrDescDianVal4;
            destination.IntEditableValor1 = source.IntEditableValor1;
            destination.IntEditableValor2 = source.IntEditableValor2;
            destination.IntEditableValor3 = source.IntEditableValor3;
            destination.IntEditableValor4 = source.IntEditableValor4;
            destination.IntPorOrigen1 = source.IntPorOrigen1;
            destination.IntPorMaximo = source.IntPorMaximo;
            destination.IntSumValaTotal = source.IntSumValaTotal;
            destination.IntAfectaCosto = source.IntAfectaCosto;
            destination.IntControlFechaLote = source.IntControlFechaLote;
            destination.IntMensajeMAx = source.IntMensajeMAx;
            destination.IntMensajeMin = source.IntMensajeMin;
            destination.IntBloqueoFecha = source.IntBloqueoFecha;
            destination.IntControlPeriodo = source.IntControlPeriodo;
            destination.IntBodegaDet = source.IntBodegaDet;
            destination.IntFormaPagoCap = source.IntFormaPagoCap;
            destination.IntManReferencia1 = source.IntManReferencia1;
            destination.StrTextoReferencia1 = source.StrTextoReferencia1;
            destination.IntAlfaRef1 = source.IntAlfaRef1;
            destination.IntCargaDescripcion1 = source.IntCargaDescripcion1;
            destination.IntFormatoFactura = source.IntFormatoFactura;
            destination.IntFormato1 = source.IntFormato1;
            destination.IntFormato2 = source.IntFormato2;
            destination.IntImprimeCant0 = source.IntImprimeCant0;
            destination.StrPagoAbr = source.StrPagoAbr;
            destination.IntTipoPago = source.IntTipoPago;
            destination.IntNit = source.IntNit;
            destination.IntTercero2Detalle = source.IntTercero2Detalle;
            destination.IntDetalle = source.IntDetalle;
            destination.IntMuestraCxcYCxp = source.IntMuestraCxcYCxp;
            destination.IntMonedaPago = source.IntMonedaPago;
            destination.IntManCartera = source.IntManCartera;
            destination.IntBase = source.IntBase;
            destination.IntCuenta = source.IntCuenta;
            destination.IntComision = source.IntComision;
            destination.IntTerceroDefecto = source.IntTerceroDefecto;
            destination.IntAccion = source.IntAccion;
            destination.IntTipoReciboAux = source.IntTipoReciboAux;
            destination.IntCambiar = source.IntCambiar;
            destination.IntBeneficiario = source.IntBeneficiario;
            destination.IntOrigenConceptoPago = source.IntOrigenConceptoPago;
            destination.IntDocRefF9 = source.IntDocRefF9;
            destination.StrComprobante = source.StrComprobante;
            destination.IntCostoAgregado = source.IntCostoAgregado;
            destination.IntValidaCantidad = source.IntValidaCantidad;
            destination.IntUndMedida = source.IntUndMedida;
            destination.IntCambiaVrUnitario = source.IntCambiaVrUnitario;
            destination.IntRegrabaDoc = source.IntRegrabaDoc;
            destination.IntValidaCosto = source.IntValidaCosto;
            destination.IntDecimalesDet = source.IntDecimalesDet;
            destination.IntDecimalesCartera = source.IntDecimalesCartera;
            destination.IntDecimalesTotales = source.IntDecimalesTotales;
            destination.IntActPosVenta = source.IntActPosVenta;
            destination.IntManPresupuesto = source.IntManPresupuesto;
            destination.IntEstado = source.IntEstado;
            destination.IdSeguridad = source.IdSeguridad;
            destination.IntPermitePedidoCero = source.IntPermitePedidoCero;
            destination.IntBtnTerminar = source.IntBtnTerminar;
            destination.IntManUbicacion = source.IntManUbicacion;
            destination.IntValorPagoPasarela = source.IntValorPagoPasarela;
            destination.IntAccionGestionPedido = source.IntAccionGestionPedido;
            destination.IntExtensionDIAN = source.IntExtensionDIAN;
            destination.IntCostoAValidar = source.IntCostoAValidar;
            destination.IntCostoXEtapas = source.IntCostoXEtapas;
            destination.IntOrigenPrecioUnitario = source.IntOrigenPrecioUnitario;
            destination.StrTextoFormatoMovil = source.StrTextoFormatoMovil;
            destination.IntPosicionTextoFormatoMovil = source.IntPosicionTextoFormatoMovil;
            destination.IntFormatoMovil = source.IntFormatoMovil;
            destination.IntEnvioGratis = source.IntEnvioGratis;
            destination.IntPagoContraEntrega = source.IntPagoContraEntrega;
            destination.IntRecoleccionTienda = source.IntRecoleccionTienda;
            destination.IntPaqueteTienda = source.IntPaqueteTienda;
            destination.IntManejaEnvio = source.IntManejaEnvio;
            destination.IntPlazoDesFinanciero = source.IntPlazoDesFinanciero;
            destination.IntFormaPagoDian = source.IntFormaPagoDian;
            destination.IntSincronizaWS = source.IntSincronizaWS;
            destination.IntAlertaAnexos = source.IntAlertaAnexos;
            destination.IntEditAlertaCasos = source.IntEditAlertaCasos;
            destination.IntEdadxFechaPago = source.IntEdadxFechaPago;
            destination.IntActivoFijo = source.IntActivoFijo;
            destination.IntControlUVT = source.IntControlUVT;
            destination.IntAlertaDiferenciaPrecio = source.IntAlertaDiferenciaPrecio;
            destination.IntDependenciaTerceroAux = source.IntDependenciaTerceroAux;
            destination.IntVendedorPorCaja = source.IntVendedorPorCaja;
            destination.IntCreaEncabezadoDoc = source.IntCreaEncabezadoDoc;
            destination.IntCantidadxFactor = source.IntCantidadxFactor;
            destination.IntImpPlastico = source.IntImpPlastico;
            destination.IntIngresoTicket = source.IntIngresoTicket;
            destination.IntGestionPagos = source.IntGestionPagos;
            destination.IntControlDiasCartera = source.IntControlDiasCartera;
            destination.IntDiasBloqueoCartera = source.IntDiasBloqueoCartera;
            destination.IntDiasXDependencia = source.IntDiasXDependencia;
            destination.IntLotexVencimiento = source.IntLotexVencimiento;
            destination.InrNoPermite0 = source.InrNoPermite0;
            destination.IntManImpuesto2 = source.IntManImpuesto2;
            destination.IntNoPermite0 = source.IntNoPermite0;
            destination.IntImpuesto2Costo = source.IntImpuesto2Costo;
            destination.IntOpcionEnvioDianPos = source.IntOpcionEnvioDianPos;
            destination.IntOpcionImpresion = source.IntOpcionImpresion;
            destination.IntValidaPrecioMaximo = source.IntValidaPrecioMaximo;
            destination.IntListaPreciosMaximo = source.IntListaPreciosMaximo;
            //destination.StrTerceroAuxDef = source.StrTerceroAuxDef;
            //destination.StrCodPrestadorSalud = source.StrCodPrestadorSalud;
            //destination.IntValidacionPrMin = source.IntValidacionPrMin;
            //destination.IntCambiaFPago = source.IntCambiaFPago;
            //destination.IntImpuesto1Costo = source.IntImpuesto1Costo;
            //destination.IntBusquedaPosTactil = source.IntBusquedaPosTactil;
            //destination.IntPeso = source.IntPeso;
            //destination.IntPromocionxCantidad = source.IntPromocionxCantidad;
            //destination.StrNombreComercialAdd = source.StrNombreComercialAdd;
            //destination.StrDireccionAdd = source.StrDireccionAdd;
            //destination.StrTelefonoAdd = source.StrTelefonoAdd;
            //destination.StrCorreoAdd = source.StrCorreoAdd;
            //destination.StrCiudadAdd = source.StrCiudadAdd;
            //destination.IntFormatoPlataformaFE = source.IntFormatoPlataformaFE;
            //destination.StrDetalleAddFE1 = source.StrDetalleAddFE1;
            //destination.StrDetalleAddFE2 = source.StrDetalleAddFE2;
            //destination.StrDetalleAddFE3 = source.StrDetalleAddFE3;
            //destination.StrDetalleAddFE4 = source.StrDetalleAddFE4;
            //destination.StrDetalleAddFE5 = source.StrDetalleAddFE5;

            return destination;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Convieret una tabla de un modelo de bd a otro modelo de bd
        /// </summary>
        /// <typeparam name="TOrigen">TOrigen</typeparam>
        /// <typeparam name="TDestino"TDestino></typeparam>
        /// <param name="origen">origen</param>
        /// <returns>Tabla convertida de un modelo a otro</returns>
        public TDestino MapByReflection<TOrigen, TDestino>(TOrigen origen)
         where TDestino : class, new()
        {
            if (origen == null)
                throw new ArgumentNullException("origen");

            TDestino destino = new TDestino();

            var propsOrigen = typeof(TOrigen).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var propsDestino = typeof(TDestino).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var propsDestinoDict = new Dictionary<string, PropertyInfo>();
            foreach (var prop in propsDestino)
                propsDestinoDict[prop.Name] = prop;

            foreach (var propOrigen in propsOrigen)
            {
                PropertyInfo propDestino;
                if (propsDestinoDict.TryGetValue(propOrigen.Name, out propDestino))
                {
                    if (propDestino.CanWrite && propDestino.PropertyType == propOrigen.PropertyType)
                    {
                        object valor = propOrigen.GetValue(origen, null);
                        propDestino.SetValue(destino, valor, null);
                    }
                }
            }

            return destino;
        }

        #endregion

        #region RollBack

        /// <summary>
        /// Elimina los detalles y el encabezado del documento si ocurre una excepción durante el registro.
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns></returns>
        public void RollBackDocumento(Documento documento)
        {
            try
            {
                Ctrl_Documentos _documentos = new Ctrl_Documentos(autenticacion);
                Ctrl_DocumentosDetalle _detalles = new Ctrl_DocumentosDetalle(autenticacion);
                Ctrl_DocumentoDetallePago _forma_pago = new Ctrl_DocumentoDetallePago(autenticacion);
                Ctrl_DocumentosCuotas _cuotas = new Ctrl_DocumentosCuotas(autenticacion);

                //obtiene las formas de pago del documento
                List<TblDocumentosPago> forma_pago = _forma_pago.Obtener(documento.Transaccion, documento.Numero.ToString());
                //obtiene los detalles del documento
                List<TblDetalleDocumentos> _detalles_datos = _detalles.ObtenerDetallesDocumento(documento.Empresa, documento.Transaccion, documento.Numero);
                //Obtiene el encabezado del documento
                List<TblDocumentos> _encabezado_datos = _documentos.ObtenerDocumentos(documento.Empresa, documento.Transaccion, documento.Numero);

                foreach (var item in forma_pago)
                {
                    //elimina las formas de pago del documento
                    _forma_pago.Eliminar(item.IntTransaccion, item.IntDocumento, item.IntForPago, item.StrDocref);
                }

                foreach (var item_detalle in _detalles_datos)
                {
                    //Elimina los detalles del documento
                    _detalles.EliminarPorId(item_detalle.IntId);
                }

                foreach (var item_encabezado in _encabezado_datos)
                {
                    //Elimina las cuotas
                    _cuotas.Eliminar(item_encabezado.IntEmpresa, item_encabezado.IntTransaccion, item_encabezado.IntDocumento);

                    //Elimina el encabezado del documento
                    _documentos.EliminarEncabezado(item_encabezado.IntEmpresa, item_encabezado.IntTransaccion, item_encabezado.IntDocumento);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Sincronizar
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Sincroniza los documentos 
        /// </summary>
        /// <param name="documentos_proceso">documentos_proceso</param>
        /// <returns>Lista de documentos sincronizados</returns>
        public List<TblDocumentos> Sincronizar(List<TblDocumentos> documentos_proceso)
        {
            try
            {
                foreach (TblDocumentos item in documentos_proceso)
                {
                    try
                    {
                        //TblDocumentos
                        this.Add(item);

                        //TblDetalleDocumentos
                        if (item.TblDetalleDocumentos != null)
                        {
                            foreach (var item_detalle in item.TblDetalleDocumentos)
                            {
                                context.TblDetalleDocumentos.Add(item_detalle);
                                context.SaveChanges();
                            }
                        }

                        //TblDocumentosCuotas
                        if (item.TblDocumentosCuotas != null)
                        {
                            foreach (var item_cuota in item.TblDocumentosCuotas)
                            {
                                context.TblDocumentosCuotas.Add(item_cuota);
                                context.SaveChanges();
                            }
                        }

                        //TblDocumentosPago
                        if (item.TblDocumentosPago != null)
                        {
                            foreach (var item_pago in item.TblDocumentosPago)
                            {
                                context.TblDocumentosPago.Add(item_pago);
                                context.SaveChanges();
                            }
                        }

                        //TblDescuentoFin
                        if (item.TblDescuentoFin != null)
                        {
                            foreach (var item_dto_fin in item.TblDescuentoFin)
                            {
                                context.TblDescuentoFin.Add(item_dto_fin);
                                context.SaveChanges();
                            }
                        }
                    }
                    catch (Exception exception)
                    {
                        item.IntSincronizado = 0;
                        item.StrMsjSincronizado = exception.Message;
                    }
                }

                return documentos_proceso;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

    }
}
