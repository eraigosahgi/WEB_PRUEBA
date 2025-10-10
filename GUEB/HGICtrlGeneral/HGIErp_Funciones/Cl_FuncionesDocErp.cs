using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlGeneral.Terceros;

namespace HGICtrlGeneral.HGIErp_Funciones
{
    public class ObjValidaCantidad
    {
        public string Mensaje { get; set; }
        public decimal Saldo { get; set; }
        public bool Kardex { get; set; }
    }

    public class Cl_FuncionesDocErp : BaseObject<TblEmpresas>
    {

        public Cl_FuncionesDocErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        public ObjValidaCantidad ValidaCantidad(string PTransaccion, short GBytMensajeMaximo, short GBytMensajeMinimo, short MintTipoTransaccion, int MintControlExistencias, short MBytManejaEnsamble, string PProducto, string PUnidad, string PLote, string PTalla, string PColor, string PBodega, ref int Respuesta, ref string PMensaje, ref decimal PCantidad, double PCantidadMinima, string PstrUbicacion)
        {
            try
            {
                short IntKardex;
                decimal Cantidad;
                decimal Saldo = 0;

                TblPresentacion PresentacionP = context.TblPresentacion.Where(t => t.StrProducto.Equals(PProducto) && t.StrUnidad == PUnidad).FirstOrDefault();
                Cantidad = PCantidad * PresentacionP.IntCantidad;

                TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(PProducto)).FirstOrDefault();
                IntKardex = Producto.IntKardex;

                TblTransacciones TransaccionG = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();

                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

                if (IntKardex == 1)
                {
                    if (TransaccionG.IntLote == 1 && TransaccionG.IntTipoTransaccion == 20 || TransaccionG.IntTipoTransaccion == 4)
                        Saldo = ctrl_erp.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PstrUbicacion, 1, 1, 1, true);
                    else
                        Saldo = ctrl_erp.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, PstrUbicacion, 0, 1, 1, true);


                    switch (MintTipoTransaccion)
                    {
                        case 1:
                            {
                                if (GBytMensajeMaximo == 1)
                                {
                                    if ((Saldo + Cantidad) > ctrl_erp.GetInventarioMaximo(PProducto, PLote, PBodega))
                                    {
                                        Respuesta = 1;
                                        PMensaje = "Existencia Por Encima del Máximo" + Environment.NewLine + Environment.NewLine;
                                    }
                                }
                                break;
                            }

                        case 20:
                        case 4:
                            {
                                if (GBytMensajeMinimo == 1)
                                {
                                    if ((Saldo + Cantidad) < ctrl_erp.GetInventarioMinimo(PProducto, PLote, PBodega))
                                    {
                                        Respuesta = 1;
                                        PMensaje = "Existencia Por debajo del Mínimo" + Environment.NewLine + Environment.NewLine;
                                    }
                                }
                                break;
                            }
                    }

                    if (PCantidadMinima > Convert.ToDouble(Cantidad) & PCantidadMinima != 0)
                    {
                        Respuesta = 2;
                        PMensaje = "La cantidad minima debe ser : " + PCantidadMinima + Environment.NewLine;
                    }

                    switch (MintControlExistencias)
                    {
                        case 1:
                            {
                                if (Cantidad > Saldo)
                                {
                                    // se valida si ya hay bloqueo
                                    if (Respuesta != 2)
                                    {
                                        Respuesta = 1;
                                        PMensaje = " Saldo Inexistente";
                                    }
                                    else
                                        PMensaje += "  Saldo Inexistente";
                                }
                                break;
                            }

                        case 2:
                            {
                                if (Cantidad < 0)
                                {
                                }
                                else if (Saldo <= 0)
                                {
                                    Respuesta = 2;
                                    PMensaje = " Saldo Inexistente";
                                }
                                else if (Cantidad > Saldo)
                                {
                                    Respuesta = 2;
                                    PMensaje = " Saldo Inexistente";
                                }
                                break;
                            }

                        case 3:
                            {
                                Saldo = Saldo - ctrl_erp.GetSaldoPedidoTotalXProducto(PTransaccion, PProducto);

                                if (Cantidad < 0)
                                {
                                }
                                else if (Saldo <= 0)
                                {
                                    Respuesta = 2;
                                    PMensaje = "La cantidad mas los pedidos supera el saldo existente." + Environment.NewLine;
                                    PMensaje = PMensaje + "Producto: " + PProducto + "," + Environment.NewLine;
                                    PMensaje = PMensaje + "Saldo: " + Saldo + "," + Environment.NewLine;
                                    PMensaje = PMensaje + "Pedido: " + Cantidad + Environment.NewLine;
                                }
                                else if (Cantidad > Saldo)
                                {
                                    Respuesta = 2;
                                    PMensaje = "La cantidad mas los pedidos supera el saldo existente." + Environment.NewLine;
                                    PMensaje = PMensaje + "Producto: " + PProducto + "," + Environment.NewLine;
                                    PMensaje = PMensaje + "Saldo: " + Saldo + "," + Environment.NewLine;
                                    PMensaje = PMensaje + "Pedido: " + Cantidad + Environment.NewLine;
                                }

                                break;
                            }
                    }
                }

                //ValidaCantidad = Respuesta;

                if (MBytManejaEnsamble == 1)
                {
                    short EnsambleXBodega;
                    short TipoEnsamble;
                    EnsambleXBodega = TransaccionG.IntEnsamblexBodega;
                    TipoEnsamble = TransaccionG.IntTipoEnsamble;
                    ValidaExistenciasEnsamble(PTransaccion, MintControlExistencias, PProducto, TipoEnsamble, EnsambleXBodega, PBodega, Cantidad, ref Respuesta, ref PMensaje);
                }

                ObjValidaCantidad retorno = new ObjValidaCantidad();
                retorno.Mensaje = PMensaje;
                retorno.Saldo = Saldo;
                retorno.Kardex = IntKardex == 1 ? true : false;

                return retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        private bool ValidaExistenciasEnsamble(string PTransaccion, int MintControlExistencias, string PProducto, short PTipoEnsamble, short PEnsambleXBodega, string Pbodega, decimal PCantidad, ref int PRespuesta, ref string Pmensaje)
        {
            short Kardex;
            int ControlExistencias;
            string ProductoPPal;
            string ProductoSec;
            decimal Cantidad;
            decimal CantidadTotal;
            string PLote = "0";
            string PTalla = "0";
            string PColor = "0";

            if (PRespuesta > 0)
                return true;

            ControlExistencias = MintControlExistencias;

            List<TblEnsamble> EnsambleProd = context.TblEnsamble.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.StrProductoPPal.Equals(PProducto) && t.IntTipo == PTipoEnsamble).ToList();

            Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

