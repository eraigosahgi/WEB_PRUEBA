using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ValidacionesAplicativo
    {
        public string Nombre { get; set; }
        public Nullable<short> Estado { get; set; }
        public string Ruta { get; set; }
        public string Version { get; set; }
        public short ValAud { get; set; }

        /// <summary>
		/// Convierte un objeto de servicios a objeto de base de datos
		/// </summary>
		/// <param name="ValidacionesAplicativo">objeto de servicios</param>
		/// <returns>objeto de base de datos</returns>
		public ValidacionesAplicativo Convertir(TblRegistro objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "ValidacionesAplicativo", "TblRegistro"));

                ValidacionesAplicativo retorno = new ValidacionesAplicativo();

                retorno.Nombre = objeto_bd.StrNombre;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Ruta = objeto_bd.StrRutaC;
                retorno.Version = objeto_bd.IntVersionBd;
                retorno.ValAud = objeto_bd.IntValAud;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="objeto_ws" type="AreaBD">objeto de servicios</param>
        /// <returns type="TblRegistro">objeto de base de datos</returns>
        public TblRegistro Convertir(ValidacionesAplicativo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "ValidacionesAplicativo"));

                TblRegistro retorno = new TblRegistro();

                retorno.StrNombre = objeto_ws.Nombre;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.StrRutaC = objeto_ws.Ruta;
                retorno.IntVersionBd = objeto_ws.Version;
                retorno.IntValAud = objeto_ws.ValAud;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
