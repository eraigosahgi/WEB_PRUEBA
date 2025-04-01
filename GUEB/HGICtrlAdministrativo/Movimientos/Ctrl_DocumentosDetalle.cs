using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral;
using HGIErp;
using FworkHgi;
using System.Data.Entity;
using System.Data.SqlClient;

namespace HGICtrlAdministrativo.Movimientos
{
    public class Ctrl_DocumentosDetalle : BaseObject<TblDetalleDocumentos>
    {
        #region Constructores 

        public Ctrl_DocumentosDetalle(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion


        public TblDetalleDocumentos InsertarPedidoDetalle(TblDetalleDocumentos objeto)
        {
            TblDetalleDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 0, 2) == true)
                {
                    objeto = Convertir(objeto);
                    objeto = CalcularValores(objeto);
                    objeto.IdSeguridad = Guid.NewGuid();

                    objeto_retorno = this.Add(objeto);

                    //** PROCESO ERP **//
                    //string mensaje = "";
                    //Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    //proceso_admin.CreaDetalleDocumentos(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrProducto, objeto.StrUnidad, objeto.StrLote, objeto.StrTalla, objeto.StrColor, objeto.IntDocRefD.ToString(), objeto.StrTercero, Convert.ToDouble(objeto.IntCantidadDoc), Convert.ToDouble(objeto.IntCantidad), Convert.ToDouble(objeto.IntValorUnitario), objeto.StrSerie, objeto.StrSerie1, objeto.StrSerie2, objeto.StrSerie3, Convert.ToDouble(objeto.IntFactor), objeto.DatFecha1.Value, objeto.DatFecha2.Value, objeto.IntBodega, false, Convert.ToDouble(objeto.IntValorDescuento), Convert.ToDouble(objeto.IntPorDescuento), objeto.StrVinculado, objeto.StrVendedor, objeto.StrSucursal, objeto.StrCCosto, objeto.StrSubCCosto, Convert.ToByte(objeto.IntTipo), Convert.ToDouble(objeto.IntValorCosto), objeto.StrDescripcion1, true, Convert.ToByte(0), ref mensaje, false, objeto.IntGratis, Convert.ToDouble(objeto.IntVlrBaseImpto), Convert.ToDouble(objeto.IntReteFte), 0);
                    //** PROCESO ERP **//

                    byte PMensaje = 1;
                    string PmensajeRet = string.Empty;

                    Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    bool PDescuentoTercero = false;
                    proceso_admin.InsertarPedidoDetalle(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrProducto, objeto.StrUnidad, objeto.StrLote, objeto.StrTalla, objeto.StrColor, objeto.IntDocRefD.ToString(), objeto.StrTercero, Convert.ToDouble(objeto.IntCantidad), Convert.ToDouble(objeto.IntCantidad), Convert.ToDouble(objeto.IntValorUnitario), objeto.StrSerie, objeto.StrSerie1, objeto.StrSerie2, objeto.StrSerie3, Convert.ToDouble(objeto.IntFactor), objeto.DatFecha1.Value, objeto.DatFecha2.Value, objeto.IntBodega, PDescuentoTercero, Convert.ToDouble(objeto.IntPorDescuento), Convert.ToDouble(objeto.IntPorDescuento), "", objeto.StrVendedor, objeto.StrSucursal, objeto.StrCCosto, objeto.StrSubCCosto, Convert.ToByte(objeto.IntTipo), Convert.ToDouble(objeto.IntValorCosto), objeto.StrDescripcion1, false, PMensaje, ref PmensajeRet);

                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDetalleDocumentos Insertar(TblDetalleDocumentos objeto)
        {
            TblDetalleDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 0, 2) == true)
                {
                    objeto = Convertir(objeto);
                    objeto = CalcularValores(objeto);
                    objeto.IdSeguridad = Guid.NewGuid();

                    objeto_retorno = this.Add(objeto);

                    //** PROCESO DEL ERP **//
                    //TblProductos producto = new TblProductos();

                    //Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
                    //producto = _producto.Consultar(objeto.StrProducto);

                    //objeto.StrUnidad = producto.StrUnidad;
                    //objeto.DatFecha1 = (objeto.DatFecha1.HasValue) ? objeto.DatFecha1.Value : DateTime.Now;
                    //objeto.DatFecha2 = (objeto.DatFecha2.HasValue) ? objeto.DatFecha2.Value : DateTime.Now;

                    //string mensaje = "";
                    //Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    //proceso_admin.CreaDetalleDocumentos(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrProducto, objeto.StrUnidad, objeto.StrLote, objeto.StrTalla, objeto.StrColor, objeto.IntDocRefD.ToString(), objeto.StrTercero, Convert.ToDouble(objeto.IntCantidadDoc), Convert.ToDouble(objeto.IntCantidad), Convert.ToDouble(objeto.IntValorUnitario), objeto.StrSerie, objeto.StrSerie1, objeto.StrSerie2, objeto.StrSerie3, Convert.ToDouble(objeto.IntFactor), objeto.DatFecha1.Value, objeto.DatFecha2.Value, objeto.IntBodega, false, Convert.ToDouble(objeto.IntValorDescuento), Convert.ToDouble(objeto.IntPorDescuento), objeto.StrVinculado, objeto.StrVendedor, objeto.StrSucursal, objeto.StrCCosto, objeto.StrSubCCosto, Convert.ToByte(objeto.IntTipo), Convert.ToDouble(objeto.IntValorCosto), objeto.StrDescripcion1, true, Convert.ToByte(0), ref mensaje, false, objeto.IntGratis, Convert.ToDouble(objeto.IntVlrBaseImpto), Convert.ToDouble(objeto.IntReteFte), 0);
                    //** FIN PROCESO ERP **//

                    Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    Task envio = proceso_admin.ProcesosInventario(objeto.StrProducto, documento);

                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        public TblDetalleDocumentos Convertir(TblDetalleDocumentos detalle)
        {

            TblDetalleDocumentos objeto = new TblDetalleDocumentos();

            try
            {
                if (detalle == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto = detalle;

                if (string.IsNullOrWhiteSpace(objeto.StrUbicacion))
                    objeto.StrUbicacion = "0";

                Ctrl_Documentos _doc = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _doc.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

                TblProductos producto = new TblProductos();

                Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
                producto = _producto.Consultar(objeto.StrProducto);

                objeto.StrUnidad = producto.StrUnidad;
                objeto.DatFecha1 = (objeto.DatFecha1.HasValue) ? objeto.DatFecha1.Value : DateTime.Now;
                objeto.DatFecha2 = (objeto.DatFecha2.HasValue) ? objeto.DatFecha2.Value : DateTime.Now;

                objeto.StrTalla = !string.IsNullOrWhiteSpace(detalle.StrTalla) ? detalle.StrTalla : "0";
                objeto.StrLote = !string.IsNullOrWhiteSpace(detalle.StrLote) ? detalle.StrLote : "0";
                objeto.StrColor = !string.IsNullOrWhiteSpace(detalle.StrColor) ? detalle.StrColor : "0";
                objeto.IntFactor = (detalle.IntFactor != 0) ? detalle.IntFactor : 1;
                objeto.StrActivoFijo = "0";
                //Si el detalle de la bodega, esta en null
                if (string.IsNullOrWhiteSpace(detalle.IntBodega))
                {
                    //Se valida entonces si el encabezado viene con bodega, si no, entonces se coloca en cero
                    objeto.IntBodega = (!string.IsNullOrWhiteSpace(documento.IntBodega)) ? documento.IntBodega : "0";
                }
                else
                {
                    //Si el detalle viene con bodega, entonces se coloca la bodega del detalle.
                    objeto.IntBodega = detalle.IntBodega;
                }


                Ctrl_Transacciones ctrl = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = ctrl.Consultar(detalle.IntTransaccion);

                if (transaccion.IntIncrementaSerie == 0)
                {
                    objeto.StrSerie = !string.IsNullOrWhiteSpace(detalle.StrSerie) ? detalle.StrSerie : "0";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(detalle.StrSerie))
                    {
                        //throw new ApplicationException("La serie no valida");

                        //Se agrega logica para validar que la serie no se repita en algún producto
                        int numero_mas_alto = 0;
                        List<TblDetalleDocumentos> _detalles = ConsultarporProducto(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrProducto).ToList();
                        try
                        {

                            if (_detalles.Count() > 0)
                            {
                                foreach (var item in _detalles)
                                {
                                    if (numero_mas_alto < Convert.ToInt32(item.StrSerie))
                                    {
                                        numero_mas_alto = Convert.ToInt32(item.StrSerie);
                                    }
                                }
                            }
                        }
                        catch (Exception)
                        {
                            objeto.StrSerie = "1";
                        }

                        if (Convert.ToInt32(detalle.StrSerie) > numero_mas_alto)
                        {
                            objeto.StrSerie = detalle.StrSerie;
                        }
                        else
                        {
                            objeto.StrSerie = Convert.ToString(numero_mas_alto + 1);
                        }
                    }
                    else
                    {
                        objeto.StrSerie = detalle.StrSerie;
                    }


                }

                objeto.StrSerie1 = !string.IsNullOrWhiteSpace(detalle.StrSerie1) ? detalle.StrSerie1 : "0";
                objeto.StrSerie2 = !string.IsNullOrWhiteSpace(detalle.StrSerie2) ? detalle.StrSerie2 : "0";
                objeto.StrSerie3 = !string.IsNullOrWhiteSpace(detalle.StrSerie3) ? detalle.StrSerie3 : "0";
                objeto.IntCantidadDoc = objeto.IntCantidad;


                //tiene Validacion no para happgi
                //objeto.IntFactor = 1;

                //objeto.IntValorCosto = 0;
                objeto.IntValorUnitarioW = 0;
                objeto.IntCostoAgregado = 0;
                objeto.IntSaldoI = 0;
                objeto.IntSaldoF = 0;
                objeto.IntVUSaldoI = 0;
                objeto.IntVUSaldoF = 0;
                objeto.StrCCosto = !string.IsNullOrWhiteSpace(detalle.StrCCosto) ? detalle.StrCCosto : "0";
                objeto.StrSubCCosto = !string.IsNullOrWhiteSpace(detalle.StrSubCCosto) ? detalle.StrSubCCosto : "0";
                objeto.StrSucursal = !string.IsNullOrWhiteSpace(detalle.StrSucursal) ? detalle.StrSucursal : "0";
                objeto.StrTercero = "0";
                objeto.StrVinculado = "0";
                objeto.IntTipo = 0;
                objeto.IntImpresion = 0;
                objeto.StrVendedor = !string.IsNullOrWhiteSpace(documento.StrDVendedor) ? documento.StrDVendedor : "0";

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        /// <summary>
        /// Obtiene la ultima serie
        /// </summary>
        /// <param name="transaccion"></param>
        /// <param name="documento"></param>
        /// <returns></returns>
        public int UltimaSerie(string transaccion, int documento)
        {
            int numero_mas_alto = 0;
            List<TblDetalleDocumentos> _detalles = Consultar(transaccion, documento).ToList();
            try
            {

                if (_detalles.Count() > 0)
                {
                    foreach (var item in _detalles)
                    {
                        if (numero_mas_alto < Convert.ToInt32(item.StrSerie))
                        {
                            numero_mas_alto = Convert.ToInt32(item.StrSerie);
                        }
                    }
                }
            }
            catch (Exception)
            {
                numero_mas_alto = 1;
            }
            return (numero_mas_alto + 1);
        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDetalleDocumentos Actualizar(TblDetalleDocumentos objeto)

        {

            TblDetalleDocumentos objeto_bd = new TblDetalleDocumentos();

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                string codigo_sucursal = objeto_bd.StrSucursal, codigo_ccosto = objeto_bd.StrCCosto, codigo_subcosto = objeto_bd.StrSubCCosto;

                //Eliminar(objeto_bd);

                objeto_bd.StrProducto = objeto.StrProducto;
                objeto_bd.StrLote = objeto.StrLote;
                objeto_bd.StrTalla = objeto.StrTalla;
                objeto_bd.StrColor = objeto.StrColor;
                objeto_bd.IntFactor = objeto.IntFactor;
                objeto_bd.IntDocRefD = objeto.IntDocRefD;
                objeto_bd.DatFecha1 = objeto.DatFecha1;
                objeto_bd.DatFecha2 = objeto.DatFecha2;

                Ctrl_Transacciones ctrl = new Ctrl_Transacciones(autenticacion);
                TblTransacciones transaccion = ctrl.Consultar(objeto_bd.IntTransaccion);

                //Si no es una compra electronica no debe hacer ninguna modificacion a todos estos valores
                if (transaccion.IntTipoDocumentoElectronico != 6)
                {
                    bool act_valores = false;

                    if (!objeto.IntCantidad.Equals(objeto_bd.IntCantidad))
                    {
                        objeto_bd.IntCantidad = objeto.IntCantidad;
                        act_valores = true;
                    }
                    if (!objeto.IntValorUnitario.Equals(objeto_bd.IntValorUnitario))
                    {
                        objeto_bd.IntValorUnitario = objeto.IntValorUnitario;
                        act_valores = true;
                    }

                    if (objeto.IntGratis == false)
                    {
                        if (objeto.IntPorDescuento != objeto_bd.IntPorDescuento && objeto.IntValorDescuento == objeto_bd.IntValorDescuento)
                        {
                            objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
                            //objeto_bd.IntValorDescuento = (objeto_bd.IntCantidad * objeto_bd.IntValorUnitario) * objeto_bd.IntPorDescuento;
                            objeto_bd.IntValorDescuento = 0;

                        }
                        else if (objeto.IntPorDescuento == objeto_bd.IntPorDescuento && objeto.IntValorDescuento != objeto_bd.IntValorDescuento)
                        {
                            objeto_bd.IntValorDescuento = objeto.IntValorDescuento;
                            //objeto_bd.IntPorDescuento = objeto_bd.IntValorDescuento / (objeto_bd.IntCantidad * objeto_bd.IntValorUnitario);
                            objeto_bd.IntPorDescuento = 0;

                        }
                        else if (act_valores == true)
                        {
                            //objeto_bd.IntValorDescuento = (objeto_bd.IntCantidad * objeto_bd.IntValorUnitario) * objeto_bd.IntPorDescuento;
                            objeto_bd.IntValorDescuento = 0;
                        }
                    }
                    else
                    {
                        objeto_bd.IntPorDescuento = 0;
                        objeto_bd.IntValorDescuento = 0;

                    }

                    objeto_bd.IntGratis = objeto.IntGratis;
                    objeto_bd.StrSucursal = objeto.StrSucursal;
                    objeto_bd.StrCCosto = objeto.StrCCosto;
                    objeto_bd.StrSubCCosto = objeto.StrSubCCosto;

                    objeto_bd.IntBienCubierto = objeto.IntBienCubierto;

                    //Validar si el costo se debe colocar aqui sin validacion de ningun tipo
                    objeto_bd.IntValorCosto = objeto.IntValorCosto;

                }
                else
                {
                    objeto_bd.StrSucursal = codigo_sucursal;
                    objeto_bd.StrCCosto = codigo_ccosto;
                    objeto_bd.StrSubCCosto = codigo_subcosto;
                }

                objeto_bd = Convertir(objeto_bd);

                objeto_bd = CalcularValores(objeto_bd);

                //objeto_bd = this.Add(objeto_bd);

                if (string.IsNullOrWhiteSpace(objeto_bd.StrDescripcion1))
                    objeto_bd.StrDescripcion1 = "";

                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto_bd.IdSeguridad),
                    new SqlParameter("@IntEmpresa", objeto_bd.IntEmpresa),
                    new SqlParameter("@IntTransaccion", objeto_bd.IntTransaccion),
                    new SqlParameter("@IntDocumento", objeto_bd.IntDocumento),
                    new SqlParameter("@StrProducto", objeto_bd.StrProducto),
                    new SqlParameter("@StrLote", objeto_bd.StrLote),
                    new SqlParameter("@StrTalla", objeto_bd.StrTalla),
                    new SqlParameter("@StrColor", objeto_bd.StrColor),
                    new SqlParameter("@IntBodega", objeto_bd.IntBodega),
                    new SqlParameter("@StrSerie", objeto_bd.StrSerie),
                    new SqlParameter("@StrSerie1", objeto_bd.StrSerie1),
                    new SqlParameter("@StrSerie2", objeto_bd.StrSerie2),
                    new SqlParameter("@StrSerie3", objeto_bd.StrSerie3),
                    new SqlParameter("@IntCantidadDoc", objeto_bd.IntCantidadDoc),
                    new SqlParameter("@IntCantidad", objeto_bd.IntCantidad),
                    new SqlParameter("@StrUnidad", objeto_bd.StrUnidad),
                    new SqlParameter("@IntFactor", objeto_bd.IntFactor),
                    new SqlParameter("@IntValorUnitario", objeto_bd.IntValorUnitario),
                    new SqlParameter("@IntValorTotal", objeto_bd.IntValorTotal),
                    new SqlParameter("@IntPorDescuento", objeto_bd.IntPorDescuento),
                    new SqlParameter("@IntValorDescuento", objeto_bd.IntValorDescuento),
                    new SqlParameter("@IntValorIva", objeto_bd.IntValorIva),
                    new SqlParameter("@IntVrImpuesto1", objeto_bd.IntVrImpuesto1),
                    new SqlParameter("@IntValorCosto", objeto_bd.IntValorCosto),
                    new SqlParameter("@IntValorUnitarioW", objeto_bd.IntValorUnitarioW),
                    new SqlParameter("@IntDocRefD", objeto_bd.IntDocRefD),
                    new SqlParameter("@IntCostoAgregado", objeto_bd.IntCostoAgregado),
                    new SqlParameter("@IntReteFte", objeto_bd.IntReteFte),
                    new SqlParameter("@IntSaldoI", objeto_bd.IntSaldoI),
                    new SqlParameter("@IntVUSaldoI", objeto_bd.IntVUSaldoI),
                    new SqlParameter("@IntSaldoF", objeto_bd.IntSaldoF),
                    new SqlParameter("@IntVUSaldoF", objeto_bd.IntVUSaldoF),
                    new SqlParameter("@DatFecha1", objeto_bd.DatFecha1),
                    new SqlParameter("@DatFecha2", objeto_bd.DatFecha2),
                    new SqlParameter("@StrSucursal", objeto_bd.StrSucursal),
                    new SqlParameter("@StrCCosto", objeto_bd.StrCCosto),
                    new SqlParameter("@StrSubCCosto", objeto_bd.StrSubCCosto),
                    new SqlParameter("@StrDescripcion1", objeto_bd.StrDescripcion1),
                    new SqlParameter("@StrTercero", objeto_bd.StrTercero),
                    new SqlParameter("@StrVinculado", objeto_bd.StrVinculado),
                    new SqlParameter("@StrVendedor", objeto_bd.StrVendedor),
                    new SqlParameter("@IntTipo", objeto_bd.IntTipo),
                    new SqlParameter("@IntImpresion", objeto_bd.IntImpresion),
                    new SqlParameter("@IntGratis", objeto_bd.IntGratis),
                    new SqlParameter("@IntVlrBaseImpto", objeto_bd.IntVlrBaseImpto),
                    new SqlParameter("@IntBienCubierto", objeto_bd.IntBienCubierto),
                    new SqlParameter("@StrUbicacion", objeto_bd.StrUbicacion),
                    new SqlParameter("@StrActivoFijo", objeto_bd.StrActivoFijo),
                    new SqlParameter("@IntRegistroTransporte", objeto_bd.IntRegistroTransporte),
                    new SqlParameter("@IntValorImpPlastico", objeto_bd.IntValorImpPlastico),
                    new SqlParameter("@IntVrImpuesto2", objeto_bd.IntVrImpuesto2),
                };

                string sql_script = string.Format("UPDATE TblDetalleDocumentos set ")
                    + "IntEmpresa= @IntEmpresa, "
                    + "IntTransaccion= @IntTransaccion, "
                    + "IntDocumento= @IntDocumento, "
                    + "StrProducto= @StrProducto, "
                    + "StrLote= @StrLote, "
                    + "StrTalla = @StrTalla, "
                    + "StrColor = @StrColor, "
                    + "IntBodega = @IntBodega, "
                    + "StrSerie = @StrSerie, "
                    + "StrSerie1 = @StrSerie1, "
                    + "StrSerie2 = @StrSerie2, "
                    + "StrSerie3 = @StrSerie3, "
                    + "IntCantidadDoc = @IntCantidadDoc, "
                    + "IntCantidad = @IntCantidad, "
                    + "StrUnidad = @StrUnidad, "
                    + "IntFactor = @IntFactor, "
                    + "IntValorUnitario = @IntValorUnitario, "
                    + "IntValorTotal = @IntValorTotal, "
                    + "IntPorDescuento = @IntPorDescuento, "
                    + "IntValorDescuento = @IntValorDescuento, "
                    + "IntValorIva = @IntValorIva, "
                    + "IntVrImpuesto1 = @IntVrImpuesto1, "
                    + "IntValorCosto = @IntValorCosto, "
                    + "IntValorUnitarioW = @IntValorUnitarioW, "
                    + "IntDocRefD = @IntDocRefD, "
                    + "IntCostoAgregado = @IntCostoAgregado, "
                    + "IntReteFte = @IntReteFte, "
                    + "IntSaldoI = @IntSaldoI, "
                    + "IntVUSaldoI = @IntVUSaldoI, "
                    + "IntSaldoF = @IntSaldoF, "
                    + "IntVUSaldoF = @IntVUSaldoF, "
                    + "DatFecha1 = @DatFecha1, "
                    + "DatFecha2 = @DatFecha2, "
                    + "StrSucursal = @StrSucursal, "
                    + "StrCCosto = @StrCCosto, "
                    + "StrSubCCosto = @StrSubCCosto, "
                    + "StrDescripcion1 = @StrDescripcion1, "
                    + "StrTercero = @StrTercero, "
                    + "StrVinculado = @StrVinculado, "
                    + "StrVendedor = @StrVendedor, "
                    + "IntTipo = @IntTipo, "
                    + "IntImpresion = @IntImpresion, "
                    + "IntGratis = @IntGratis, "
                    + "IntVlrBaseImpto = @IntVlrBaseImpto, "
                    + "IntBienCubierto = @IntBienCubierto, "
                    + "StrUbicacion = @StrUbicacion, "
                    + "StrActivoFijo = @StrActivoFijo, "
                    + "IntRegistroTransporte = @IntRegistroTransporte, "
                    + "IntValorImpPlastico = @IntValorImpPlastico, "
                    + "IntVrImpuesto2 = @IntVrImpuesto2 "
                    + "WHERE IdSeguridad = @IdSeguridad";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                //** PROCESO ERP **//
                //string mensaje = "";
                //Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                //proceso_admin.CreaDetalleDocumentos(objeto_bd.IntTransaccion, objeto_bd.IntDocumento, objeto_bd.StrProducto, objeto_bd.StrUnidad, objeto_bd.StrLote, objeto_bd.StrTalla, objeto_bd.StrColor, objeto_bd.IntDocRefD.ToString(), objeto_bd.StrTercero, Convert.ToDouble(objeto_bd.IntCantidadDoc), Convert.ToDouble(objeto_bd.IntCantidad), Convert.ToDouble(objeto_bd.IntValorUnitario), objeto_bd.StrSerie, objeto_bd.StrSerie1, objeto_bd.StrSerie2, objeto_bd.StrSerie3, Convert.ToDouble(objeto_bd.IntFactor), objeto_bd.DatFecha1.Value, objeto_bd.DatFecha2.Value, objeto_bd.IntBodega, false, Convert.ToDouble(objeto_bd.IntValorDescuento), Convert.ToDouble(objeto_bd.IntPorDescuento), objeto_bd.StrVinculado, objeto_bd.StrVendedor, objeto_bd.StrSucursal, objeto_bd.StrCCosto, objeto_bd.StrSubCCosto, Convert.ToByte(objeto_bd.IntTipo), Convert.ToDouble(objeto_bd.IntValorCosto), objeto_bd.StrDescripcion1, true, Convert.ToByte(0), ref mensaje, false, objeto_bd.IntGratis, Convert.ToDouble(objeto_bd.IntVlrBaseImpto), Convert.ToDouble(objeto_bd.IntReteFte), 0, objeto_bd.IdSeguridad.ToString());
                //** FIN PROCESO ERP **//

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_bd;
        }


        /// <summary>
        /// Actualiza el detalle y los totales del documento
        /// </summary>
        /// <param name="objeto">Objeto Tbl del detalle que tiene modificacion</param>
        /// <returns>Objeto Tbl del documento con totales Actualizados</returns>
        public TblDocumentos ActualizarDocumentoDet(TblDetalleDocumentos objeto)
        {

            TblDocumentos documento = new TblDocumentos();
            try
            {

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
                documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 1, 2) == true)
                {
                    TblDetalleDocumentos detalle = new TblDetalleDocumentos();
                    detalle = Actualizar(objeto);

                    //Proceso que hace ERP
                    _documento.TotalesDocumento(ref documento);

                    //Proceso Inventario
                    Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    Task envio = proceso_admin.ProcesosInventario(objeto.StrProducto, documento);

                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return documento;

        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblDetalleDocumentos Eliminar(TblDetalleDocumentos objeto)
        {
            TblDetalleDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }



        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblDetalleDocumentos> Consultar(string codigo_transaccion, int codigo_documento)
        {
            var datos = (from item in context.TblDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == codigo_documento
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Retorna lista de productos de un mismo documento
        /// </summary>
        /// <param name="codigo_transaccion">Transacción</param>
        /// <param name="codigo_documento">Documnento</param>
        /// <param name="codigo_producto">Producto</param>
        /// <returns>Lista de Detalles</returns>
        public List<TblDetalleDocumentos> ConsultarporProducto(string codigo_transaccion, int codigo_documento, string codigo_producto)
        {
            var datos = (from item in context.TblDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == codigo_documento
                               && item.StrProducto.Equals(codigo_producto)
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblDetalleDocumentos ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }



        public TblDetalleDocumentos CalcularValores(TblDetalleDocumentos detalle)

        {
            TblDetalleDocumentos objeto = new TblDetalleDocumentos();

            try
            {

                objeto = detalle;
                TblProductos producto = new TblProductos();

                //producto = (from item in context.TblProductos where item.StrIdProducto.Equals(objeto.StrProducto) select item).FirstOrDefault();
                //decimal iva = producto.TblIvas.intValor;
                Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
                producto = _producto.Consultar(objeto.StrProducto);

                TblTransacciones transaccion = new TblTransacciones();
                //transaccion = (from item in context.TblTransacciones where item.IntIdTransaccion.Equals(objeto.IntTransaccion) && item.IntEmpresa.Equals(objeto.IntEmpresa) select item).FirstOrDefault();
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                transaccion = _transaccion.Consultar(objeto.IntTransaccion);

                Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

                //Tercero encabezado
                //TblTerceros tercero = new TblTerceros();
                //Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);
                //tercero = _tercero.Consultar(detalle.TblDocumentos.StrTercero);

                //Ctrl_Empresas _empresas = new Ctrl_Empresas(autenticacion);
                //TblEmpresas empresas = _empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                //int decimales_detalle_valor = empresas.IntDecimalesAdm;
                //int decimales_detalle_valorD = empresas.IntDecimalesAdmD;
                //int decimales_detalle_precio = empresas.IntDecimalesPrecio;
                //int decimales_detalle_cantidad = empresas.IntDecimalesCan;
                //int decimales_detalle_porcentaje = empresas.IntDecimalesPorcentaje;

                int decimales_detalle = transaccion.IntDecimalesDet;

                if (!transaccion.IntTipoDocumentoElectronico.Equals(6))
                {
                    decimal iva_calculado = 0;


                    #region Calculo de Cantidad(Factor - Unidades)
                    decimal cantidad_calculada = 0;
                    //Validar el calculo de la Cantidad
                    if (transaccion.IntManFactor == 1)
                    {
                        if (transaccion.IntCantidadxFactor == 1 && transaccion.IntCalculoFactor == 1)
                        {
                            int serie = objeto.StrSerie == "0" ? 1 : Convert.ToInt32(objeto.StrSerie);
                            int serie1 = objeto.StrSerie1 == "0" ? 1 : Convert.ToInt32(objeto.StrSerie1);
                            int serie2 = objeto.StrSerie2 == "0" ? 1 : Convert.ToInt32(objeto.StrSerie2);
                            int serie3 = objeto.StrSerie3 == "0" ? 1 : Convert.ToInt32(objeto.StrSerie3);


                            objeto.IntFactor = serie * serie1 * serie2 * serie3;
                            objeto.IntCantidad = serie * serie1 * serie2 * serie3 * objeto.IntFactor;

                            if (transaccion.IntNoCantidadFactor == 1)
                            {
                                cantidad_calculada = objeto.IntFactor;
                            }
                            else
                            {
                                cantidad_calculada = objeto.IntCantidad;
                            }

                        }
                        else
                        {
                            if (transaccion.IntNoCantidadFactor == 1)
                            {
                                cantidad_calculada = objeto.IntCantidad;
                            }
                            else
                            {
                                if (transaccion.IntCantidadxFactor == 1 || transaccion.IntCalculoFactor == 1)
                                {
                                    cantidad_calculada = objeto.IntCantidad;
                                }
                                else
                                {
                                    cantidad_calculada = objeto.IntCantidad * objeto.IntFactor;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (transaccion.IntCantidadxFactor == 1 && transaccion.IntCalculoFactor == 1)
                        {
                            int serie = objeto.StrSerie == "0" ? 1 : Convert.ToInt32(objeto.StrSerie);
                            int serie1 = objeto.StrSerie1 == "0" ? 1 : Convert.ToInt32(objeto.StrSerie1);
                            int serie2 = objeto.StrSerie2 == "0" ? 1 : Convert.ToInt32(objeto.StrSerie2);
                            int serie3 = objeto.StrSerie3 == "0" ? 1 : Convert.ToInt32(objeto.StrSerie3);


                            objeto.IntFactor = serie * serie1 * serie2 * serie3;
                            objeto.IntCantidad = serie * serie1 * serie2 * serie3 * objeto.IntFactor;

                            if (transaccion.IntNoCantidadFactor == 1)
                            {
                                cantidad_calculada = objeto.IntFactor;
                            }
                            else
                            {
                                cantidad_calculada = objeto.IntCantidad;
                            }

                        }
                        else
                        {
                            if (transaccion.IntNoCantidadFactor == 1)
                            {
                                cantidad_calculada = objeto.IntCantidad;
                            }
                            else
                            {
                                if (transaccion.IntCantidadxFactor == 1 || transaccion.IntCalculoFactor == 1)
                                {
                                    cantidad_calculada = objeto.IntCantidad;
                                }
                                else
                                {
                                    cantidad_calculada = objeto.IntCantidad * objeto.IntFactor;
                                }
                            }
                        }
                    }
                    #endregion


                    #region Calculo Total
                    //Valida como se calcula el total del detalle
                    if (transaccion.IntIvaIncluido == 0)
                    {
                        objeto.IntValorTotal = decimal.Round((cantidad_calculada * objeto.IntValorUnitario), decimales_detalle, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        decimal resta_procentaje = 0;
                        decimal resta_valor = 0;
                        decimal val_unit_siniva = 0;
                        if (producto.TblIvas.intValor.Value > 0)
                        {
                            //Iva es calculado del detalle
                            if (transaccion.IntIva == 1)
                            {
                                objeto.IntValorTotal = 1;
                                iva_calculado = CalculaIva(transaccion, producto, objeto, documento.TblTerceros);
                                objeto.IntValorIva = decimal.Round(iva_calculado, decimales_detalle, MidpointRounding.AwayFromZero);

                                if (objeto.IntValorIva != 0)
                                {
                                    resta_procentaje += producto.TblIvas.intValor.Value;
                                }
                            }
                        }

                        if (producto.TblImpuesto1.intValor > 0 && transaccion.IntManImpuesto1 == 1)
                        {
                            resta_procentaje += producto.TblImpuesto1.intValor;
                        }
                        else if (producto.IntImpConsumo > 0 && transaccion.IntManImpuesto1 == 1)
                        {
                            resta_valor = producto.IntImpConsumo * cantidad_calculada;
                        }

                        if (transaccion.IntManImpuesto2 == 1)
                        {
                            Ctrl_TarifasImpto1 _ctrtarfias = new Ctrl_TarifasImpto1(autenticacion);
                            TblImpuesto1 impuesto = _ctrtarfias.Consultar(producto.IntImpuesto2);
                            if (impuesto != null)
                            {
                                if (impuesto.intValor > 0)
                                {
                                    resta_procentaje += impuesto.intValor;
                                }
                            }
                        }

                        objeto.IntValorTotal = ((cantidad_calculada * objeto.IntValorUnitario) - resta_valor) / (1 + resta_procentaje);
                        val_unit_siniva = objeto.IntValorTotal / ((cantidad_calculada == 0) ? 1 : cantidad_calculada); // Se agrega validación temporal de la cantidad para la descarga de pedidos
                        val_unit_siniva = decimal.Round(val_unit_siniva, decimales_detalle, MidpointRounding.AwayFromZero);
                        objeto.IntValorTotal = val_unit_siniva * cantidad_calculada;
                        objeto.IntValorTotal = decimal.Round(objeto.IntValorTotal, decimales_detalle, MidpointRounding.AwayFromZero);
                    }
                    #endregion

                    #region Calculo del Procentaje y valor del Descuento
                    objeto.IntPorDescuento = (objeto.IntPorDescuento == 0) && (objeto.IntValorDescuento > 0) ? decimal.Round((objeto.IntValorDescuento / objeto.IntValorTotal), 8, MidpointRounding.AwayFromZero) : objeto.IntPorDescuento;
                    objeto.IntValorDescuento = (objeto.IntPorDescuento > 0) && (objeto.IntValorDescuento == 0) ? decimal.Round((objeto.IntValorTotal * (objeto.IntPorDescuento)), decimales_detalle, MidpointRounding.AwayFromZero) : objeto.IntValorDescuento;


                    #endregion

                    //Validacion Calculo de IVA para happgi solo aplica 0 - 1
                    switch (transaccion.IntIva)
                    {
                        //No Aplica IVA
                        case 0:
                            objeto.IntValorIva = decimal.Round(0, decimales_detalle, MidpointRounding.AwayFromZero);
                            break;
                        //Iva es calculado del detalle
                        case 1:
                            iva_calculado = CalculaIva(transaccion, producto, objeto, documento.TblTerceros);
                            objeto.IntValorIva = decimal.Round(iva_calculado, decimales_detalle, MidpointRounding.AwayFromZero);
                            break;
                        //IVA es Calculado del Subtotal tomando la tarifa general
                        case 2:
                            objeto.IntValorIva = decimal.Round(0, decimales_detalle, MidpointRounding.AwayFromZero);
                            break;
                        //IVA es Calculado del Valor1 tomando la tarifa general
                        case 3:
                            objeto.IntValorIva = decimal.Round(0, decimales_detalle, MidpointRounding.AwayFromZero);
                            break;

                    }


                    //este calculo tiene su proceso
                    //objeto.IntValorTotal = decimal.Round((objeto.IntCantidad * objeto.IntValorUnitario), decimales_detalle, MidpointRounding.AwayFromZero);

                    #region Calcula Impuesto al consumo
                    if (transaccion.IntManImpuesto1 == 1)
                    {
                        if (producto.TblImpuesto1.intValor > 0)
                            objeto.IntVrImpuesto1 = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblImpuesto1.intValor), decimales_detalle, MidpointRounding.AwayFromZero);
                        else if (producto.IntImpConsumo > 0)
                            objeto.IntVrImpuesto1 = decimal.Round((cantidad_calculada * producto.IntImpConsumo), decimales_detalle, MidpointRounding.AwayFromZero);
                    }
                    #endregion

                    #region Calcula Impuesto2 ultraprocesados  
                    if (transaccion.IntManImpuesto2 == 1)
                    {
                        Ctrl_TarifasImpto1 _ctrtarfias = new Ctrl_TarifasImpto1(autenticacion);
                        TblImpuesto1 impuesto = _ctrtarfias.Consultar(producto.IntImpuesto2);
                        if (impuesto != null)
                        {
                            if (impuesto.intValor > 0)
                                objeto.IntVrImpuesto2 = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * impuesto.intValor), decimales_detalle, MidpointRounding.AwayFromZero);
                            //else if (producto.IntImpConsumo > 0)
                            //    objeto.IntVrImpuesto1 = decimal.Round((objeto.IntCantidad * producto.IntImpConsumo), decimales_detalle, MidpointRounding.AwayFromZero);
                        }

                    }
                    #endregion

                    #region Calcula Impuesto plastico
                    if (transaccion.IntImpPlastico == 1 && producto.IntImpPlastico == 1)
                    {
                        Ctrl_ParametrosAnyo _ctrparamanyos = new Ctrl_ParametrosAnyo(autenticacion);
                        TblAnos parametros_anyo = _ctrparamanyos.Consultar(autenticacion.App_Parametros.UsuarioAnyo);
                        if (parametros_anyo == null)
                        {
                            throw new ApplicationException("No se encontró registrado el año " + autenticacion.App_Parametros.UsuarioAnyo);
                        }
                        decimal factor = 0.00005m;
                        objeto.IntValorImpPlastico = objeto.IntCantidad * producto.IntPeso * factor * parametros_anyo.IntUvt;
                        objeto.IntValorImpPlastico = decimal.Round((objeto.IntValorImpPlastico), decimales_detalle, MidpointRounding.AwayFromZero);
                    }
                    #endregion

                    objeto.IntVlrBaseImpto = decimal.Round((objeto.IntValorTotal - objeto.IntValorDescuento), decimales_detalle, MidpointRounding.AwayFromZero);

                    if (objeto.IntGratis == true)
                        objeto.IntValorTotal = 0;

                    //Se valida que selecciono bien cubierto el documento tenga la fecha igual al dia de esta normatividad
                    if (objeto.IntBienCubierto == 1)
                    {
                        Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
                        bool dias_siniva = _calendario.ConsultarDiasSinIvas(documento.DatFecha);
                        if (dias_siniva == true)
                        {
                            objeto.IntValorIva = 0;
                        }
                        else
                        {
                            objeto.IntBienCubierto = 0;
                        }
                    }
                }

                #region Asignacion segun el manejo de unidad(Presentacion)
                objeto.StrUnidad = producto.StrUnidad;
                #endregion

                #region Calcula ReteFte

                decimal rete_fte_det_calc = 0;
                if (producto.TblRetencionFte.IntPorcentaje > 0 || producto.TblRetencionFte.IntPorcentajePn > 0)
                {
                    if (documento.TblTerceros.IntResp05 == 1)
                    {
                        rete_fte_det_calc = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblRetencionFte.IntPorcentaje), decimales_detalle, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        rete_fte_det_calc = decimal.Round(((objeto.IntValorTotal - objeto.IntValorDescuento) * producto.TblRetencionFte.IntPorcentajePn), decimales_detalle, MidpointRounding.AwayFromZero);
                    }
                }
                objeto.IntReteFte = decimal.Round(rete_fte_det_calc, decimales_detalle, MidpointRounding.AwayFromZero);

                #endregion


            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;

        }

        /// <summary>
        /// Proceso para calcular IVA del detalle
        /// </summary>
        /// <param name="transaccion"></param>
        /// <param name="producto"></param>
        /// <param name="detalle"></param>
        /// <param name="tercero"></param>
        /// <returns></returns>
        public decimal CalculaIva(TblTransacciones transaccion, TblProductos producto, TblDetalleDocumentos detalle, TblTerceros tercero)
        {
            decimal iva = 0;
            bool calcula_iva = true;

            Ctrl_RetRegimen _perfil = new Ctrl_RetRegimen(autenticacion);
            TblRetRegimen perfil_trib_iva = _perfil.ObtenerImptosTransacion(transaccion, tercero);

            //Si tiene marcado Factura o pruebas en la transaccion calcula IVA, se valida si tiene el perfil tributario ninguno o especial para no calcular IVA
            if (transaccion.IntFactura == 1 || transaccion.IntFactura == 2)
            {
                //Si el producto no tiene asignado una tarifa de IVA no calcula
                if (producto.TblIvas.intValor > 0)
                {
                    if (tercero.IntRegimen == 0 || tercero.IntRegimen == 3)
                        calcula_iva = false;
                }
                else
                {
                    calcula_iva = false;
                }
            }
            else
            {
                if (producto.TblIvas.intValor > 0)
                {
                    if (perfil_trib_iva != null)
                    {
                        //Si no tiene opcion de factura o pruebas, valida que el perfil tributario del tercero tenga permitido calcular IVA
                        calcula_iva = (bool)perfil_trib_iva.IntIva;
                    }
                    else
                    {
                        calcula_iva = false;
                    }
                }
                else
                {
                    calcula_iva = false;
                }

            }

            if (calcula_iva == true)
            {
                iva = ((detalle.IntValorTotal - detalle.IntValorDescuento) * producto.TblIvas.intValor.Value);
            }

            return iva;
        }



        public int ValidarCantidad(TblTransacciones transaccion, TblProductos producto, string cantidad_doc, string lote, string talla, string color, string bodega, string ubicacion, ref string Mensaje)
        {

            //Si se quiere hacer con logica directa en happgi
            //Sp_SaldosProductos_Result respuesta = new Sp_SaldosProductos_Result();

            int cantidad = 0;

            //Proceso Inventario
            Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
            cantidad = proceso_admin.ValidaCantidad(transaccion.IntIdTransaccion, (byte)transaccion.IntMensajeMAx, (byte)transaccion.IntMensajeMin, (byte)transaccion.IntTipoTransaccion, (byte)transaccion.IntControlExistencias, (byte)transaccion.IntManEnsamble, producto.StrIdProducto, producto.StrUnidad, lote, talla, color, bodega, cantidad_doc, Convert.ToInt32(transaccion.IntCantidadMinima), ubicacion, ref Mensaje);

            return cantidad;

        }


        //Se comenta por si se cambia la forma de Calcular el detalle y los totales del documento
        /*
		public TblDetalleDocumentos CalcularDetalleAct(TblDetalleDocumentos detalle)
		{

			TblDetalleDocumentos objeto = new TblDetalleDocumentos();

			try
			{
				
				if (detalle == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto = detalle;


				TblDetalleDocumentos objeto_bd = ConsultarPorCodigo((Guid)objeto.IdSeguridad);

				if (objeto_bd == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntCantidad = objeto.IntCantidad.Equals(objeto_bd.IntCantidad) ? objeto_bd.IntCantidad : objeto_bd.IntCantidad + (objeto.IntCantidad * -1);
				objeto.IntValorUnitario = objeto.IntValorUnitario.Equals(objeto_bd.IntValorUnitario) ? objeto_bd.IntValorUnitario : (objeto_bd.IntValorUnitario - objeto.IntValorUnitario) * -1;
				objeto.IntPorDescuento = objeto.IntPorDescuento.Equals(objeto_bd.IntPorDescuento) ? objeto_bd.IntPorDescuento : (objeto_bd.IntPorDescuento - objeto.IntPorDescuento) * -1;
				
				decimal val_descuento = (objeto.IntCantidad * (objeto_bd.IntValorUnitario + objeto.IntValorUnitario)) * objeto.IntPorDescuento;
				objeto.IntValorDescuento = objeto.IntValorDescuento.Equals(val_descuento) ? objeto_bd.IntValorDescuento : (objeto_bd.IntValorDescuento - val_descuento) * -1;

				

				objeto = Convertir(objeto);
				objeto = CalcularValores(objeto);


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto;

		}*/

        public bool ActualizarBodegaDetalle(TblDetalleDocumentos detalle, string bodega)
        {


            try
            {

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@Bodega", bodega),
                    new SqlParameter("@IdSeguridad", detalle.IdSeguridad),
                    new SqlParameter("@IntCantidadDoc", detalle.IntCantidadDoc),
                    new SqlParameter("@StrUbicacion", detalle.StrUbicacion),
                };

                string cambio_bodega = " IntBodega = @Bodega , IntCantidadDoc=@IntCantidadDoc, StrUbicacion = @StrUbicacion ";

                string sql_script = string.Format("UPDATE TblDetalleDocumentos set {0} ", cambio_bodega)

                + "WHERE IdSeguridad = @IdSeguridad";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                return true;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public void CreaDetalleDocumentosAjuste(string PStrTransaccion, long PIntDocumento, string PStrBodega, int PIntTipoTransaccion)
        {
            try
            {

                var query = (from fisico in context.TblFisicoInf
                             join producto in context.TblProductos
                             on fisico.StrProducto equals producto.StrIdProducto
                             where fisico.IntBodega == PStrBodega
                             && ((PIntTipoTransaccion == 1 && fisico.IntDiferencia > 0) || (PIntTipoTransaccion != 1 && fisico.IntDiferencia < 0))
                             select new
                             {
                                 IntEmpresa = fisico.IntEmpresa,
                                 IntTransaccion = PStrTransaccion,
                                 IntDocumento = PIntDocumento,
                                 StrProducto = fisico.StrProducto,
                                 StrLote = fisico.StrLote,
                                 StrTalla = fisico.StrTalla,
                                 StrColor = fisico.StrColor,
                                 IntBodega = PStrBodega,
                                 IntDiferencia = Math.Abs(fisico.IntDiferencia),
                                 StrUnidad = producto.StrUnidad,
                                 IntValorUnitario = fisico.IntCosto,
                                 IntValorTotal = Math.Abs(fisico.IntDiferencia) * fisico.IntCosto,
                                 StrUbicacion = fisico.StrUbicacion,
                                 FechaHora = DateTime.Now
                             }).ToList();

                if (query != null)
                {
                    foreach (var item in query)
                    {
                        TblDetalleDocumentos objeto = new TblDetalleDocumentos();

                        objeto.IntEmpresa = item.IntEmpresa;
                        objeto.IntTransaccion = PStrTransaccion;
                        objeto.IntDocumento = Convert.ToInt32(PIntDocumento);
                        objeto.StrProducto = item.StrProducto;
                        objeto.StrLote = item.StrLote;
                        objeto.StrTalla = item.StrTalla;
                        objeto.StrColor = item.StrColor;
                        objeto.IntBodega = PStrBodega;
                        objeto.IntCantidadDoc = Math.Abs(item.IntDiferencia);
                        objeto.IntCantidad = Math.Abs(item.IntDiferencia);
                        objeto.StrUnidad = item.StrUnidad;
                        objeto.IntValorUnitario = item.IntValorUnitario;
                        objeto.IntValorTotal = item.IntValorTotal;
                        objeto.StrUbicacion = item.StrUbicacion;
                        objeto.DatFecha1 = item.FechaHora;
                        objeto.DatFecha2 = item.FechaHora;

                        Insertar(objeto);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos por Código Empresa, Código Transacción y Documento
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="documento">documento</param>
        /// <returns>Obtiene los documentos</returns>
        public List<TblDetalleDocumentos> ObtenerDocumento(int codigo_empresa, string codigo_transaccion, int documento)
        {
            try
            {
                // TblTransacciones.IntCausacion
                short tipoTransaccion = 1;

                var _informe = from doc in context.TblDetalleDocumentos
                               where doc.IntEmpresa.Equals((short)codigo_empresa)
                               && doc.IntTransaccion.Equals(codigo_transaccion)
                               && doc.IntDocumento == documento
                               && doc.TblDocumentos.TblTransacciones.IntCausacion == tipoTransaccion
                               orderby doc.IntTransaccion
                               select doc;

                return _informe.ToList();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
