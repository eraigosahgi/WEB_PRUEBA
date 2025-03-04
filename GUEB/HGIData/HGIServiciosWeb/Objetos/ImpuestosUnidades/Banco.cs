using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Banco
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CCosto { get; set; }
        public short TipoCuenta { get; set; }
        public string NumCuenta { get; set; }
        public string Entidad { get; set; }
        public int Ach { get; set; }
        public string ComercioId { get; set; }
        public string ComercioClave { get; set; }
        public string ComercioIdRuta { get; set; }
        public int ComercioIdPasarela { get; set; }
        public string CodigoServicio { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_bancos" type="TblBancos">objeto de base de datos</param>
		/// <returns type="Banco">objeto de servicios</returns>
		public static Banco Convertir(TblBancos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblBancos", "Banco"));

                Banco retorno = new Banco();
                retorno.Codigo = objeto_bd.StrIdBanco;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CCosto = objeto_bd.StrCCosto;
                retorno.TipoCuenta = objeto_bd.IntTipoCuenta;
                retorno.NumCuenta = objeto_bd.StrNumCuenta;
                retorno.Entidad = objeto_bd.StrEntidad;
                retorno.Ach = objeto_bd.IntAch;
                retorno.ComercioId = (objeto_bd.StrComercioConfigId != null) ? objeto_bd.StrComercioConfigId : "";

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
        /// <param name="objeto_ws" type="Banco">objeto de servicios</param>
        /// <returns type="TblBancos">objeto de base de datos</returns>
        public TblBancos Convertir(Banco objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "banco"));

                //objeto_ws.Validar();

                TblBancos retorno = new TblBancos();
                retorno.StrIdBanco = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrCCosto = objeto_ws.CCosto;
                retorno.IntTipoCuenta = objeto_ws.TipoCuenta;
                retorno.StrNumCuenta = objeto_ws.NumCuenta;
                retorno.StrEntidad = objeto_ws.Entidad;
                retorno.IntAch = objeto_ws.Ach;
                retorno.StrComercioConfigId = objeto_ws.ComercioId;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
