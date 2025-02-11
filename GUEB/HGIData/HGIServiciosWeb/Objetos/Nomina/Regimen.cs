using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Regimen
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public short Cesantias { get; set; }
        public short DiasCesantias { get; set; }
        public short PrimaServicios { get; set; }
        public short DiasPrimaServicios { get; set; }
        public short Vacaciones { get; set; }
        public short DiasVacaciones { get; set; }
        public bool SabadosFestivos { get; set; }
        public short PrimaVacaciones { get; set; }
        public short DiasPrimaVacaciones { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblRegimenLab">objeto de base de datos</param>
		/// <returns type="Regimen">objeto de servicios</returns>
		public Regimen Convertir(TblRegimenLab objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblRegimenLab", "Regimen"));

                Regimen retorno = new Regimen();
                retorno.Codigo = objeto_bd.IntIdRegimen;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Cesantias = objeto_bd.IntCesantias;
                retorno.DiasCesantias = objeto_bd.IntDiasCesantias;
                retorno.PrimaServicios = objeto_bd.IntPrimaServicios;
                retorno.DiasPrimaServicios = objeto_bd.IntDiasPrimaServicios;
                retorno.Vacaciones = objeto_bd.IntVacaciones;
                retorno.DiasVacaciones = objeto_bd.IntDiasVacaciones;
                retorno.SabadosFestivos = objeto_bd.BitSabadosFestivos;
                retorno.PrimaVacaciones = objeto_bd.IntPrimaVacaciones;
                retorno.DiasPrimaVacaciones = objeto_bd.IntDiasPrimaVacaciones;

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
        /// <param name="objeto_ws" type="Regimen">objeto de servicios</param>
        /// <returns type="TblRegimenLab">objeto de base de datos</returns>
        public TblRegimenLab Convertir(Regimen objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Regimen", "Regimen"));

                //objeto_ws.Validar();

                TblRegimenLab retorno = new TblRegimenLab();
                retorno.IntIdRegimen = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntCesantias = objeto_ws.Cesantias;
                retorno.IntDiasCesantias = objeto_ws.DiasCesantias;
                retorno.IntPrimaServicios = objeto_ws.PrimaServicios;
                retorno.IntDiasPrimaServicios = objeto_ws.DiasPrimaServicios;
                retorno.IntVacaciones = objeto_ws.Vacaciones;
                retorno.IntDiasVacaciones = objeto_ws.DiasVacaciones;
                retorno.BitSabadosFestivos = objeto_ws.SabadosFestivos;
                retorno.IntPrimaVacaciones = objeto_ws.PrimaVacaciones;
                retorno.IntDiasPrimaVacaciones = objeto_ws.DiasPrimaVacaciones;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
