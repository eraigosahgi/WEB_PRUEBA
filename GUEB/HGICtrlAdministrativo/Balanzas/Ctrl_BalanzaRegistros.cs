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

        public string InsertarDetalleBalanzaProceso(string codigoEanDoc, string bodega, string transaccion, int documento, string tercero, string vinculado, decimal porcDescDoc, string usuario)
        {

            string mensaje = string.Empty;
            try
            {
                var hoy = DateTime.Today;

                /* ──────────────────────────────────────────
                   1) ¿Existen registros del ticket hoy?
                   ────────────────────────────────────────── */
                int registros = context.TblBalanzaRegistros
                                  .Count(r => r.StrEANDoc == codigoEanDoc
                                            && r.IntBodega == bodega
                                            && r.DatFecha == hoy);

                if (registros == 0)
                {
                    throw new ApplicationException("No se encontró ticket registrado");
                }

                /* ──────────────────────────────────────────
                   2) Validar productos inexistentes en ERP
                   ────────────────────────────────────────── */
                var productosFaltantes =
                    from r in context.TblBalanzaRegistros
                    where r.StrEANDoc == codigoEanDoc
                          && r.IntBodega == bodega
                          && r.DatFecha == hoy
                          && !context.TblProductos.Any(p => p.StrIdProducto == r.StrProducto)
                    select new { r.StrProducto, r.StrEANDoc };

                if (productosFaltantes.Any())
                {
                    string msg = "Los siguientes productos no están creados en el ERP y se encuentran "
                               + "registrados en el ticket. Favor revisar y realizar las correcciones:\n"
                               + string.Join("\n", productosFaltantes.Select(p => $"• {p.StrProducto}"));

                    throw new ApplicationException(msg);

                }

                /* ──────────────────────────────────────────
                   3) Insertar detalle por cada ítem
                   ────────────────────────────────────────── */
                var items =
                    from r in context.TblBalanzaRegistros
                    join p in context.TblProductos
                         on r.StrProducto equals p.StrIdProducto into pj
                    from p in pj.DefaultIfEmpty()                          // LEFT JOIN
                    where r.IntBodega == bodega
                              && r.StrEANDoc == codigoEanDoc
                              && r.DatFecha == hoy
                    select new
                    {
                        Producto = r.StrProducto,
                        Unidad = p != null ? p.StrUnidad : "",
                        Cantidad = r.IntCantidad,
                        PrecioBase = p != null ? p.IntPrecio1 : 0,
                        Vendedor = r.StrVendedor
                    };

                int linea = 0;

                Ctrl_Vendedores _ctrlv = new Ctrl_Vendedores(autenticacion);
                Ctrl_DocumentosDetalle _detalleDocumento = new Ctrl_DocumentosDetalle(autenticacion);

                foreach (var it in items)
                {
                    linea++;

                    Cl_FuncionesBDErp _ctrl_bd = new Cl_FuncionesBDErp(autenticacion);
                    decimal descuento = _ctrl_bd.GetPorcentajeDescuentoAplicar(tercero, vinculado, it.Producto, transaccion, porcDescDoc, 0, bodega);


                    decimal precio = _ctrl_bd.GetProductoPrecio(bodega, tercero, it.Producto, 0, hoy, vinculado);





                    TblVendedores datos = _ctrlv.Consultar(it.Vendedor);
                    /* Validar vendedor */
                    if (datos == null)
                    {
                        string mensje = ($"Vendedor no existe. Verifique.\n\nRegistro: {linea}\nVendedor: {it.Vendedor}\nProducto: {it.Producto}");


                    }

                    ///* Crear detalle */
                    //FuncionesBD.CreaDetalleDocumentos(
                    //    transaccion, documento,
                    //    it.Producto, it.Unidad,
                    //    "0", "0", "0", "0", "0",
                    //    it.Cantidad, it.Cantidad,
                    //    precio,
                    //    $"{codigoEanDoc}{linea - 1}",  // serie
                    //    "0", "0", codigoEanDoc,
                    //    1, hoy, hoy, bodega,
                    //    0, 0, descuento, "0",
                    //    it.Vendedor, "0", "0", "0",
                    //    0, 0, "", false, 1, "", false);

                    TblDetalleDocumentos det = new TblDetalleDocumentos();
                    det.IntTransaccion = transaccion;
                    det.IntDocumento = documento;   
                    det.StrProducto = it.Producto;
                    det.StrUnidad = it.Unidad;
                    det.IntBodega = bodega;
                    det.StrSerie = $"{codigoEanDoc}{linea - 1}"; // serie
                    det.IntCantidadDoc = it.Cantidad;
                    det.IntCantidad = it.Cantidad;
                    det.IntValorUnitario = precio;                    
                    det.IntDocRefD = 1; // Asignar un valor por defecto, si es necesario
                    det.DatFecha1 = hoy;
                    det.DatFecha2 = hoy;
                    det.StrVendedor = it.Vendedor;
                    det.StrTercero = tercero;
                    det.StrVinculado = vinculado;
                    det.IntValorDescuento = descuento;
                    det.IntValorTotal = it.Cantidad * precio - descuento;
                    det.IntValorIva = 0; // Asignar 0 si no aplica IVA
                    det.IntValorCosto = 0; // Asignar 0 si no aplica costo
                    det.IntFactor = 1; // Asignar un factor por defecto, si es necesario
                    _detalleDocumento.Add(det);


                }

                /* ──────────────────────────────────────────
                   4) Marcar como facturado
                   ────────────────────────────────────────── */
                context.TblBalanzaRegistros
                  .Where(r => r.IntBodega == bodega &&
                              r.StrEANDoc == codigoEanDoc &&
                              r.DatFecha == hoy)
                  .ToList()
                  .ForEach(r => r.IntFacturado = true);

                context.SaveChanges();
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

        #endregion
    }
}
