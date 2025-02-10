using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Actividad
    {
        public string CodigoActividad { get; set; }
        public string Descripcion { get; set; }
        public int Tipo { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="Actividad">objeto de base de datos</param>
        /// <returns></returns>
        public  Actividad Convertir(TblActividades objeto_bd)
        {
            try
            {
                Actividad retorno = new Actividad();
                if (objeto_bd == null)
                    return new Actividad();

                retorno.CodigoActividad = objeto_bd.StrIdActividad;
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
        /// <returns type="TblActividades">objeto de base de datos</returns>
        public TblActividades Convertir(Actividad objeto_ws)
        {
            try
            {

                TblActividades retorno = new TblActividades();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Activiades"));

                retorno.StrIdActividad = objeto_ws.CodigoActividad;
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
