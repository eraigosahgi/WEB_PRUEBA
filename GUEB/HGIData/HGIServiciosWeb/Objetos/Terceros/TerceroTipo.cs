using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class TerceroTipo
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public System.Nullable<short> ListaPrecio { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblTiposTercero">objeto de base de datos</param>
		/// <returns type="TerceroTipo">objeto de servicios</returns>
		public TerceroTipo Convertir(TblTiposTercero objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TerceroTipo"));

                TerceroTipo retorno = new TerceroTipo();
                retorno.Codigo = objeto_bd.IntIdTipoTercero;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.ListaPrecio = objeto_bd.IntPrecio;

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
        /// <param name="objeto_ws" type="TerceroTipo">objeto de servicios</param>
        /// <returns type="TblTiposTercero">objeto de base de datos</returns>
        public TblTiposTercero Convertir(TerceroTipo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TerceroTipo"));

                //objeto_ws.Validar();

                TblTiposTercero retorno = new TblTiposTercero();
                retorno.IntIdTipoTercero = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntPrecio = objeto_ws.ListaPrecio;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
