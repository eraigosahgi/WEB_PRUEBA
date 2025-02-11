using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PagoElectronicoDocumentos
    {
        public System.Guid IdRegistro { get; set; }
        public short Empresa { get; set; }
        public int Documento { get; set; }
        public string Transaccion { get; set; }
        public decimal ValorPago { get; set; }
        public string IdBanco { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

        /// Convierte un objeto de servicios a un objeto de base de datos.
		/// </summary>
		/// <param name="detalle_pagoe"></param>
		/// <returns></returns>
		public TblDetallesPagoE ConvertirDetalle(PagoElectronicoDocumentos objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "pagos", "pagos"));

                TblDetallesPagoE retorno = new TblDetallesPagoE();

                retorno.StrIdRegistro = objeto_ws.IdRegistro;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                retorno.IntValorPago = objeto_ws.ValorPago;
                retorno.StrIdBanco = objeto_ws.IdBanco;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Conviertwe un objeto de base de datos a un objeto de servicio.
        /// </summary>
        /// <param name="detalle_pagoe"></param>
        /// <returns></returns>
        public PagoElectronicoDocumentos ConvertirDetalle(TblDetallesPagoE objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "pagos", "pagos"));

                PagoElectronicoDocumentos retorno = new PagoElectronicoDocumentos();

                retorno.IdRegistro = objeto_bd.StrIdRegistro;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Empresa = (short)objeto_bd.IntEmpresa;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                retorno.ValorPago = objeto_bd.IntValorPago;
                retorno.IdBanco = objeto_bd.StrIdBanco;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
