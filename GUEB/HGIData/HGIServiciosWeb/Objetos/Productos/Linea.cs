using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Linea
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public Decimal Porcentaje { get; set; }
        public short VendedorDetalle { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblLineas">objeto de base de datos</param>
        /// <returns type="Linea">objeto de servicios</returns>
        public Linea Convertir(TblLineas objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblLineas", "Línea"));

                Linea retorno = new Linea();
                retorno.Codigo = objeto_bd.StrIdLinea.FormatString();
                retorno.Descripcion = objeto_bd.StrDescripcion.FormatString();

                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.VendedorDetalle = (objeto_bd.IntVendedorDetalle.HasValue) ? (objeto_bd.IntVendedorDetalle.Value) : (short)0;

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
        /// <param name="objeto_ws" type="Linea">objeto de servicios</param>
        /// <returns type="TblLineas">objeto de base de datos</returns>
        public TblLineas Convertir(Linea objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Linea", "Línea"));

                //objeto_ws.Validar();

                TblLineas retorno = new TblLineas();
                retorno.StrIdLinea = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.IntVendedorDetalle = objeto_ws.VendedorDetalle;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
