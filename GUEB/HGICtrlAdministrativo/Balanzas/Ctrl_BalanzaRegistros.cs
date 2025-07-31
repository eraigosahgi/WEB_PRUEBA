using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Terceros;
using HGIData.HGIServiciosWeb;
using HGICtrlGeneral.Localizacion;
using HGICtrlAdministrativo.Movimientos;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;
using FworkHgi;
using System.Configuration;
using System.Drawing.Text;

namespace HGICtrlAdministrativo.BalanzaRegistros
{
    public class Ctrl_BalanzaRegistros : BaseObject<TblBalanzaRegistros>
    {
        #region Constructores 
        public Ctrl_BalanzaRegistros(ModeloAutenticacion autenticacion) : base(autenticacion)
        {
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblBalanzaRegistros Insertar(TblBalanzaRegistros objeto)
        {
            TblBalanzaRegistros objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// Inserta los detalles de un ticket de balanza en el documento ERP.
        /// </summary>
        /// <param name="codigoEanDoc"></param>
        /// <param name="bodega"></param>
        /// <param name="transaccion"></param>
        /// <param name="documento"></param>
        /// <param name="tercero"></param>
        /// <param name="vinculado"></param>
        /// <param name="porcDescDoc"></param>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public string InsertarDetalleBalanzaProceso(string codigoEanDoc, string bodega, string transaccion, int documento, string tercero, string vinculado, decimal porcDescDoc, string usuario)
        {

            string mensaje = string.Empty;
            try
            {
                var hoy = DateTime.Today;

                /* 1) ¿Existen registros del ticket hoy?*/
                int registros = context.TblBalanzaRegistros
                                  .Count(r => r.StrEANDoc == codigoEanDoc
                                            && r.IntBodega == bodega
                                            && r.IntFacturado == false
                                            && r.DatFecha == hoy);

                if (registros == 0)
                {
                    throw new ApplicationException("No se encontró ticket registrado");
                }


                /* Verificar si hay productos faltantes */
                var productosFaltantes = (from r in context.TblBalanzaRegistros
                                          where r.StrEANDoc == codigoEanDoc
                                                && r.IntBodega == bodega
                                                && DbFunctions.TruncateTime(r.DatFecha) == hoy.Date  // si solo importa la fecha
                                                && !context.TblProductos.Any(p => p.StrIdProducto == r.StrProducto)
                                          select r.StrProducto)           // solo queremos el código
                                         .ToList();                       // ¡Aquí se ejecuta la consulta!

                /* Si hay productos faltantes, los concatenamos en un mensaje*/
                if (productosFaltantes.Any())
                {
                    mensaje = "Los siguientes productos no están creados en el ERP y se encuentran "
                               + "registrados en el ticket. Favor revisar y realizar las correcciones:\n"
                               + string.Join("\n", productosFaltantes.Select(p => $"• {p}"));

                }


                /* 2) ¿Existen registros del ticket hoy y no facturados? */
                var items =
                    from r in context.TblBalanzaRegistros
                    join p in context.TblProductos
                         on r.StrProducto equals p.StrIdProducto into pj
                    from p in pj.DefaultIfEmpty()
                    where p != null
                       && r.IntBodega == bodega
                       && r.StrEANDoc == codigoEanDoc
                       && DbFunctions.TruncateTime(r.DatFecha) == hoy.Date
                    select new
                    {
                        Producto = r.StrProducto,
                        Unidad = p != null ? p.StrUnidad : "",
                        Cantidad = r.IntCantidad,
                        PrecioBase = p != null ? p.IntPrecio1 : 0,
                        Vendedor = r.StrVendedor,
                        IdSeguridad = r.IdSeguridad
                    };

                int linea = 0;

                Cl_FuncionesBDErp _ctrl_bd = new Cl_FuncionesBDErp(autenticacion);
                Ctrl_Vendedores _ctrlv = new Ctrl_Vendedores(autenticacion);
                Ctrl_DocumentosDetalle _detalleDocumento = new Ctrl_DocumentosDetalle(autenticacion);

                List<Guid> idsSeguridadAFacturar = new List<Guid>();
                /// Asignamos los valores del registro de balanza
                foreach (var it in items)
                {
                    linea++;
                    TblVendedores datos = _ctrlv.Consultar(it.Vendedor);
                    /* Validar vendedor */
                    if (datos == null)
                    {
                        mensaje += ($"  \n\n Vendedor no existe. Verifique.\n\nRegistro: {linea}\nVendedor: {it.Vendedor}\nProducto: {it.Producto}");
                    }
                    else
                    {
                        /// Asignamos el porcentaje de descuento
                        decimal descuento = _ctrl_bd.GetPorcentajeDescuentoAplicar(tercero, vinculado, it.Producto, transaccion, porcDescDoc, 0, bodega);
                        /// Asignamos el precio
                        decimal precio = _ctrl_bd.GetProductoPrecio(bodega, tercero, it.Producto, 0, hoy, vinculado);

                        TblDetalleDocumentos det = new TblDetalleDocumentos();
                        det.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                        det.IntTransaccion = transaccion;
                        det.IntDocumento = documento;
                        det.StrProducto = it.Producto;
                        det.StrUnidad = it.Unidad;
                        det.IntBodega = bodega;
                        det.IntCantidadDoc = it.Cantidad;
                        det.IntCantidad = it.Cantidad;
                        det.IntValorUnitario = precio;
                        det.DatFecha1 = hoy;
                        det.DatFecha2 = hoy;
                        det.StrVendedor = it.Vendedor;
                        det.StrTercero = tercero;
                        det.StrVinculado = vinculado;
                        det.IntPorDescuento = descuento;
                        //det.IntValorTotal = it.Cantidad * precio - descuento;                    
                        _detalleDocumento.Insertar(det, false);

                        TblBalanzaRegistros registro = new TblBalanzaRegistros();

                        // Asignamos los valores del registro de balanza
                        idsSeguridadAFacturar.Add(it.IdSeguridad);

                    }

                }
                //Actualizamos los registros de la balanza que fueron facturados
                context.TblBalanzaRegistros
                              .Where(r => idsSeguridadAFacturar.Contains(r.IdSeguridad))
                               .ToList()
                               .ForEach(r => r.IntFacturado = true);

                context.SaveChanges();

                if (!string.IsNullOrEmpty(mensaje))
                {
                    return mensaje;
                }

                return "OK";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        /// <summary>
        /// Lee el código de barra del ticket, calcula cantidades / descuentos
        /// y crea el renglón en DetalleDocumentos.
        /// </summary>
        public string LeerTicket(string codigo, string transaccion, int documento, string bodega, string tercero, string dependencia, decimal descuentoDoc)
        {
            try
            {

                var hoy = DateTime.Today;

                Cl_FuncionesBDErp _ctrl_bd = new Cl_FuncionesBDErp(autenticacion);

                // -----------------------------------------------------------------
                // 1. Parseo del código de barras: 5 dígitos de producto y 5 de peso
                // -----------------------------------------------------------------
                int codProducto = int.Parse(codigo.Substring(2, 5));   // Mid(3,5)
                int pesoProducto = int.Parse(codigo.Substring(7, 5));   // Mid(8,5)

                // -----------------------------------------------------------------
                // 2. Producto
                // -----------------------------------------------------------------
                var producto = context.TblProductos
                                  .AsNoTracking()
                                  .FirstOrDefault(p => p.StrIdProducto == codProducto.ToString());

                if (producto is null)
                {
                    throw new ApplicationException($"El producto con el código {codProducto} no existe.");
                }

                // -----------------------------------------------------------------
                // 3. ¿La unidad se expresa en kilos? (IntDivideLecturaTicket = 1)
                // -----------------------------------------------------------------
                bool manejaKilos = context.TblUnidades
                                      .Where(u => u.StrIdUnidad == producto.StrUnidad)
                                      .Select(u => u.IntDivideLecturaTicket == 1)
                                      .FirstOrDefault();

                decimal cantidad = manejaKilos
                                  ? pesoProducto / 1000   // gramos → kilos
                                  : pesoProducto;

                // -----------------------------------------------------------------
                // 4. Precio, descuento y existencias
                // -----------------------------------------------------------------
                decimal precio = _ctrl_bd.GetProductoPrecio(bodega, "", codProducto.ToString(), 0, DateTime.Now, "0");

                decimal descuento = _ctrl_bd.GetPorcentajeDescuentoAplicar(tercero, dependencia, codProducto.ToString(), transaccion, descuentoDoc, 0, bodega);

                Ctrl_ProductosPresentacion _ctrlpresentacion = new Ctrl_ProductosPresentacion(autenticacion);
                decimal cantidadInv = cantidad == 0 ? 0 : cantidad * _ctrlpresentacion.GetPresentacionCantidad(codProducto.ToString(), producto.StrUnidad);


                TblDetalleDocumentos det = new TblDetalleDocumentos();
                det.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                det.IntTransaccion = transaccion;
                det.IntDocumento = documento;
                det.StrProducto = codProducto.ToString();
                //det.StrUnidad = it.Unidad;
                det.IntBodega = bodega;
                det.IntCantidadDoc = cantidad;
                det.IntCantidad = cantidad;
                det.IntValorUnitario = precio;
                det.DatFecha1 = hoy;
                det.DatFecha2 = hoy;

                det.StrTercero = tercero;

                det.IntPorDescuento = descuento;
                //det.IntValorTotal = it.Cantidad * precio - descuento;
                Ctrl_DocumentosDetalle _detalleDocumento = new Ctrl_DocumentosDetalle(autenticacion);
                _detalleDocumento.Insertar(det, false);


                return "OK";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #endregion


        #region Consultar
        /// <summary>
        /// obtiene los registros de la balanza para un EANDoc específico.
        /// </summary>
        /// <returns></returns>
        public List<TblBalanzaRegistros> Consultar(string eandoc)
        {
            try
            {
                var datos = (from item in context.TblBalanzaRegistros
                             where item.StrEANDoc.Equals(eandoc)
                             select item).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        ///     
        /// </summary>
        /// <param name="idseguridad"></param>
        /// <returns></returns>
        /// <exception cref="ApplicationException"></exception>
        public TblBalanzaRegistros ConsultarIdSeguridad(Guid idseguridad)
        {
            try
            {

                var datos = (from item in context.TblBalanzaRegistros
                             where item.IdSeguridad.Equals(idseguridad)
                             select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}
