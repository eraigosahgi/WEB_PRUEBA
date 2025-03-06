using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Clase
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CodigoConcepto { get; set; }
        public string CodigoBanco { get; set; }
        public string CodigoBancoTarjetaCredito { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblClases">objeto de base de datos</param>
		/// <returns type="Clase">objeto de servicios</returns>
		public static Clase Convertir(TblClases objeto_bd)
        {
            try
            {
                Clase retorno = new Clase();

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblClases", "Clase"));

                retorno.Codigo = objeto_bd.StrIdClase;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoConcepto = objeto_bd.StrConcepto;
                retorno.CodigoBanco = objeto_bd.StrIdBanco;
                retorno.CodigoBancoTarjetaCredito = objeto_bd.StrIdBancoTCredito;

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
        /// <param name="objeto_ws" type="Clase">objeto de servicios</param>
        /// <returns type="TblClases">objeto de base de datos</returns>
        public TblClases Convertir(Clase objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Clase", "Clase"));

                //objeto_ws.Validar();

                TblClases retorno = new TblClases();
                retorno.StrIdClase = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrConcepto = objeto_ws.CodigoConcepto;
                retorno.StrIdBanco = objeto_ws.CodigoBanco;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
