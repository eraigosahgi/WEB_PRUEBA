using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class RetencionFuente
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public int Base { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal PorcentajePn { get; set; }
        public int BaseIca { get; set; }
        public decimal PorcentajeIca { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_retencion_fte" type="TblUnidades">objeto de base de datos</param>
		/// <returns type="RetencionFuente">objeto de servicios</returns>
		public static RetencionFuente Convertir(TblRetencionFte objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblRetencionFte", "RetencionFuente"));

                RetencionFuente retorno = new RetencionFuente();
                retorno.Codigo = objeto_bd.IntIdRetencion;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Base = objeto_bd.IntBase;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.PorcentajePn = objeto_bd.IntPorcentajePn;
                retorno.BaseIca = objeto_bd.IntBaseIca;
                retorno.PorcentajeIca = objeto_bd.IntPorcentajeIca;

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
        /// <param name="objeto_ws" type="RetencionFuente">objeto de servicios</param>
        /// <returns type="TblRetencionFte">objeto de base de datos</returns>
        public TblRetencionFte Convertir(RetencionFuente objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "RetencionFuente"));

               // objeto_ws.Validar();

                TblRetencionFte retorno = new TblRetencionFte();
                retorno.IntIdRetencion = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntBase = objeto_ws.Base;
                retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.IntPorcentajePn = objeto_ws.PorcentajePn;
                retorno.IntBaseIca = objeto_ws.BaseIca;
                retorno.IntPorcentajeIca = objeto_ws.PorcentajeIca;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
