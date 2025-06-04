using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Tipo
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CodigoConcepto { get; set; }
        public string CodigoConceptoAuxiliar { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblTipos">objeto de base de datos</param>
		/// <returns type="Tipo">objeto de servicios</returns>
		public Tipo Convertir(TblTipos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblTipos", "Tipo"));

                Tipo retorno = new Tipo();
                retorno.Codigo = objeto_bd.StrIdTipo;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoConcepto = objeto_bd.StrConcepto;
                retorno.CodigoConceptoAuxiliar = objeto_bd.StrConceptoAux;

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
        /// <param name="_objeto_serv" type="Tipo">objeto de servicios</param>
        /// <returns type="TblTipos">objeto de base de datos</returns>
        public TblTipos Convertir(Tipo objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Tipo", "Tipo"));

                //objeto_ws.Validar();

                TblTipos retorno = new TblTipos();
                retorno.StrIdTipo = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrConcepto = objeto_ws.CodigoConcepto;
                retorno.StrConceptoAux = objeto_ws.CodigoConceptoAuxiliar;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