            foreach (TblEnsamble item in EnsambleProd)
            {
                try
                {
                    ProductoPPal = item.StrProductoPPal;
                    ProductoSec = item.StrProductoSecundario;
                    Cantidad = item.IntCantidad;

                    if (PEnsambleXBodega == 1)
                        Pbodega = item.StrBodega;

                    TblProductos Producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(ProductoSec)).FirstOrDefault();

                    Kardex = Producto.IntKardex;

                    CantidadTotal = PCantidad * Cantidad;


                    if (Kardex == 1)
                    {
                        switch (ControlExistencias)
                        {
                            case 1:
                                {
                                    if (CantidadTotal > ctrl_erp.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, "0", 1, 1, 1, true))
                                    {
                                        PRespuesta = 1;
                                        Pmensaje = " Saldo Inexistente Producto Ensamble " + ProductoSec;
                                    }
                                    break;
                                }

                            case 2:
                                {
                                    if (CantidadTotal > ctrl_erp.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, "0", 1, 1, 1, true))
                                    {
                                        PRespuesta = 2;
                                        Pmensaje = " Saldo Inexistente Producto Ensamble " + ProductoSec;
                                    }

                                    break;
                                }
                        }
                    }

                }
                catch (Exception exception)
                {
                    throw new ApplicationException(exception.Message, exception.InnerException);
                }
            }

            return true;
        }

        public decimal ProductoVrUnitario(string PstrBodega, string PstrTercero, string PVinculado, string PstrProducto, string PstrLote, string PstrTalla, string PstrColor, decimal Pintcantidad, DateTime PdatFecha, string PTransaccion)
        {
            try
            {

                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
                DataTable datos_transacciones = new DataTable();

                string sql = "Select IntCapturaTotal, IntPrecioUnitario, IntIvaIncluido, IntOrigenPrecioUnitario from TblTransacciones where IntIdTransaccion='" + PTransaccion + "'";
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                datos_transacciones = CMD.SelectSqlDataSet(sql, "TB1").Tables["TB1"];

                string PstrUnidad = ctrl_erp.GetProductoCampoString(PstrProducto, "StrUnidad");

                short GintCapturaTotal = 0, IntValorUnitarioTr = 0, IntOrigenPrecioUnitario = 0;
                bool GBolIvaIncluido = false;

                if (datos_transacciones.Rows.Count > 0)
                {
                    GintCapturaTotal = Convert.ToInt16(datos_transacciones.Rows[0]["IntCapturaTotal"]);
                    IntValorUnitarioTr = Convert.ToInt16(datos_transacciones.Rows[0]["IntPrecioUnitario"]);
                    GBolIvaIncluido = Convert.ToBoolean(datos_transacciones.Rows[0]["IntIvaIncluido"]);
                    IntOrigenPrecioUnitario = Convert.ToInt16(datos_transacciones.Rows[0]["IntOrigenPrecioUnitario"]);
                }

                if (GintCapturaTotal == 0)
                {
                    switch (IntValorUnitarioTr)
                    {
                        case 0:
                            {
                                break;
                            }
                        case 1:
                        case 3:
                        case 6:
                        case 8:
                            {
                                switch (IntOrigenPrecioUnitario)
                                {
                                    case 0:
                                        {
                                            return ctrl_erp.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado);
                                        }
                                    case 1:
                                        {
                                            return GetProductoPrecioMenudeo(PstrBodega, PstrTercero, PVinculado, PstrProducto, PdatFecha, PstrUnidad);
                                        }
                                    case 2:
                                        {
                                            return ctrl_erp.GetProductoPrecioXCantidad(PstrProducto, Pintcantidad);
                                        }
                                    case 3:
                                        {
                                            return ctrl_erp.GetProductoPrecioXLote(PstrProducto, PstrLote, PstrTalla, PstrColor);

                                        }
                                }
                                break;
                            }
                        case 2:
                        case 4:
                            {
                                return ctrl_erp.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, false);
                            }
                        case 5:
                            {
                                return PrecioPorcentaje(PstrTercero, PVinculado, PstrProducto, PstrLote, PdatFecha, PstrBodega, GBolIvaIncluido, PTransaccion);
                            }
                    }
                }

                return 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoPrecioMenudeo(string PstrBodega, string PstrTercero, string PVinculado, string PstrProducto, DateTime PdatFecha, string PUnidad)
        {
            try
            {
                decimal Lista = 0;
                decimal VPrecio;
                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                byte EnsambleRecalculaPrecio = Cl_FuncionesBD.GetEmpresaCampoByte("IntEnsambleRecalculaPrecio", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

                Lista = ctrl_erp.GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado);

                if (Lista == 0)
                    Lista = ctrl_erp.GetTerceroListaPrecio(PstrTercero);

                if (Lista == 0)
                    Lista = ctrl_erp.GetBodegaListaPrecio(PstrBodega);

                if (Lista == 0)
                    Lista = 1;

                if (ctrl_erp.TieneEnsambleProducto(PstrProducto) & EnsambleRecalculaPrecio == 1)
                    VPrecio = GetProductoEnsamblePrecio(PstrProducto, (int)Lista);
                else
                    VPrecio = GetTerceroProductoPrecio(PstrTercero, PstrProducto);

                if (VPrecio == 0)
                    VPrecio = ctrl_erp.GetProductoPrecioProducto(PstrProducto, (short)Lista);

                return VPrecio;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoEnsamblePrecio(string PstrProducto, int PbytListaPrecio)
        {
            try
            {
                decimal PrTotal = 0;
                decimal Cantidad;
                decimal Precio;

                var propiedad = typeof(TblProductos).GetProperty($"IntPrecio{PbytListaPrecio}");

                var resultado = (from item in context.TblPresentacion
                                 join ensamble in context.TblEnsamble
                                     on item.StrProducto equals ensamble.StrProductoSecundario
                                 join producto in context.TblProductos
                                     on new { item.StrUnidad, StrProductoSecundario = ensamble.StrProductoSecundario }
                                     equals new { producto.StrUnidad, StrProductoSecundario = producto.StrIdProducto }
                                 where ensamble.StrProductoPPal.Equals(PstrProducto)
                                 select new
                                 {
                                     item.StrProducto,
                                     ensamble.IntCantidad,
                                     Precio = (decimal)propiedad.GetValue(item)
                                 }).ToList();


                Cantidad = resultado.Sum(x => x.IntCantidad);
                Precio = resultado.Sum(x => x.Precio);
                PrTotal = PrTotal + (Cantidad * Precio);

                return PrTotal;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal PrecioPorcentaje(string PstrTercero, string PVinculado, string PstrProducto, string PstrLote, DateTime PdatFecha, string PstrBodega, bool GBolIvaIncluido, string PTransaccion)
        {
            decimal IntPorcentaje = 0;
            decimal IntPrecioPorcentaje = 0;

            byte IntFormaCosteo = Cl_VariablesGlobales.IntFormaCosteo;

            Cl_FuncionesBDErp cl_funciones_bd = new Cl_FuncionesBDErp(autenticacion);

            if (IntFormaCosteo == 0)
            {
                IntPorcentaje = (cl_funciones_bd.GetProductoCampoDecimal(PstrProducto, "IntPorcentaje")) + 1;

                if (IntPorcentaje == 1)
                    cl_funciones_bd.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado);
                else
                {
                    if (string.IsNullOrWhiteSpace(PstrBodega))
                        IntPrecioPorcentaje = cl_funciones_bd.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, false) * IntPorcentaje;
                    else
                        IntPrecioPorcentaje = cl_funciones_bd.GetProductoUltimoCosto(PstrProducto) * IntPorcentaje;
                    if (GBolIvaIncluido)
                        IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (cl_funciones_bd.ProductoIva(PstrProducto, PstrTercero) + cl_funciones_bd.ProductoImpuesto1(PstrProducto)));
                }
            }
            else
            {
                IntPorcentaje = 1 - (cl_funciones_bd.GetProductoCampoDecimal(PstrProducto, "IntPorcentaje"));
                if (IntPorcentaje == 0)
                    // Call PrecioProducto(PstrProducto, GBytManejaFechas, PdatFecha)
                    cl_funciones_bd.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado);
                else
                {
                    IntPrecioPorcentaje = cl_funciones_bd.GetProductoUltimoCosto(PstrProducto) / IntPorcentaje;
                    if (GBolIvaIncluido)
                        IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (cl_funciones_bd.ProductoIva(PstrProducto, PstrTercero) + cl_funciones_bd.ProductoImpuesto1(PstrProducto)));
                }
            }
            return IntPrecioPorcentaje;
        }

        public int ValidaVrUnitario(string Producto, string PBodega, string PLote, string PTransaccion, string PTercero, string PVinculado, DateTime PFecha, decimal PValor, byte PValidaCosto, byte PValidaPrecio, byte GBytListaPreciosMinimo, ref byte Respuesta, ref string PMensaje, bool GBolIvaIncluido, bool BolDescuentaIvaDelvalor, int ValidacionCostoTransaccion, byte PValidaPrecioMaximo = 0, byte PListaPreciosMax = 0)
        {
            decimal IntPrecioPorcentaje;
            byte IntActualiza = 1;

            TblEmpresas _empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();
            TblTransacciones _transaccion = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();
            TblProductos _producto = context.TblProductos.Where(t => t.StrIdProducto.Equals(Producto)).FirstOrDefault();

            Cl_FuncionesBDErp _ctrl_FuncionesBDErp = new Cl_FuncionesBDErp(autenticacion);

            int DecimalesTransaccion = _transaccion.IntDecimalesDet;
            short IntEnsambleRecalculaPrecio = _empresa.IntEnsambleRecalculaPrecio;
            short IntKardex = _producto.IntKardex;
            decimal IntPorcentaje = _producto.IntPorcentaje;

            if (IntKardex == 1)
            {
                if (IntActualiza == 1)
                {
                    if (GBolIvaIncluido && BolDescuentaIvaDelvalor)
                    {
                        decimal valor = PValor / (1 + _ctrl_FuncionesBDErp.ProductoIva(Producto, PTercero) + _ctrl_FuncionesBDErp.ProductoImpuesto1(Producto));
                        PValor = Math.Round(valor, DecimalesTransaccion, MidpointRounding.AwayFromZero);
                    }
                }

                switch (PValidaCosto)
                {
                    case 1:
                        {
                            // se valida si el costo se valida mas la rentabilidad
                            if (ValidacionCostoTransaccion == 0)
                            {
                                if (PValor < _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false) & Respuesta != 2)
                                {
                                    Respuesta = 1;
                                    PMensaje = " Precio por Debajo Del costo";
                                }
                            }
                            // se valida si el costo es por división o multiplicación
                            else if (IntEnsambleRecalculaPrecio == 0)
                            {
                                IntPorcentaje = IntPorcentaje + 1;
                                IntPrecioPorcentaje = _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false) * IntPorcentaje;
                                if (PValor < IntPrecioPorcentaje)
                                {
                                    Respuesta = 1;
                                    PMensaje = " Precio por Debajo Del costo + la rentabilidad";
                                }
                            }
                            else
                            {
                                // si es por división
                                IntPorcentaje = 1 - IntPorcentaje;
                                // se valida que el porcentaje no sea cero
                                if (IntPorcentaje == 0)
                                {
                                    if (PValor < _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false))
                                    {
                                        Respuesta = 1;
                                        PMensaje = " Precio por Debajo Del costo";
                                    }
                                }
                                else
                                {
                                    IntPrecioPorcentaje = _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false) / IntPorcentaje;
                                    if (PValor < IntPrecioPorcentaje)
                                    {
                                        Respuesta = 1;
                                        PMensaje = " Precio por Debajo Del costo + la rentabilidad";
                                    }
                                }
                            }

                            break;
                        }

                    case 2:
                        {
                            // se valida si el costo se valida mas la rentabilidad
                            if (ValidacionCostoTransaccion == 0)
                            {
                                if (PValor < _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false))
                                {
                                    Respuesta = 2;
                                    PMensaje = " Precio por Debajo Del costo";
                                }
                            }
                            // se valida si el costo es por división o multiplicacion
                            else if (IntEnsambleRecalculaPrecio == 0)
                            {
                                IntPrecioPorcentaje = _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false) * IntPorcentaje;
                                if (PValor < IntPrecioPorcentaje)
                                {
                                    Respuesta = 2;
                                    PMensaje = " Precio por Debajo Del costo + la rentabilidad";
                                }
                            }
                            else
                            {
                                // si es por división
                                IntPorcentaje = 1 - IntPorcentaje;
                                // se valida que el porcentaje no sea cero
                                if (IntPorcentaje == 0)
                                {
                                    if (PValor < _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false))
                                    {
                                        Respuesta = 2;
                                        PMensaje = " Precio por Debajo Del costo";
                                    }
                                }
                                else
                                {
                                    IntPrecioPorcentaje = _ctrl_FuncionesBDErp.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, false) / IntPorcentaje;
                                    if (PValor < IntPrecioPorcentaje)
                                    {
                                        Respuesta = 2;
                                        PMensaje = " Precio por Debajo Del costo + la rentabilidad";
                                    }
                                }
                            }

                            break;
                        }
                }
            }

            if (Respuesta != 2)
            {
                if (PValidaPrecio == 1)
                {
                    decimal Precio = _ctrl_FuncionesBDErp.GetProductoPrecio(PBodega, PTercero, Producto, GBytListaPreciosMinimo, PFecha, PVinculado);
                    if (GBolIvaIncluido)
                    {
                        Precio = Math.Round(Precio / (1 + _ctrl_FuncionesBDErp.ProductoIva(Producto, PTercero) + _ctrl_FuncionesBDErp.ProductoImpuesto1(Producto)), DecimalesTransaccion, MidpointRounding.AwayFromZero);
                    }
                    if (PValor < Precio)
                    {
                        Respuesta = 2;
                        PMensaje = "Valor por debajo del precio minimo registrado para este producto.";
                    }
                }
            }

            if (Respuesta != 2 && PValidaPrecioMaximo == 1)
            {
                decimal Precio = _ctrl_FuncionesBDErp.GetProductoPrecio(PBodega, PTercero, Producto, PListaPreciosMax, PFecha, PVinculado);
                if (GBolIvaIncluido)
                {
                    Precio = Math.Round(Precio / (1 + _ctrl_FuncionesBDErp.ProductoIva(Producto, PTercero) + _ctrl_FuncionesBDErp.ProductoImpuesto1(Producto)), DecimalesTransaccion, MidpointRounding.AwayFromZero);
                }
                if (PValor > Precio)
                {
                    Respuesta = 2;
                    PMensaje = "Este valor supera el precio máximo registrado para este producto.";
                }
                else
                {
                    Respuesta = 99;
                }
            }

            return Respuesta;

        }

        public bool ValidaDescuentoMaximo(short GbytValidaDescuento, decimal PPorcentaje, string PTercero, string PProducto, string PLote, string PTransaccion, ref decimal DescuentoMaximo)
        {
            try
            {
                if (GbytValidaDescuento == 0)
                    return true;
                if (PProducto == "0")
                    return true;
                if (PPorcentaje > 1)
                    return false;

                Cl_FuncionesBDErp cl_funciones_bd = new Cl_FuncionesBDErp(autenticacion);
                DescuentoMaximo = cl_funciones_bd.GetProductoDescuentoMaximo(PTransaccion, PProducto, PLote);

                if (DescuentoMaximo == 0)
                    return true;

                if (DescuentoMaximo >= PPorcentaje)
                    return true;
                return false;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetTerceroProductoPrecio(string PstrTercero, string PstrProducto)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select intprecio" + Environment.NewLine;
            Strsql += "from TblProductosTercero" + Environment.NewLine;
            Strsql += "where StrTercero = '" + PstrTercero + "'" + Environment.NewLine;
            Strsql += "And StrProducto = '" + PstrProducto + "'" + Environment.NewLine;
            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public decimal ValidaTerceroPuntoVenta(string PTercero, decimal Cupo)
        {
            try
            {

                Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(autenticacion);
                int cartera_vencida = _ctrl_funcionesBDErp.ValidaTerceroCarteraVencida(PTercero, true);

                if (cartera_vencida == 1)
                {
                    return 0;
                }

                decimal cupo_cartera = _ctrl_funcionesBDErp.ValidaTerceroCupoPuntoVenta(PTercero, Cupo);

                if (cupo_cartera <= 0)
                {
                    return 0;
                }
                else
                {
                    return cupo_cartera;
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        //public bool CreaDetalleDocumentos(string PTransaccion, long PDocumento, string PProducto, string PStrUnidad, string PLote, string PTalla, string PColor, string PstrDocRefD, string PstrTercero1, decimal PintCantidad, double PintCantidadInv, double PintPrecio1, decimal PstrSerie, decimal PstrSerie1, decimal PstrSerie2, decimal PstrSerie3, decimal PintFactor, DateTime PDatFecha1, DateTime PDatFecha2, string PstrBodega, bool PDescuentoTercero, double PDescuentoU, double PPorDescuento, string PStrDependencia, string PVendedor, string PSucursal, string PCCosto, string PSubCCosto, byte PTipo, double PintValorCosto, string PDescripcion1, bool PActualizaPrecio0, byte PMensaje, ref string PmensajeRet, bool PPedido = false, bool PGratis = false, double PValorBaseImpuesto = 0, double IntValRteFuente = 0, string StrUbicacion = "0", bool ConvierteFE = false, double PintValorMoneda = 1, bool SoloRecalcula = false, string IdSeguridadDet = null, double ValorTotal = 0, double ValorImpuesto2 = 0, short IvaIncluidoDoc = 0)
        //{
        //	string Strsql;
        //	double MIntIva;
        //	double MIntImpuesto1A;
        //	double MIntImpuesto2A;
        //	double MintVrTotal;
        //	// Dim mstrUnidad1 As String
        //	decimal PintSaldo;
        //	int ControlExistencias = 0;
        //	double MintPorDescuento;
        //	double MintValDescuento;
        //	short DecimalesDetTr;
        //	double PintVUSaldoF;
        //	TblTransacciones TransaccionG;
        //	string PstrTerceroDocumento = "";
        //	double RestaValor;
        //	decimal IntFactorW = 1;
        //	decimal IntCantidadw;
        //	int IntBaseAjuste = 10;
        //	decimal IntVrSubTotal;
        //	decimal VrIvaC;
        //	decimal VrImpConsumo;
        //	double VrImpPlastico;

        //	int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
        //	int IdAplicativo = autenticacion.App_Codigo;

        //	TblEmpresas Empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();

        //	int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
        //	int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
        //	short PedidoXTalla = Empresa.IntPedidosXTalla;
        //	short PedidoXColor = Empresa.IntPedidosXColor;
        //	short PedidoXVinculado = Empresa.IntPedidosXVinculado;
        //	short PedidoXBodega = Empresa.IntPedidosXBodega;
        //	short PedidoXSerie = Empresa.IntPedidosXLote;
        //	short SaldoXLote = Empresa.IntInventarioLote;
        //	short SaldoXTalla = Empresa.IntInvTalla;
        //	short SaldoXColor = Empresa.IntInvColor;
        //	DateTime FechaNula = new DateTime(1900, 01, 01);
        //	int IntKardexAutomatico = Empresa.IntKardexAut;

        //	TblAnos Anyo = context.TblAnos.Where(t => t.IntIdAno == autenticacion.App_Parametros.UsuarioAnyo).FirstOrDefault();
        //	decimal ValorUVT = Anyo.IntUvt;
        //	// PintVUSaldoF = PintValorCosto

        //	Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);

        //	// convierte el DataTable al objeto
        //	TransaccionG = context.TblTransacciones.Where(t => t.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && t.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();

        //	DecimalesDetTr = TransaccionG.IntDecimalesDet;

        //	TblDocumentos DocumentoG = context.TblDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion.Equals(PTransaccion) && t.IntDocumento == PDocumento).FirstOrDefault();
        //	PstrTerceroDocumento = DocumentoG.StrTercero;

        //	// 720813-optimizacion
        //	TblProductos ProductoG = context.TblProductos.Where(t => t.StrIdProducto.Equals(PProducto)).FirstOrDefault();

        //	try
        //	{
        //		if (ProductoG.IntVigente == 0)
        //			return false;

        //		if (TransaccionG.IntTipoTransaccion == 20 | TransaccionG.IntTipoTransaccion == 4)
        //		{
        //			ControlExistencias = TransaccionG.IntControlExistencias;
        //			if (ProductoG.IntKardex == 0)
        //				ControlExistencias = 0;
        //		}
        //		// se valida si es pedido
        //		if (PPedido)
        //		{
        //			TblDetalleDocumentos DetalleG = context.TblDetalleDocumentos.Where(t => t.IntEmpresa == EmpresaActual && t.IntTransaccion.Equals(PTransaccion) && t.IntDocumento == PDocumento && t.StrProducto.Equals(PProducto)).FirstOrDefault();

        //			// Se valida si ya se ingreso informacion con las condiciones dadas
        //			if (DetalleG.IntCantidad != 0 & PLote == "0" & PedidoXTalla == 0 & PedidoXColor == 0 & PedidoXVinculado == 0)
        //			{
        //				// Se valida si es el mismo pedido para que reste la cantidad y descargar el restante
        //				if (DetalleG.IntDocRefD.ToString().Equals(PstrDocRefD))
        //				{
        //					// se valida si maneja pedido por serie.
        //					if (PedidoXSerie == 0)
        //						PintCantidad = DetalleG.IntCantidad;
        //				}
        //			}
        //		}

        //		if (TransaccionG.IntManFactor == 1)
        //			PintFactor = 1;


        //		if (TransaccionG.IntNoCantidadFactor == 1)
        //			IntFactorW = 1;
        //		else
        //			IntFactorW = PintFactor;

        //		// [771439] - Si va hacer este calculo no puede ser de produccion porque en PstrSerie se lleva el codigo del producto principal
        //		if (TransaccionG.IntCalculoFactor == 1 & TransaccionG.IntProductoProduccion == 0)
        //		{
        //			// Cambiar por TransaccionG.IntCantidadxFactor
        //			if (TransaccionG.IntCantidadxFactor == 1)
        //				PintFactor = PstrSerie * PstrSerie1 * PstrSerie2 * PstrSerie3;
        //		}

        //		// Se agrega para el calculo de la cantidad cuando se maneja CantidadxFactor
        //		if (TransaccionG.IntCalculoFactor == 1 & TransaccionG.IntCantidadxFactor == 1 & TransaccionG.IntProductoProduccion == 0)
        //		{
        //			PstrSerie = PstrSerie == 0 ? 1 : PstrSerie;
        //			PstrSerie1 = PstrSerie1 == 0 ? 1 : PstrSerie1;
        //			PstrSerie2 = PstrSerie2 == 0 ? 1 : PstrSerie2;
        //			PstrSerie3 = PstrSerie3 == 0 ? 1 : PstrSerie3;

        //			PintCantidad = PstrSerie * PstrSerie1 * PstrSerie2 * PstrSerie3 * PintFactor;
        //		}

        //		if (TransaccionG.IntProductoProduccion == 1)
        //		{
        //			if (TransaccionG.IntNoCantidadFactor == 1)
        //			{
        //				// Valida si se encuentra en la pestaña de producción
        //				// y si los valores de base y cantidad traen valores.
        //				if (DocumentoG.IntBaseP > 0 & DocumentoG.IntCantidadP > 0)
        //					PintFactor = (PintCantidad / DocumentoG.IntBaseP / DocumentoG.IntCantidadP) * 100;
        //				else
        //					PintFactor = 0;
        //			}
        //			else
        //				PintCantidad = (PintFactor / 100) * DocumentoG.IntBaseP * DocumentoG.IntCantidadP;
        //		}


        //		//var SaldoInv = new List<object>();
        //		List<object> SaldoInv = new List<object>();

        //		if (ControlExistencias == 2 & ConvierteFE == false)
        //		{
        //			// Se agrega validacion si la empresa maneja el inventario por lote
        //			// Si estan enviando lote es por que lo asignan al momento de descargar el pedido
        //			if (SaldoXLote == 1 & PLote == "0" & PPedido == true & SaldoXTalla == 0 & SaldoXColor == 0)
        //			{
        //				SaldoInv = context.QrySaldosInvCant.Join(
        //					context.TblLotes,
        //					saldo => new { saldo.StrProducto, saldo.StrLote },
        //					lote => new { lote.StrProducto, lote.StrLote },
        //					(saldo, lote) => new { saldo, lote }
        //				)
        //				.Where(joined =>
        //					joined.saldo.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa &&
        //					joined.saldo.intano == this.autenticacion.App_Parametros.UsuarioAnyo &&
        //					joined.saldo.intperiodo == this.autenticacion.App_Parametros.UsuarioPeriodo &&
        //					joined.saldo.StrProducto.Equals(PProducto) &&
        //					joined.saldo.intBodega.Equals(PstrBodega) &&
        //					joined.saldo.IntCantidadFinal > 0
        //				).ToList();

        //				// Segun opcion ordena los lotes para descargar el proximo a vencer o el primero que se hizo
        //				if (Empresa.IntFechaLote == 1)
        //					SaldoInv.OrderBy(x => x.lote.DatVencimiento);
        //				else
        //					SaldoInv.OrderBy(x => x.lote.DatProduccion);

        //				try
        //				{
        //					PintSaldo = SaldoInv.Sum(x => (x.saldo.IntCantidadFinal.HasValue) ? x.saldo.IntCantidadFinal.Value : 0);
        //				}
        //				catch (Exception exception)
        //				{
        //					PintSaldo = 0;
        //				}
        //			}
        //			else
        //				// PintSaldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PstrBodega, true)
        //				PintSaldo = ctrl_erp.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PstrBodega, StrUbicacion, 1, 1, 1, true);

        //			// No cambia la cantidad cuando se esta recalculando el detalle
        //			if (SoloRecalcula == false)
        //			{
        //				if (PintSaldo >= 0)
        //				{
        //					if (PintCantidad > PintSaldo)
        //						PintCantidad = PintSaldo;
        //				}
        //				else
        //				{
        //					PintCantidad = 0;
        //					PmensajeRet = "Saldo Insuficiente";
        //					return false;

        //				}
        //			}
        //		}
        //		// SE QUITA SEGUN CASO 430736
        //		// If PintPrecio1 = 0 Then
        //		// If PActualizaPrecio0 Then

        //		// PintPrecio1 = Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero1, PProducto, 0, Date.Now)
        //		// End If

        //		// End If

        //		// Si se lleno el datatable es por que maneja lotes y se va empezar a descontar
        //		if (Lector != null & Lector.Rows.Count > 0 & PPedido == true)
        //		{
        //			double cantidad_lote;

        //			// Se asigna la cantidad segun el orden de los lotes
        //			if (PintCantidad >= Lector.Rows(0)("Cantidad"))
        //				cantidad_lote = Lector.Rows(0)("Cantidad");
        //			else
        //				cantidad_lote = PintCantidad;
        //			PintCantidad -= cantidad_lote;
        //			PintCantidadInv = cantidad_lote;

        //			if (TransaccionG.IntNoCantidadFactor == 1)
        //				MintVrTotal = cantidad_lote * PintPrecio1;
        //			else
        //				MintVrTotal = cantidad_lote * PintPrecio1 * PintFactor;



        //			if (TransaccionG.IntManImpuesto1 == 1)
        //			{
        //				MIntImpuesto1A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto1(PProducto, obj_variables_globales);
        //				MIntImpuesto1A = MIntImpuesto1A + (cantidad_lote * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo", obj_variables_globales)) * PintValorMoneda;
        //			}
        //			else
        //				MIntImpuesto1A = 0;
        //			MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr);

        //			// se valida si la transaccion tiene o maneja impuesto saludable
        //			if (TransaccionG.IntManImpuesto2 == 1)
        //				MIntImpuesto2A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto2(PProducto, obj_variables_globales);
        //			else
        //				MIntImpuesto2A = 0;

        //			MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr);

        //			if (SoloRecalcula == false)
        //				IvaIncluidoDoc = TransaccionG.IntIvaIncluido;

        //			Cl_FuncionesDoc.CalculaValorTotalDetalle(IvaIncluidoDoc, TransaccionG, PstrTercero1, PProducto, 0, MIntImpuesto1A, RestaValor, TransaccionG.IntFactorFactor, cantidad_lote, cantidad_lote, PintPrecio1, MintVrTotal, IntFactorW, PintFactor, PStrUnidad, TransaccionG.IntValidaCantidadFactor, TransaccionG.IntDecimalesDet, IntCantidadw, obj_variables_globales);

        //			if (PDescuentoTercero)
        //			{
        //				MintPorDescuento = Cl_FuncionesBD.GetTerceroCampoDouble(PstrTercero1, "IntDescuento", obj_variables_globales);

        //				MintValDescuento = MintVrTotal * MintPorDescuento;
        //			}
        //			else
        //			{
        //				if (PDescuentoU > 0)
        //				{
        //					MintValDescuento = PDescuentoU * cantidad_lote;
        //					if (MintVrTotal == 0)
        //						MintPorDescuento = 0;
        //					else
        //						MintPorDescuento = MintValDescuento / (MintVrTotal);
        //				}
        //				else
        //					MintPorDescuento = PPorDescuento;

        //				// MintValDescuento1 = (PintCantidad * PintPrecio1 * GintFactor) * MintPorDescuento
        //				MintValDescuento = Math.Round(MintVrTotal * MintPorDescuento, DecimalesDetTr);
        //			}

        //			if (Cl_FuncionesBD.GetTransaccionIva(PTransaccion, PstrTercero1, obj_variables_globales) == 1)
        //			{
        //				if (TransaccionG.IntIvaIncluido == 1)
        //					MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1, obj_variables_globales);
        //				else
        //					MIntIva = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoIva(PProducto, PstrTercero1, obj_variables_globales);
        //			}
        //			else
        //				MIntIva = 0;
        //			MIntIva = Math.Round(MIntIva, DecimalesDetTr);



        //			// mstrUnidad1 = Cl_FuncionesBD.GetProductoCampoString(PProducto, "strUnidad")
        //			// MintVrTotal = Round((PintCantidad * PintPrecio * GintFactor), GintDecimalesAdm)

        //			MintVrTotal = Math.Round(MintVrTotal, DecimalesDetTr);

        //			PValorBaseImpuesto = decimal.Round(MintVrTotal, DecimalesDetTr, MidpointRounding.AwayFromZero) - decimal.Round(MintValDescuento, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00M;
        //			// Proceso para el producto que es gratis y no debe sumar a los totales
        //			if (TransaccionG.IntGratis > 0 & PGratis)
        //				MintVrTotal = decimal.Round(0, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00M;

        //			// Se agrega para que calcule el Impuesto al plastico desde el detalle.
        //			if (TransaccionG.IntImpPlastico & ProductoG.IntImpPlastico)
        //				VrImpPlastico = cantidad_lote * ProductoG.IntPeso * 0.00005 * ValorUVT;
        //			else
        //				VrImpPlastico = 0;

        //			Cl_Versiones.EstablecerConfiguracionRegional();

        //			PintVUSaldoF = PintPrecio1;

        //			// Se agrega condición para que no inserte el detalle cuando se este recalculando el detalle por cambio de fila o columna
        //			if (SoloRecalcula == false)
        //			{
        //				Strsql = "SELECT " + EmpresaActual + Constants.vbCrLf;
        //				Strsql += ",'" + PTransaccion + "'" + Constants.vbCrLf;
        //				Strsql += "," + PDocumento + Constants.vbCrLf;
        //				Strsql += ",'" + PProducto + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + Lector.Rows(0)("lote") + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PTalla + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PColor + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PstrBodega + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie1 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie2 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie3 + "'" + Constants.vbCrLf;
        //				Strsql += "," + cantidad_lote + Constants.vbCrLf;
        //				Strsql += "," + PintCantidadInv + Constants.vbCrLf;
        //				Strsql += ",'" + PStrUnidad + "'" + Constants.vbCrLf;
        //				Strsql += "," + PintFactor + Constants.vbCrLf;
        //				Strsql += "," + PintPrecio1 + Constants.vbCrLf;
        //				Strsql += "," + MintVrTotal + Constants.vbCrLf;
        //				Strsql += "," + MintPorDescuento + Constants.vbCrLf;
        //				Strsql += "," + MintValDescuento + Constants.vbCrLf;
        //				Strsql += "," + MIntIva + Constants.vbCrLf;
        //				Strsql += "," + MIntImpuesto1A + Constants.vbCrLf;
        //				Strsql += "," + MIntImpuesto2A + Constants.vbCrLf;
        //				Strsql += "," + PintValorCosto + Constants.vbCrLf;
        //				Strsql += "," + PintPrecio1 + Constants.vbCrLf;
        //				Strsql += ",'" + PstrDocRefD + "' " + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + PintVUSaldoF + Constants.vbCrLf;
        //				if (PDatFecha1 == FechaNula)
        //					Strsql += ",Null" + Constants.vbCrLf;
        //				else
        //					Strsql += ",'" + PDatFecha1 + "'" + Constants.vbCrLf;
        //				if (PDatFecha2 == FechaNula)
        //					Strsql += ",Null" + Constants.vbCrLf;
        //				else
        //					Strsql += ",'" + PDatFecha2 + "'" + Constants.vbCrLf;

        //				// Strsql += ",'" & PDatFecha1 & "'" & vbCrLf
        //				// Strsql += ",'" & PDatFecha2 & "'" & vbCrLf
        //				Strsql += ",'" + PSucursal + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PCCosto + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PSubCCosto + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PDescripcion1 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrTercero1 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PStrDependencia + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PVendedor + "'" + Constants.vbCrLf;
        //				Strsql += "," + PTipo + Constants.vbCrLf;
        //				Strsql += ",'" + PGratis + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PValorBaseImpuesto + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + Lector.Rows(0)("Ubicacion") + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + VrImpPlastico + "'" + Constants.vbCrLf;

        //				bool respuesta;

        //				if ((IdAplicativo >= 23 & IdAplicativo < 30) & (IdSeguridadDet != "" | IdSeguridadDet != null))
        //				{
        //					Strsql += ",'" + IdSeguridadDet + "'" + Constants.vbCrLf;
        //					respuesta = Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales, IdSeguridadDet);
        //				}
        //				else
        //					respuesta = Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales);

        //				// Se valida si con lo que se ingreso ya termina segun lo pedido
        //				if (PintCantidad != 0 & respuesta == true)
        //					return true;
        //				else
        //					return false;
        //			}
        //		}
        //		else
        //		{
        //			if (TransaccionG.IntNoCantidadFactor == 1)
        //				MintVrTotal = PintCantidad * PintPrecio1;
        //			else
        //				MintVrTotal = PintCantidad * PintPrecio1 * PintFactor;

        //			if (Cl_FuncionesDoc.ValidaDescuentoMaximo(TransaccionG.IntValidaPorDescuento, PPorDescuento, PstrTercero1, ProductoG.StrIdProducto, PLote, TransaccionG.IntIdTransaccion, obj_variables_globales) == false)
        //			{
        //				// ojo Prueba
        //				// ValidaCampos(PDgrDetalle, PTransaccion, GStrTercero, GStrBodega, GDatFecha, "PDes", 0, "", IntPorDescuento, True, False, True, MBytManejaEnsamble, GBolIvaIncluido, GbytValidaDescuento, GBytMensajeMaximo, GBytMensajeMinimo, GintCapturaTotal, GIntPorDescuento, GintDescuentoCompuesto, MintTipoTransaccion, MintControlExistencias, IntValorUnitarioTr, MbytIncrementaSerie, MintValidaCantidad, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, AsignaFactor, PBytControlFechaLote, PBytAsumeCantidadUno)
        //				StrMensajeDescuento = "El descuento para el producto: " + ProductoG.StrIdProducto + " supero el Descuento Máximo permitido.";
        //				PPorDescuento = Cl_FuncionesDoc.DescuentoMaximo(PstrTercero1, ProductoG.StrIdProducto, obj_variables_globales);
        //			}
        //			else
        //				StrMensajeDescuento = "";

        //			if (TransaccionG.IntCapturaTotal == 1)
        //			{
        //				try
        //				{
        //					if (SoloRecalcula)
        //						MintVrTotal = ValorTotal;

        //					if (PintCantidad != 0)
        //						PintPrecio1 = MintVrTotal / PintCantidad;
        //					else
        //						PintPrecio1 = 0;
        //				}


        //				catch (Exception ex)
        //				{
        //					PintPrecio1 = 0;
        //				}
        //			}
        //			else if (TransaccionG.IntNoCantidadFactor == 1)
        //			{
        //				IntFactorW = 1;
        //				try
        //				{
        //					IntCantidadw = PstrSerie * PstrSerie1 * PstrSerie2 * PstrSerie3;
        //				}
        //				catch (Exception ex)
        //				{
        //					IntCantidadw = IntFactorW;
        //				}
        //			}
        //			else
        //			{
        //				IntFactorW = PintFactor;
        //				// Para que el total del documento sea por la cantidad del documento cuando se tiene marcado IntCantidadxfactor
        //				if (PintFactor != 0)
        //					IntCantidadw = PintCantidad / PintFactor;
        //			}

        //			// Se agrega para calculo correcto del Impuesto 1 y 2 en el detalle del documento
        //			// se valida que el documento no sea una compra electronica para que recalcule
        //			if (TransaccionG.IntTipoDocumentoElectronico != 6)
        //			{
        //				if (TransaccionG.IntManImpuesto1 == 1 & ProductoG.IntAIU != 5)
        //				{
        //					try
        //					{
        //						VrImpConsumo = ProductoG.IntImpConsumo * PintCantidad;
        //					}
        //					catch (Exception ex)
        //					{
        //						VrImpConsumo = Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "IntImpConsumo", obj_variables_globales) * PintCantidad;
        //					}
        //				}
        //				else
        //					VrImpConsumo = 0;

        //				if (TransaccionG.IntManImpuesto2 == 1 & ProductoG.IntAIU == 5)
        //				{
        //					try
        //					{
        //						VrImpConsumo = ProductoG.IntImpConsumo * PintCantidad;
        //					}
        //					catch (Exception ex)
        //					{
        //						VrImpConsumo = Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "IntImpConsumo", obj_variables_globales) * PintCantidad;
        //					}
        //				}
        //				MIntImpuesto1A = VrImpConsumo;

        //				if (SoloRecalcula == false)
        //					IvaIncluidoDoc = TransaccionG.IntIvaIncluido;

        //				CalculaValorTotalDetalle(IvaIncluidoDoc, TransaccionG, PstrTerceroDocumento, PProducto, 0, MIntImpuesto1A, RestaValor, TransaccionG.IntFactorFactor, PintCantidadInv, PintCantidad, PintPrecio1, MintVrTotal, IntFactorW, PintFactor, PStrUnidad, TransaccionG.IntValidaCantidadFactor, TransaccionG.IntDecimalesDet, IntCantidadw, obj_variables_globales);

        //				if (PDescuentoTercero)
        //					MintPorDescuento = Cl_FuncionesBD.GetTerceroCampoDouble(PstrTercero1, "IntDescuento", obj_variables_globales);
        //				else
        //					MintPorDescuento = PPorDescuento;
        //				if (PintCantidad != 0)
        //					MintValDescuento = GetVrDescuento((MintVrTotal / PintCantidad), PintCantidad, PstrTercero1, DocumentoG.IntVinculado, PProducto, PTransaccion, DocumentoG.IntPorDescuento, MintPorDescuento, obj_variables_globales);
        //				else
        //					MintValDescuento = 0;

        //				// Se calcula el descuento
        //				// [771399] Cuando se esta insertando un registro y este trae un valor de descuento, se asigna ese valor y no se calcula.
        //				if (SoloRecalcula == false & PDescuentoU > 0)
        //				{
        //					MintValDescuento = PDescuentoU;
        //					if (PPorDescuento == 0)
        //						MintPorDescuento = MintValDescuento / (MintVrTotal);
        //				}
        //				else
        //					MintValDescuento = MintVrTotal * MintPorDescuento;

        //				MintValDescuento = Math.Round(MintValDescuento, DecimalesDetTr);

        //				MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr);

        //				if (Cl_FuncionesBD.GetTransaccionIva(PTransaccion, PstrTerceroDocumento, obj_variables_globales) == 1)
        //					MIntIva = calcularValorIva(TransaccionG, PstrTercero1, ProductoG.StrIdProducto, (MintVrTotal - MintValDescuento), obj_variables_globales);
        //				else
        //					MIntIva = 0;
        //				MIntIva = Math.Round(MIntIva, DecimalesDetTr);
        //			}


        //			// If TransaccionG.IntManImpuesto1 = 1 Then
        //			// MIntImpuesto1A = (MintVrTotal - MintValDescuento) * Cl_FuncionesBD.ProductoImpuesto1(PProducto)
        //			// MIntImpuesto1A = MIntImpuesto1A + (PintCantidad * Cl_FuncionesBD.GetProductoCampoDouble(PProducto, "intimpConsumo"))
        //			// Else
        //			// MIntImpuesto1A = 0
        //			// End If
        //			// MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr)

        //			// mstrUnidad1 = Cl_FuncionesBD.GetProductoCampoString(PProducto, "strUnidad")
        //			// MintVrTotal = Round((PintCantidad * PintPrecio * GintFactor), GintDecimalesAdm)


        //			MintVrTotal = Math.Round(MintVrTotal, DecimalesDetTr);

        //			PValorBaseImpuesto = decimal.Round(MintVrTotal, DecimalesDetTr, MidpointRounding.AwayFromZero) - decimal.Round(MintValDescuento, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00M;

        //			PintVUSaldoF = PintPrecio1;

        //			// [732524] - Si es un producto gratis no debe calcular retencion.
        //			if (PGratis == false)
        //				IntValRteFuente = Cl_FuncionesBD.RetencionProducto(PProducto, PstrTercero1, obj_variables_globales) * (MintVrTotal - MintValDescuento);

        //			// Se agrega para calculo del costo desde el detalle
        //			if (IntKardexAutomatico == 1)
        //			{
        //				// se valida el tipo costeo de la transaccion
        //				switch (TransaccionG.IntTipoCosteo)
        //				{
        //					case 3:
        //						{
        //							if (PGratis)
        //								PintValorCosto = 0;
        //							else if (PintValorCosto == 0)
        //								PintValorCosto = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PstrBodega, PTransaccion, false, obj_variables_globales) * PintCantidad;
        //							break;
        //						}

        //					case 4:
        //						{
        //							try
        //							{
        //								PintValorCosto = Cl_FuncionesBD.GetProductoCostoDocumento(DocumentoG.IntTranAux, DocumentoG.IntDocRef, PProducto, obj_variables_globales) * PintCantidad;
        //							}
        //							catch (Exception ex)
        //							{
        //							}

        //							break;
        //						}

        //					default:
        //						{
        //							PintValorCosto = Cl_FuncionesBD.GetInventarioCosto(PProducto, PLote, PstrBodega, PTransaccion, false, obj_variables_globales) * PintCantidad;
        //							break;
        //						}
        //				}

        //				PintValorCosto = decimal.Round(PintValorCosto, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //			}

        //			// Se agrega para calculo correcto del Impuesto 1 y 2 en el detalle del documento
        //			// se valida que el documento no sea una compra electronica para que no redondee valores
        //			if (TransaccionG.IntTipoDocumentoElectronico != 6)
        //			{

        //				// Se agrega para que calcule el Impuesto al plastico desde el detalle.
        //				if (TransaccionG.IntImpPlastico & ProductoG.IntImpPlastico)
        //					VrImpPlastico = PintCantidad * ProductoG.IntPeso * 0.00005 * ValorUVT;
        //				else
        //					VrImpPlastico = 0;

        //				if (TransaccionG.IntManImpuesto1 == 1 & ProductoG.IntAIU != 5)
        //				{
        //					if (VrImpConsumo == 0)
        //						MIntImpuesto1A = Cl_FuncionesBD.ProductoImpuesto1(PProducto, obj_variables_globales) * (MintVrTotal - MintValDescuento);
        //					else
        //						MIntImpuesto1A = VrImpConsumo;
        //					VrImpConsumo = 0;
        //				}
        //				else if (ProductoG.IntAIU != 5 | MIntImpuesto1A > 0)
        //					MIntImpuesto1A = 0;

        //				MIntImpuesto1A = Math.Round(MIntImpuesto1A, DecimalesDetTr);

        //				MIntImpuesto2A = ValorImpuesto2;
        //				if (TransaccionG.IntManImpuesto2 == 1 & ProductoG.IntAIU != 5 & (TransaccionG.IntCxP == 0 | Cl_FuncionesBD.GetTerceroCampoByte(DocumentoG.StrTercero, "IntImpuestoSaludable", obj_variables_globales)))
        //				{
        //					if (VrImpConsumo == 0)
        //						MIntImpuesto2A = Cl_FuncionesBD.ProductoImpuesto2(PProducto, obj_variables_globales) * (MintVrTotal - MintValDescuento);
        //					else
        //						MIntImpuesto2A = VrImpConsumo;
        //				}
        //				else if (ProductoG.IntAIU == 5 & (TransaccionG.IntCxP == 0 | Cl_FuncionesBD.GetTerceroCampoByte(DocumentoG.StrTercero, "IntImpuestoSaludable", obj_variables_globales)))
        //					MIntImpuesto2A = VrImpConsumo;

        //				MIntImpuesto2A = Math.Round(MIntImpuesto2A, DecimalesDetTr);

        //				if (TransaccionG.IntAjuste == 1 & MIntIva > 0)
        //				{
        //					if (TransaccionG.IntTipoDocumentoElectronico == 0)
        //					{
        //						IntBaseAjuste = 10;
        //						IntVrSubTotal = MintVrTotal - MintValDescuento + MIntIva;
        //						VrIvaC = IntVrSubTotal % IntBaseAjuste;
        //						if (IntVrSubTotal / (double)IntBaseAjuste != Conversion.Int(IntVrSubTotal / (double)IntBaseAjuste))
        //							MIntIva = (decimal.Round(IntVrSubTotal / (double)IntBaseAjuste, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) * IntBaseAjuste) - (MintVrTotal - MintValDescuento);
        //					}
        //				}

        //				if (PValorBaseImpuesto == 0 | TransaccionG.IntBaseImptoDet == 0)
        //					PValorBaseImpuesto = decimal.Round(MintVrTotal, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) - decimal.Round(MintValDescuento, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00M;

        //				// Proceso para el producto que es gratis y no debe sumar a los totales
        //				if (TransaccionG.IntGratis > 0 & PGratis)
        //					MintVrTotal = decimal.Round(0, DecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00M;

        //				MintValDescuento = decimal.Round(MintValDescuento, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //				MIntIva = decimal.Round(MIntIva, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //				MIntImpuesto1A = decimal.Round(MIntImpuesto1A, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //				MIntImpuesto2A = decimal.Round(MIntImpuesto2A, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //				MintVrTotal = decimal.Round(MintVrTotal, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //			}

        //			if (TransaccionG.IntTipoDocumentoElectronico == 6)
        //			{
        //				MintPorDescuento = PPorDescuento;
        //				MintValDescuento = PDescuentoU;
        //			}

        //			// Se agrega condición para que no inserte el detalle cuando se este recalculando el detalle por cambio de fila o columna
        //			if (SoloRecalcula == false)
        //			{
        //				Strsql = "SELECT " + EmpresaActual + Constants.vbCrLf;
        //				Strsql += ",'" + PTransaccion + "'" + Constants.vbCrLf;
        //				Strsql += "," + PDocumento + Constants.vbCrLf;
        //				Strsql += ",'" + PProducto + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PLote + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PTalla + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PColor + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PstrBodega + "' " + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie1 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie2 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrSerie3 + "'" + Constants.vbCrLf;
        //				Strsql += "," + PintCantidad + Constants.vbCrLf;
        //				Strsql += "," + PintCantidadInv + Constants.vbCrLf;
        //				Strsql += ",'" + PStrUnidad + "'" + Constants.vbCrLf;
        //				Strsql += "," + PintFactor + Constants.vbCrLf;
        //				Strsql += "," + PintPrecio1 + Constants.vbCrLf;
        //				Strsql += "," + MintVrTotal + Constants.vbCrLf;
        //				Strsql += "," + MintPorDescuento + Constants.vbCrLf;
        //				Strsql += "," + MintValDescuento + Constants.vbCrLf;
        //				Strsql += "," + MIntIva + Constants.vbCrLf;
        //				Strsql += "," + MIntImpuesto1A + Constants.vbCrLf;
        //				Strsql += "," + MIntImpuesto2A + Constants.vbCrLf;
        //				Strsql += "," + PintValorCosto + Constants.vbCrLf;
        //				Strsql += "," + PintPrecio1 + Constants.vbCrLf;
        //				Strsql += ",'" + PstrDocRefD + "' " + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + IntValRteFuente + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + 0 + Constants.vbCrLf;
        //				Strsql += "," + PintVUSaldoF + Constants.vbCrLf;
        //				if (PDatFecha1 == FechaNula)
        //					Strsql += ",Null" + Constants.vbCrLf;
        //				else
        //					Strsql += ",'" + PDatFecha1.ToString(Fecha.formato_fecha_hginet) + "'" + Constants.vbCrLf;
        //				if (PDatFecha2 == FechaNula)
        //					Strsql += ",Null" + Constants.vbCrLf;
        //				else
        //					Strsql += ",'" + PDatFecha2.ToString(Fecha.formato_fecha_hginet) + "'" + Constants.vbCrLf;

        //				// Strsql += ",'" & PDatFecha1 & "'" & vbCrLf
        //				// Strsql += ",'" & PDatFecha2 & "'" & vbCrLf
        //				Strsql += ",'" + PSucursal + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PCCosto + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PSubCCosto + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PDescripcion1 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PstrTercero1 + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PStrDependencia + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + PVendedor + "'" + Constants.vbCrLf;
        //				Strsql += "," + PTipo + Constants.vbCrLf;
        //				Strsql += ",'" + PGratis + "'" + Constants.vbCrLf;
        //				Strsql += "," + PValorBaseImpuesto + Constants.vbCrLf;
        //				Strsql += ",'" + StrUbicacion + "'" + Constants.vbCrLf;
        //				Strsql += ",'" + VrImpPlastico + "'" + Constants.vbCrLf;
        //				// si es pedido retorna siempre falso para el manejo de insercion  de lotes
        //				if (PPedido)
        //				{
        //					if ((IdAplicativo >= 23 & IdAplicativo < 30) & (IdSeguridadDet != "" | IdSeguridadDet != null))
        //					{
        //						Strsql += ",'" + IdSeguridadDet + "'" + Constants.vbCrLf;
        //						Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales, IdSeguridadDet);
        //					}
        //					else
        //						Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales);
        //					return false;
        //				}
        //				else if ((IdAplicativo >= 23 & IdAplicativo < 30) & (IdSeguridadDet != "" | IdSeguridadDet != null))
        //				{
        //					Strsql += ",'" + IdSeguridadDet + "'" + Constants.vbCrLf;
        //					Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales, IdSeguridadDet);
        //				}
        //				else
        //					return Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, PMensaje, PmensajeRet, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, obj_variables_globales);
        //			}
        //		}

        //		// Se agrega para actualizar los valores en la grid 
        //		if (!IsNothing(PDgrDetalle))
        //		{
        //			{
        //				var withBlock = PDgrDetalle.GridView1;

        //				// se valida que el documento no sea una compra electronica para que recalcule
        //				if (TransaccionG.IntTipoDocumentoElectronico != 6)
        //				{
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "Cantidad", PintCantidad);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "CantidadInv", PintCantidadInv);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrUnitario", PintPrecio1);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "Valor", MintVrTotal);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrIva", MIntIva);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrImpuesto1", MIntImpuesto1A);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrImpuesto2", MIntImpuesto2A);
        //					withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "ImptoPlastico", VrImpPlastico);
        //				}
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "Factor", PintFactor);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrCosto", PintValorCosto);
        //				// PDgrDetalle.SetVrDefectoGrid("VrCosto", IntVrCosto, False, True)
        //				IntValRteFuente = decimal.Round(IntValRteFuente, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "PDes", MintPorDescuento);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrDes", MintValDescuento);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "ReteFte", IntValRteFuente);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "VrBaseImpto", PValorBaseImpuesto);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "BienCubierto", PGratis);
        //				withBlock.SetRowCellValue(withBlock.FocusedRowHandle, "Total", (MintVrTotal + MIntIva + MIntImpuesto1A + MIntImpuesto2A) - MintValDescuento);
        //			}
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		// Cl_Funciones.DesplegarError(ex)
        //		// Return False
        //		throw new ApplicationException(ex.Message, ex.InnerException);
        //	}

        //	return true;
        //}


    }
}
