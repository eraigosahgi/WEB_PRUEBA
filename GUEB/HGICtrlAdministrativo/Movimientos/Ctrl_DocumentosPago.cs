using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using HGICtrlUtilidades.Enumerables.PagosElectronicos;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.Recursos;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIData.Objetos;
using HGInetControladores;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGICtrlGeneral.HGIErp_Funciones.Cl_FuncionesBDErp;

namespace HGICtrlAdministrativo.Movimientos
{
    public partial class Ctrl_DocumentosPago : BaseObject<TblDocumentosPago>
    {

        #region Constructores 

        public Ctrl_DocumentosPago(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        public TblDocumentosPago Insertar(TblDocumentosPago objeto)
        {
            TblDocumentosPago objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
                Ctrl_Transacciones tr = new Ctrl_Transacciones(autenticacion);

                TblDocumentos documento = doc.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);
                TblTransacciones tr_info = tr.Consultar(objeto.IntTransaccion);

                if (doc.Validaciones_documento(documento, objeto.IntTransaccion, 0, 1) == true)
                {
                    objeto.IdRegistro = ConsultarDocPagoConsecutivo(objeto.IntTransaccion, objeto.IntDocumento) + 1;
                    objeto.StrBanco = string.IsNullOrEmpty(objeto.StrBanco) ? "0" : objeto.StrBanco;
                    objeto_retorno = this.Add(objeto);
                }

                //Se valida si tiene habilitado el banco en la forma de pago del documento punto de venta
                Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                Ctrl_FormasPago FPago_obj = new Ctrl_FormasPago(autenticacion);
                TblFormasdePago FPago_datos = FPago_obj.Consultar(objeto.IntForPago);

                // Si la forma de pago tiene grupo devolución, se genera un anticipo
                if (FPago_datos.IntFpGrupo == 11)
                {
                    GeneraAnticipo(objeto, documento, tr_info, datos_empresa.IntTipoCartera);
                }
                //Si tiene habilitado crea el movimiento bancario y puede ser visible en el informe de tesoreria
                if (datos_empresa.IntMostrarBanco == 1)
                {
                    Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);
                    _ProcesosAdmin.CrearPagoxFormaPago(documento, tr_info, datos_empresa.IntTipoCartera, Convert.ToInt16(FPago_datos.IntFpGrupo), 1, objeto, null);
                }


                if (FPago_datos.IntFpGrupo == 5)
                {
                    GeneraCarteraFPago(objeto.IntTransaccion, objeto.IntDocumento, "0", 5);
                }

