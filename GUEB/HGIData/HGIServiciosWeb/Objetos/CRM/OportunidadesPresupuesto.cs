using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class OportunidadesPresupuesto
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="presupuestos" type="TblOportunidadesPresupuesto">objeto de base de datos</param>
        /// <returns type="OportunidadesPresupuesto">objeto de servicios</returns>
        public OportunidadesPresupuesto Convertir(TblOportunidadesPresupuesto objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblOportunidadesPresupuesto"));

                OportunidadesPresupuesto retorno = new OportunidadesPresupuesto();

                retorno.Codigo = objeto_bd.StrIdOportunidadesPresupuesto;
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
        /// <param name="_objeto_serv" type="OportunidadesPresupuesto">objeto de servicios</param>
        /// <returns type="TblOportunidadesPresupuesto">objeto de base de datos</returns>
        public TblOportunidadesPresupuesto Convertir(OportunidadesPresupuesto objeto_ws)
        {
            try
            {
                TblOportunidadesPresupuesto retorno = new TblOportunidadesPresupuesto();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TblOportunidadesPresupuesto"));
              
                retorno.StrIdOportunidadesPresupuesto = objeto_ws.Codigo;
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
