using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Cuotas
    {
       
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public short Cuota { get; set; }
        public DateTime FechaVence { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Valor { get; set; }
        public decimal Interes { get; set; }
        public decimal Capital { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }



        /// <summary>
        /// Convierte un objeto de base de datos a un objeto de servicio
        /// </summary>
        /// <param name="objeto_bd">cuota</param>
        /// <returns>Objeto de tipo Cuotas</returns>
        public Cuotas Convertir(TblDocumentosCuotas objeto_bd)
        {
            try
            {
                Cuotas retorno = new Cuotas();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Cuotas", "TblDocumentosCuotas"));

                retorno.FechaVence = (objeto_bd.DatVencimiento.HasValue) ? objeto_bd.DatVencimiento.Value : new DateTime(1900, 1, 1);
                retorno.Capital = (objeto_bd.IntCapital.HasValue) ? objeto_bd.IntCapital.Value : 0;
                retorno.Cuota = objeto_bd.IntCuota;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Interes = (objeto_bd.IntInteres.HasValue) ? objeto_bd.IntInteres.Value : 0;
                retorno.Porcentaje = (objeto_bd.IntPorcentaje.HasValue) ? objeto_bd.IntPorcentaje.Value : 0;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                retorno.Valor = (objeto_bd.IntValor.HasValue) ? objeto_bd.IntValor.Value : 0;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                return retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicio a un objeto de base de datos
        /// </summary>
        /// <param name="cuota">cuota</param>
        /// <returns>objeto de tipo TblDocumentosCuotas</returns>
        public  TblDocumentosCuotas Convertir(Cuotas objeto_ws)
        {
            try
            {
                TblDocumentosCuotas retorno = new TblDocumentosCuotas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocumentosCuotas", "Cuotas"));

                retorno.DatVencimiento = objeto_ws.FechaVence;
                retorno.IntCapital = objeto_ws.Capital;
                retorno.IntCuota = objeto_ws.Cuota;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntInteres = objeto_ws.Interes;
                retorno.IntPorcentaje = objeto_ws.Porcentaje;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                return retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

       
    }
}

