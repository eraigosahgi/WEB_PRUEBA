using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using System.Data.SqlClient;
using HGICtrlUtilidades.Funciones;
using HGInetFeAPI.ServicioResolucion;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades.Objetos;
using HGICtrlUtilidades.Recursos;

namespace HGICtrlGeneral.Configuracion
{
    public class Ctrl_Transacciones : BaseObject<TblTransacciones>
    {

        #region Consultar

        public List<TblTransacciones> ConsultarDescargaPedidos(string transaccion_pedido)
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                          && item.IntTransaccionPedido.Equals(transaccion_pedido)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTransacciones> Consultar()
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         // && !item.IntCausacion.Equals(3)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene transacciones punto de venta
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTransacciones> ObtenerPos()
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntPuntoVenta == 1
                         select item).ToList();
            return datos;
        }

        /// <summary>
        /// Obtiene lista de transacciones
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="transaccion_tipo_pos"></param>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, string tipo, bool valida_pv = false, bool extras = true)
        {
            try
            {

                int tipo_trx = 0;
                int.TryParse(tipo, out tipo_trx);

                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray combinedFilter = new JArray();
                JArray customFilterEmpresa = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });

                if (autenticacion.App_Codigo == 26 && valida_pv == true)
                {
                    JArray customFilterPuntoVenta = new JArray(new object[] { "IntPuntoVenta", "=", 0 });
                    combinedFilter.Add(customFilterPuntoVenta);
                }

                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }

                combinedFilter.Add(customFilterEmpresa);

                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {

                    if (extras)
                    {
                        // Consultar permisos extras
                        Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
                        var transaccionesPermisos = _objeto.ConsultarPermisosExtra(autenticacion.App_Usuario, "1", "*");

                        var transaccionesPermitidas = transaccionesPermisos.Select(e => e.Opcion).ToList();

                        resultado = DataSourceLoader.Load((context.TblTransacciones).Where(x => (x.IntCausacion == tipo_trx || tipo.Equals("*")) && transaccionesPermitidas.Contains(x.IntIdTransaccion)), loadOptions);
                    }
                    else
                    {
                        resultado = DataSourceLoader.Load(context.TblTransacciones, loadOptions);
                    }

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene lista de transacciones
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="transaccion_tipo_pos"></param>
        /// <returns></returns>
        /// 
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                // Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
                var internalFilter = new JArray(loadOptions.Filter);
                JArray combinedFilter = new JArray();
                JArray customFilterEmpresa = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });

                if (loadOptions.Filter != null)
                {
                    combinedFilter.Add(internalFilter);
                    combinedFilter.Add("and");
                }

                combinedFilter.Add(customFilterEmpresa);

                loadOptions.Filter = combinedFilter;

                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {

                    resultado = DataSourceLoader.Load(context.TblTransacciones, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Consulta todas las transacciones por tipo causacion
        /// </summary>
        /// <returns></returns>
        public List<TblTransacciones> ConsultarTipo(int tipo)
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntCausacion == tipo
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta todas las transacciones de tipo documentos
        /// </summary>
        /// <returns></returns>
        public List<TblTransacciones> ConsultarDocumentos()
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntCausacion.Equals(1)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta todas las transacciones de tipo Pagos
        /// </summary>
        /// <returns></returns>
        public List<TblTransacciones> ConsultarPagos()
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntCausacion.Equals(2)
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta todas las transacciones de tipo Causaciones
        /// </summary>
        /// <returns></returns>
        public List<TblTransacciones> ConsultarCausaciones()
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && item.IntCausacion.Equals(3)
                         select item).ToList();

            return datos;
        }

        public List<TblTransacciones> ConsultarMaestro()
        {
            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTransacciones Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && item.IntIdTransaccion.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        public short ConsultarTipo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && item.IntIdTransaccion.Equals(codigo)
                         select item.IntTipoTransaccion).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene la transacción según el comprobante
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTransacciones ConsultarPorComprobante(string codigo_comprobante)
        {
            if (string.IsNullOrEmpty(codigo_comprobante))
                throw new ApplicationException("No se encontró el código del comprobante.");

            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && item.StrComprobante.Equals(codigo_comprobante)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene la transacción según el comprobante
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public string ConsultarTransaccionPorComprobante(string codigo_comprobante)
        {
            if (string.IsNullOrEmpty(codigo_comprobante))
                throw new ApplicationException("No se encontró el código del comprobante.");

            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && item.StrComprobante.Equals(codigo_comprobante)
                         select item).FirstOrDefault();

            if (datos != null)
            {
                return datos.IntIdTransaccion;
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// Consulta si la bodega que se esta inactivando, tiene bodegas por defecto.
        /// </summary>
        /// <param name="bodega">bodega</param>
        /// <returns>Json con codigo y descripcion de las transaccion</returns>
        public string ConsultarBodegasDefecto(string bodega)
        {
            if (string.IsNullOrEmpty(bodega))
                throw new ApplicationException("No se encontró el código de la bodega.");

            var datos = (from item in context.TblTransacciones
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && (item.StrBodegaDef.Equals(bodega) || item.StrBodegaDDef.Equals(bodega))
                         select item).ToList();

            if (datos.Count > 0)
            {
                string resultado = string.Empty;
                foreach (var item in datos)
                {
                    resultado += string.Format(" Codigo: {0} - Descripcion: {1} <br>", item.IntIdTransaccion, item.StrDescripcion);
                }
                return string.Format("No se puede inactivar esta Bodega ya que esta por defecto en las siguientes Transacciones <br> {0}", resultado);

            }
            else
            {
                return "";
            }
        }
        #endregion

        #region Constructores 

        public Ctrl_Transacciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTransacciones Insertar(TblTransacciones objeto)
        {
            TblTransacciones objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (autenticacion.App_Edicion_Codigo < 1)
                {
                    objeto.IntCreaEncabezadoDoc = 0;
                }

                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                objeto.IntActualizaConsecutivo = objeto.IntPuntoVenta;

                objeto = Convertir(objeto);

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {

                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("PK_TblRetRegimen"))
                    {
                        throw new ApplicationException("Impuesto duplicado");
                    }
                    else
                    {
                        throw new ApplicationException(e.Message, e.InnerException);
                    }
                }
                else
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }

            return objeto_retorno;
        }

        #endregion

        #region Actualizar
        public TblTransacciones Actualizar(TblTransacciones objeto)
        {
            TblTransacciones objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IntIdTransaccion);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro no encontrado.");

                //objeto = Convertir(objeto);

                #region Validar_Happgi_Plus
                //Si la edición es mayor o igual a 1 entonces podemos actualizar ese campo, de lo contrario
                //es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
                if (autenticacion.App_Edicion_Codigo >= 1)
                {
                    //General
                    objeto_retorno.IntPuntoVenta = objeto.IntPuntoVenta;
                    //objeto_retorno.IntActualizaConsecutivo = objeto.IntPuntoVenta; //SE LE ASIGNA PUNTO DE VENTA PARA QUE PONGA CONSECUTIVO AL IMPRIMIR SI ES PUNTO DE VENTA
                    objeto_retorno.IntPrecioUnitario = objeto.IntPrecioUnitario;
                    objeto_retorno.IntFormatoFactura = objeto.IntFormatoFactura;
                    objeto_retorno.IntFormatoPlataformaFE = objeto.IntFormatoPlataformaFE;
                    objeto_retorno.IntCausacion = objeto.IntCausacion;
                    objeto_retorno.IntContFecha = objeto.IntContFecha;
                    objeto_retorno.IntBloqueoFecha = objeto.IntBloqueoFecha;
                    objeto_retorno.IntValidaDocRef = objeto.IntValidaDocRef;
                    objeto_retorno.IntImpresionLote = objeto.IntImpresionLote;
                    objeto_retorno.IntCreaEncabezadoDoc = objeto.IntCreaEncabezadoDoc;
                    // POS
                    if (autenticacion.App_Codigo == 26)
                    {
                        objeto_retorno.IntOpcionImpresion = objeto.IntOpcionImpresion;
                    }

                    //Documentos
                    objeto_retorno.IntManSucursal = objeto.IntManSucursal;
                    objeto_retorno.IntManCCosto = objeto.IntManCCosto;
                    objeto_retorno.IntManSubCCosto = objeto.IntManSubCCosto;
                    objeto_retorno.IntManClase = objeto.IntManClase;
                    objeto_retorno.IntVendedor = objeto.IntVendedor;
                    objeto_retorno.IntVendedorUsuario = objeto.IntVendedorUsuario;
                    objeto_retorno.IntBodega = objeto.IntBodega;
                    objeto_retorno.IntParametro1 = objeto.IntParametro1;
                    objeto_retorno.IntActualizaIvaIncluido = objeto.IntActualizaIvaIncluido;
                    objeto_retorno.IntMuestraExistencias = objeto.IntMuestraExistencias;
                    objeto_retorno.IntBodegaDestino = objeto.IntBodegaDestino;

                    objeto_retorno.IntSucursalDet = objeto.IntSucursalDet;
                    objeto_retorno.IntCCostoDet = objeto.IntCCostoDet;
                    objeto_retorno.IntSubCCostoDet = objeto.IntSubCCostoDet;
                    objeto_retorno.IntTotalesManual = objeto.IntTotalesManual;

                    //-- Tributarios
                    objeto_retorno.IntFormatoFecha = objeto.IntFormatoFecha;
                    //objeto_retorno.IntActualizaConsecutivo = objeto.IntActualizaConsecutivo;
                    objeto_retorno.IntObservacionTercero = objeto.IntObservacionTercero;

                    //Cartera
                    objeto_retorno.IntCxC = objeto.IntCxC;
                    objeto_retorno.IntCxP = objeto.IntCxP;
                    objeto_retorno.IntCapCartera = objeto.IntCapCartera;
                    objeto_retorno.IntDefaultCartera = objeto.IntDefaultCartera;
                    objeto_retorno.IntSoloNeto = objeto.IntSoloNeto;
                    objeto_retorno.IntCargarF8 = objeto.IntCargarF8;

                    //-- reglas
                    objeto_retorno.IntCantidadUno = objeto.IntCantidadUno;
                    objeto_retorno.IntCantidadMinima = objeto.IntCantidadMinima;

                    //-- descuentos
                    //objeto_retorno.IntDescuentoFin = objeto.IntDescuentoFin;
                    //objeto_retorno.IntDescuentoFinProd = objeto.IntDescuentoFinProd;

                    //Inventarios
                    objeto_retorno.IntIncrementaSerie = objeto.IntIncrementaSerie;
                    objeto_retorno.IntTipoTransaccion = objeto.IntTipoTransaccion;
                    objeto_retorno.IntTipoCosteo = objeto.IntTipoCosteo;
                    objeto_retorno.IntControlExistencias = objeto.IntControlExistencias;
                    objeto_retorno.IntPermiteAjuste = objeto.IntPermiteAjuste;
                    //-- costo
                    objeto_retorno.IntMuestraCosto = objeto.IntMuestraCosto;
                    objeto_retorno.IntCapturaCosto = objeto.IntCapturaCosto;
                    objeto_retorno.IntValidaCosto = objeto.IntValidaCosto;

                    // Pedidos
                    objeto_retorno.IntPedido = objeto.IntPedido;
                    objeto_retorno.IntTransaccionPedido = objeto.IntTransaccionPedido;
                    objeto_retorno.IntTipoPedido = objeto.IntTipoPedido;
                    objeto_retorno.IntGestionPedidos = objeto.IntGestionPedidos;
                    objeto_retorno.IntGenDocumento = objeto.IntGenDocumento;
                    objeto_retorno.IntBodegaAux = objeto.IntBodegaAux;
                    objeto_retorno.IntDocumentoAuxTerceroAux = objeto.IntDocumentoAuxTerceroAux;
                    objeto_retorno.IntGenDocumentoCar = objeto.IntGenDocumentoCar;
                    objeto_retorno.IntTransaccionGenDocumento = objeto.IntTransaccionGenDocumento;
                    objeto_retorno.IntPorcentajeGen = objeto.IntPorcentajeGen;

                    /// Dian
                    objeto_retorno.IntControlRangos = objeto.IntControlRangos;
                    objeto_retorno.IntManejaAnexos = objeto.IntManejaAnexos;
                    objeto_retorno.IntEmailDependencia = objeto.IntEmailDependencia;
                    objeto_retorno.IntMandatario = objeto.IntMandatario;
                    objeto_retorno.IntAgrupaDetalle = objeto.IntAgrupaDetalle;

                    //-- Doc Ref XML
                    objeto_retorno.IntReceiptDocument = objeto.IntReceiptDocument;
                    objeto_retorno.IntAdditionalReference = objeto.IntAdditionalReference;
                    objeto_retorno.IntFechaAdditionalReference = objeto.IntFechaAdditionalReference;

                    // Parámetros
                    objeto_retorno.IntFechas = objeto.IntFechas;
                    objeto_retorno.StrFecha1 = objeto.StrFecha1;
                    objeto_retorno.StrFecha2 = objeto.StrFecha2;
                    objeto_retorno.StrFecha3 = objeto.StrFecha3;
                    objeto_retorno.StrFecha4 = objeto.StrFecha4;

                    //pagos                
                    objeto_retorno.IntTipoPago = objeto.IntTipoPago;
                    objeto_retorno.IntNit = objeto.IntNit;
                    objeto_retorno.IntTercero2Detalle = objeto.IntTercero2Detalle;
                    objeto_retorno.IntCuenta = objeto.IntCuenta;
                    objeto_retorno.IntBase = objeto.IntBase;
                    objeto_retorno.IntBeneficiario = objeto.IntBeneficiario;
                    objeto_retorno.IntDetalle = objeto.IntDetalle;
                    objeto_retorno.IntMuestraCxcYCxp = objeto.IntMuestraCxcYCxp;
                    objeto_retorno.IntComision = objeto.IntComision;
                    objeto_retorno.IntAccion = objeto.IntAccion;
                    objeto_retorno.IntRevCartera = objeto.IntRevCartera;
                    objeto_retorno.StrConceptoPago = objeto.StrConceptoPago;
                    objeto_retorno.IntOrigenConceptoPago = objeto.IntOrigenConceptoPago;

                    //Defecto
                    objeto_retorno.StrTerceroDef = objeto.StrTerceroDef;
                    objeto_retorno.StrFPAnticiposDef = objeto.StrFPAnticiposDef;
                    objeto_retorno.StrBodegaDef = objeto.StrBodegaDef;
                    objeto_retorno.StrSucursalesDef = objeto.StrSucursalesDef;
                    objeto_retorno.StrCCostoDef = objeto.StrCCostoDef;
                    objeto_retorno.StrSubCCostoDef = objeto.StrSubCCostoDef;
                    objeto_retorno.StrTransaccionDef = objeto.StrTransaccionDef;
                    objeto_retorno.StrFormaDePagoDef = objeto.StrFormaDePagoDef;
                    objeto_retorno.StrConceptoDocAdicionalDef = objeto.StrConceptoDocAdicionalDef;
                    objeto_retorno.StrBodegaDDef = objeto.StrBodegaDDef;
                }
                #endregion

                //Para ediciones mayores a 1
                if (autenticacion.App_Edicion_Codigo > 1)
                {
                    //General
                    objeto_retorno.IntControlFechaLote = objeto.IntControlFechaLote;
                    objeto_retorno.IntOrigenPrecioUnitario = objeto.IntOrigenPrecioUnitario;
                    objeto_retorno.IntControlCambios = objeto.IntControlCambios;
                    objeto_retorno.IntImprimeCant0 = objeto.IntImprimeCant0;
                    objeto_retorno.IntEmailAuto = objeto.IntEmailAuto;
                    objeto_retorno.IntImpresionLote = objeto.IntImpresionLote;
                    objeto_retorno.IntResumen = objeto.IntResumen;
                    objeto_retorno.IntValidaEstado = objeto.IntValidaEstado;
                    objeto_retorno.IntPermitePedidoCero = objeto.IntPermitePedidoCero;
                    objeto_retorno.IntNoPermite0 = objeto.IntNoPermite0;


                    //Documentos
                    objeto_retorno.IntCampoProdDet = objeto.IntCampoProdDet;
                    objeto_retorno.IntLote = objeto.IntLote;
                    objeto_retorno.IntLotexVencimiento = objeto.IntLotexVencimiento;
                    objeto_retorno.IntTalla = objeto.IntTalla;
                    objeto_retorno.IntColor = objeto.IntColor;
                    objeto_retorno.IntManSerie = objeto.IntManSerie;
                    objeto_retorno.IntManSerie1 = objeto.IntManSerie1;
                    objeto_retorno.IntManSerie2 = objeto.IntManSerie2;
                    objeto_retorno.IntManSerie3 = objeto.IntManSerie3;
                    objeto_retorno.IntFecha1 = objeto.IntFecha1;
                    objeto_retorno.IntFecha2 = objeto.IntFecha2;
                    objeto_retorno.IntManDocRefD = objeto.IntManDocRefD;
                    objeto_retorno.IntVinculado = objeto.IntVinculado;
                    objeto_retorno.IntImagenes = objeto.IntImagenes;
                    objeto_retorno.IntCasos = objeto.IntCasos;
                    objeto_retorno.IntEditAlertaCasos = objeto.IntEditAlertaCasos;
                    objeto_retorno.IntPagos = objeto.IntPagos;
                    objeto_retorno.IntForPagoDIAN = objeto.IntForPagoDIAN;
                    objeto_retorno.IntLocalEnc = objeto.IntLocalEnc;
                    objeto_retorno.IntTipoEvento = objeto.IntTipoEvento;
                    objeto_retorno.IntManReferencia = objeto.IntManReferencia;
                    objeto_retorno.IntActPosVenta = objeto.IntActPosVenta;
                    objeto_retorno.IntManPresupuesto = objeto.IntManPresupuesto;
                    objeto_retorno.IntVendedorPorCaja = objeto.IntVendedorPorCaja;
                    objeto_retorno.IntIngresoTicket = objeto.IntIngresoTicket;
                    objeto_retorno.IntBusquedaPosTactil = objeto.IntBusquedaPosTactil;
                    objeto_retorno.IntVendedorDet = objeto.IntVendedorDet;
                    objeto_retorno.IntTerceroDet = objeto.IntTerceroDet;
                    objeto_retorno.IntVinculadoDet = objeto.IntVinculadoDet;
                    objeto_retorno.IntCargaDescripcion1 = objeto.IntCargaDescripcion1;
                    objeto_retorno.IntBaseImptoDet = objeto.IntBaseImptoDet;
                    objeto_retorno.IntManUbicacion = objeto.IntManUbicacion;
                    objeto_retorno.IntPeso = objeto.IntPeso;
                    objeto_retorno.IntActivoFijo = objeto.IntActivoFijo;
                    objeto_retorno.IntBodegaDet = objeto.IntBodegaDet;
                    objeto_retorno.IntBasesTerceroReferencia = objeto.IntBasesTerceroReferencia;
                    objeto_retorno.IntIvaMonofasico = objeto.IntIvaMonofasico;

                    //Cartera
                    objeto_retorno.IntDescuentoAplicacion = objeto.IntDescuentoAplicacion;
                    objeto_retorno.IntDescuentoPrioridad1 = objeto.IntDescuentoPrioridad1;
                    objeto_retorno.IntDescuentoPrioridad2 = objeto.IntDescuentoPrioridad2;
                    objeto_retorno.IntDescuentoPrioridad3 = objeto.IntDescuentoPrioridad3;
                    objeto_retorno.IntManCuotas = objeto.IntManCuotas;
                    objeto_retorno.IntIntervaloCuotas = objeto.IntIntervaloCuotas;
                    objeto_retorno.IntCapPorIntereses = objeto.IntCapPorIntereses;
                    objeto_retorno.IntManInteres = objeto.IntManInteres;
                    objeto_retorno.IntCarteraOtroPeriodo = objeto.IntCarteraOtroPeriodo;
                    objeto_retorno.IntPermitePago = objeto.IntPermitePago;
                    objeto_retorno.IntTipoReciboPago = objeto.IntTipoReciboPago;
                    objeto_retorno.IntCapturaTotal = objeto.IntCapturaTotal;
                    objeto_retorno.IntMuestraCantidad = objeto.IntMuestraCantidad;
                    objeto_retorno.IntValidaPrecio1 = objeto.IntValidaPrecio1;
                    objeto_retorno.IntListaPreciosMinimo = objeto.IntListaPreciosMinimo;
                    objeto_retorno.IntValidacionPrMin = objeto.IntValidacionPrMin;
                    objeto_retorno.IntValidaPrecioMaximo = objeto.IntValidaPrecioMaximo;
                    objeto_retorno.IntListaPreciosMaximo = objeto.IntListaPreciosMaximo;
                    objeto_retorno.IntImportar = objeto.IntImportar;
                    objeto_retorno.IntCostoAlImportar = objeto.IntCostoAlImportar;
                    objeto_retorno.IntMoneda = objeto.IntMoneda;
                    objeto_retorno.IntAjuste = objeto.IntAjuste;
                    objeto_retorno.IntAjusteValor = objeto.IntAjusteValor;
                    objeto_retorno.IntFletes = objeto.IntFletes;
                    objeto_retorno.IntFleteNoBases = objeto.IntFleteNoBases;
                    objeto_retorno.IntFleteXCiudad = objeto.IntFleteXCiudad;
                    objeto_retorno.IntDescuentoFin = objeto.IntDescuentoFin;
                    objeto_retorno.IntDescuentoFinProd = objeto.IntDescuentoFinProd;
                    objeto_retorno.IntPlazoDesFinanciero = objeto.IntPlazoDesFinanciero;
                    objeto_retorno.IntValidaPorDescuento = objeto.IntValidaPorDescuento;
                    objeto_retorno.IntDescMaxPrioridad1 = objeto.IntDescMaxPrioridad1;
                    objeto_retorno.IntDescMaxPrioridad2 = objeto.IntDescMaxPrioridad2;
                    objeto_retorno.IntDescMaxPrioridad3 = objeto.IntDescMaxPrioridad3;
                    objeto_retorno.IntDescMaxPrioridad4 = objeto.IntDescMaxPrioridad4;
                    objeto_retorno.IntControlDiasCartera = objeto.IntControlDiasCartera;
                    objeto_retorno.IntDiasBloqueoCartera = objeto.IntDiasBloqueoCartera;
                    objeto_retorno.IntDiasXDependencia = objeto.IntDiasXDependencia;

                    //Inventarios
                    objeto_retorno.IntManFactor = objeto.IntManFactor;
                    objeto_retorno.IntCalculoFactor = objeto.IntCalculoFactor;
                    objeto_retorno.StrFactorTexto = objeto.StrFactorTexto;
                    objeto_retorno.IntNoCantidadFactor = objeto.IntNoCantidadFactor;
                    objeto_retorno.IntAsignaFactor = objeto.IntAsignaFactor;
                    objeto_retorno.IntCantidadxFactor = objeto.IntCantidadxFactor;
                    objeto_retorno.IntMensajeMin = objeto.IntMensajeMin;
                    objeto_retorno.IntMensajeMAx = objeto.IntMensajeMAx;
                    objeto_retorno.IntManMenudeo = objeto.IntManMenudeo;
                    objeto_retorno.IntValidaCantidad = objeto.IntValidaCantidad;
                    objeto_retorno.IntUndMedida = objeto.IntUndMedida;
                    objeto_retorno.IntCambiaVrUnitario = objeto.IntCambiaVrUnitario;
                    objeto_retorno.IntPromocionxCantidad = objeto.IntPromocionxCantidad;
                    objeto_retorno.IntRegrabaDoc = objeto.IntRegrabaDoc;
                    objeto_retorno.IntManEnsamble = objeto.IntManEnsamble;
                    objeto_retorno.IntTrEnsamble = objeto.IntTrEnsamble;
                    objeto_retorno.IntTipoEnsamble = objeto.IntTipoEnsamble;
                    objeto_retorno.IntIncluyeProductoEnsamble = objeto.IntIncluyeProductoEnsamble;
                    objeto_retorno.IntEnsamblexBodega = objeto.IntEnsamblexBodega;
                    objeto_retorno.IntIvaenCosto = objeto.IntIvaenCosto;
                    objeto_retorno.IntImpuesto1Costo = objeto.IntImpuesto1Costo;
                    objeto_retorno.IntImpuesto2Costo = objeto.IntImpuesto2Costo;
                    objeto_retorno.IntCostoAgregado = objeto.IntCostoAgregado;
                    objeto_retorno.IntCostoAValidar = objeto.IntCostoAValidar;
                    objeto_retorno.IntTotalCantidadXFactor = objeto.IntTotalCantidadXFactor;
                    objeto_retorno.IntValidaCantidadFactor = objeto.IntValidaCantidadFactor;

                    //Pedidos
                    objeto_retorno.IntManejaPuntos = objeto.IntManejaPuntos;
                    objeto_retorno.DatVencePuntos = objeto.DatVencePuntos;
                    objeto_retorno.IntAccionGestionPedido = objeto.IntAccionGestionPedido;
                    objeto_retorno.StrMonedaDocAux = objeto.StrMonedaDocAux;

                    //Producción
                    objeto_retorno.IntProductoProduccion = objeto.IntProductoProduccion;
                    objeto_retorno.IntCantidadProduccion = objeto.IntCantidadProduccion;
                    objeto_retorno.IntBtnTerminar = objeto.IntBtnTerminar;
                    objeto_retorno.IntCostoXEtapas = objeto.IntCostoXEtapas;
                    objeto_retorno.IntVrUnitarioProduccion = objeto.IntVrUnitarioProduccion;

                    //Dian
                    objeto_retorno.IntValorPagoPasarela = objeto.IntValorPagoPasarela;
                    objeto_retorno.IntExtensionDIAN = objeto.IntExtensionDIAN;
                    objeto_retorno.IntFormaPagoDian = objeto.IntFormaPagoDian;
                    objeto_retorno.IntAlertaAnexos = objeto.IntAlertaAnexos;
                    objeto_retorno.StrCodPrestadorSalud = objeto.StrCodPrestadorSalud;

                    //Parametros
                    objeto_retorno.IntTerceroRfcia = objeto.IntTerceroRfcia;
                    objeto_retorno.StrNombreTerceroRef = objeto.StrNombreTerceroRef;
                    objeto_retorno.IntManReferencia2 = objeto.IntManReferencia2;
                    objeto_retorno.StrTextoReferencia2 = objeto.StrTextoReferencia2;
                    objeto_retorno.IntAlfaRef2 = objeto.IntAlfaRef2;
                    objeto_retorno.IntManReferencia3 = objeto.IntManReferencia3;
                    objeto_retorno.StrTextoReferencia3 = objeto.StrTextoReferencia3;
                    objeto_retorno.IntAlfaRef3 = objeto.IntAlfaRef3;
                    objeto_retorno.IntReferenciaDatosLote = objeto.IntReferenciaDatosLote;
                    objeto_retorno.IntValParametro1 = objeto.IntValParametro1;
                    objeto_retorno.StrValParametro1 = objeto.StrValParametro1;
                    objeto_retorno.IntAplicaValParametro1 = objeto.IntAplicaValParametro1;
                    objeto_retorno.IntPorValParametro1 = objeto.IntPorValParametro1;
                    objeto_retorno.StrDescDianVal1 = objeto.StrDescDianVal1;
                    objeto_retorno.IntPorOrigen1 = objeto.IntPorOrigen1;
                    objeto_retorno.IntPorMaximo = objeto.IntPorMaximo;
                    objeto_retorno.IntEditableValor1 = objeto.IntEditableValor1;
                    objeto_retorno.IntEditableValor2 = objeto.IntEditableValor2;
                    objeto_retorno.IntEditableValor3 = objeto.IntEditableValor3;
                    objeto_retorno.IntEditableValor4 = objeto.IntEditableValor4;
                    objeto_retorno.IntSumValaTotal = objeto.IntSumValaTotal;
                    objeto_retorno.IntAfectaCosto = objeto.IntAfectaCosto;
                    objeto_retorno.IntMuestraTexto1 = objeto.IntMuestraTexto1;
                    objeto_retorno.IntDependenciaTerceroAux = objeto.IntDependenciaTerceroAux;
                    objeto_retorno.StrTipoTerceroRef = objeto.StrTipoTerceroRef;
                    objeto_retorno.StrCampania = objeto.StrCampania;
                    objeto_retorno.IntSmartPdfAdjunto = objeto.IntSmartPdfAdjunto;
                    objeto_retorno.IntValParametro2 = objeto.IntValParametro2;
                    objeto_retorno.IntValParametro3 = objeto.IntValParametro3;
                    objeto_retorno.IntValParametro4 = objeto.IntValParametro4;
                    objeto_retorno.StrValParametro2 = objeto.StrValParametro2;
                    objeto_retorno.StrValParametro3 = objeto.StrValParametro3;
                    objeto_retorno.StrValParametro4 = objeto.StrValParametro4;
                    objeto_retorno.IntAplicaValParametro2 = objeto.IntAplicaValParametro2;
                    objeto_retorno.IntAplicaValParametro3 = objeto.IntAplicaValParametro3;
                    objeto_retorno.IntAplicaValParametro4 = objeto.IntAplicaValParametro4;
                    objeto_retorno.IntPorValParametro2 = objeto.IntPorValParametro2;
                    objeto_retorno.IntPorValParametro3 = objeto.IntPorValParametro3;
                    objeto_retorno.IntPorValParametro4 = objeto.IntPorValParametro4;
                    objeto_retorno.StrDescDianVal2 = objeto.StrDescDianVal2;

                    //Defecto
                    objeto_retorno.StrTerceroAuxDef = objeto.StrTerceroAuxDef;
                    objeto_retorno.StrClaseDef = objeto.StrClaseDef;

                    //Movil
                    objeto_retorno.StrTextoFormatoMovil = objeto.StrTextoFormatoMovil;
                    objeto_retorno.IntPosicionTextoFormatoMovil = objeto.IntPosicionTextoFormatoMovil;

                    //pagos
                    objeto_retorno.IntBloqueaPagoNoTercero = objeto.IntBloqueaPagoNoTercero;
                    objeto_retorno.IntMonedaPago = objeto.IntMonedaPago;
                    objeto_retorno.IntManCartera = objeto.IntManCartera;
                    //objeto_retorno.IntParametro1 = objeto.IntParametro1;
                    objeto_retorno.IntEdadxFechaPago = objeto.IntEdadxFechaPago;
                    objeto_retorno.IntGestionPagos = objeto.IntGestionPagos;
                    objeto_retorno.StrTipoCarteraDiferencia = objeto.StrTipoCarteraDiferencia;
                    objeto_retorno.IntDocRefF9 = objeto.IntDocRefF9;
                    objeto_retorno.IntFormaPagoCap = objeto.IntFormaPagoCap;
                    objeto_retorno.IntTipoReciboAux = objeto.IntTipoReciboAux;

                    //Campos Formatos
                    objeto_retorno.StrNombreComercialAdd = objeto.StrNombreComercialAdd;
                    objeto_retorno.StrDireccionAdd = objeto.StrDireccionAdd;
                    objeto_retorno.StrTelefonoAdd = objeto.StrTelefonoAdd;
                    objeto_retorno.StrCorreoAdd = objeto.StrCorreoAdd;
                    objeto_retorno.StrCiudadAdd = objeto.StrCiudadAdd;
                    objeto_retorno.StrDetalleAddFE1 = objeto.StrDetalleAddFE1;
                    objeto_retorno.StrDetalleAddFE2 = objeto.StrDetalleAddFE2;
                    objeto_retorno.StrDetalleAddFE3 = objeto.StrDetalleAddFE3;
                    objeto_retorno.StrDetalleAddFE4 = objeto.StrDetalleAddFE4;
                    objeto_retorno.StrDetalleAddFE5 = objeto.StrDetalleAddFE5;

                }

                #region General
                objeto_retorno.IntManConsecutivo = objeto.IntManConsecutivo;
                objeto_retorno.IntFormatoFactura = objeto.IntFormatoFactura;
                objeto_retorno.IntIdTransaccion = objeto.IntIdTransaccion;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntCuadre = objeto.IntCuadre;
                objeto_retorno.IntOperacionDoc = objeto.IntOperacionDoc;
                objeto_retorno.IntTipoDocumentoElectronico = objeto.IntTipoDocumentoElectronico;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.IntVisible = objeto.IntVisible;
                objeto_retorno.IntControlUVT = objeto.IntControlUVT;

                #endregion

                #region Documentos
                objeto_retorno.IntDctoRef = objeto.IntDctoRef;
                objeto_retorno.IntManMoneda = objeto.IntManMoneda;
                //objeto_retorno.IntParametro1 = objeto.IntParametro1;
                objeto_retorno.IntConceptoDocAdicional = objeto.IntConceptoDocAdicional;
                objeto_retorno.IntForPagoDIAN = objeto.IntForPagoDIAN;
                objeto_retorno.IntGratis = objeto.IntGratis;

                objeto_retorno.IntIvaIncluido = objeto.IntIvaIncluido;
                objeto_retorno.IntManImpuesto1 = objeto.IntManImpuesto1;
                objeto_retorno.IntManImpuesto2 = objeto.IntManImpuesto2;
                objeto_retorno.IntImpPlastico = objeto.IntImpPlastico;

                objeto_retorno.IntIva = objeto.IntIva;
                objeto_retorno.IntFactura = objeto.IntFactura;
                objeto_retorno.IntDecimalesDet = objeto.IntDecimalesDet;
                objeto_retorno.IntDecimalesCartera = objeto.IntDecimalesCartera;
                objeto_retorno.IntDecimalesTotales = objeto.IntDecimalesTotales;
                objeto_retorno.IntPlazoDoc = objeto.IntPlazoDoc;
                objeto_retorno.IntUtilidad = objeto.IntUtilidad;
                objeto_retorno.StrObservaciones = objeto.StrObservaciones;

                objeto_retorno.IntDescuento = objeto.IntDescuento;
                objeto_retorno.IntCapPorDescuento = objeto.IntCapPorDescuento;
                objeto_retorno.IntCapturaDescuento = objeto.IntCapturaDescuento;
                #endregion

                #region Inventarios
                objeto_retorno.StrFactorTexto = (!string.IsNullOrWhiteSpace(objeto.StrFactorTexto)) ? objeto.StrFactorTexto : "Factor";
                #endregion

                #region Dian
                objeto_retorno.StrNumResolucion = objeto.StrNumResolucion;
                objeto_retorno.StrPrefijo = objeto.StrPrefijo;
                objeto_retorno.DatFechaIniResol = objeto.DatFechaIniResol;
                objeto_retorno.DatFechaResol = objeto.DatFechaResol;
                objeto_retorno.DatFechaAprob = objeto.DatFechaAprob;
                objeto_retorno.IntDocI = objeto.IntDocI;
                objeto_retorno.IntDocF = objeto.IntDocF;
                objeto_retorno.StrClaveTecnicaDIAN = objeto.StrClaveTecnicaDIAN;
                objeto_retorno.IntAvisoRango = objeto.IntAvisoRango;
                objeto_retorno.IntAvisoRangoDias = objeto.IntAvisoRangoDias;
                objeto_retorno.IntEstadoFacturaE = objeto.IntEstadoFacturaE;
                objeto_retorno.StrIdSetDian = objeto.StrIdSetDian;
                objeto_retorno.InDespatchReference = objeto.InDespatchReference;
                objeto_retorno.StrResolucion = objeto.StrResolucion;
                objeto_retorno.IntDocRefDian = objeto.IntDocRefDian;
                objeto_retorno.IntOpcionEnvioDianPos = objeto.IntOpcionEnvioDianPos;
                #endregion

                #region Parametros
                objeto_retorno.IntManReferencia1 = objeto.IntManReferencia1;
                objeto_retorno.StrTextoReferencia1 = objeto.StrTextoReferencia1;
                objeto_retorno.IntAlfaRef1 = objeto.IntAlfaRef1;
                #endregion

                #region Impuestos
                objeto_retorno.IntBaseReteFteXTercero = objeto.IntBaseReteFteXTercero;
                objeto_retorno.IntBaseReteIvaXTercero = objeto.IntBaseReteIvaXTercero;
                objeto_retorno.IntBaseReteCreeAIU = objeto.IntBaseReteCreeAIU;
                #endregion

                #region Defecto
                objeto_retorno.StrConceptoDocAdicionalDef = objeto.StrConceptoDocAdicionalDef;
                #endregion

                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTransacciones Eliminar(TblTransacciones objeto)
        {
            TblTransacciones objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Convertir
        public TblTransacciones Convertir(TblTransacciones objeto)
        {
            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (autenticacion.App_Edicion_Codigo > 1)
                {
                    //General
                    objeto.IntPagoF3 = 0;
                    objeto.IntControlPeriodo = 0;

                    //Inventarios
                    objeto.IntUndMedida = 0;

                    //-- costo
                    objeto.IntIvaenCosto = 0;

                    // Parámetros
                    objeto.IntManReferencia2 = 0;
                    objeto.StrTextoReferencia2 = "0";
                    objeto.IntManReferencia3 = 0;
                    objeto.StrTextoReferencia3 = "0";
                    objeto.IntReferenciaDatosLote = 0;
                    objeto.IntAlfaRef2 = 0;
                    objeto.IntAlfaRef3 = 0;
                    objeto.IntMuestraTexto1 = 0;
                    objeto.IntSmartPdfAdjunto = 0;

                    //pagos
                    objeto.IntMonedaPago = 0;
                    objeto.IntManCartera = 0;
                    objeto.StrPagoAbr = "0";
                    objeto.IntFormaPagoCap = 0;

                    //Defecto
                    objeto.StrTerceroAuxDef = (string.IsNullOrEmpty(objeto.StrTerceroAuxDef) ? "0" : objeto.StrTerceroAuxDef);
                }

                if (autenticacion.App_Edicion_Codigo == 1)
                {
                    //General
                    objeto.IntPagoF3 = 0;
                    objeto.IntControlPeriodo = 0;
                    objeto.IntControlCambios = 0;
                    objeto.IntImprimeCant0 = 0;
                    objeto.IntEmailAuto = 0;
                    objeto.IntValidaEstado = 0;
                    objeto.IntOrigenPrecioUnitario = 0;
                    objeto.IntManPresupuesto = 0;

                    //Documentos
                    //-- Campos Encabezado
                    objeto.IntVinculado = 0;
                    objeto.IntImagenes = 0;
                    objeto.IntCasos = 0;
                    objeto.IntPagos = 0;
                    objeto.IntTipoEvento = 0;
                    objeto.IntLote = 0;
                    objeto.IntTalla = 0;
                    objeto.IntColor = 0;
                    objeto.IntLotexVencimiento = 0;
                    objeto.IntManSerie = 0;
                    objeto.IntManSerie1 = 0;
                    objeto.IntManSerie2 = 0;
                    objeto.IntManSerie3 = 0;

                    //--Campos Detalle
                    objeto.IntVendedorDet = 0;
                    objeto.IntTerceroDet = 0;
                    objeto.IntVinculadoDet = 0;
                    objeto.IntBodegaDet = 0;
                    objeto.IntManDocRefD = 0;

                    //-- Tributarios
                    objeto.IntBasesTerceroReferencia = 0;
                    objeto.IntIvaMonofasico = 0;

                    //Cartera
                    objeto.IntCarteraOtroPeriodo = 0;
                    objeto.IntPermitePago = 0;
                    objeto.IntDescuentoFinProd = 0;
                    objeto.IntTipoReciboPago = "0";
                    objeto.IntDescuentoAplicacion = 0;
                    objeto.IntDescuentoPrioridad1 = 0;
                    objeto.IntDescuentoPrioridad2 = 0;
                    objeto.IntDescuentoPrioridad3 = 0;

                    //-- reglas
                    objeto.IntCapturaTotal = 0;
                    objeto.IntMuestraCantidad = 0;
                    objeto.IntFletes = 0;
                    objeto.IntFleteNoBases = 0;
                    objeto.IntFleteXCiudad = 0;
                    objeto.IntListaPreciosMinimo = 0;
                    objeto.IntMoneda = 0;
                    objeto.IntAjuste = 0;

                    //Inventarios
                    objeto.IntUndMedida = 0;
                    objeto.StrFactorTexto = "Factor";


                    //-- costo
                    objeto.IntIvaenCosto = 0;

                    // Parámetros
                    objeto.IntManReferencia2 = 0;
                    objeto.StrTextoReferencia2 = "0";
                    objeto.IntManReferencia3 = 0;
                    objeto.StrTextoReferencia3 = "0";
                    objeto.IntReferenciaDatosLote = 0;
                    objeto.IntAlfaRef2 = 0;
                    objeto.IntAlfaRef3 = 0;
                    objeto.IntMuestraTexto1 = 0;
                    objeto.IntTerceroRfcia = 0;
                    objeto.StrNombreTerceroRef = "0";
                    objeto.IntSmartPdfAdjunto = 0;

                    //pagos
                    objeto.IntBloqueaPagoNoTercero = 0;
                    objeto.IntMonedaPago = 0;
                    objeto.IntManCartera = 0;
                    objeto.StrPagoAbr = "0";
                    objeto.IntFormaPagoCap = 0;

                    //Defecto
                    objeto.StrTerceroAuxDef = "0";
                    objeto.StrClaseDef = "0";

                };

                if (autenticacion.App_Edicion_Codigo == -1)
                {
                    //Documentos
                    objeto.IntLote = 0;
                    objeto.IntTalla = 0;
                    objeto.IntColor = 0;
                    objeto.IntLotexVencimiento = 0;
                    objeto.IntManSerie = 0;
                    objeto.IntManSerie1 = 0;
                    objeto.IntManSerie2 = 0;
                    objeto.IntManSerie3 = 0;
                    objeto.IntManPresupuesto = 0;

                    //Cartera
                    objeto.IntCarteraOtroPeriodo = 0;
                    objeto.IntPermitePago = 0;
                    objeto.IntDescuentoFinProd = 0;
                    objeto.IntTipoReciboPago = "0";
                    objeto.IntDescuentoAplicacion = 0;
                    objeto.IntDescuentoPrioridad1 = 0;
                    objeto.IntDescuentoPrioridad2 = 0;
                    objeto.IntDescuentoPrioridad3 = 0;

                    //Defecto
                    objeto.StrTerceroDef = "0";
                    objeto.StrFPAnticiposDef = "0";
                    objeto.StrBodegaDef = "0";
                    objeto.IntCreaEncabezadoDoc = 0;
                    objeto.StrBodegaDDef = "0";
                    objeto.StrSucursalesDef = "0";
                    objeto.StrCCostoDef = "0";
                    objeto.StrSubCCostoDef = "0";
                    objeto.StrTransaccionDef = "0";
                    objeto.StrFormaDePagoDef = "0";
                    objeto.IntPrecioUnitario = 1;
                    objeto.IntOrigenPrecioUnitario = 0;

                    //Cartera
                    objeto.IntDescuentoAplicacion = 0;
                    objeto.IntDescuentoPrioridad1 = 0;
                    objeto.IntDescuentoPrioridad2 = 0;
                    objeto.IntDescuentoPrioridad3 = 0;

                    //Inventarios
                    objeto.StrFactorTexto = "Factor";

                    //Parametros
                    objeto.IntTerceroRfcia = 0;
                    objeto.StrNombreTerceroRef = "0";

                    //Defecto
                    objeto.StrTerceroAuxDef = "0";
                    objeto.StrClaseDef = "0";

                    //pagos
                    objeto.IntBloqueaPagoNoTercero = 0;

                };

                //Documentos
                objeto.IntOpControlReferencia = 0;
                objeto.IntVlrBaseImpto = 0;
                objeto.StrValParametro1 = "Valor 1";
                objeto.StrValParametro2 = "Valor 2";
                objeto.StrValParametro3 = "Valor 3";
                objeto.StrValParametro4 = "Valor 4";
                objeto.IntEditableValor1 = 0;
                objeto.IntEditableValor2 = 0;
                objeto.IntEditableValor3 = 0;
                objeto.IntEditableValor4 = 0;

                //Inventarios
                objeto.IntTrEnsamble = "0";
                objeto.IntCambiaVrUnitario = 0;

                //Pedidos
                objeto.IntTipoComprobante = "0";
                objeto.StrMonedaDocAux = "0";

                //Dian
                objeto.IntVersionFe = 1;

                //Parametros
                objeto.StrTipoTerceroRef = "*";
                objeto.IntAplicaValParametro1 = 0;
                objeto.IntAplicaValParametro2 = 0;
                objeto.IntAplicaValParametro3 = 0;
                objeto.IntAplicaValParametro4 = 0;

                //Pagos
                objeto.StrTipoCarteraDiferencia = "0";
                objeto.IntTipoReciboAux = "0";
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        #endregion

        #region Comprobantes

        /// <summary>
        /// Actualizar Comprobante en la tabla de transacciones
        /// </summary>
        /// <param name="codigo_comprobante">codigo de comprobante</param>
        /// <param name="codigo_transaccion"> codigo de transacción</param>
        /// <returns>true si se ejecuto con exito</returns>
        public bool ActualizarComprobante(string codigo_comprobante, string codigo_transaccion)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo_comprobante))
                    throw new ApplicationException("No se encontró el código del comprobante.");

                if (string.IsNullOrEmpty(codigo_transaccion))
                    throw new ApplicationException("No se encontró el código de la transacción.");


                //Consultamos la transacción
                TblTransacciones transaccion = (from item in context.TblTransacciones
                                                where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                   && item.IntIdTransaccion.Equals(codigo_transaccion)
                                                select item).FirstOrDefault();


                //Si la transacción no existe, retornamos un false ya que no se puede hacer mas nada.
                if (transaccion != null)
                {
                    //Si la transacción existe, entonces validamos que realmente tenga el comprobante que se esta enviando.
                    if (transaccion.StrComprobante != codigo_comprobante)
                    {
                        transaccion.StrComprobante = codigo_comprobante;

                        this.Edit(transaccion);

                    }

                    //Luego necesitamos buscar todas las transacciones que tienen este comprobante para quitarlo ya que  debe estar este comprobante, solo en la transacción indicada
                    List<TblTransacciones> transacciones = (from item in context.TblTransacciones
                                                            where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                            && item.StrComprobante.Equals(codigo_comprobante)
                                                            && item.IntIdTransaccion != codigo_transaccion
                                                            select item).ToList();

                    //Recorro todas las transacciones que tienen el mismo comprobante y les asigno un string.empty
                    foreach (var item in transacciones)
                    {
                        item.StrComprobante = string.Empty;
                        this.Edit(item);
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                Cl_RegistroLog.Guardar(codigo_transaccion, "codigo_transaccion", e.Message, e.InnerException.Message);

                throw new ApplicationException(e.Message, e.InnerException);

            }
        }


        /// <summary>
        /// Limpia el Comprobante en las transacciones
        /// </summary>
        /// <param name="codigo_comprobante">codigo de comprobante</param>
        /// <param name="codigo_transaccion"> codigo de transacción</param>
        /// <returns>true si se ejecuto con exito</returns>
        public bool limpiarComprobante(string codigo_comprobante)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo_comprobante))
                    throw new ApplicationException("No se encontró el código del comprobante.");

                //Luego necesitamos buscar todas las transacciones que tienen este comprobante para quitarlo 
                List<TblTransacciones> transacciones = (from item in context.TblTransacciones
                                                        where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                        && item.StrComprobante.Equals(codigo_comprobante)
                                                        select item).ToList();

                //Recorro todas las transacciones que tienen el mismo comprobante y les asigno un string.empty
                foreach (var item in transacciones)
                {
                    item.StrComprobante = string.Empty;
                    this.Edit(item);
                }

                return true;

            }
            catch (Exception e)
            {
                Cl_RegistroLog.Guardar(codigo_comprobante, "codigo_comprobante", e.Message, e.InnerException.Message);

                throw new ApplicationException(e.Message, e.InnerException);
            }
        }


        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las transacciones Código y Descripcioón
        /// </summary>
        /// <param name="codigo_empresa">código de la empresa</param>
        /// <param name="codigo_transaccion">código de la transacción</param>
        /// <returns>Objeto de  tipo TransaccionLista</returns>
        public List<HGIData.HGIServiciosWeb.Objetos.Configuracion.TransaccionLista> ConsultarLista(string codigo_transaccion, string tipo_transaccion = "*", string codigo_usuario = "*")
        {
            try
            {
                List<string> transacciones = Cl_Coleccion.ConvertirLista(codigo_transaccion, ',');

                short tipo_trx = 0;
                short.TryParse(tipo_transaccion, out tipo_trx);

                List<HGIData.HGIServiciosWeb.Objetos.Configuracion.TransaccionLista> lista_transacciones = (from item in context.TblTransacciones
                                                                                                            where (transacciones.Contains(item.IntIdTransaccion) || codigo_transaccion.Equals("*"))
                                                                                                            && (item.IntCausacion == tipo_trx || tipo_transaccion.Equals("*"))
                                                                                                            && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                                                                            select new HGIData.HGIServiciosWeb.Objetos.Configuracion.TransaccionLista
                                                                                                            {
                                                                                                                CodigoTransaccion = item.IntIdTransaccion,
                                                                                                                DescripcionTransaccion = item.StrDescripcion
                                                                                                            }).ToList();

                if (lista_transacciones.Any())
                {
                    if (!codigo_usuario.Equals("*"))
                    {
                        Ctrl_OpcionesExtrasPorUsuario ctrl_opc_extra = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);

                        // obtiene las transacciones asociadas a un usuario o a su perfil                        
                        List<PermisoUsuario> transacciones_usuario = ctrl_opc_extra.ConsultarPermisosExtra(codigo_usuario, "1");

                        // filtra las transacciones asociadas al usuario y asignados al vendedor
                        if (transacciones_usuario.Any())
                        {
                            List<string> codigos_transacciones = transacciones_usuario.Select(_x => _x.Opcion).ToList();

                            List<HGIData.HGIServiciosWeb.Objetos.Configuracion.TransaccionLista> transacciones_filtradas = lista_transacciones.Where(x => codigos_transacciones.Contains(x.CodigoTransaccion)).ToList();

                            return transacciones_filtradas;
                        }
                    }
                }

                return lista_transacciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos de una transacción
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <returns>Datos de una transacción</returns>
        public TblTransacciones ConsultarTransaccion(int codigo_empresa, string codigo_transaccion)
        {
            try
            {
                short empresaShort = (short)codigo_empresa;

                var _transaccion = (from transaccion in context.TblTransacciones
                                    where transaccion.IntEmpresa == empresaShort
                                    && (transaccion.IntIdTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                    select transaccion).FirstOrDefault();

                return _transaccion;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las transacciones por empresa
        /// </summary>
        /// <param name="codigo_empresa">código de la empresa</param>
        /// <param name="codigo_transaccion">código de la transacción</param>
        /// <returns></returns>
        public List<TblTransacciones> Consultar(string codigo_empresa, string codigo_transaccion)
        {
            try
            {
                short id_empresa = -1;
                short.TryParse(codigo_empresa, out id_empresa);

                var datos = (from item in context.TblTransacciones
                             where (item.IntEmpresa == id_empresa || codigo_empresa.Equals("*"))
                                && (item.IntIdTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                             select item).ToList();

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Realiza Validaciones para una Transacción (Existencia y Estado)  genera excepciones
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="tipo_documento">tipo_documento</param>
        /// <returns>Resultado de la Validación de la Transacción</returns>
        public TblTransacciones Validar(int codigo_empresa, string codigo_transaccion, short tipo_documento)
        {
            try
            {
                var _transaccion = (from transaccion in context.TblTransacciones
                                    where transaccion.IntEmpresa == codigo_empresa
                                    && (transaccion.IntIdTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                    select transaccion).FirstOrDefault();

                if (_transaccion == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la transacción", codigo_transaccion));
                else if (_transaccion.IntEstado != 1)
                    throw new ArgumentException(string.Format("La transacción {0} no se encuentra activa.", codigo_transaccion));
                else if (_transaccion.IntCausacion != 1 && tipo_documento == 1)
                    throw new ArgumentException(string.Format("La transacción {0} no corresponde al tipo documento.", codigo_transaccion));
                else if (_transaccion.IntCausacion != 2 && tipo_documento == 2)
                    throw new ArgumentException(string.Format("La transacción {0} no corresponde al tipo documento pagos.", codigo_transaccion));
                else if (_transaccion.IntCausacion != 3 && tipo_documento == 3)
                    throw new ArgumentException(string.Format("La transacción {0} no corresponde al tipo causación.", codigo_transaccion));

                return _transaccion;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
