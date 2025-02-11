using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoCategoria
    {
        public string CodigoProducto { get; set; }
        public string CodigoCategoria { get; set; }
        public System.Nullable<bool> Estado { get; set; }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblProductosXCategoria">objeto de base de datos</param>
		/// <returns type="ProductoCategoria">objeto de servicios</returns>
		public ProductoCategoria Convertir(TblProductosXCategoria objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblProductosXCategoria"));

                ProductoCategoria retorno = new ProductoCategoria();

                retorno.CodigoProducto = objeto_bd.StrProducto;
                retorno.CodigoCategoria = objeto_bd.StrCategoria;
                retorno.Estado = objeto_bd.IntValor;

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
        /// <param name="objeto_ws" type="ProductoCategoria">objeto de servicios</param>
        /// <returns type="TblProductosXCategoria">objeto de base de datos</returns>
        public TblProductosXCategoria Convertir(ProductoCategoria objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ProductoCategoria"));

                TblProductosXCategoria retorno = new TblProductosXCategoria();

                retorno.StrProducto = objeto_ws.CodigoProducto;
                retorno.StrCategoria = objeto_ws.CodigoCategoria;
                retorno.IntValor = objeto_ws.Estado;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
