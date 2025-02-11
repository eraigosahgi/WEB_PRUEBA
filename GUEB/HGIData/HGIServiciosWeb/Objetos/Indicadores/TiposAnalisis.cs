using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TiposAnalisis
    {
        public int IdAnalisis { get; set; }
        public string DescripcionAnalisis { get; set; }
        public decimal Ponderacion { get; set; }

        public  TblTiposAnalisis Convertir(TiposAnalisis objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblTiposAnalisis", "TiposAnalisis"));

                TblTiposAnalisis retorno = new TblTiposAnalisis();

                retorno.IntIdTipoAnalisis = objeto_ws.IdAnalisis;
                retorno.StrDescripcion = objeto_ws.DescripcionAnalisis;
                retorno.IntPonderacion = objeto_ws.Ponderacion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// convierte un objeto de base de datos a objeto de servicios.
        /// </summary>
        /// <param name="tipo_analisis">objeto de tipo base de datos</param>
        /// <returns></returns>
        public TiposAnalisis Convertir(TblTiposAnalisis objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TiposAnalisis", "TblTiposAnalisis"));

                TiposAnalisis retorno = new TiposAnalisis();

                retorno.IdAnalisis = objeto_bd.IntIdTipoAnalisis;
                retorno.DescripcionAnalisis = objeto_bd.StrDescripcion;
                retorno.Ponderacion = objeto_bd.IntPonderacion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
