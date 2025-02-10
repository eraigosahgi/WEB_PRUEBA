using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Causa
    {
        public string CodigoCausa { get; set; }
        public string Descripcion { get; set; }
        public int Tipo { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }


        /// <summary>
		/// convierte un objeto de base de datos a un objeto de servicios.
		/// </summary>
		/// <param name="causas">objeto de base de datos</param>
		/// <returns></returns>
		public Causa Convertir(TblCausas objeto_bd)
        {
            try
            {
                Causa retorno = new Causa();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblCausas"));

                retorno.CodigoCausa = objeto_bd.StrIdCausa;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Tipo = (objeto_bd.IntTipo.HasValue) ? objeto_bd.IntTipo.Value : 0;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;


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
        /// <param name="causas">objeto de base de datos</param>
        /// <returns></returns>
        public TblCausas Convertir(Causa objeto_ws)
        {
            try
            {
                TblCausas retorno = new TblCausas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Causa"));

                retorno.StrIdCausa = objeto_ws.CodigoCausa;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntTipo = objeto_ws.Tipo;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntVisibilidad = objeto_ws.Visibilidad;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