                //Para generar cartera por domicilio no se debe manejar GeneraDocAux
                if (FPago_datos.IntFpGrupo == 10 && tr_info.IntDocumentoAuxTerceroAux == 1 && tr_info.IntGenDocumentoCar == 1 && tr_info.IntGenDocumento == 0)
                {
                    GeneraCarteraDomicilio(tr_info, documento, objeto, datos_empresa.IntTipoCartera, Convert.ToInt16(FPago_datos.IntFpGrupo));
                }
            }
            catch (ExcepcionHgi e)
            {
                string mensaje_adicional = string.Empty;

                if (string.IsNullOrEmpty(e.Excepcion.Message))
                {
                    if (objeto != null)
                        mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.MensajeAdicional, e.Excepcion.Message);
                }
                else
                {
                    mensaje_adicional = e.Excepcion.Message;
                }

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Inserta un pago
        /// </summary>
        /// <param name="obj_pago">objeto pasarela pagos PI</param>
        /// <param name="documento">TblDocumento</param>
        /// <returns>TblDocumentoPago</returns>
        public TblDocumentosPago InsertarPagoEcommerce(TblPasarelaPagosPI obj_pago, TblDocumentos documento)
        {
            try
            {
                //Consultamos los parametros de Ecommerce de la compañia
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
                var paramtros = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                TblDocumentosPago pago = new TblDocumentosPago();

                pago.IntEmpresa = documento.IntEmpresa;
                pago.IntTransaccion = documento.IntTransaccion;
                pago.IntDocumento = documento.IntDocumento;
                try
                {
                    switch (obj_pago.IntPagoFormaPago)
                    {
                        case 29:
                            pago.IntForPago = (string.IsNullOrEmpty(paramtros.TblFormaDefPagoPSE)) ? Convert.ToInt16(paramtros.TblFormasDePAgoDef) : Convert.ToInt16(paramtros.TblFormaDefPagoPSE);
                            break;
                        case 31:
                        case 32:
                            pago.IntForPago = (string.IsNullOrEmpty(paramtros.TblFormaDefPagoTaCredito)) ? Convert.ToInt16(paramtros.TblFormasDePAgoDef) : Convert.ToInt16(paramtros.TblFormaDefPagoTaCredito);
                            break;
                        default:
                            pago.IntForPago = Convert.ToInt16(paramtros.TblFormasDePAgoDef);
                            break;
                    }
                }
                catch (Exception)
                {
                }
                pago.StrDocref = obj_pago.StrIdSeguridadPago; //Pago de 9 digitos generado por plataforma de servicios
                pago.StrBanco = paramtros.TblBancosDef;
                pago.StrTransref = documento.IntTranAux;
                pago.IntValor = obj_pago.IntValor;
                string FormaDePago = "";
                try
                {
                    FormaDePago = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormasPago>(obj_pago.IntPagoFormaPago));
                }
                catch (Exception)
                {
                }

                pago.StrObservaciones = string.Format("Id Pago: {0}{1}Franquicia: {2}{3}F. Pago: {4}", obj_pago.StrPagoTransaccionCUS, System.Environment.NewLine, obj_pago.StrPagoCodFranquicia, System.Environment.NewLine, FormaDePago);
                try
                {
                    if (pago.StrObservaciones.Length > 100)
                    {
                        pago.StrObservaciones = pago.StrObservaciones.Substring(0, 100);
                    }
                }
                catch (Exception)
                {
                    pago.StrObservaciones = string.Format("Id Pago: {0}{1}Franquicia: {2}", obj_pago.StrPagoTransaccionCUS, System.Environment.NewLine, obj_pago.StrPagoCodFranquicia);
                }
                pago.IdSeguridad = Guid.NewGuid();

                pago = this.Add(pago);

                return pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        public TblDocumentosPago InsertarPagoPuntos(TblDocumentosPago registro_pago)
        {
            decimal valorPago;
            short formaPago = 0;
            decimal valorTotal = 0;
            decimal puntos = 0;

            try
            {
                TblPuntosXFPago puntoPago = context.TblPuntosXFPago.Where(x => x.IntTipo == 1).FirstOrDefault();
                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);

                var parametros = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                if (puntoPago != null)
                {
                    formaPago = puntoPago.IntFormaPago;
                    valorTotal = Convert.ToDecimal(puntoPago.IntValorTotal);
                    puntos = puntoPago.IntPuntos;
                }
                else
                {
                    throw new ApplicationException("No se han configurado los datos para la redención de puntos.");
                }

                if (puntos <= 0)
                    throw new ApplicationException("Validar la configuración para la redención de puntos.");

                valorPago = (registro_pago.IntPuntos * valorTotal) / puntos;

                registro_pago.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                registro_pago.StrTransref = "0";
                registro_pago.IntForPago = formaPago;
                registro_pago.StrBanco = parametros.TblBancosDef;
                registro_pago.StrDocref = "0";
                registro_pago.IntValor = valorPago;

                registro_pago = this.Add(registro_pago);

                return registro_pago;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void CalcularPuntosFpago(TblDocumentosPago objetoPago, bool eliminar = false)
        {
            double puntos = 0;
            double puntosConfig = 0;
            double IntBase = 1;
            double valorTotal = 0;
            decimal acumuladoPuntos = 0;
            string StrSql;

            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            if (objetoPago == null)
                throw new ApplicationException("No se encontraron datos.");


            Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
            TblDocumentos documento = doc.ConsultarPorCodigo(objetoPago.IntTransaccion, objetoPago.IntDocumento);

            Ctrl_Transacciones Tr = new Ctrl_Transacciones(autenticacion);
            TblTransacciones Transaccion = Tr.Consultar(objetoPago.IntTransaccion);

            if (Transaccion.IntManejaPuntos == 1 || Transaccion.IntManejaPuntos == 2)
            {
                TblPuntosXFPago prmPuntos = context.TblPuntosXFPago.Where(t => t.IntFormaPago == objetoPago.IntForPago && t.IntTipo == 0).FirstOrDefault();

                acumuladoPuntos = documento.IntPuntos;
                if (prmPuntos != null)
                {
                    puntosConfig = prmPuntos.IntPuntos;
                    IntBase = Convert.ToDouble(prmPuntos.IntValorTotal);
                }

                valorTotal = Convert.ToDouble(objetoPago.IntValor);

                if (valorTotal >= IntBase)
                {
                    puntos = (valorTotal * puntosConfig) / IntBase;
                }


                puntos = Math.Round(puntos, 0, MidpointRounding.AwayFromZero);

                if (eliminar)
                {
                    acumuladoPuntos -= Convert.ToDecimal(puntos);
                }
                else
                {
                    acumuladoPuntos += Convert.ToDecimal(puntos);
                }

                if (Transaccion.IntManejaPuntos == 2)
                {
                    acumuladoPuntos *= -1;
                }

                StrSql = "UPDATE TblDocumentos " + Environment.NewLine;
                StrSql += "SET IntPuntos = " + acumuladoPuntos.ToString(CultureInfo.InvariantCulture) + Environment.NewLine;
                StrSql += "WHERE IntTransaccion = '" + Transaccion.IntIdTransaccion + "' " + Environment.NewLine;
                StrSql += "And Intempresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + " " + Environment.NewLine;
                StrSql += "And IntDocumento = " + documento.IntDocumento;

                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql);
            }

        }

        public decimal CalcularPuntosFpagoList(List<TblDocumentosPago> objetoPago, string cod_transaccion, int cod_documento)
        {
            double puntos = 0;
            double puntosConfig = 0;
            double IntBase = 1;
            double valorTotal = 0;
            decimal acumuladoPuntos = 0;

            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            if (objetoPago == null)
                throw new ApplicationException("No se encontraron datos.");


            Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
            TblDocumentos documento = doc.ConsultarPorCodigo(cod_transaccion, cod_documento);

            Ctrl_Transacciones Tr = new Ctrl_Transacciones(autenticacion);
            TblTransacciones Transaccion = Tr.Consultar(cod_transaccion);

            if (Transaccion.IntManejaPuntos == 1 || Transaccion.IntManejaPuntos == 2)
            {

                foreach (var item in objetoPago)
                {
                    TblPuntosXFPago prmPuntos = context.TblPuntosXFPago.Where(t => t.IntFormaPago == item.IntForPago && t.IntTipo == 0).FirstOrDefault();

                    if (prmPuntos != null)
                    {
                        puntosConfig = prmPuntos.IntPuntos;
                        IntBase = Convert.ToDouble(prmPuntos.IntValorTotal);
                    }

                    valorTotal = Convert.ToDouble(item.IntValor);

                    if (valorTotal >= IntBase)
                    {
                        puntos = (valorTotal * puntosConfig) / IntBase;
                    }

                    puntos = Math.Round(puntos, 0, MidpointRounding.AwayFromZero);

                    acumuladoPuntos += Convert.ToDecimal(puntos);
                }



                if (Transaccion.IntManejaPuntos == 2)
                {
                    acumuladoPuntos *= -1;
                }
            }

            return acumuladoPuntos;


        }

        public List<TblDocumentosPago> InsertarPagosAnticipos(List<TblDocumentosPago> lista_pagos, ModeloAutenticacion auth)
        {
            // Controladores
            var ctrlDetPago = new Ctrl_DetallePago(autenticacion);
            var ctrlProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);
            var ctrlDocumentos = new Ctrl_Documentos(autenticacion);
            var ctrlConceptoPago = new Ctrl_ConceptosPago(autenticacion);
            var ctrlEmpresas = new Ctrl_Empresas(autenticacion);
            var ctrlTransacciones = new Ctrl_Transacciones(autenticacion);
            var ctrlFormaPago = new Ctrl_FormasPago(autenticacion);

            // Parámetros de empresa
            var parametros = ctrlEmpresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            // Listas
            var registrosInsertados = new List<TblDocumentosPago>();
            var detalles = new List<TblDetallePagos>();
            var listaAnticipos = new List<ResumenCartera>();
            var transaccionPpalInfo = new TblTransacciones();

            long documento = 0;
            string reciboPago = "0";
            string transaccion = "0";
            int id_registro = 0;

            //Se valida si alguna de las formas de pago esta inactiva para no insertar ningun registro
            foreach (var pago in lista_pagos)
            {
                var transaccionAnticipoInfo = ctrlTransacciones.Consultar(pago.StrTransref);
                var formapagoInfo = ctrlFormaPago.Consultar(Convert.ToInt16(transaccionAnticipoInfo.StrFPAnticiposDef));

                if (transaccionPpalInfo.IntIdTransaccion == null)
                {
                    transaccionPpalInfo = ctrlTransacciones.Consultar(pago.IntTransaccion);
                }

                if (formapagoInfo.IntConsulta == 0)
                {
                    throw new ApplicationException(string.Format("La forma de pago [{0} - {1}] esta inactiva, valide la configuración. ", formapagoInfo.IntIdFormaPago, formapagoInfo.StrDescripcion));
                }
            }

            foreach (var pago in lista_pagos)
            {
                try
                {
                    var transaccionAnticipoInfo = ctrlTransacciones.Consultar(pago.StrTransref);
                    var documentoInfo = ctrlDocumentos.ConsultarPorCodigo(pago.IntTransaccion, pago.IntDocumento);
                    var formapagoInfo = ctrlFormaPago.Consultar(Convert.ToInt16(transaccionAnticipoInfo.StrFPAnticiposDef));

                    // Consulta la lista cuando esta vacia
                    if (listaAnticipos.Count == 0)
                    {
                        listaAnticipos = ctrlProcesosAdmin.ObtenerCarteraPago(auth, transaccionPpalInfo, documentoInfo.StrTercero, 2);
                    }

                    var anticipo = listaAnticipos.FirstOrDefault(a => a.Doc == Convert.ToInt32(pago.StrDocref));

                    var nuevoPago = new TblDocumentosPago
                    {
                        IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                        IntTransaccion = pago.IntTransaccion,
                        IntDocumento = pago.IntDocumento,
                        IntForPago = Convert.ToInt16(transaccionAnticipoInfo.StrFPAnticiposDef),
                        StrDocref = pago.StrDocref,
                        StrTransref = pago.StrTransref,
                        StrBanco = formapagoInfo.StrIdBancoFPago,
                        IntValor = pago.IntValor,
                        IdRegistro = ConsultarDocPagoConsecutivo(pago.IntTransaccion, pago.IntDocumento) + 1
                    };

                    // Concepto de pago
                    string codConcepto = parametros.TblConceptosPagoDef;
                    var conceptoInfo = ctrlConceptoPago.Consultar(codConcepto);

                    //Se valida que la transacción de pago no venga vacia.
                    if (transaccionPpalInfo.IntTipoReciboPago == string.Empty)
                        throw new ApplicationException(string.Format("La transacción {0} no tiene transacción de pago asociada, valide la configuración", pago.IntTransaccion));

                    if (id_registro == 0)
                        id_registro = ctrlDetPago.ConsultarConsecutivo(transaccionPpalInfo.IntTipoReciboPago, pago.IntDocumento);

                    id_registro++;

                    // Crea detalle de pago y lo añade a la lista
                    var detPago = ConstruirDetallePagoAnticipo(transaccionPpalInfo, id_registro, pago, anticipo, documentoInfo, codConcepto, conceptoInfo);

                    detalles.Add(detPago);

                    reciboPago = transaccionPpalInfo.IntTipoReciboPago;
                    transaccion = transaccionPpalInfo.IntIdTransaccion;
                    documento = pago.IntDocumento;

                    registrosInsertados.Add(this.Add(nuevoPago));

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            CrearPago(auth, transaccion, documento, reciboPago, detalles, 0);

            return registrosInsertados;
        }

        private TblDetallePagos ConstruirDetallePagoAnticipo(TblTransacciones transaccionPpalInfo, int id_registro, TblDocumentosPago pago, ResumenCartera anticipo, TblDocumentos documentoInfo, string codConcepto, TblConceptosPago conceptoInfo)
        {
            return new TblDetallePagos
            {
                IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                IntTipoRecibo = transaccionPpalInfo.IntTipoReciboPago,
                IntRecibo = pago.IntDocumento,
                IntRegistro = id_registro,
                IntTransaccion = pago.StrTransref,
                IntDocumento = Convert.ToInt32(pago.StrDocref),
                IntCuota = anticipo?.Cuota ?? 0,
                StrGrupo = anticipo?.Grupo ?? "0",
                StrTipoCartera = anticipo?.Tc ?? "0",
                StrConcepto = codConcepto,
                IntPago = pago.IntValor * -1,
                IntDocRef = pago.StrDocref,
                StrTercero = documentoInfo.StrTercero,
                IntNaturaleza = 2,
                StrCuentaPCGA = conceptoInfo.StrCuentaPCGA,
                StrCuentaNIIF = conceptoInfo.StrCuentaNIIF,
                StrSucursal = "0",
                StrCCosto = "0",
                StrSubCCosto = "0",
                StrDetalle = string.Empty,
                IntBase = 0,
                IntBase2 = 0,
                IntGrupo = 0,
                StrTercero2 = "0"
            };
        }

        private bool CrearPago(ModeloAutenticacion auth, string codTransaccion, long codDocumento, string codRecibo, List<TblDetallePagos> detalles, short grupo_FPago)
        {
            var ctrlDetPago = new Ctrl_DetallePago(auth);
            var ctrlProcesosAdmin = new Ctrl_ProcesosAdmin(auth);
            var ctrlEmpresas = new Ctrl_Empresas(auth);
            var ctrlConcepto = new Ctrl_ConceptosPago(auth);
            var ctrlDocumentos = new Ctrl_Documentos(auth);

            var parametros = ctrlEmpresas.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
            var concepto = ctrlConcepto.Consultar(parametros.TblConceptosPagoDef);
            var documentoOrigen = ctrlDocumentos.ConsultarPorCodigo(codTransaccion, Convert.ToInt32(codDocumento));

            string tercero = documentoOrigen.StrTercero;

            if (grupo_FPago == 10)
            {
                tercero = documentoOrigen.StrTerceroAux;
            }

            var docPago = new TblDocPagos
            {
                IntEmpresa = documentoOrigen.IntEmpresa,
                IntTipoRecibo = codRecibo,
                IntRecibo = Convert.ToInt32(codDocumento),
                DatFecha = documentoOrigen.DatFecha,
                StrTercero = tercero,
                IntAno = documentoOrigen.IntAno,
                DatFechaPago = documentoOrigen.DatFecha,
                StrUsuarioGra = auth.App_Parametros.UsuarioNombre,
                StrMoneda = "0",
                IntVinculado = "0"
            };

            try
            {
                ctrlProcesosAdmin.GuardarPago(docPago, null);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("PRIMARY KEY"))
                {
                    return false;
                    throw;
                }

            }

            try
            {
                foreach (var det in detalles)
                    ctrlDetPago.Insertar(det);
            }
            catch (Exception)
            {
                return false;
                throw;
            }

            return true;
        }
        #endregion Insertar

        #region Consultar
        public List<TblDocumentosPago> ConsultarPagosPos(string codigo_transaccion, int documento)
        {
            var datos = (from item in context.TblDocumentosPago
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == documento
                         select item).OrderBy(x => x.IdRegistro).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de pagos por documento y transacción
        /// </summary>
        /// <param name="loadOptions">Opciones de carga</param>
        /// <param name="codigo_transaccion">ID de la transacción</param>
        /// <param name="documento">ID del documento</param>
        /// <returns></returns>
        public LoadResult ConsultarPagosPos(DataSourceLoadOptions loadOptions, string codigo_transaccion, int documento)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    //resultado = DataSourceLoader.Load(context.TblPresentacion, loadOptions);
                    resultado = DataSourceLoader.Load(context.TblDocumentosPago.Where(x => x.IntTransaccion.Equals(codigo_transaccion) && x.IntDocumento == documento), loadOptions);

                    return resultado;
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
        /// Obtiene pagos por ID de seguridad
        /// </summary>
        /// <param name="id_seguridad">ID de seguridad</param>
        /// <returns>Objeto con datos del pago</returns>
        public TblDocumentosPago ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblDocumentosPago
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene lista de pagos por documento y transacción
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <param name="documento">Documento</param>
        /// <returns></returns>
        public int ConsultarDocPagoConsecutivo(string codigo_transaccion, int documento)
        {

            var datos = (from item in context.TblDocumentosPago
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                              && item.IntTransaccion.Equals(codigo_transaccion)
                              && item.IntDocumento == documento
                         select item).OrderByDescending(x => x.IdRegistro).Take(1).FirstOrDefault();

            if (datos != null)
            {
                return datos.IdRegistro;
            }
            else
            {
                return 0;
            }

        }

        /// <summary>
        /// Obtiene la suma de los pagos
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <param name="documento">Documento</param>
        /// <returns></returns>
        public decimal ConsultarTotalDetallePagoDocumentoPos(string codigo_transaccion, int documento)
        {

            var datos = (from doc in context.TblDocumentosPago
                         join fp in context.TblFormasdePago on doc.IntForPago equals fp.IntIdFormaPago
                         where doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && doc.IntTransaccion == codigo_transaccion
                            && doc.IntDocumento == documento
                            && fp.IntFpGrupo != 5 // Condición para excluir crédito si es necesario
                         select doc.IntValor).DefaultIfEmpty(0).Sum();

            return datos;

        }

        /// <summary>
        /// Obtiene los puntos redimidos de un tercero
        /// </summary>
        /// <param name="tercero">tercero a consultar</param>
        /// <returns>Objeto con datos de los puntos redimidos</returns>
        public object ConsultarPuntosRedim(string tercero)
        {
            var datos = (from pago in context.TblDocumentosPago
                         join doc in context.TblDocumentos
                         on new { pago.IntEmpresa, pago.IntTransaccion, pago.IntDocumento }
                         equals new { doc.IntEmpresa, doc.IntTransaccion, doc.IntDocumento }
                         where doc.StrTercero == tercero
                               && pago.IntPuntos != 0
                         orderby doc.DatFecha descending
                         select new
                         {
                             Transaccion = pago.IntTransaccion,
                             Documento = pago.IntDocumento,
                             Fecha = doc.DatFecha,
                             Puntos = pago.IntPuntos,
                             IdSeguridad = doc.IdSeguridad

                         }).ToList();

            return datos;
        }

        #endregion Consultar

        #region Actualizar
        public TblDocumentosPago Actualizar(TblDocumentosPago objeto)

        {

            TblDocumentosPago objeto_bd = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = doc.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                Ctrl_Transacciones tr = new Ctrl_Transacciones(autenticacion);
                TblTransacciones tr_info = tr.Consultar(objeto.IntTransaccion);

                objeto_bd = ConsultarPorCodigo(objeto.IdSeguridad);

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (doc.Validaciones_documento(documento, objeto.IntTransaccion, 1, 1) == true)
                {

                    objeto.IdRegistro = objeto_bd.IdRegistro;
                    objeto.IdSeguridad = objeto_bd.IdSeguridad;
                    objeto.StrBanco = string.IsNullOrEmpty(objeto.StrBanco) ? objeto_bd.StrBanco : objeto.StrBanco;

                    Ctrl_FormasPago FPago_obj = new Ctrl_FormasPago(autenticacion);
                    TblFormasdePago FPago_datos = FPago_obj.Consultar(objeto.IntForPago);

                    //Se valida que cuando se pague con domicilio si se maneje tercero aux.
                    if (FPago_datos.IntFpGrupo == 10 && (tr_info.IntTerceroRfcia == 0 || documento.StrTerceroAux == "0"))
                        throw new ApplicationException(string.Format("Para usar esta forma de pago debe manejar tercero auxiliar en el documento."));

                    this.Delete(objeto_bd);

                    this.Add(objeto);

                    //Se valida si tiene habilitado el banco en la forma de pago del documento punto de venta
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    //Si tiene habilitado crea el movimiento bancario y puede ser visible en el informe de tesoreria
                    if (datos_empresa.IntMostrarBanco == 1)
                    {
                        Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);

                        _ProcesosAdmin.CrearPagoxFormaPago(documento, tr_info, datos_empresa.IntTipoCartera, Convert.ToInt16(FPago_datos.IntFpGrupo), 2, objeto, objeto_bd);

                    }

                    //Cuando se cambia la forma de pago de un registro ya ingresado, se eliminan de cartera los pagos a crédito si es necesario.
                    if (objeto.IntForPago != objeto_bd.IntForPago)
                    {
                        EliminarVentaCredito(documento, tr_info, objeto, Convert.ToInt16(FPago_datos.IntFpGrupo));
                    }

                    //Genera cartera para la forma de pago crédito
                    if (FPago_datos.IntFpGrupo == 5)
                    {
                        GeneraCarteraFPago(objeto.IntTransaccion, objeto.IntDocumento, "0", 5);
                    }

                    //Genera cartera forma de pago domicilio
                    //En esta forma de pago no se debe manejar en la tr Genera Doc Aux pero si Genera Cartera tercero aux y Tercero Aux
                    if (FPago_datos.IntFpGrupo == 10 && tr_info.IntDocumentoAuxTerceroAux == 1 && tr_info.IntGenDocumentoCar == 1 && tr_info.IntGenDocumento == 0)
                    {
                        GeneraCarteraDomicilio(tr_info, documento, objeto, datos_empresa.IntTipoCartera, Convert.ToInt16(FPago_datos.IntFpGrupo));
                    }

                    //Genera cartera para las notas credito
                    if (FPago_datos.IntFpGrupo == 11)
                    {
                        GeneraAnticipo(objeto, documento, tr_info, datos_empresa.IntTipoCartera);
                    }

                    //objeto_bd.IntForPago = objeto.IntForPago;
                    //objeto_bd.StrBanco = objeto.StrBanco;
                    //objeto_bd.StrDocref = objeto.StrDocref;
                    //objeto_bd.IntValor = objeto.IntValor;
                    //objeto_bd.StrObservaciones = objeto.StrObservaciones;

                    //objeto_bd = this.Edit(objeto_bd);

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

                mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);
                try
                {
                    Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                }
                catch (Exception)
                {
                }
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_bd;

        }
        #endregion Actualizar

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void Eliminar(TblDocumentosPago objeto)
        {
            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Documentos doc = new Ctrl_Documentos(autenticacion);
                Ctrl_DetallePago det = new Ctrl_DetallePago(autenticacion);
                Ctrl_Transacciones tr = new Ctrl_Transacciones(autenticacion);
                Cl_FuncionesBDErp obj_bdErp = new Cl_FuncionesBDErp(autenticacion);
                Ctrl_FormasPago obj_FPago = new Ctrl_FormasPago(autenticacion);

                TblDocumentos documento = doc.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);
                TblTransacciones tr_info = tr.Consultar(objeto.IntTransaccion);

                TblFormasdePago FPago = obj_FPago.Consultar(objeto.IntForPago);
                int grupo_formaPago = 5;
                string transaccion = documento.IntTransaccion;

                if (doc.Validaciones_documento(documento, objeto.IntTransaccion, 0, -1) == true)
                {


                    if (FPago.IntFpGrupo == 10)
                    {
                        grupo_formaPago = 10;
                        transaccion = tr_info.IntTransaccionGenDocumento;

                    }

                    if (FPago.IntFpGrupo == 5 || FPago.IntFpGrupo == 10)
                    {
                        //Se valida si existen ventas a credito
                        var ventaCredito = Convert.ToDecimal(obj_bdErp.GetSqlTotalDetallePagoDocumentoPos(documento.IntTransaccion, documento.IntDocumento, false, grupo_formaPago));

                        if (ventaCredito > 0)
                        {
                            Ctrl_DocumentosCuotas obj_DocCuotas = new Ctrl_DocumentosCuotas(autenticacion);

                            var DocCuotas_Info = obj_DocCuotas.Consultar(transaccion, documento.IntDocumento);

                            if (DocCuotas_Info.Count > 0)
                            {
                                //Se calcula el saldo restante a credito
                                var saldoRestante = ventaCredito - objeto.IntValor;

                                //Cuando aun hay valor a credito se actualiza, si no se elimina
                                if (saldoRestante > 0)
                                {
                                    DocCuotas_Info[0].IntValor = saldoRestante;
                                    DocCuotas_Info[0].IntCapital = saldoRestante;

                                    obj_DocCuotas.Actualizar(DocCuotas_Info[0]);
                                }
                                else
                                {
                                    obj_DocCuotas.Eliminar(DocCuotas_Info[0]);

                                }
                            }
                        }

                    }

                    this.Delete(objeto);

                    //Se valida si tiene habilitado el banco en la forma de pago del documento punto de venta
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    //Se eliminan los detalles del documento de pago realacionados.
                    var trInfo = tr.Consultar(objeto.IntTransaccion);

                    //Si tiene habilitado crea el movimiento bancario y puede ser visible en el informe de tesoreria
                    if (datos_empresa.IntMostrarBanco == 1)
                    {
                        Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(autenticacion);

                        _ProcesosAdmin.CrearPagoxFormaPago(documento, trInfo, datos_empresa.IntTipoCartera, 0, 3, objeto, null);

                    }

                    //------------------------------------
                    //Elima pagos creados por anticipo
                    //------------------------------------                    

                    //Consulta el detalle del documento de pago
                    var detalleInfo = det.ConsultarDetalle(trInfo.IntTipoReciboPago, objeto.IntDocumento);

                    if (detalleInfo.Count > 0)
                    {
                        //Detalles del pago que se deben eliminar
                        var condiciones = new[]
                        {
                            new { Doc = Convert.ToInt32(objeto.StrDocref), Tr = objeto.StrTransref },
                            new { Doc = 0, Tr = "0" }
                        };

                        //Valida si el detalle se encuentra en la lista
                        foreach (var c in condiciones)
                        {
                            int idx = detalleInfo.FindIndex(d => d.IntDocumento == c.Doc && d.IntTransaccion == c.Tr);

                            if (idx >= 0)
                            {
                                det.Eliminar(detalleInfo[idx]);
                            }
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

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
        }

        /// <summary>
        /// Elimina pagos del documento por medio del ID de seguridad
        /// </summary>
        /// <param name="IdSeguridad">ID de seguridad del pago a eliminar</param>
        /// <returns>Objeto con datos del pago eliminado</returns>
        public TblDocumentosPago Eliminar(Guid IdSeguridad)
        {
            TblDocumentosPago objeto_retorno = null;

            try
            {
                // Consultar pago
                objeto_retorno = ConsultarPorCodigo(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                // Eliminar pago
                this.Delete(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion Eliminar

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina las formas de pago del documento por transacción, numero documento y empresa.
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="forma_pago">forma_pago</param>
        /// <param name="documento_referencia">documento_referencia</param>
        /// <returns></returns>
        public List<TblDocumentosPago> Eliminar(string codigo_transaccion, int numero_documento, int forma_pago, string documento_referencia)
        {
            try
            {
                List<TblDocumentosPago> obj = ObtenerDocEliminar(numero_documento.ToString(), codigo_transaccion).Where(datos => datos.IntForPago == forma_pago && datos.StrDocref.Equals(documento_referencia)).ToList();

                if (obj != null)
                {
                    foreach (TblDocumentosPago item in obj)
                    {
                        try
                        {
                            this.Delete(item);
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la forma de pago del documento", numero_documento));

                // obtiene nuevamente la información
                obj = ObtenerDocEliminar(numero_documento.ToString(), codigo_transaccion);

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Actualizar 
        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Actualiza el documento de pago en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns>Datos del documento de pago actualizado</returns>
        public TblDocPagos Actualizar(DocumentoPagos documento)
        {
            try
            {
                Ctrl_DocPagos doc_pagos = new Ctrl_DocPagos(autenticacion);
                Ctrl_DocumentoDetallePago doc_detalle_pago = new Ctrl_DocumentoDetallePago(autenticacion);

                // valida que el objeto no contenga error
                if (documento.Error != null)
                    return doc_pagos.Convertir(documento);

                // valida los datos del documento de pago
                documento = Validar(documento, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblDocPagos documento_pago = doc_pagos.Convertir(documento);

                if (string.IsNullOrWhiteSpace(documento_pago.StrVendedor))
                {
                    Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = ctrl_Empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    if (datos_empresa != null)
                        documento_pago.StrVendedor = datos_empresa.StrVendedorDocEcommerce;
                    else
                        documento_pago.StrVendedor = "0";
                }

                // actualiza el documento de pago en la base de datos
                context.TblDocPagos.Add(documento_pago);
                context.SaveChanges();

                //Si no graba con esto que hay arriba toca con esto
                //var existente = context.TblDocPagos
                //          .AsNoTracking()
                //          .FirstOrDefault(d =>
                //              d.IntEmpresa == documento_pago.IntEmpresa &&
                //              d.IntTipoRecibo == documento_pago.IntTipoRecibo &&
                //              d.IntRecibo == documento_pago.IntRecibo);

                //if (existente == null)
                //{
                //    context.TblDocPagos.Add(documento_pago);
                //}
                //else
                //{
                //    context.TblDocPagos.Attach(documento_pago);
                //    var entry = context.Entry(documento_pago);

                //    entry.CurrentValues.SetValues(documento_pago);
                //    entry.Property(p => p.IntEmpresa).IsModified = false;
                //    entry.Property(p => p.IntTipoRecibo).IsModified = false;
                //    //    entry.Property(p => p.IntRecibo).IsModified = false;
                //}

                //    context.SaveChanges();

                //this.Editar<TblDocPagos>(documento_pago, new string[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" });

                return documento_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region Obtener
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el ID de seguridad
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <returns>ID de seguridad</returns>
        public TblDocPagos ConsultarId(Guid id_seguridad)
        {
            var datos = (from item in context.TblDocPagos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documento para eliminar
        /// </summary>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <returns>Lista de documentos para eliminar</returns>
        public List<TblDocumentosPago> ObtenerDocEliminar(string numero_documento, string codigo_transaccion)
        {
            try
            {
                int numero_doc = -1;
                int.TryParse(numero_documento, out numero_doc);

                var lista_documentos = (from documento in context.TblDocumentosPago
                                        where (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                        && (documento.IntDocumento == numero_doc || numero_documento.Equals("*"))
                                        && (documento.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                        select documento).ToList();

                return lista_documentos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos de pagos
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <returns>Documento de pago</returns>
        public TblDocPagos Obtener(int codigo_empresa, string codigo_transaccion, int documento)
        {
            try
            {
                var datos = from doc_pago in context.TblDocPagos
                            where doc_pago.IntEmpresa == codigo_empresa
                            && doc_pago.IntTipoRecibo.Equals(codigo_transaccion)
                            && doc_pago.IntRecibo == documento
                            orderby doc_pago.IntTipoRecibo
                            select doc_pago;

                return datos.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de las formas de pago de los documentos.
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista de las formas de pago de los documentos.</returns>
        public List<TblDocumentosPago> Obtener(string codigo_transaccion, string numero_documento)
        {
            try
            {
                int numero_doc = -1;
                int.TryParse(numero_documento, out numero_doc);

                var lista_documentos = (from documento in context.TblDocumentosPago
                                        where (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                        && (documento.IntDocumento == numero_doc || numero_documento.Equals("*"))
                                        && (documento.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                        select documento).ToList();

                return lista_documentos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene un documento por id de seguridad.
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <returns>TblDocPagos con documento por id de seguridad.</returns>
        public TblDocPagos ObtenerIdSeguridad(Guid id_seguridad)
        {
            try
            {
                short tipoTransaccion = 2;

                TblDocPagos info_documento = (from documento in context.TblDocPagos
                                              join transaccion in context.TblTransacciones on documento.IntTipoRecibo equals transaccion.IntIdTransaccion
                                              where (documento.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                              && (documento.IdSeguridad.Equals(id_seguridad))
                                              && (transaccion.IntCausacion == tipoTransaccion)
                                              orderby documento.IntTipoRecibo, documento.IntRecibido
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
        ///  Obtiene el próximo consecutivo del documento de pago
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <returns>Próximo consecutivo del documento de pago</returns>
        public int ObtenerConsecutivo(int codigo_empresa, string codigo_transaccion)
        {
            try
            {
                var _informe = from documento in context.TblDocPagos
                               where documento.IntEmpresa.Equals(codigo_empresa)
                               && documento.IntTipoRecibo.Equals(codigo_transaccion)
                               orderby documento.IntRecibo descending
                               select documento;

                if (_informe.FirstOrDefault() == null)
                    return 1;
                else
                    return Convert.ToInt32(_informe.FirstOrDefault().IntRecibo) + 1;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los documentos de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>lista de los documentos de pago</returns>
        public List<TblDocPagos> ObtenerDocumentosPago(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                var _informe = (from doc_pago in context.TblDocPagos
                                where (doc_pago.IntEmpresa == empresa)
                                && doc_pago.IntTipoRecibo.Equals(codigo_transaccion)
                                && doc_pago.IntRecibo == numero_documento
                                select doc_pago).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region Agregar
        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de las formas de pago de los documentos.
        /// </summary>
        /// <param name="forma_pago">forma_pago</param>
        /// <returns>Lista de documento detalle pago</returns>
        public List<DocumentoDetallePago> Agregar(List<DocumentoDetallePago> forma_pago)
        {
            try
            {
                foreach (var item in forma_pago)
                {
                    try
                    {
                        TblDocumentosPago tmp_detalle_doc = AgregarItem(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return forma_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Agrega el documento de pago en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>Documento de pago agregado</returns>
        public TblDocPagos Agregar(DocumentoPagos documento, TblTransacciones transaccion = null)
        {
            try
            {
                HGICtrlGeneral.Cl_VariablesGlobales.MostrarBarraEstado = false;
                ObjVariablesGlobales obj_variables_globales = null;

                Validaciones(documento);

                // agrega el encabezado del documento de pago
                Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(autenticacion);
                TblDocPagos pago = ctrl_DocPagos.Convertir(documento);

                if (string.IsNullOrWhiteSpace(pago.StrVendedor))
                {
                    Ctrl_Empresas clase_empresa = new Ctrl_Empresas(autenticacion);

                    TblEmpresas datos_empresa = clase_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    if (datos_empresa != null)
                        pago.StrVendedor = datos_empresa.StrVendedorDocEcommerce;
                    else
                        pago.StrVendedor = "0";
                }

                // valida que el objeto no contenga error
                if (documento.Error != null)
                    return pago;

                // valida si la transacción es nula la obtiene
                if (transaccion == null)
                {
                    Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);
                    transaccion = ctrl_Transacciones.Consultar(pago.IntTipoRecibo);
                }

                //// agrega encabezado pago
                //     Respuesta respuesta_encabezado = Cl_FuncionesGenerales.GrabarPago(ref pago, ref transaccion, true, true, null, null, ref obj_variables_globales);

                //ValidarRespuestas clase_validaciones = new ValidarRespuestas();
                //bool carga_excepcion = clase_validaciones.ValidarRespuesta(respuesta_encabezado.IdRespuesta);

                // si se genera error en el proceso lanza la excepción
                //if (carga_excepcion && !string.IsNullOrWhiteSpace(respuesta_encabezado.Mensaje))
                //    throw new ApplicationException(respuesta_encabezado.Mensaje, respuesta_encabezado.Excepcion);

                TblDocPagos tmp_documento = ObtenerIdSeguridad(documento.IdSeguridad);

                return tmp_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Encabezado Documento - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Agrega la forma de pago del documento.
        /// </summary>
        /// <param name="forma_pago">forma_pago</param>
        /// <returns>Item agregado</returns>
        public TblDocumentosPago AgregarItem(DocumentoDetallePago forma_pago)
        {
            DocumentoDetallePago doc_detalle_pago = new DocumentoDetallePago();
            Ctrl_DocumentoDetallePago ctrl_DocumentoDetallePago = new Ctrl_DocumentoDetallePago(autenticacion);
            try
            {   // valida que el objeto no contenga error
                if (forma_pago.Error != null)
                    return doc_detalle_pago.Convertir(forma_pago);

                //valida los datos del detalle documento
                forma_pago = ctrl_DocumentoDetallePago.Validar(forma_pago, Crud.Insertar);

                // convertir el objeto a base de datos
                TblDocumentosPago registro = doc_detalle_pago.Convertir(forma_pago);

                // inserta  la forma de pago del documento en la base de datos
                this.Add(registro);

                //Actualiza el valor de pago en el documento.
                List<TblDocumentosPago> pagos_doc = Obtener(forma_pago.CodigoTransaccion, forma_pago.NumeroDocumento.ToString());
                decimal vlr_pago_doc = 0;
                foreach (var item in pagos_doc)
                {
                    vlr_pago_doc += item.IntValor;
                }

                Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _documento.ObtenerDocumento(forma_pago.CodigoEmpresa, forma_pago.CodigoTransaccion, forma_pago.NumeroDocumento);

                if (documento == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", forma_pago.NumeroDocumento));

                documento.IntPago = vlr_pago_doc;

                context.SaveChanges();

                return registro;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de los documentos de pagos en la base de datos
        /// </summary>
        /// <param name="documentos_pagos">documentos_pagos</param>
        /// <returns>Lista de los documentos de pagosa agregados</returns>
        public List<DocumentoPagos> AgregarDocumento(List<DocumentoPagos> documentos_pagos)
        {
            DocumentoPagos _pago = new DocumentoPagos();
            List<DocumentoPagos> docs_retorno = new List<DocumentoPagos>();
            try
            {
                TblTransacciones transaccion = new TblTransacciones { IntIdTransaccion = "" };
                ObjVariablesGlobales obj_variables_globales = null;

                foreach (var item in documentos_pagos)
                {
                    bool agrego_documento = false;

                    try
                    {
                        _pago = item;

                        TblDocPagos tmp_pago = null;

                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();
                        else
                        {
                            tmp_pago = ConsultarId(item.IdSeguridad);
                        }

                        //valida si el documento existe y lo agrega 
                        if (tmp_pago == null)
                        {
                            if (item.Documento <= 0)
                                item.Documento = ObtenerConsecutivo(item.Empresa, item.Transaccion);

                            // agrega el encabezado del documento
                            tmp_pago = Agregar(item);
                        }
                        else
                        {
                            //Valida si el objeto enviado es igual al que se tiene en la BD
                            if (!tmp_pago.IntTipoRecibo.Equals(item.Transaccion))
                                throw new ApplicationException("El documento no coincide con la transacción enviada");
                            else if (tmp_pago.IntEmpresa != item.Empresa)
                                throw new ApplicationException("El documento no coincide con la empresa enviada");

                            //Se actualiza la demas informacion segun objeto enviado
                            tmp_pago = Actualizar(item);

                            //Elimino detalle que tengo en BD, para ingresar informacion del objeto enviado
                            Ctrl_DetallePago ctrl_DetallePago = new Ctrl_DetallePago(autenticacion);
                            ctrl_DetallePago.EliminarDetalle(tmp_pago.IntEmpresa, tmp_pago.IntTipoRecibo, tmp_pago.IntRecibo, "*");

                            //Elimino Forma de pago que tengo en BD, para ingresar informacion del objeto enviado
                            Ctrl_FormasPago _detalle_banco = new Ctrl_FormasPago(autenticacion);
                            _detalle_banco.EliminarFormaPago(tmp_pago.IntEmpresa, tmp_pago.IntTipoRecibo, tmp_pago.IntRecibo, "*");
                        }

                        // obtiene la transacción
                        if (!transaccion.IntIdTransaccion.Equals(item.Transaccion))
                        {
                            Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);
                            transaccion = ctrl_Transacciones.Consultar(item.Transaccion);
                        }

                        agrego_documento = true;

                        // agrega los detalles del documento de pago
                        if (item.PagoDetalle != null && item.PagoDetalle.Any())
                        {
                            Ctrl_DetallePago _detalle_documento = new Ctrl_DetallePago(autenticacion);

                            // actualiza los detalles si se genera consecutivo automático
                            item.PagoDetalle = _detalle_documento.ActualizarNumeroDetalles(tmp_pago.IntRecibo, item.PagoDetalle);

                            // agrega los detalles del documento de pago
                            item.PagoDetalle = _detalle_documento.Agregar(item.PagoDetalle);
                        }

                        // agrega los detalles del documento de movimiento bancario
                        if (item.PagoForma != null && item.PagoForma.Any())
                        {
                            Ctrl_FormasPago _detalle_banco = new Ctrl_FormasPago(autenticacion);

                            // actualiza los movimientos bancarios si se genera consecutivo automático
                            item.PagoForma = _detalle_banco.ActualizarNumeroMovimientos(tmp_pago.IntRecibo, item.PagoForma);

                            // agrega los movimientos bancarios del documento de pago
                            item.PagoForma = _detalle_banco.Agregar(item.PagoForma);
                        }

                        // genera los procesos adicionales del ERP para el pago

                        TblDocPagos doc_procesado = new TblDocPagos();

                        //Totaliza y realiza los procesos auxiliares del documento, envia email.
                        doc_procesado = ProcesarPago(tmp_pago, transaccion);

                        //Añade el documento procesado a la lista de retorno
                        Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(autenticacion);
                        DocumentoPagos doc_retorno = ctrl_DocPagos.ConvertirWS(doc_procesado);

                        doc_retorno.PagoDetalle = item.PagoDetalle;
                        doc_retorno.PagoForma = item.PagoForma;

                        docs_retorno.Add(doc_retorno);

                    }
                    catch (Exception excepcion)
                    {
                        context = null;
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;

                        // proceso para eliminar la informacion del documento si presenta error después de agregar encabezado
                        try
                        {
                            if (agrego_documento)
                                RollBackDocumentoPago(_pago);
                        }
                        catch (Exception excepcion_roll)
                        {
                            error.Mensaje = string.Format("{0}  Error al realizar RollBack del Pago: {1}", error.Mensaje, excepcion_roll.Message);
                            throw;
                        }

                        // agrega el error en los detalles del documento de pago
                        if (item.PagoDetalle != null && item.PagoDetalle.Any())
                        {
                            foreach (var itemDetalle in item.PagoDetalle)
                            {
                                itemDetalle.Error = error;
                            }
                        }

                        // agrega el error en los detalles del documento de movimiento bancario
                        if (item.PagoForma != null && item.PagoForma.Any())
                        {
                            foreach (var itemMovBanco in item.PagoForma)
                            {
                                itemMovBanco.Error = error;
                            }
                        }
                    }
                }

                if (docs_retorno.Count() > 0)
                    return docs_retorno;
                else
                    return documentos_pagos;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Validar la información del documento de pago
        /// </summary>
        /// <param name="documento">documento</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Información de documento validada</returns>
        public DocumentoPagos Validar(DocumentoPagos documento, Crud operacion)
        {
            // valida objeto recibido
            if (documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "documento", "DocumentoPagos"));

            // validar el número del documento de pago
            if (documento.Documento < 0)
                throw new ApplicationException(string.Format("El número consecutivo del comprobante {0} debe ser mayor a cero; el documento no se creó.", documento.Documento));

            // valida periodo (año y mes)
            if (documento.Fecha.Month != documento.Periodo || documento.Fecha.Year != documento.Ano)
                throw new ArgumentException(string.Format("La fecha no corresponde con el periodo indicado."));

            // valida la empresa del documento con respecto a la empresa de autenticación
            if (documento.Empresa != this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                throw new ArgumentException(string.Format("La empresa del documento no corresponde con la empresa de autenticación."));

            // valida que el período del documento esté abierto (0)
            Ctrl_Calendario ctrl_Calendario = new Ctrl_Calendario(autenticacion);
            if (ctrl_Calendario.PeriodoGuardado(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Ano, documento.Periodo, (short)ConexionDatosHGInet.HGInet.Version.ObtenerIdAplicacion("HGInet Administrativo")))
                throw new ApplicationException(string.Format("El periodo {0} de {1} se encuentra guardado; el documento no se creó.", documento.Periodo, documento.Ano));

            // obtener la transacción del documento
            Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);
            // TblTransacciones.IntCausacion
            short tipoTransaccion = 2;

            // valida la transacción de tipo pago
            TblTransacciones transaccion = ctrl_Transacciones.Validar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Transaccion, tipoTransaccion);

            // valida la existencia y estado del tercero
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
            ctrl_Terceros.ValidarExistenciaTercero(documento.Tercero);
            //ctrl_Terceros.ValidarExistencia<TblTerceros>(new string[] { "StrIdTercero", "IntTEstado" }, new object[] { documento.Tercero, Convert.ToInt16(1) }, true);

            // obtener el tercero del documento           
            TblTerceros tercero = ctrl_Terceros.Consultar(documento.Tercero);

            // valida la existencia del vinculado asociado al tercero
            Ctrl_Vinculados ctrl_Vinculados = new Ctrl_Vinculados(autenticacion);
            ctrl_Vinculados.ValidarExistenciaVinculado(documento.Vinculado);

            // validar cantidad máxima de caracteres en observaciones
            if (documento.Observaciones != null && documento.Observaciones.Length > 500)
                throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Observaciones", 500));


            // obtiene el documento de pago
            TblDocPagos doc_pagos = this.Obtener(documento.Empresa, documento.Transaccion, documento.Documento);

            // operación: 1-Crear  2-Modificar
            if (operacion == Crud.Insertar)
            {
                if (documento.Documento == 0)
                {
                    // obtiene el próximo consecutivo si el número de pago es cero
                    documento.Documento = ObtenerConsecutivo(documento.Empresa, documento.Transaccion);
                }
                else
                {
                    // valida si la transacción controla consecutivo y el número del documento es 0
                    if (transaccion.IntManConsecutivo == 1)
                    {   // obtiene el próximo consecutivo
                        documento.Documento = ObtenerConsecutivo(documento.Empresa, documento.Transaccion);
                    }
                    else if (transaccion.IntManConsecutivo == 0)
                    {
                        // valida la existencia del recibo (documento)
                        if (doc_pagos != null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectExistError, "el documento", documento.Documento));
                    }
                }

            }
            else if (operacion == Crud.Actualizar && doc_pagos == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", documento.Documento));

            // almacena la fecha del documento sin hora
            documento.Fecha = documento.Fecha.Date;
            documento.FechaPago = documento.FechaPago.Date;
            documento.Beneficiario = string.Format("{0} Nit. {1}", tercero.StrNombre, tercero.IntIdentificacion);
            documento.FechaGraba = Cl_Fecha.GetFecha();

            return documento;
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Ejecuta el procedimiento para procesar el pago desde el ERP
        /// </summary>
        /// <param name="pago">pago</param>
        /// <param name="transaccion">transaccion</param>
        /// <returns>Datos del pago</returns>
        public TblDocPagos ProcesarPago(TblDocPagos pago, TblTransacciones transaccion = null)
        {
            try
            {
                ObjVariablesGlobales obj_variables_globales = null;

                // valida si la transacción es nula la obtiene
                if (transaccion == null)
                {
                    Ctrl_Transacciones ctrl_Transacciones = new Ctrl_Transacciones(autenticacion);
                    transaccion = ctrl_Transacciones.Consultar(pago.IntTipoRecibo);
                }

                //Reparar lo de las tablas 444
                //// procesa pago
                //Respuesta respuesta_proceso = Cl_FuncionesGenerales.GrabarPago(ref pago, ref transaccion, false, true, null, null, ref obj_variables_globales);

                //// si se genera error en el proceso lanza la excepción
                //if (respuesta_proceso.Codigo != CodigoRespuesta.OK)
                //    throw new ApplicationException(respuesta_proceso.Mensaje, respuesta_proceso.Excepcion);

                return pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Elimina los detalles y el encabezado del documento pago si ocurre una excepción durante el registro.
        /// </summary>
        /// <param name="documento">documento</param>
        public void RollBackDocumentoPago(DocumentoPagos documento)
        {
            try
            {
                Ctrl_DetallePago _detalles = new Ctrl_DetallePago(autenticacion);
                Ctrl_FormasPago _formas_pago = new Ctrl_FormasPago(autenticacion);

                //Obtiene las formas de pago del documento de pago
                List<TblForPagos> _formas_datos = _formas_pago.ObtenerFormasPago(documento.Empresa, documento.Transaccion, documento.Documento);
                //Obtiene los detalles del documento de pago
                List<TblDetallePagos> _detalles_datos = _detalles.ObtenerDetallesPago(documento.Empresa, documento.Transaccion, documento.Documento);
                //Obtiene el encabezado del documento de pago
                List<TblDocPagos> _encabezado_datos = ObtenerDocumentosPago(documento.Empresa, documento.Transaccion, documento.Documento);

                foreach (var item_forma_pago in _formas_datos)
                {
                    //Elimina las formas de pago del documento de pago
                    _formas_pago.EliminarFormaPago(item_forma_pago.IntEmpresa, item_forma_pago.IntTipoRecibo, item_forma_pago.IntRecibo, "*");
                }

                foreach (var item_detalle in _detalles_datos)
                {
                    //Elimina los detalles del documento
                    _detalles.EliminarDetalle(item_detalle.IntEmpresa, item_detalle.IntTipoRecibo, item_detalle.IntRecibo, "*", false);
                }

                foreach (var item_encabezado in _encabezado_datos)
                {
                    //Elimina el encabezado del documento de pago
                    Eliminar(item_encabezado.IntEmpresa, item_encabezado.IntTipoRecibo, item_encabezado.IntRecibo);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la cantidad de caracteres
        /// </summary>
        /// <param name="documento"></param>
        /// <returns>Validación de caracteres</returns>
        public DocumentoPagos Validaciones(DocumentoPagos documento)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(documento.Observaciones))
                    if (documento.Observaciones.Length > 500)
                        throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Observaciones", 500));

                if (!string.IsNullOrWhiteSpace(documento.Beneficiario))
                    if (documento.Beneficiario.Length > 180)
                        throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Beneficiario", 180));

                return documento;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina los documentos de pago
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>TblDocPagos</returns>
        public TblDocPagos Eliminar(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                TblDocPagos obj = new TblDocPagos();

                var _pago = (from documento in context.TblDocPagos
                             join transaccion in context.TblTransacciones on documento.IntTipoRecibo equals transaccion.IntIdTransaccion
                             where (documento.IntRecibo == numero_documento)
                             && (documento.IntTipoRecibo.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                             && (documento.IntEmpresa == empresa)
                             select documento).Distinct();

                if (_pago.Any())
                {
                    foreach (var item in _pago)
                    {
                        try
                        {
                            context.TblDocPagos.Remove(item);
                            context.SaveChanges();
                        }
                        catch (Exception excepcion)
                        {
                            Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                            throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                        }
                    }
                }

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

        #region anticipos
        public List<dynamic> ConsultarResumenCarteraPago(ModeloAutenticacion auth, string tipoRecibo, string tercero)
        {
            if (auth == null)
                throw new ArgumentNullException(nameof(auth));

            Ctrl_Transacciones _Transacciones = new Ctrl_Transacciones(auth);
            TblTransacciones transaccion = _Transacciones.Consultar(tipoRecibo);

            Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(auth);
            List<ResumenCartera> datos = _ProcesosAdmin.ObtenerCarteraPago(auth, transaccion, tercero, 2);

            var resultado = datos.Select(x => new
            {
                Guid = Guid.NewGuid(),
                x.Empresa,
                x.Tr,
                x.Des,
                x.Doc,
                x.Cuota,
                x.Grupo,
                x.Tc, //Tipo cartera
                x.DocRef,
                x.Valor,
                x.Aplicar
            }).ToList<dynamic>();

            return resultado;
        }

        public void GeneraAnticipo(TblDocumentosPago registro_pago, TblDocumentos Doc_Info, TblTransacciones tr_info, int ManejaTipoCartera)
        {
            Ctrl_DocPagos DocPago_obj = new Ctrl_DocPagos(autenticacion);
            Ctrl_DetallePago DetPago_obj = new Ctrl_DetallePago(autenticacion);
            Cl_FuncionesBDErp Bd_obj = new Cl_FuncionesBDErp(autenticacion);
            Ctrl_Documentos obj_documento = new Ctrl_Documentos(autenticacion);

            var DocPago_info = DocPago_obj.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, registro_pago.IntTransaccion, registro_pago.IntDocumento);
            var DetPago_info = DetPago_obj.ConsultarDetalle(registro_pago.IntTransaccion, registro_pago.IntDocumento);
            string tipoCartera = Bd_obj.GetCarteraTipoCartera(Doc_Info.IntTranAux, Convert.ToInt64(Doc_Info.IntDocRef));
            decimal saldoCartera = Bd_obj.GetCarteraDocumento(Doc_Info.IntTranAux, Convert.ToInt64(Doc_Info.IntDocRef));

            if (saldoCartera <= 0)
            {
                tipoCartera = "0";
                if (ManejaTipoCartera == 1)
                {
                    tipoCartera = tr_info.StrTipoCarteraDiferencia;
                }
            }

            if (DocPago_info == null)
            {
                var docPago = new TblDocPagos
                {
                    IntEmpresa = Doc_Info.IntEmpresa,
                    IntTipoRecibo = Doc_Info.IntTransaccion,
                    IntRecibo = Convert.ToInt32(Doc_Info.IntDocumento),
                    DatFecha = Doc_Info.DatFecha,
                    StrTercero = Doc_Info.StrTercero,
                    IntAno = Doc_Info.IntAno,
                    IntPeriodo = Doc_Info.IntPeriodo,
                    DatFechaPago = Doc_Info.DatFecha,
                    StrUsuarioGra = autenticacion.App_Parametros.UsuarioNombre,
                    StrMoneda = "0",
                    IntVinculado = "0",
                    DatFechaGra = Doc_Info.DatFecha,
                    IntPago = 0,
                    IntRecibido = 0,
                    IntCaja = "0",
                    IntGestion = 0,
                    Impresiones = 0,
                    StrVendedor = "0",
                    StrParametroDoc = "0"
                };

                DocPago_obj.Insertar(docPago);
            }


            if (DetPago_info.Count > 0)
            {
                var valor_restante = DetPago_info[0].IntPago - registro_pago.IntValor;

                if (valor_restante != 0)
                {
                    try
                    {
                        DetPago_info[0].IntPago = registro_pago.IntValor;
                        DetPago_obj.ActualizarDetallePago(DetPago_info[0]);
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            else
            {
                var detalle = new TblDetallePagos
                {
                    IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                    IntTipoRecibo = registro_pago.IntTransaccion,
                    IntRecibo = registro_pago.IntDocumento,
                    IntRegistro = 1,
                    IntTransaccion = Doc_Info.IntTranAux,
                    IntDocumento = Convert.ToInt32(Doc_Info.IntDocRef),
                    IntCuota = 1,
                    StrGrupo = "0",
                    StrTipoCartera = tipoCartera,
                    StrConcepto = tr_info.StrConceptoPago,
                    IntPago = registro_pago.IntValor,
                    IntDocRef = "0",
                    StrTercero = Doc_Info.StrTercero,
                    IntNaturaleza = 1,
                    StrCuentaPCGA = "0",
                    StrCuentaNIIF = "0",
                    StrSucursal = "0",
                    StrCCosto = "0",
                    StrSubCCosto = "0",
                    StrDetalle = string.Empty,
                    IntBase = 0,
                    IntBase2 = 0,
                    IntGrupo = 0,
                    StrTercero2 = "0"
                };

                DetPago_obj.Insertar(detalle);
            }
        }

        public void GeneraCarteraFPago(string cod_transaccion, int cod_documento, string tr_aux, short grupo_FPago)
        {
            try
            {
                Ctrl_Transacciones obj_transaccion = new Ctrl_Transacciones(autenticacion);
                Ctrl_Documentos obj_documento = new Ctrl_Documentos(autenticacion);
                Cl_FuncionesBDErp obj_BdErp = new Cl_FuncionesBDErp(autenticacion);
                Ctrl_DocumentosCuotas obj_DocCuotas = new Ctrl_DocumentosCuotas(autenticacion);

                var transaccion_info = obj_transaccion.Consultar(cod_transaccion);
                var documento_info = obj_documento.ConsultarPorCodigo(cod_transaccion, cod_documento);
                var documentoAux_info = obj_documento.ConsultarPorCodigo(tr_aux, cod_documento);
                decimal valorCredito;
                string transaccion = transaccion_info.IntIdTransaccion;

                //Se consulta si existe algun pago con la forma de pago
                valorCredito = Convert.ToDecimal(obj_BdErp.GetSqlTotalDetallePagoDocumentoPos(transaccion_info.IntIdTransaccion, documento_info.IntDocumento, false, grupo_FPago));


                if (valorCredito <= 0)
                    return;

                if (grupo_FPago == 10)
                {
                    transaccion = tr_aux;
                    documentoAux_info.IntCartera = 1;
                    documentoAux_info.StrTercero = documento_info.StrTerceroAux;
                    obj_documento.Actualizar(documentoAux_info);
                }

                if (grupo_FPago == 5)
                {
                    documento_info.IntCartera = 1;
                    obj_documento.Actualizar(documento_info);
                }

                var nuevaCuota = new TblDocumentosCuotas
                {
                    IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa,
                    IntTransaccion = transaccion,
                    IntDocumento = documento_info.IntDocumento,
                    DatVencimiento = documento_info.DatVencimiento,
                    IntCuota = 1,
                    IntPorcentaje = 1,
                    IntValor = valorCredito,
                    IntCapital = valorCredito,
                    IntInteres = 0,
                };

                var resp = new TblDocumentosCuotas();

                try
                {
                    resp = obj_DocCuotas.Insertar(nuevaCuota);
                }
                catch (Exception ex)
                {
                    if (ex.Message.ToLower().Contains("ya existe"))
                    {
                        var obj_DocCuota = obj_DocCuotas.Consultar(transaccion, cod_documento);

                        obj_DocCuotas.Eliminar(obj_DocCuota[0]);
                    }

                }
            }
            catch (Exception)
            {
                throw;
            }


        }
        #endregion

        public void GeneraCarteraDomicilio(TblTransacciones tr_info, TblDocumentos doc_info, TblDocumentosPago registro_pago, int ManejaTipoCartera, short grupo_FPago)
        {
            List<TblDetallePagos> lista_detalles = new List<TblDetallePagos>();
            Cl_FuncionesBDErp Bd_obj = new Cl_FuncionesBDErp(autenticacion);
            Ctrl_Documentos doc_obj = new Ctrl_Documentos(autenticacion);
            Ctrl_DocPagos DocPago_obj = new Ctrl_DocPagos(autenticacion);

            var docAux_info = doc_obj.ConsultarPorCodigo(tr_info.IntTransaccionGenDocumento, registro_pago.IntDocumento);
            string tipoCartera = Bd_obj.GetCarteraTipoCartera(doc_info.IntTranAux, Convert.ToInt64(doc_info.IntDocRef));

            if (docAux_info == null)
            {
                var doc = new TblDocumentos
                {
                    IntEmpresa = doc_info.IntEmpresa,
                    IntTransaccion = tr_info.IntTransaccionGenDocumento,
                    IntDocumento = doc_info.IntDocumento,
                    IntDocRef = doc_info.IntDocRef,
                    IntAno = doc_info.IntAno,
                    IntPeriodo = doc_info.IntPeriodo,
                    DatFecha = doc_info.DatFecha,
                    DatVencimiento = doc_info.DatVencimiento,
                    StrTercero = doc_info.StrTerceroAux,
                    DatFechaGra = DateTime.Now,
                    StrUsuarioGra = autenticacion.App_Parametros.UsuarioNombre,
                    StrMoneda = string.IsNullOrEmpty(doc_info.StrMoneda) ? "0" : doc_info.StrMoneda,
                    IntVinculado = string.IsNullOrEmpty(doc_info.IntVinculado) ? "0" : doc_info.IntVinculado,
                    StrTipoCartera = tipoCartera,
                    IntTipoDoc = doc_info.IntTipoDoc,
                    DatVencimientoPuntos = doc_info.DatVencimientoPuntos,
                    IntCartera = 1
                };

                try
                {
                    doc_obj.Insertar(doc);
                }
                catch (Exception ex)
                {

                }


            }

            GeneraCarteraFPago(doc_info.IntTransaccion, doc_info.IntDocumento, tr_info.IntTransaccionGenDocumento, 10);
        }

        public void EliminarVentaCredito(TblDocumentos obj_documento, TblTransacciones obj_Transaccion, TblDocumentosPago registro_pago, short grupo_formaPago)
        {
            try
            {
                var obj_bdErp = new Cl_FuncionesBDErp(autenticacion);

                // Trae DataTable y construye índice (Grupo -> Total)
                DataTable ventaCredito = obj_bdErp.GetSqlTotalDetallePagoDocumentoPos(obj_documento.IntTransaccion, obj_documento.IntDocumento, false, grupo_formaPago, 2);

                var totalesPorGrupo = (ventaCredito != null && ventaCredito.Rows.Count > 0)
                    ? ventaCredito
                        .AsEnumerable()
                        .GroupBy(r => r.Field<short>("Grupo"))
                        .ToDictionary(
                            g => g.Key,
                            g => g.Sum(r => r.Field<decimal?>("Valor") ?? 0m)
                        )
                    : new Dictionary<short, decimal>();

                var obj_DocCuotas = new Ctrl_DocumentosCuotas(autenticacion);

                var cuotasCredito = obj_DocCuotas.Consultar(obj_documento.IntTransaccion, obj_documento.IntDocumento);

                var cuotasDomicilio = obj_DocCuotas.Consultar(obj_Transaccion.IntTransaccionGenDocumento, obj_documento.IntDocumento);

                // Obtiene totales por grupo (si no existe clave, queda 0)
                decimal totalCredito = 0m, totalDomicilio = 0m;
                totalesPorGrupo.TryGetValue(5, out totalCredito);   // Grupo 5 = Crédito
                totalesPorGrupo.TryGetValue(10, out totalDomicilio); // Grupo 10 = Domicilio

                Action<TblDocumentosCuotas, decimal> reglaActualizarCredito =
                    (cuota, totalGrupo) =>
                    {
                        var restante = totalGrupo - cuota.IntValor;
                        if (restante > 0m)
                        {
                            cuota.IntValor = restante;
                            cuota.IntCapital = restante;
                        }
                        else
                        {
                            cuota.IntValor = totalGrupo;
                            cuota.IntCapital = totalGrupo;
                        }
                        obj_DocCuotas.Actualizar(cuota);
                    };

                //var restante1 = totalCredito - cuotasCredito[0].IntValor;
                //if (restante1 > 0m)
                //{
                //    cuotasCredito[0].IntValor = restante1;
                //    cuotasCredito[0].IntCapital = restante1;
                //    //obj_DocCuotas.Actualizar(cuotasCredito[0]);
                //}
                //else
                //{
                //    cuotasCredito[0].IntValor = totalCredito;
                //    cuotasCredito[0].IntCapital = totalCredito;
                //}

                Action<TblDocumentosCuotas, decimal> reglaActualizarDomicilio =
                    (cuota, totalGrupo) =>
                    {
                        var restante = totalGrupo - cuota.IntValor;
                        if (restante != 0m)
                        {
                            var nuevo = cuota.IntValor - registro_pago.IntValor;
                            cuota.IntValor = nuevo;
                            cuota.IntCapital = nuevo;
                        }
                        else
                        {
                            cuota.IntValor = totalGrupo;
                            cuota.IntCapital = totalGrupo;
                        }
                        obj_DocCuotas.Actualizar(cuota);
                    };

                // Aplicar helper genérico para cada grupo
                SincronizarCuota(
                    cuotasCredito,
                    totalCredito,
                    reglaActualizarCredito,
                    obj_DocCuotas,
                    etiqueta: "Crédito",
                    transaccion: obj_documento.IntTransaccion,
                    documento: obj_documento.IntDocumento
                );

                SincronizarCuota(
                    cuotasDomicilio,
                    totalDomicilio,
                    reglaActualizarDomicilio,
                    obj_DocCuotas,
                    etiqueta: "Domicilio",
                    transaccion: obj_Transaccion.IntTransaccionGenDocumento,
                    documento: obj_documento.IntDocumento
                );
            }
            catch (Exception ex)
            {
                // Envuelve con contexto para diagnóstico
                throw new ApplicationException(
                    "Error en EliminarVentaCredito: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Helper genérico para eliminar/actualizar una cuota según el total del grupo.
        /// </summary>
        private void SincronizarCuota(List<TblDocumentosCuotas> cuotas, decimal valorGrupo, Action<TblDocumentosCuotas, decimal> reglaActualizar, Ctrl_DocumentosCuotas servicio, string etiqueta, string transaccion, long documento)
        {
            try
            {
                if (cuotas == null || cuotas.Count == 0)
                    return;

                var cuota = cuotas[0];

                // Si no hay valor en el grupo, elimina la cuota existente
                if (valorGrupo == 0m)
                {
                    servicio.Eliminar(cuota);
                    return;
                }

                // Si hay valor en el grupo, aplica la regla específica
                reglaActualizar(cuota, valorGrupo);
            }
            catch (Exception ex)
            {
                // Añadimos contexto útil al error
                var contexto = string.Format(
                    "Error al sincronizar cuota ({0}) T:{1} D:{2}",
                    etiqueta, transaccion, documento);

                throw new ApplicationException(contexto + ": " + ex.Message, ex);
            }
        }
    }
}
