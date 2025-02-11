using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoEquivalente
    {
        public string CodigoProducto { get; set; }
        public string CodigoProductoEquivalente { get; set; }
        public int Proceso { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblProductosEquivalentes">objeto de base de datos</param>
		/// <returns type="ProductoEquivalente">objeto de servicios</returns>
		public ProductoEquivalente Convertir(TblProductosEquivalentes objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblProductosEquivalentes"));

                ProductoEquivalente retorno = new ProductoEquivalente();

                retorno.CodigoProducto = objeto_bd.StrProducto;
                retorno.CodigoProductoEquivalente = objeto_bd.StrEquivalente;
                retorno.Proceso = objeto_bd.IntProceso;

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
        /// <param name="objeto_ws" type="ProductoEquivalente">objeto de servicios</param>
        /// <returns type="TblProductosEquivalentes">objeto de base de datos</returns>
        public TblProductosEquivalentes Convertir(ProductoEquivalente objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ProductoEquivalente"));

                TblProductosEquivalentes retorno = new TblProductosEquivalentes();

                retorno.StrProducto = objeto_ws.CodigoProducto;
                retorno.StrEquivalente = objeto_ws.CodigoProductoEquivalente;
                retorno.IntProceso = objeto_ws.Proceso;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
