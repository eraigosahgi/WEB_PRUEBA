using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public  class Presentacion
    {
        public string Producto { get; set; }
        public string Unidad { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio1 { get; set; }
        public decimal Precio2 { get; set; }
        public decimal Precio3 { get; set; }
        public decimal Precio4 { get; set; }
        public decimal Precio5 { get; set; }
        public decimal Precio6 { get; set; }
        public decimal Precio7 { get; set; }
        public decimal Precio8 { get; set; }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto" type="TblProductos">objeto de base de datos</param>
		/// <returns type="Producto">objeto de servicios</returns>
		public Presentacion Convertir(TblPresentacion objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblPresentacion", "Presentacion"));

                Presentacion retorno = new Presentacion();

                retorno.Producto = objeto_bd.StrProducto;
                retorno.Unidad = objeto_bd.StrUnidad;
                retorno.Cantidad = objeto_bd.IntCantidad;
                retorno.Precio1 = objeto_bd.IntPrecio1;
                retorno.Precio2 = objeto_bd.IntPrecio2;
                retorno.Precio3 = objeto_bd.IntPrecio3;
                retorno.Precio4 = objeto_bd.IntPrecio4;
                retorno.Precio5 = objeto_bd.IntPrecio5;
                retorno.Precio6 = objeto_bd.IntPrecio6;
                retorno.Precio7 = objeto_bd.IntPrecio7;
                retorno.Precio8 = objeto_bd.IntPrecio8;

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
        /// <param name="objeto_ws" type="Producto">objeto de servicios</param>
        /// <returns type="TblProductos">objeto de base de datos</returns>
        public TblPresentacion Convertir(Presentacion objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Presentaciones", "Presentaciones"));

                TblPresentacion retorno = new TblPresentacion();
                retorno.StrProducto = objeto_ws.Producto;
                retorno.StrUnidad = objeto_ws.Unidad;
                objeto_ws.Cantidad = objeto_ws.Cantidad;
                objeto_ws.Precio1 = objeto_ws.Precio1;
                objeto_ws.Precio2 = objeto_ws.Precio2;
                objeto_ws.Precio3 = objeto_ws.Precio3;
                objeto_ws.Precio4 = objeto_ws.Precio4;
                objeto_ws.Precio5 = objeto_ws.Precio5;
                objeto_ws.Precio6 = objeto_ws.Precio6;
                objeto_ws.Precio7 = objeto_ws.Precio7;
                objeto_ws.Precio8 = objeto_ws.Precio8;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
