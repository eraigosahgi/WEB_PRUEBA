using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ConceptoPago
    {
        public string IdConcepto { get; set; }
        public string Descripcion { get; set; }
        public short TipoConcepto { get; set; }
        public string CuentaNIIF { get; set; }
        public string CuentaPCGA { get; set; }
        public int Operacion { get; set; }
        public short Cartera { get; set; }
        public int Comision { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de base de datos</param>
        /// <returns></returns>
        public static ConceptoPago Convertir(TblConceptosPago objeto_bd)
        {
            try
            {
                ConceptoPago retorno = new ConceptoPago();


                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblConceptosPago"));

                retorno.Cartera = (objeto_bd.IntCartera.HasValue) ? objeto_bd.IntCartera.Value : (short)0;
                retorno.Comision = (objeto_bd.IntComision.HasValue) ? objeto_bd.IntComision.Value : (short)0;
                retorno.CuentaNIIF = objeto_bd.StrCuentaNIIF;
                retorno.CuentaPCGA = objeto_bd.StrCuentaPCGA;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.IdConcepto = objeto_bd.StrIdConceptoPago;
                retorno.Operacion = (objeto_bd.IntOperacion.HasValue) ? objeto_bd.IntOperacion.Value : (short)0;
                retorno.TipoConcepto = (objeto_bd.IntTipoConcepto.HasValue) ? objeto_bd.IntTipoConcepto.Value : (short)0;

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
        /// <param name="objeto_bd" type="ConceptoPago">objeto de servicios</param>
        /// <returns type="TblConceptosPago">objeto de base de datos</returns>
        public TblConceptosPago Convertir(ConceptoPago objeto_bd)
        {
            try
            {
                TblConceptosPago retorno = new TblConceptosPago();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "retorno"));

                retorno.IntCartera = objeto_bd.Cartera;
                retorno.IntComision = objeto_bd.Comision;
                retorno.StrCuentaNIIF = objeto_bd.CuentaNIIF;
                retorno.StrCuentaPCGA = objeto_bd.CuentaPCGA;
                retorno.StrDescripcion = objeto_bd.Descripcion;
                retorno.StrIdConceptoPago = objeto_bd.IdConcepto;
                retorno.IntOperacion = objeto_bd.Operacion;
                retorno.IntTipoConcepto = objeto_bd.TipoConcepto;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
