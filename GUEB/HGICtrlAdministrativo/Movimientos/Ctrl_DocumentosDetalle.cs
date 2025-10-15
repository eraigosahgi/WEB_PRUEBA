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
using HGICtrlGeneral.HGIErp_Funciones;
using System.Globalization;
using HGIData.HGIServiciosWeb;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb.Objetos.Productos;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades.Enumerables.DatosFijos;
using System.Data;
using System.Diagnostics;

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
                    bool isEnsamble = false;

                    objeto = Convertir(objeto, ref isEnsamble);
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
        public TblDetalleDocumentos Insertar(TblDetalleDocumentos objeto, bool obtiene_detalle = true, bool nota_credito = false)
        {
            TblDetalleDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(autenticacion);
                TblDocumentos documento = _documento.ConsultarPorCodigo(objeto.IntTransaccion, objeto.IntDocumento);

                if (_documento.Validaciones_documento(documento, objeto.IntTransaccion, 0, 2, nota_credito) == true)
                {
                    bool isEnsamble = false;
                    objeto = Convertir(objeto, ref isEnsamble, obtiene_detalle);
                    objeto = CalcularValores(objeto);
                    objeto.IdSeguridad = Guid.NewGuid();

                    try
                    {
                        objeto_retorno = this.Add(objeto);
                    }
                    catch (Exception exec)
                    {
                        if (exec.Message.Contains("Ya existe un registro con el código ingresado."))
                        {
                            Ctrl_Transacciones ctrl = new Ctrl_Transacciones(autenticacion);
                            TblTransacciones transaccion = ctrl.Consultar(objeto.IntTransaccion);

                            if (transaccion.IntIncrementaSerie == 0)
                            {
                                objeto.StrSerie = !string.IsNullOrWhiteSpace(objeto.StrSerie) ? objeto.StrSerie : "0";
                            }
                            else
                            {

                                if (transaccion.IntIncrementaSerie == 1 && transaccion.IntManSerie == 0)
                                {
                                    //Se agrega logica para validar que la serie no se repita en algún producto
                                    int numero_mas_alto = 0;
                                    List<TblDetalleDocumentos> _detalles = ConsultarporProducto(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrProducto).ToList();
                                    try
                                    {
                                        objeto.StrSerie = ObtenerMarcaTiempo().ToString();
                                    }
                                    catch (Exception)
                                    {
                                        objeto.StrSerie = "1";
                                    }
                                }
                                else
                                {
                                    if (string.IsNullOrWhiteSpace(objeto.StrSerie))
                                    {
                                        throw new ApplicationException("La serie no valida");
                                    }
                                    else
                                    {
                                        objeto.StrSerie = objeto.StrSerie;
                                    }
                                }
                            }

                            objeto_retorno = this.Add(objeto);
                        }
                        else
                        {
                            throw new ApplicationException("No se pudo insertar el detalle");
                        }

                    }


                    if (isEnsamble && nota_credito == false)
                    {
                        string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                        string query_manensamble =
                            "SELECT IntManEnsamble" + Environment.NewLine +
                            "FROM TblTransacciones" + Environment.NewLine +
                            "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine +
                            "AND IntIdTransaccion = '" + objeto_retorno.IntTransaccion + "'";

                        bool transaccion_maneja_ensamble = Convert.ToBoolean(HGICtrlUtilidades.Funciones.Cl_FuncionesBD.RetornaSql(query_manensamble, conexion_sql));

                        if (transaccion_maneja_ensamble)
                        {
                            // Ejecuta SP de ensamble
                            string sql_sp = string.Format("exec sp_AgregarSecundariosDeEnsambleADetalle " +
                                "@StrProductoPPal = '{0}'," +
                                "@IntEmpresa = {1}, " +
                                "@IntTransaccion = '{2}', " +
                                "@IntDocumento = {3}, " +
                                "@IdEnsamble = '{4}'," +
                                "@StrTercero = '{5}', " +
                                "@StrVinculado = '{6}', " +
                                "@StrVendedor = '{7}', " +
                                "@IntImpresion = {8}, " +
                                "@IntGratis = {9}, " +
                                "@IntBienCubierto = {10}, " +
                                "@StrUbicacion = '{11}', " +
                                "@IntRegistroTransporte = {12}," +
                                "@StrBodegaDefault = '{13}'," +
                                "@PIntCantidadProducto = {14}",

                                objeto_retorno.StrProducto,                             //0 - Producto
                                autenticacion.App_Parametros.UsuarioCodigoEmpresa,      //1 - Empresa
                                objeto_retorno.IntTransaccion,                          //2 - Transacción
                                objeto_retorno.IntDocumento,                            //3 - Documento
                                objeto_retorno.IdSeguridad,                             //4 - ProductoPpal
                                objeto_retorno.StrTercero,                              //5 - Tercero
                                objeto_retorno.StrVinculado,                            //6 - Vinculado
                                objeto_retorno.StrVendedor,                             //7 - Vendedor
                                0,                                                      //8 - Impresion
                                1,                                                      //9 - Gratis
                                0,                                                      //10 - Bien Cubierto
                                '0',                                                    //11 - Ubicación
                                0,                                                      //12 - Registro Transporte
                                objeto_retorno.IntBodega,                               //13 - Bodega
                                objeto_retorno.IntCantidad.ToString().Replace(',', '.')  //14 - Cantidad
                            );

                            HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccionMSG(sql_sp, 1, conexion_sql);
                        }
                    }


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

        public TblDetalleDocumentos Convertir(TblDetalleDocumentos detalle, ref bool isEnsamble, bool obtiene_detalle = true)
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

                if (producto.TblEnsamble.Count > 0)
                {
                    isEnsamble = true;
                }
                else
                {
                    isEnsamble = false;
                }

                objeto.StrUnidad = producto.StrUnidad;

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

                if (transaccion.IntOrigenPrecioUnitario == 2 && transaccion.IntPrecioUnitario == 3)
                {
                    Cl_FuncionesDocErp _ctrl = new Cl_FuncionesDocErp(autenticacion);
                    decimal precio_cantidad = _ctrl.ProductoVrUnitario(objeto.IntBodega, "", "", objeto.StrProducto, "0", "0", "0", objeto.IntCantidad, DateTime.Now, objeto.IntTransaccion);
                    objeto.IntValorUnitario = precio_cantidad;
                }

                if (transaccion.IntIncrementaSerie == 0)
                {
                    objeto.StrSerie = !string.IsNullOrWhiteSpace(detalle.StrSerie) ? detalle.StrSerie : "0";
                }
                else
                {

                    if (transaccion.IntIncrementaSerie == 1 && transaccion.IntManSerie == 0)
                    {
                        //Se agrega logica para validar que la serie no se repita en algún producto
                        int numero_mas_alto = 0;
                        List<TblDetalleDocumentos> _detalles = ConsultarporProducto(objeto.IntTransaccion, objeto.IntDocumento, objeto.StrProducto).ToList();
                        try
                        {
                            if (objeto.StrSerie == "Null" || objeto.StrSerie == "")
                            {
                                objeto.StrSerie = ObtenerMarcaTiempo().ToString();
                            }
                            //if (_detalles.Count() > 0)
                            //{
                            //    foreach (var item in _detalles)
                            //    {
                            //        if (numero_mas_alto < Convert.ToInt32(item.StrSerie))
                            //        {
                            //            numero_mas_alto = Convert.ToInt32(item.StrSerie);
                            //        }
                            //    }
                            //}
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
                        if (string.IsNullOrWhiteSpace(detalle.StrSerie))
                        {
                            throw new ApplicationException("La serie no valida");
                        }
                        else
                        {
                            objeto.StrSerie = detalle.StrSerie;
                        }
                    }
                }

                objeto.StrSerie1 = !string.IsNullOrWhiteSpace(detalle.StrSerie1) ? detalle.StrSerie1 : "0";
                objeto.StrSerie2 = !string.IsNullOrWhiteSpace(detalle.StrSerie2) ? detalle.StrSerie2 : "0";
                objeto.StrSerie3 = !string.IsNullOrWhiteSpace(detalle.StrSerie3) ? detalle.StrSerie3 : "0";
                objeto.IntCantidadDoc = objeto.IntCantidad;


                //tiene Validacion no para happgi
                //objeto.IntFactor = 1;

                if (transaccion.IntTipoTransaccion == 20) //Si la transaccion es una salida llena los valores debe obtener los valores ya que no ejecuta proceso de inventario.
                {
                    Ctrl_Empresas _emp = new Ctrl_Empresas(autenticacion);
                    int forma_costeo = _emp.ConsultarKardexAut(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                    if (forma_costeo == 1)
                    {
                        if (!obtiene_detalle)
                        {
                            Ctrl_ProcesosAdmin _controlador = new Ctrl_ProcesosAdmin(autenticacion);

                            try
                            {
                                objeto.IntValorCosto = _controlador.ObtenerCostoProducto(detalle.StrProducto, detalle.StrLote, detalle.IntBodega) * detalle.IntCantidad;
                            }
                            catch (Exception)
                            {

                            }
                        }
                        else
                        {
                            if (transaccion.IntCapturaCosto == 0)
                            {
                                Ctrl_ProcesosAdmin _controlador = new Ctrl_ProcesosAdmin(autenticacion);

                                try
                                {
                                    objeto.IntValorCosto = _controlador.ObtenerCostoProducto(detalle.StrProducto, detalle.StrLote, detalle.IntBodega) * detalle.IntCantidad;
                                }
                                catch (Exception)
                                {

                                }
                            }
                            else
                            {
                                objeto.IntValorCosto = detalle.IntValorCosto;
                            }
                        }

                        decimal saldo = 0;
                        Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

                        if (transaccion.IntLote == 1)
                            try
                            {
                                saldo = ctrl_erp.GetInventarioSaldo(detalle.StrProducto, detalle.StrLote, detalle.StrTalla, detalle.StrColor, detalle.IntBodega, detalle.StrUbicacion, 1, 1, 1, true);
                            }
                            catch (Exception)
                            {

                            }
                        else
                            try
                            {
                                saldo = ctrl_erp.GetInventarioSaldo(detalle.StrProducto, detalle.StrLote, detalle.StrTalla, detalle.StrColor, detalle.IntBodega, detalle.StrUbicacion, 0, 1, 1, true);
                            }
                            catch (Exception)
                            {

                            }

                        objeto.IntValorUnitarioW = objeto.IntValorCosto;
                        objeto.IntCostoAgregado = 0;
                        objeto.IntSaldoI = 0;
                        objeto.IntSaldoF = saldo - detalle.IntCantidad;
                        objeto.IntVUSaldoI = 0;
                        objeto.IntVUSaldoF = objeto.IntValorCosto / detalle.IntCantidad;
                    }
                }
                else
                {
                    if (transaccion.IntCapturaCosto == 0)
                    {
                        Ctrl_Empresas _emp = new Ctrl_Empresas(autenticacion);
                        int forma_costeo = _emp.ConsultarKardexAut(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                        if (forma_costeo == 1)
                        {
                            objeto.IntValorCosto = detalle.IntCantidad * detalle.IntValorUnitario;
                        }
                    }
                    else
                    {
                        objeto.IntValorCosto = detalle.IntValorCosto;
                    }

                    //objeto.IntValorUnitarioW = 0;
                    //objeto.IntCostoAgregado = 0;
                    //objeto.IntSaldoI = 0;
                    //objeto.IntSaldoF = 0;
                    //objeto.IntVUSaldoI = 0;
                    //objeto.IntVUSaldoF = 0;
                }

                objeto.StrCCosto = !string.IsNullOrWhiteSpace(detalle.StrCCosto) ? detalle.StrCCosto : "0";
                objeto.StrSubCCosto = !string.IsNullOrWhiteSpace(detalle.StrSubCCosto) ? detalle.StrSubCCosto : "0";
                objeto.StrSucursal = !string.IsNullOrWhiteSpace(detalle.StrSucursal) ? detalle.StrSucursal : "0";
                objeto.StrTercero = "0";
                objeto.StrVinculado = "0";
                objeto.IntTipo = 0;
                objeto.IntImpresion = 0;
                objeto.StrVendedor = !string.IsNullOrWhiteSpace(documento.StrDVendedor) ? documento.StrDVendedor : "0";

                //JAFM 
                if (!obtiene_detalle)
                {
                    Cl_FuncionesDocErp _ctrl = new Cl_FuncionesDocErp(autenticacion);

                    decimal precio = _ctrl.ProductoVrUnitario(detalle.IntBodega, documento.StrTercero, detalle.StrVinculado, detalle.StrProducto, detalle.StrLote, detalle.StrTalla, detalle.StrColor, detalle.IntCantidad, DateTime.Now, detalle.IntTransaccion);
                    objeto.IntValorUnitario = precio;

                    if (transaccion.IntDescuento == 1)
                    {
                        Cl_FuncionesBDErp _ctrl_bd = new Cl_FuncionesBDErp(autenticacion);
                        decimal porcentaje_descuento = _ctrl_bd.GetPorcentajeDescuentoAplicar(documento.StrTercero, detalle.StrVinculado, detalle.StrProducto, detalle.IntTransaccion, documento.IntPorDescuento, detalle.IntPorDescuento, detalle.IntBodega);
                        objeto.IntPorDescuento = porcentaje_descuento;
                    }
                }

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto;
        }

        public int ObtenerMarcaTiempo()
        {
            DateTime ahora = DateTime.Now;
            string marca = ahora.ToString("HHmmssfff"); // HH = hora (24h), mm = minuto, ss = segundo, fff = milisegundos
            return int.Parse(marca);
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
            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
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
                objeto_bd.StrSerie = objeto.StrSerie;
                objeto_bd.StrSerie1 = objeto.StrSerie1;
                objeto_bd.StrSerie2 = objeto.StrSerie2;
                objeto_bd.StrSerie3 = objeto.StrSerie3;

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
                        else if (objeto.IntPorDescuento != objeto_bd.IntPorDescuento && objeto.IntValorDescuento != objeto_bd.IntValorDescuento)
                        {
                            objeto_bd.IntPorDescuento = objeto.IntPorDescuento;
                            objeto_bd.IntValorDescuento = objeto.IntValorDescuento;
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

                bool isEnsamble = false;

                objeto_bd = Convertir(objeto_bd, ref isEnsamble, true);

                objeto_bd = CalcularValores(objeto_bd);

                //objeto_bd = this.Add(objeto_bd);

                if (string.IsNullOrWhiteSpace(objeto_bd.StrDescripcion1))
                    objeto_bd.StrDescripcion1 = "";

                string sql_script = $@"
                UPDATE TblDetalleDocumentos SET
                    IntEmpresa = {objeto_bd.IntEmpresa},
                    IntTransaccion = '{objeto_bd.IntTransaccion}',
                    IntDocumento = {objeto_bd.IntDocumento},
                    StrProducto = '{objeto_bd.StrProducto}',
                    StrLote = '{objeto_bd.StrLote}',
                    StrTalla = '{objeto_bd.StrTalla}',
                    StrColor = '{objeto_bd.StrColor}',
                    IntBodega = '{objeto_bd.IntBodega}',
                    StrSerie = '{objeto_bd.StrSerie}',
                    StrSerie1 = '{objeto_bd.StrSerie1}',
                    StrSerie2 = '{objeto_bd.StrSerie2}',
                    StrSerie3 = '{objeto_bd.StrSerie3}',
                    IntCantidadDoc = {objeto_bd.IntCantidadDoc.ToString(CultureInfo.InvariantCulture)},
                    IntCantidad = {objeto_bd.IntCantidad.ToString(CultureInfo.InvariantCulture)},
                    StrUnidad = '{objeto_bd.StrUnidad}',
                    IntFactor = {objeto_bd.IntFactor.ToString(CultureInfo.InvariantCulture)},
                    IntValorUnitario = {objeto_bd.IntValorUnitario.ToString(CultureInfo.InvariantCulture)},
                    IntValorTotal = {objeto_bd.IntValorTotal.ToString(CultureInfo.InvariantCulture)},
                    IntPorDescuento = {objeto_bd.IntPorDescuento.ToString(CultureInfo.InvariantCulture)},
                    IntValorDescuento = {objeto_bd.IntValorDescuento.ToString(CultureInfo.InvariantCulture)},
                    IntValorIva = {objeto_bd.IntValorIva.ToString(CultureInfo.InvariantCulture)},
                    IntVrImpuesto1 = {objeto_bd.IntVrImpuesto1.ToString(CultureInfo.InvariantCulture)},
                    IntValorCosto = {objeto_bd.IntValorCosto.ToString(CultureInfo.InvariantCulture)},
                    IntValorUnitarioW = {objeto_bd.IntValorUnitarioW.ToString(CultureInfo.InvariantCulture)},
                    IntDocRefD = {objeto_bd.IntDocRefD.ToString(CultureInfo.InvariantCulture)},
                    IntCostoAgregado = {objeto_bd.IntCostoAgregado.ToString(CultureInfo.InvariantCulture)},
                    IntReteFte = {objeto_bd.IntReteFte.ToString(CultureInfo.InvariantCulture)},
                    IntSaldoI = {objeto_bd.IntSaldoI.ToString(CultureInfo.InvariantCulture)},
                    IntVUSaldoI = {objeto_bd.IntVUSaldoI.ToString(CultureInfo.InvariantCulture)},
                    IntSaldoF = {objeto_bd.IntSaldoF.ToString(CultureInfo.InvariantCulture)},
                    IntVUSaldoF = {objeto_bd.IntVUSaldoF.ToString(CultureInfo.InvariantCulture)},
                    DatFecha1 = {(objeto_bd.DatFecha1.HasValue ? $"'{objeto_bd.DatFecha1.Value:yyyy-MM-dd HH:mm:ss}'" : "NULL")},
                    DatFecha2 = {(objeto_bd.DatFecha2.HasValue ? $"'{objeto_bd.DatFecha2.Value:yyyy-MM-dd HH:mm:ss}'" : "NULL")},
                    StrSucursal = '{objeto_bd.StrSucursal}',
                    StrCCosto = '{objeto_bd.StrCCosto}',
                    StrSubCCosto = '{objeto_bd.StrSubCCosto}',
                    StrDescripcion1 = '{objeto_bd.StrDescripcion1}',
                    StrTercero = '{objeto_bd.StrTercero}',
                    StrVinculado = '{objeto_bd.StrVinculado}',
                    StrVendedor = '{objeto_bd.StrVendedor}',
                    IntTipo = {objeto_bd.IntTipo},
                    IntImpresion = {objeto_bd.IntImpresion},
                    IntGratis = {((objeto_bd.IntGratis) ? 1 : 0)},
                    IntVlrBaseImpto = {objeto_bd.IntVlrBaseImpto.ToString(CultureInfo.InvariantCulture)},
                    IntBienCubierto = {objeto_bd.IntBienCubierto},
                    StrUbicacion = '{objeto_bd.StrUbicacion}',
                    StrActivoFijo = '{objeto_bd.StrActivoFijo}',
                    IntRegistroTransporte = {((objeto_bd.IntRegistroTransporte) ? 1 : 0)},
                    IntValorImpPlastico = {objeto_bd.IntValorImpPlastico.ToString(CultureInfo.InvariantCulture)},
                    IntVrImpuesto2 = {objeto_bd.IntVrImpuesto2.ToString(CultureInfo.InvariantCulture)}
                WHERE IdSeguridad = '{objeto_bd.IdSeguridad}'";

                HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(sql_script, 1, conexion_sql);

                if (isEnsamble && transaccion.IntManEnsamble == 1)
                {
                    string strsqlDelete = "DELETE FROM TblDetalleDocumentos" + Environment.NewLine +
                    "WHERE IdProductoPpal = '" + objeto_bd.IdSeguridad + "'" + Environment.NewLine +
                    "AND IntEmpresa = " + objeto_bd.IntEmpresa + Environment.NewLine +
                    "AND IntTransaccion = '" + objeto_bd.IntTransaccion + "'" + Environment.NewLine +
                    "AND IntDocumento = " + objeto_bd.IntDocumento;

                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(strsqlDelete, 1, conexion_sql);

                    // Ejecuta SP de ensamble
                    string sql_sp = string.Format("exec sp_AgregarSecundariosDeEnsambleADetalle " +
                        "@StrProductoPPal = '{0}'," +
                        "@IntEmpresa = {1}, " +
                        "@IntTransaccion = '{2}', " +
                        "@IntDocumento = {3}, " +
                        "@IdEnsamble = '{4}'," +
                        "@StrTercero = '{5}', " +
                        "@StrVinculado = '{6}', " +
                        "@StrVendedor = '{7}', " +
                        "@IntImpresion = {8}, " +
                        "@IntGratis = {9}, " +
                        "@IntBienCubierto = {10}, " +
                        "@StrUbicacion = '{11}', " +
                        "@IntRegistroTransporte = {12}," +
                        "@StrBodegaDefault = '{13}'," +
                        "@PIntCantidadProducto = {14}",

                        objeto_bd.StrProducto,                              //0 - Producto
                        autenticacion.App_Parametros.UsuarioCodigoEmpresa,  //1 - Empresa
                        objeto_bd.IntTransaccion,                           //2 - Transacción
                        objeto_bd.IntDocumento,                             //3 - Documento
                        objeto_bd.IdSeguridad,                              //4 - ProductoPpal
                        objeto_bd.StrTercero,                               //5 - Tercero
                        objeto_bd.StrVinculado,                             //6 - Vinculado
                        objeto_bd.StrVendedor,                              //7 - Vendedor
                        0,                                                  //8 - Impresion
                        1,                                                  //9 - Gratis
                        0,                                                  //10 - Bien Cubierto
                        '0',                                                //11 - Ubicación
                        0,                                                  //12 - Registro Transporte
                        objeto_bd.IntBodega,                                //13 - Bodega
                        objeto_bd.IntCantidad.ToString().Replace(',', '.')  //14 - Cantidad
                    );

                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(sql_sp, 1, conexion_sql);
                }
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

                string Strsql = "SELECT TOP 1 *" + Environment.NewLine +
                                "FROM TblEnsamble" + Environment.NewLine +
                                "WHERE StrProductoPPal = '" + objeto.StrProducto + "'";

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                if (dt != null && dt.Rows.Count > 0)
                {
                    string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                    string strsqlDelete = "DELETE FROM TblDetalleDocumentos" + Environment.NewLine +
                      "WHERE IdProductoPpal = '" + objeto.IdSeguridad + "'" + Environment.NewLine +
                      "AND IntEmpresa = " + objeto.IntEmpresa + Environment.NewLine +
                      "AND IntTransaccion = '" + objeto.IntTransaccion + "'" + Environment.NewLine +
                      "AND IntDocumento = " + objeto.IntDocumento;

                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(strsqlDelete, 1, conexion_sql);
                }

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
        /// Retorna lista de productos de un mismo documento por el producto principal del ensamble
        /// </summary>
        /// <param name="codigo_transaccion"></param>
        /// <param name="codigo_documento"></param>
        /// <param name="codigo_producto"></param>
        /// <returns></returns>
        public List<TblDetalleDocumentos> ConsultarporProductoPrincipalEnsamble(string codigo_transaccion, int codigo_documento, Guid codigo_producto)
        {
            var datos = (from item in context.TblDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == codigo_documento
                               && item.IdProductoPpal == codigo_producto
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

                #region LoteProximoVencer

                if (transaccion.IntLotexVencimiento == 1)
                {
                    Ctrl_ProcesosAdmin ctrl_admin = new Ctrl_ProcesosAdmin(autenticacion);
                    var lote = new object();

                    try
                    {
                        lote = ctrl_admin.LoteProximoVencer(objeto.StrProducto, objeto.IntBodega, 0);

                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }

                    if (lote == null)
                        lote = "0";

                    objeto.StrLote = lote.ToString();
                }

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

                        Insertar(objeto, false, false);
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
        /// Insertar los detalles de documentos en la base de datos
        /// </summary>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="detalles_documentos">detalles_documentos</param>
        /// <param name="transaccion_documento">transaccion_documento</param>
        /// <param name="tercero_encabezado">tercero_encabezado</param>
        /// <param name="descuento_tercero">descuento_tercero</param>
        /// <param name="calcula_serie">calcula_serie</param>
        /// <param name="vinculado_documento">vinculado_documento</param>
        /// <returns></returns>
        public List<DocumentoDetalle> Agregar(int numero_documento, List<DocumentoDetalle> detalles_documentos, TblTransacciones transaccion_documento, string tercero_encabezado, double descuento_tercero, bool calcula_serie = true, string vinculado_documento = "0")
        {
            try
            {
                int serie = 1;
                Ctrl_Productos clase_producto = new Ctrl_Productos(autenticacion);

                ObjVariablesGlobales obj_variables_globales = null;

                foreach (var item in detalles_documentos)
                {
                    try
                    {
                        item.Documento = numero_documento;

                        //valida que el tercero del detalle sea el mismo del encabezado si no lo asigna
                        /*if (!item.Tercero.Equals(tercero_encabezado))
							item.Tercero = tercero_encabezado;*/

                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();

                        // valida si la transaccion auto incrementa serie 
                        if (transaccion_documento.IntIncrementaSerie == 1 && calcula_serie)
                            item.Serie = serie.ToString();

                        TblProductos datos_producto = clase_producto.Consultar(item.Producto);

                        if (datos_producto == null)
                            throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "producto", item.Producto));

                        decimal desc_captura_detalle = 0;
                        if ((transaccion_documento.IntDescuento == 1))
                        {
                            if ((transaccion_documento.IntCapPorDescuento == 1))
                            {
                                desc_captura_detalle = item.PorcentajeDescuento;
                            }
                        }

                        double vl_Unitario = 0;
                        //Valida si la transaccion Tiene parametrizado: 1 - Precio Producto Sugerido ó 2 - Valor Kardex Sugerido
                        //Si es asi asigna el valor enviado y lo envia a generar los demas valores. 
                        if (transaccion_documento.IntPrecioUnitario > 0 && transaccion_documento.IntPrecioUnitario < 3)
                        {
                            vl_Unitario = Convert.ToDouble(item.ValorUnitario);
                        }

                        //Obtiene los valores del producto segun la parametrizacion
                        ValoresProducto valores = clase_producto.ProcesoPrecioVenta(datos_producto, tercero_encabezado, item.Bodega, item.Lote, item.Talla, item.Color, item.Unidad, transaccion_documento, "", descuento_tercero, Convert.ToDouble(desc_captura_detalle), vinculado_documento, vl_Unitario, 1, item.ProductoGratis, item.Factor);

                        //Se llena con 1 el factor para estos casos para evitar calculos erroneos
                        if (transaccion_documento.IntManFactor == 0 && item.Factor == 0)
                            item.Factor = 1;
                        else if (transaccion_documento.IntManFactor == 1 && item.Factor == 0)
                            item.Factor = 1;

                        if (transaccion_documento.IntIvaIncluido == 1)
                        {
                            item.ValorUnitario = Convert.ToDecimal(valores.PrecioFinal);
                        }
                        else
                        {
                            item.ValorUnitario = Convert.ToDecimal(valores.PrecioBase);
                        }

                        bool procesa_descuento = true;

                        if (transaccion_documento.IntCapturaDescuento == 1)
                        {

                            if (item.ValorDescuento > 0)
                            {
                                procesa_descuento = false;

                                if (item.PorcentajeDescuento == 0)
                                {
                                    item.PorcentajeDescuento = item.ValorDescuento / (item.Cantidad * Convert.ToDecimal(valores.PrecioFinal)) * 100;
                                }
                            }
                        }

                        if (procesa_descuento)
                        {
                            if (valores.PorcentajeDescuento >= 0)
                                item.PorcentajeDescuento = Convert.ToDecimal(valores.PorcentajeDescuento);
                            else
                                item.PorcentajeDescuento = 0;

                            if (valores.ValorDescuento >= 0)
                                item.ValorDescuento = Convert.ToDecimal(valores.ValorDescuento) * (item.Cantidad * item.Factor);
                        }

                        item.ValorIva = valores.ValorIva * (item.Cantidad * item.Factor);

                        if (!item.ProductoGratis)
                            item.ValorTotal = Convert.ToDecimal(valores.PrecioBase) * (item.Cantidad * item.Factor);

                        item.ValorBaseImpuesto = Convert.ToDecimal((Convert.ToDecimal(valores.PrecioBase) * item.Cantidad));

                        try
                        {
                            item.ReteFte = Convert.ToDecimal(Cl_FuncionesBD.RetencionProducto(datos_producto.StrIdProducto, tercero_encabezado, ref obj_variables_globales)) * (item.ValorTotal - item.ValorDescuento);
                        }
                        catch (Exception)
                        {
                            item.ReteFte = 0;
                        }

                        item.ValorImpuesto1 = (valores.ValorImpuesto1 * item.Cantidad);
                        item.ValorImpuesto2 = (valores.ValorImpuesto2 * item.Cantidad);

                        Ctrl_Documentos clase_detalle_doc = new Ctrl_Documentos(autenticacion);

                        TblDetalleDocumentos tmp_detalle_doc = Agregar(item);
                        item.Id = tmp_detalle_doc.IntId;
                        serie++;
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return detalles_documentos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(string.Format("Detalle Documento - {0}", excepcion.Message), excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega un detalle de documento en la base de datos
        /// </summary>
        /// <param name="detalle">detalle</param>
        /// <returns>Datos del detalle documento creado</returns>       
        public TblDetalleDocumentos Agregar(DocumentoDetalle detalle)
        {
            try
            {   // valida que el objeto no contenga error
                DocumentoDetalle documento_detalle = new DocumentoDetalle();

                if (detalle.Error != null)
                    return documento_detalle.Convertir(detalle);

                // valida los datos del detalle documento
                detalle = Validar(detalle, Crud.Insertar);

                // convertir el objeto a base de datos
                TblDetalleDocumentos detalle_documento = documento_detalle.Convertir(detalle);

                // inserta el detalle documento en la base de datos               
                this.Add(detalle_documento);

                return detalle_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega los detalles de documentos en la base de datos
        /// </summary>
        /// <param name="detalles_documentos">detalles_documentos</param>
        /// <returns>Datos de los detalles de documentos creados</returns>
        public List<DocumentoDetalle> Agregar(List<DocumentoDetalle> detalles_documentos)
        {
            try
            {
                List<DocumentoDetalle> detalles_nuevos = new List<DocumentoDetalle>();
                List<TblDocumentos> lista_documentos = new List<TblDocumentos>();
                List<TblTransacciones> lista_transacciones = new List<TblTransacciones>();
                Ctrl_Transacciones clase_transaccion = new Ctrl_Transacciones(autenticacion);
                Ctrl_Documentos clase_documento = new Ctrl_Documentos(autenticacion);
                ObjVariablesGlobales obj_var_globales = new ObjVariablesGlobales();

                TblTransacciones transaccion_documento = clase_transaccion.ConsultarTransaccion(detalles_documentos.FirstOrDefault().Empresa, detalles_documentos.FirstOrDefault().Transaccion);

                if (transaccion_documento == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la transacción", detalles_documentos.FirstOrDefault().Transaccion));

                lista_transacciones.Add(transaccion_documento);

                TblDocumentos documento = clase_documento.ObtenerDocumento(Convert.ToInt32(detalles_documentos.FirstOrDefault().Empresa), detalles_documentos.FirstOrDefault().Transaccion, detalles_documentos.FirstOrDefault().Documento);

                if (documento == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", detalles_documentos.FirstOrDefault().Documento));

                //valida si el documento ya se encuentra sincronizado a la dian.
                clase_documento.ValidarEstadoDian(documento.IntTransaccion, documento.IntDocumento, documento.IntAno, documento.IntPeriodo);

                lista_documentos.Add(documento);

                int serie = 0;

                if (documento != null)
                    serie = documento.TblDetalleDocumentos.Count() + 1;

                detalles_documentos = detalles_documentos.OrderBy(x => x.Transaccion).ThenBy(x => x.Documento).ToList();

                foreach (var item in detalles_documentos)
                {
                    try
                    {
                        if (!transaccion_documento.IntIdTransaccion.Equals(item.Transaccion))
                        {
                            transaccion_documento = clase_transaccion.ConsultarTransaccion(item.Empresa, item.Transaccion);

                            if (transaccion_documento == null)
                                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la transacción", item.Transaccion));

                            TblTransacciones transaccion_item = lista_transacciones.Where(x => x.IntIdTransaccion.Equals(item.Transaccion)).FirstOrDefault();

                            if (transaccion_item != null)
                                lista_transacciones.Add(transaccion_documento);
                        }

                        if (documento.IntDocumento != item.Documento)
                        {
                            documento = clase_documento.ObtenerDocumento(Convert.ToInt32(item.Empresa), transaccion_documento.IntIdTransaccion, item.Documento);
                            serie = documento.TblDetalleDocumentos.Count() + 1;

                            if (documento == null)
                                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", item.Documento));

                            TblDocumentos doc_exite = lista_documentos.Where(x => x.IntDocumento == item.Documento && x.IntTransaccion == item.Transaccion).FirstOrDefault();

                            if (doc_exite == null)
                                lista_documentos.Add(documento);
                        }
                        try
                        {
                            item.Serie = serie.ToString();
                            List<DocumentoDetalle> documentos_proceso = new List<DocumentoDetalle>();
                            documentos_proceso.Add(item);
                            DocumentoDetalle documento_procesado = Agregar(documento.IntDocumento, documentos_proceso, transaccion_documento, documento.StrTercero, Convert.ToDouble(documento.IntPorDescuento), false, documento.IntVinculado).FirstOrDefault();
                            detalles_nuevos.Add(documento_procesado);
                            serie++;
                        }
                        catch (Exception excepcion)
                        {
                            throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        detalles_nuevos.Add(item);
                    }
                }

                foreach (var item in lista_documentos)
                {
                    TblTransacciones transaccion_item = lista_transacciones.Where(x => x.IntIdTransaccion.Equals(item.IntTransaccion)).FirstOrDefault();

                    if (transaccion_item != null)
                        clase_documento.ProcesoDocumento(item, true, 0, transaccion_item);
                }

                return detalles_nuevos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el número del documento en los detalles
        /// </summary>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="detalle_documento">detalle_documento</param>
        /// <returns>Datos de los detalles de documentos</returns>
        public List<DocumentoDetalle> ActualizarNumeroDetalles(int numero_documento, List<DocumentoDetalle> detalle_documento)
        {
            try
            {
                foreach (var item in detalle_documento)
                {
                    try
                    {
                        if (numero_documento < 0)
                            throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "numero_documento", numero_documento));
                        else if (numero_documento > 0 && item.Documento == 0)
                            item.Documento = numero_documento;
                        else if (numero_documento > 0 && item.Documento != numero_documento)
                            throw new ApplicationException("El número del documento en el detalle no corresponde al mismo del encabezado.");
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.VALIDACION, excepcion);
                        item.Error = error;
                    }
                }

                return detalle_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina el detalle y genera un nuevo registro
        /// </summary>
        /// <param name="detalles">detalles</param>
        /// <returns></returns>
        public List<DocumentoDetalle> ActualizarDetalle(List<DocumentoDetalle> detalles)
        {
            try
            {
                Ctrl_Documentos clase_documento = new Ctrl_Documentos(autenticacion);

                foreach (var item in detalles)
                {
                    try
                    {
                        TblDocumentos datos_documento = clase_documento.ObtenerDocumento(item.Empresa, item.Transaccion, item.Documento);

                        if (datos_documento != null)
                        {
                            //valida si el documento ya se encuentra sincronizado a la dian.
                            clase_documento.ValidarEstadoDian(datos_documento.IntTransaccion, datos_documento.IntDocumento, datos_documento.IntAno, datos_documento.IntPeriodo);
                        }

                        //Elimina el detalle por ID
                        bool respuesta_detalle = EliminarPorId(item.Id);

                        if (respuesta_detalle)
                        {
                            //Agrega nuevamente el detalle del documento con un nuevo ID
                            TblDetalleDocumentos detalle = Agregar(item);
                            item.Id = detalle.IntId;
                        }

                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return detalles;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los detalles de documentos en la base de datos
        /// </summary>
        /// <param name="detalles">detalles</param>
        /// <returns>Datos de los detalles de documentos creados</returns>
        public List<DocumentoDetalle> Actualizar(List<DocumentoDetalle> detalles)
        {
            try
            {
                foreach (var item in detalles)
                {
                    try
                    {
                        TblDetalleDocumentos tmp_detalle = Actualizar(item);

                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return detalles;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza un detalle de documento en la base de datos
        /// </summary>
        /// <param name="detalle">detalle</param>
        /// <returns>Datos del detalle documento creado</returns>
        public TblDetalleDocumentos Actualizar(DocumentoDetalle detalle)
        {
            try
            {   // valida que el objeto no contenga error
                DocumentoDetalle document_detalle = new DocumentoDetalle();

                if (detalle.Error != null)
                    return document_detalle.Convertir(detalle);

                // valida los datos del detalle documento
                detalle = Validar(detalle, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblDetalleDocumentos detalle_documento = document_detalle.Convertir(detalle);

                // actualiza el detalle del documento en la base de datos
                //this.Edit(detalle_documento);

                return detalle_documento;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina los documentos
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Obj</returns>
        public TblDetalleDocumentos Eliminar(short empresa, string codigo_transaccion, int numero_documento, string serie)
        {
            try
            {
                short tipoTransaccion = 1;

                Ctrl_Documentos clase_documento = new Ctrl_Documentos(autenticacion);

                TblDocumentos datos_documento = clase_documento.ObtenerDocumento(empresa, codigo_transaccion, numero_documento);

                if (datos_documento != null)
                {
                    //valida si el documento ya se encuentra sincronizado a la dian.
                    clase_documento.ValidarEstadoDian(datos_documento.IntTransaccion, datos_documento.IntDocumento, datos_documento.IntAno, datos_documento.IntPeriodo);
                }

                TblDetalleDocumentos obj = new TblDetalleDocumentos();

                var _detalle = (from documento in context.TblDetalleDocumentos
                                join transaccion in context.TblTransacciones on documento.IntTransaccion equals transaccion.IntIdTransaccion
                                where (documento.IntEmpresa == empresa)
                                && (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (documento.IntDocumento == numero_documento)
                                && (documento.StrSerie.Equals(serie) || serie.Equals("*"))
                                && (transaccion.IntCausacion == tipoTransaccion)
                                select documento).Distinct();

                if (_detalle.Any())
                {
                    foreach (var item in _detalle)
                    {
                        try
                        {
                            var flag_datos = item;
                            //this.Delete(item);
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

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina un detalle por id
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>Bool</returns>
        public bool EliminarPorId(int id)
        {
            try
            {
                bool respuesta = false;

                TblDetalleDocumentos obj = (from documento in context.TblDetalleDocumentos
                                            where (documento.IntId == id)
                                            select documento).FirstOrDefault();

                if (obj != null)
                {
                    try
                    {
                        Ctrl_Documentos clase_documento = new Ctrl_Documentos(autenticacion);
                        TblDocumentos datos_documento = clase_documento.ObtenerDocumento(obj.IntEmpresa, obj.IntTransaccion, obj.IntDocumento);

                        if (datos_documento != null)
                        {
                            //valida si el documento ya se encuentra sincronizado a la dian.
                            clase_documento.ValidarEstadoDian(datos_documento.IntTransaccion, datos_documento.IntDocumento, datos_documento.IntAno, datos_documento.IntPeriodo);
                        }

                        this.Delete(obj);

                        respuesta = true;
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_ELIMINAR, excepcion);
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }

                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el id detalle de documento", id));

                return respuesta;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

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

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Consulta el detalle del documento por ID
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>Detalle del documento por ID</returns>
        TblDetalleDocumentos ConsultarPorId(int id)
        {
            try
            {
                TblDetalleDocumentos datos = (from item in context.TblDetalleDocumentos
                                              where item.IntId.Equals(id)
                                              select item).FirstOrDefault();
                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB ******* 
        /// Obtiene la lista de los detalles del documento
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista de los detalles del documento</returns>
        public List<TblDetalleDocumentos> ObtenerDetallesDocumento(short empresa, string codigo_transaccion, int numero_documento)
        {
            try
            {
                short tipoTransaccion = 1;

                List<TblDetalleDocumentos> _informe = (from doc in context.TblDetalleDocumentos
                                                       where doc.IntTransaccion.Equals(codigo_transaccion)
                                                       && doc.IntDocumento == numero_documento
                                                       && doc.IntEmpresa == empresa
                                                       && doc.TblDocumentos.TblTransacciones.IntCausacion == tipoTransaccion
                                                       orderby doc.IntTransaccion
                                                       select doc).ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #region Validaciones 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos del objeto
        /// </summary>
        /// <param name="detalle_documento">detalle documento</param>
        /// <param name="operacion">indica el tipo de operación en base de datos</param>
        /// <returns>detalle documento</returns>
        public DocumentoDetalle Validar(DocumentoDetalle detalle_documento, Crud operacion)
        {
            // validar objeto recibido
            if (detalle_documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "detalle_documento", "DocumentoDetalle"));

            if (detalle_documento.Id <= 0 && operacion == Crud.Actualizar)
                throw new ApplicationException(string.Format("El ID del documento no puede ser {0}", detalle_documento.Id));

            // valida la existencia del encabezado
            Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
            TblDocumentos documento = _documento.ObtenerDocumento(detalle_documento.Empresa, detalle_documento.Transaccion, detalle_documento.Documento);

            if (documento == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", detalle_documento.Documento));

            //valida si el documento ya se encuentra sincronizado a la dian.
            _documento.ValidarEstadoDian(documento.IntTransaccion, documento.IntDocumento, documento.IntAno, documento.IntPeriodo);

            // valida que la cantidad sea mayor que cero
            if (detalle_documento.Cantidad < 0)
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "cantidad", detalle_documento.Cantidad));

            // valida la existencia del vinculado asociado al tercero
            Ctrl_Vinculados _vinculado = new Ctrl_Vinculados(autenticacion);
            TblVinculados tbl_vinculado = _vinculado.Obtener(detalle_documento.Vinculado, detalle_documento.Tercero);
            if (tbl_vinculado == null)
                throw new ApplicationException(string.Format("El Vinculado {0}, no se encuentra configurado para el Tercero {1}.", detalle_documento.Vinculado, detalle_documento.Tercero));

            /*Si la bodega del vinculado es diferente de cero, la asigna al encabezado del documento*/
            if (!tbl_vinculado.StrBodega.Equals("0"))
                detalle_documento.Bodega = tbl_vinculado.StrBodega;

            // valida la existencia de la bodega
            Ctrl_Bodegas _bodega = new Ctrl_Bodegas(autenticacion);
            TblBodegas tbl_bodega = _bodega.Consultar(detalle_documento.Bodega);

            if (tbl_bodega == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Bodega", detalle_documento.Bodega));

            // valida la existencia del producto
            Ctrl_Productos _producto = new Ctrl_Productos(autenticacion);
            TblProductos tbl_producto = _producto.Consultar(detalle_documento.Producto);

            if (tbl_producto == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Producto", detalle_documento.Producto));


            // valida que el porcentaje ingresado del descuento sea en el rango de 0 - 100
            if (detalle_documento.PorcentajeDescuento < 0 || detalle_documento.PorcentajeDescuento > 100)
                //throw new ApplicationException(string.Format("El valor del descuento no puede ser " + detalle_documento.PorcentajeDescuento) + "%.");
                detalle_documento.PorcentajeDescuento = 0;

            // valida la transacción de tipo documento
            Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
            short tipoTransaccion = 1;

            TblTransacciones transaccion = _transaccion.Validar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, detalle_documento.Transaccion, tipoTransaccion);

            // valida la existencia de la sucursal
            Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(autenticacion);
            TblSucursales tbl_sucursales = _sucursal.Consultar(detalle_documento.Sucursal);

            if (tbl_sucursales == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "la Sucursal", detalle_documento.Sucursal));

            if (string.IsNullOrWhiteSpace(detalle_documento.CentroCosto) || detalle_documento.CentroCosto.Equals("0"))
                detalle_documento.CentroCosto = transaccion.StrCCostoDef;

            if (string.IsNullOrWhiteSpace(detalle_documento.SubcentroCosto) || detalle_documento.SubcentroCosto.Equals("0"))
                detalle_documento.SubcentroCosto = transaccion.StrSubCCostoDef;

            // valida la existencia del centro de costo
            Ctrl_CentrosCostos _ccosto = new Ctrl_CentrosCostos(autenticacion);
            TblCCosto tbl_costo = _ccosto.Consultar(detalle_documento.CentroCosto);

            if (tbl_costo == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el CentroCosto", detalle_documento.CentroCosto));

            // valida la existencia del subcentro de costo
            Ctrl_SubcentrosCostos _subcentro_costo = new Ctrl_SubcentrosCostos(autenticacion);
            TblSubCCosto tbl_subcosto = _subcentro_costo.Consultar(detalle_documento.SubcentroCosto);

            if (tbl_subcosto == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el SubcentroCosto", detalle_documento.SubcentroCosto));

            // valida la existencia del vendedor
            Ctrl_Vendedores _vendedor = new Ctrl_Vendedores(autenticacion);
            TblVendedores tbl_vendedor = _vendedor.ConsultarCodigo(detalle_documento.Vendedor).FirstOrDefault();

            if (tbl_vendedor == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el Vendedor", detalle_documento.Vendedor));


            // valida la existencia y estado del tercero
            //valida la existencia y estado del tercero
            Ctrl_Terceros _tercero = new Ctrl_Terceros(autenticacion);
            TblTerceros tercero = _tercero.ConsultarPorCodigo(detalle_documento.Tercero);

            if (tercero == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el tercero", detalle_documento.Tercero));

            if (tercero.IntTEstado == 0)
                throw new ApplicationException(string.Format("El tercero {0}, se encuentra inactivo.", detalle_documento.Tercero));

            // valida el valor posisitivo del documento referencia
            if (detalle_documento.DocumentoRerenciaD < 0)
                throw new ApplicationException(string.Format("El campo documento referencia no puede tomar el valor " + detalle_documento.DocumentoRerenciaD));

            //Valida que la unidad recibida se encuentre en la lista de unidades de presentación del producto.
            Ctrl_ProductosPresentacion _presentacion = new Ctrl_ProductosPresentacion(autenticacion);
            List<TblPresentacion> lista_presentaciones = _presentacion.ObtenerPresentaciones(detalle_documento.Producto, "*", "*", "*", "*");

            TblPresentacion presentacion = lista_presentaciones.Where(x => x.StrUnidad.Equals(detalle_documento.Unidad)).FirstOrDefault();

            if (presentacion == null)
                throw new ApplicationException(string.Format("La unidad {0}, no se encuentra configurada para el producto {1}.", detalle_documento.Unidad, detalle_documento.Producto));

            //calcula la cantidad del producto de acuerdo con la presentación
            detalle_documento.Cantidad = detalle_documento.CantidadDocumento * _presentacion.ObtenerCantidadPorPresentacion(detalle_documento.Producto, detalle_documento.Unidad);

            //Validacion de Talla
            if (string.IsNullOrWhiteSpace(detalle_documento.Talla))
                detalle_documento.Talla = "0";
            //Validacion de Color
            if (string.IsNullOrWhiteSpace(detalle_documento.Color))
                detalle_documento.Color = "0";
            //Validacion de Sarie2
            if (string.IsNullOrWhiteSpace(detalle_documento.Serie2))
                detalle_documento.Serie2 = "0";

            // validar cantidad máxima de caracteres en descripción
            if (detalle_documento.Descripcion1 != null && detalle_documento.Descripcion1.Length > 500)
                throw new ApplicationException(string.Format("La cantidad máxima de caracteres para el campo {0} es {1}.", "Descripcion1", 500));

            // valida valor unitario, valor total, valor iva, valor costo y valor impuesto 1

            if (operacion == Crud.Actualizar)
            {
                //Obtiene el detalle del documento por ID
                TblDetalleDocumentos det_existente = ConsultarPorId(detalle_documento.Id);

                if (det_existente == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el id del detalle del documento", detalle_documento.Id));
                else
                    detalle_documento.Id = det_existente.IntId;
            }

            detalle_documento.Fecha1 = detalle_documento.Fecha1.Value.Date;
            detalle_documento.Fecha2 = detalle_documento.Fecha2.Value.Date;

            return detalle_documento;
        }

        #endregion

        #endregion

    }
}
