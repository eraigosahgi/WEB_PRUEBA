using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Iva
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public System.Nullable<decimal> Valor { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_ivas" type="TblUnidades">objeto de base de datos</param>
        /// <returns type="Iva">objeto de servicios</returns>
        public static Iva Convertir(TblIvas objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblIvas", "Iva"));

                Iva retorno = new Iva();
                retorno.Codigo = objeto_bd.IntIdIva;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Valor = objeto_bd.intValor;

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
        /// <param name="iva" type="Iva">objeto de servicios</param>
        /// <returns type="TblIvas">objeto de base de datos</returns>
        public TblIvas Convertir(Iva objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Iva"));

               // objeto_ws.Validar();

                TblIvas retorno = new TblIvas();
                retorno.IntIdIva = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.intValor = Convert.ToDecimal(objeto_ws.Valor);

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
