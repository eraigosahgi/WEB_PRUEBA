using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class MaximoMinimo
    {
        public string Producto { get; set; }
        public string Bodega { get; set; }
        public decimal Maximo { get; set; }
        public decimal Minimo { get; set; }
        public string Ubicacion { get; set; }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblMaximoMinimo">objeto de base de datos</param>
		/// <returns type="MaximoMinimo">objeto de servicios</returns>
		public MaximoMinimo Convertir(TblMaximoMinimo objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "MaximoMinimo", "TblMaximoMinimo"));

                MaximoMinimo retorno = new MaximoMinimo();

                retorno.Producto = objeto_bd.StrProducto;
                retorno.Bodega = objeto_bd.IntBodega;
                retorno.Maximo = objeto_bd.IntMaximo;
                retorno.Minimo = objeto_bd.IntMinimo;
                retorno.Ubicacion = objeto_bd.StrUbicacion;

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
        /// <param name="objeto_ws" type="MaximoMinimo">objeto de servicios</param>
        /// <returns type="TblMaximoMinimo">objeto de base de datos</returns>
        public TblMaximoMinimo Convertir(MaximoMinimo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "MaximoMinimo", "MaximoMinimo"));

                //objeto_ws.Validar();

                TblMaximoMinimo retorno = new TblMaximoMinimo();

                retorno.StrProducto = objeto_ws.Producto;
                retorno.IntBodega = objeto_ws.Bodega;
                retorno.IntMaximo = objeto_ws.Maximo;
                retorno.IntMinimo = objeto_ws.Minimo;
                retorno.StrUbicacion = objeto_ws.Ubicacion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
