using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class ContratoTercero
    {
        public string ReferenciaTercero { get; set; }
        public string Codigo { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="referencias" type="TblReferencias">objeto de base de datos</param>
        /// <returns type="Referencia">objeto de servicios</returns>
        public ContratoTercero Convertir(TblReferenciasTercero objeto_bd)
        {
            try
            {

                ContratoTercero retorno = new ContratoTercero();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Contrato", "TblReferenciasTercero"));

                retorno.Codigo = objeto_bd.StrTercero;
                //retorno.Empresa = objeto_bd.IntEmpresa;
                //retorno.Cantidad = objeto_bd.IntCantidad;
                //retorno.Comentario = objeto_bd.StrComentario;
                //retorno.Documento = (objeto_bd.IntDocumento != null) ? objeto_bd.IntDocumento : 0;
                //retorno.FechaFinal = objeto_bd.DatFechaF.Value;
                //retorno.FechaInicial = objeto_bd.DatFechaI;
                //retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.ReferenciaTercero = objeto_bd.StrReferencia;
                //retorno.Renovacion = (objeto_bd.IntRenovacion.HasValue) ? objeto_bd.IntRenovacion.Value : false;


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
        /// <param name="_objeto_serv" type="Referencia">objeto de servicios</param>
        /// <returns type="TblReferencias">objeto de base de datos</returns>
        public TblReferenciasTercero Convertir(ContratoTercero objeto_ws)
        {
            try
            {
                TblReferenciasTercero retorno = new TblReferenciasTercero();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Contrato"));


                retorno.StrTercero = objeto_ws.Codigo;
                //retorno.IntEmpresa = objeto_ws.Empresa;
                //retorno.IntCantidad = objeto_ws.Cantidad;
                //retorno.StrComentario = objeto_ws.Comentario;
                //retorno.IntDocumento = objeto_ws.Documento;
                //retorno.DatFechaF = objeto_ws.FechaFinal;
                //retorno.DatFechaI = objeto_ws.FechaInicial;
                //retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.StrReferencia = objeto_ws.ReferenciaTercero;
                //retorno.IntRenovacion = objeto_ws.Renovacion;


                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
