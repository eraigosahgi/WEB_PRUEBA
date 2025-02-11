using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TarifaImpuesto1
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public System.Nullable<decimal> Valor { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblImpuesto1">objeto de base de datos</param>
		/// <returns type="TarifaImpuesto1">objeto de servicios</returns>
		//public TarifaImpuesto1 Convertir(TblImpuesto1 objeto_bd)
  //      {
            //try
            //{
            //    if (objeto_bd == null)
            //        throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblImpuesto1", "TarifaImpuesto1"));

            //    TarifaImpuesto1 retorno = new TarifaImpuesto1(
            //        objeto_bd.IntIdCodigo,
            //        objeto_bd.StrDescripcion,
            //        objeto_bd.intValor);

                //return retorno;
            //}
            //catch (Exception excepcion)
            //{
            //    throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            //}
        //}

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="TarifaImpuesto1">objeto de servicios</param>
        /// <returns type="TblImpuesto1">objeto de base de datos</returns>
        public TblImpuesto1 Convertir(TarifaImpuesto1 objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TarifaImpuesto1", "TarifaImpuesto1"));

                //objeto_ws.Validar();

                TblImpuesto1 retorno = new TblImpuesto1();
                retorno.IntIdCodigo = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.intValor = objeto_ws.Valor.Value;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
