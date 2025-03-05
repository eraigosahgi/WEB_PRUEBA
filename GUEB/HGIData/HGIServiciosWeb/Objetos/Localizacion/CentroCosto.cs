using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CentroCosto
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public short Estado { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblCCosto">objeto de base de datos</param>
		/// <returns type="CentroCosto">objeto de servicios</returns>
		public static CentroCosto Convertir(TblCCosto objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblCCosto", "CentroCosto"));

                CentroCosto retorno = new CentroCosto();

                retorno.Codigo = objeto_bd.StrIdCCosto;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Estado = objeto_bd.IntEstado;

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
        /// <param name="objeto_ws" type="CentroCosto">objeto de servicios</param>
        /// <returns type="TblCCosto">objeto de base de datos</returns>
        public TblCCosto Convertir(CentroCosto objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "CentroCosto", "CentroCosto"));

                //objeto_ws.Validar();

                TblCCosto retorno = new TblCCosto();

                retorno.StrIdCCosto = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntEstado = objeto_ws.Estado;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
