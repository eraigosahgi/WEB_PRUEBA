using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TarifaCREE
    {
        public int IdTarifaCREE { get; set; }
        public string Descripcion { get; set; }
        public System.Nullable<decimal> PorcentajeTarifa { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblTarifasCree">objeto de base de datos</param>
		/// <returns type="TarifaCREEBD">objeto de servicios</returns>
		public TarifaCREE Convertir(TblTarifasCree objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblEmpresas"));

                TarifaCREE retorno = new TarifaCREE();

                retorno.IdTarifaCREE = objeto_bd.IntIdTarifaCree;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.PorcentajeTarifa = objeto_bd.IntPorTar;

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
        /// <param name="objeto_ws" type="TarifaCREE">objeto de servicios</param>
        /// <returns type="TblTarifasCree">objeto de base de datos</returns>
        public TblTarifasCree Convertir(TarifaCREE objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TarifaCREE"));

               // objeto_ws.Validar();

                TblTarifasCree retorno = new TblTarifasCree();

                retorno.IntIdTarifaCree = objeto_ws.IdTarifaCREE;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntPorTar = objeto_ws.PorcentajeTarifa;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
