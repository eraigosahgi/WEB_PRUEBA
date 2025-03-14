using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroProducto
    {
        public string Tercero { get; set; }
        public string CodigoLinea { get; set; }
        public string CodigoGrupo { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoVinculado { get; set; }
        public Decimal Precio { get; set; }
        public int ListaPrecio { get; set; }
        public Decimal Descuento { get; set; }
        public string CodigoMoneda { get; set; }
        public string RefTercero { get; set; }
        public int Orden { get; set; }
        public Error Error { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblProductosTercero">objeto de base de datos</param>
        /// <returns type="TerceroProducto">objeto de servicios</returns>
        public static TerceroProducto Convertir(TblProductosTercero objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TerceroProducto"));

                TerceroProducto retorno = new TerceroProducto();
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.CodigoGrupo = objeto_bd.StrGrupo;
                retorno.CodigoProducto = objeto_bd.StrProducto;
                retorno.CodigoVinculado = objeto_bd.StrVinculado;
                retorno.Precio = (objeto_bd.IntPrecio.HasValue) ? (objeto_bd.IntPrecio.Value) : 0;
                retorno.ListaPrecio = (objeto_bd.IntLista.HasValue) ? (objeto_bd.IntLista.Value) : 0;
                retorno.Descuento = (objeto_bd.IntDescuento.HasValue) ? (objeto_bd.IntDescuento.Value) : 0;
                retorno.CodigoMoneda = objeto_bd.StrMoneda;
                retorno.Orden = objeto_bd.IntOrden;
                retorno.RefTercero = objeto_bd.StrRefTercero;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="dato" type="TerceroProducto">objeto de servicios</param>
        /// <returns type="TblProductosTercero">objeto de base de datos</returns>
        public TblProductosTercero Convertir(TerceroProducto objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TerceroProducto"));

                TblProductosTercero retorno = new TblProductosTercero();
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.StrLinea = objeto_ws.CodigoLinea;
                retorno.StrGrupo = objeto_ws.CodigoGrupo;
                retorno.StrProducto = objeto_ws.CodigoProducto;
                retorno.StrVinculado = objeto_ws.CodigoVinculado;
                retorno.IntPrecio = objeto_ws.Precio;
                retorno.IntLista = objeto_ws.ListaPrecio;
                retorno.IntDescuento = objeto_ws.Descuento;
                retorno.StrMoneda = objeto_ws.CodigoMoneda;
                retorno.IntOrden = objeto_ws.Orden;
                retorno.StrRefTercero = objeto_ws.RefTercero;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
