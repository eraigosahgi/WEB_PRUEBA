using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Concepto
    {
        public string IdConcepto { get; set; }
        public string Descripcion { get; set; }
        public decimal Recargo { get; set; }
        public short TipoConcepto { get; set; }
        public short FormaLiquida { get; set; }
        public int ValorBase { get; set; }
        public decimal Valor { get; set; }
        public string TipoConceptoTexto { get; set; }
        public string FormaLiquidaTexto { get; set; }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblConceptosNom">objeto de base de datos</param>
		/// <returns type="Concepto">objeto de servicios</returns>
		public Concepto Convertir(TblConceptosNom objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblConceptosNom"));

                Concepto retorno = new Concepto();

                retorno.IdConcepto = objeto_bd.StrIdConcepto;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Recargo = objeto_bd.IntRecargo;
                retorno.TipoConcepto = objeto_bd.IntTipoConcepto;
                retorno.FormaLiquida = objeto_bd.IntFormaLiquida;
                retorno.ValorBase = objeto_bd.IntValorBase;
                retorno.Valor = objeto_bd.IntValor;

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
        /// <param name="concepto" type="Concepto">objeto de servicios</param>
        /// <returns type="TblConceptosNom">objeto de base de datos</returns>
        public TblConceptosNom Convertir(Concepto objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Concepto"));

                //objeto_ws.Validar();

                TblConceptosNom retorno = new TblConceptosNom();

                retorno.StrIdConcepto = objeto_ws.IdConcepto;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntRecargo = objeto_ws.Recargo;
                retorno.IntTipoConcepto = objeto_ws.TipoConcepto;
                retorno.IntFormaLiquida = objeto_ws.FormaLiquida;
                retorno.IntValorBase = objeto_ws.ValorBase;
                retorno.IntValor = objeto_ws.Valor;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
