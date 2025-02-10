using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Diagnostico
    {
        public string CodigoDiagnostico { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="Diagnostico">objeto de base de datos</param>
        /// <returns></returns>
        public Diagnostico Convertir(TblDiagnosticos objeto_bd)
        {
            try
            {
                Diagnostico retorno = new Diagnostico();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblDiagnosticos"));

                retorno.CodigoDiagnostico = objeto_bd.StrIdDiagnostico;
                retorno.Descripcion = objeto_bd.StrDescripcion;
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
        /// <returns type="TblDiagnosticos">objeto de base de datos</returns>
        public TblDiagnosticos Convertir(Diagnostico objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Diagnosticos"));

                TblDiagnosticos retorno = new TblDiagnosticos();

                retorno.StrIdDiagnostico = objeto_ws.CodigoDiagnostico;
                retorno.StrDescripcion = objeto_ws.Descripcion;


                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
