using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Area
    {
        public string CodigoArea { get; set; }
        public string Descripcion { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFinal { get; set; }
        public int DiasLaborales { get; set; }
        public bool RecordarCita { get; set; }
        public int RecordarCitaAntes { get; set; }
        public bool MostrarFotosAgenda { get; set; }
        public bool CargarFestivos { get; set; }
        //public System.Data.Linq.Binary FotoArea { get; set; }

        /// <summary>
		/// convierte un objeto de base de datos a un objeto de servicios.
		/// </summary>
		/// <param name="objeto_bd">objeto de base de datos</param>
		/// <param name="incluir_foto">incluir foto si/no</param>
		/// <returns></returns>
		public Area Convertir(TblAreas objeto_bd, bool incluir_foto = false)
        {
            try
            {
                Area retorno = new Area();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "Tblobjeto_bd"));

                retorno.CodigoArea = objeto_bd.StrIdArea;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.DiasLaborales = (objeto_bd.IntDiasLaborales.HasValue) ? objeto_bd.IntDiasLaborales.Value : 0;
                retorno.CargarFestivos = (objeto_bd.BitCargarFestivos.HasValue) ? objeto_bd.BitCargarFestivos.Value : false;
                retorno.HoraFinal = (objeto_bd.DatHoraFinal.HasValue) ? objeto_bd.DatHoraFinal.Value : new DateTime(1990, 1, 1, 00, 00, 00);
                retorno.HoraInicio = (objeto_bd.DatHoraInicio.HasValue) ? objeto_bd.DatHoraInicio.Value : new DateTime(1990, 1, 1, 00, 00, 00);
                retorno.RecordarCita = (objeto_bd.BitRecordarCitas.HasValue) ? objeto_bd.BitRecordarCitas.Value : false;
                retorno.MostrarFotosAgenda = (objeto_bd.BitMostrarFotosAgenda.HasValue) ? objeto_bd.BitMostrarFotosAgenda.Value : false;
                retorno.RecordarCitaAntes = (objeto_bd.IntRecordarCitasAntes.HasValue) ? objeto_bd.IntRecordarCitasAntes.Value : 0;
                //if (incluir_foto && retorno.FotoArea != null)
                //    retorno.FotoArea = objeto_bd.FotoArea;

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
        /// <param name="_objeto_serv" type="AreaBD">objeto de servicios</param>
        /// <returns type="TblAreas">objeto de base de datos</returns>
        public TblAreas Convertir(Area objeto_ws, bool incluir_foto = false)
        {
            try
            {
                TblAreas retorno = new TblAreas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Area"));

                retorno.StrIdArea = objeto_ws.CodigoArea;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntDiasLaborales = objeto_ws.DiasLaborales;
                retorno.BitCargarFestivos = objeto_ws.CargarFestivos;
                retorno.DatHoraFinal = objeto_ws.HoraFinal;
                retorno.DatHoraInicio = objeto_ws.HoraInicio;
                retorno.BitMostrarFotosAgenda = objeto_ws.MostrarFotosAgenda;
                retorno.BitRecordarCitas = objeto_ws.RecordarCita;
                retorno.IntRecordarCitasAntes = objeto_ws.RecordarCitaAntes;
                //if (incluir_foto && objeto_ws.FotoArea != null)
                //    retorno.FotoArea = objeto_ws.FotoArea;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
