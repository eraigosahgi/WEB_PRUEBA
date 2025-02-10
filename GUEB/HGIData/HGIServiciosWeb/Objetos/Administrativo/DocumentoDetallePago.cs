using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoDetallePago
    {
        public int IdDocumentoPago { get; set; }
        public short CodigoEmpresa { get; set; }
        public string CodigoTransaccion { get; set; }
        public int NumeroDocumento { get; set; }
        public short CodigoFormaPago { get; set; }
        public string DescripcionFormaPago { get; set; }
        public string CodigoBanco { get; set; }
        public string DescripcionBanco { get; set; }
        public string DocumentoReferencia { get; set; }
        public string CodigoTransaccionReferencia { get; set; }
        public int Puntos { get; set; }
        public decimal Valor { get; set; }
        public Error Error { get; set; }
        public System.Guid IdSeguridad { get; set; }


        /// <summary>
		/// Convierte un objeto de servicio a un objeto de base de datos
		/// </summary>
		/// <param name="objeto_ws">objeto de tipo DocumentoDetallePago</param>
		/// <returns></returns>
		public TblDocumentosPago Convertir(DocumentoDetallePago objeto_ws)
        {
            try
            {
                TblDocumentosPago retorno = new TblDocumentosPago();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocumentosPago", "DocumentoDetallePago"));


                retorno.IdRegistro = objeto_ws.IdDocumentoPago;
                retorno.IntDocumento = objeto_ws.NumeroDocumento;
                retorno.IntEmpresa = objeto_ws.CodigoEmpresa;
                retorno.IntForPago = objeto_ws.CodigoFormaPago;
                retorno.IntPuntos = objeto_ws.Puntos;
                retorno.IntTransaccion = objeto_ws.CodigoTransaccion;
                retorno.IntValor = objeto_ws.Valor;
                retorno.StrBanco = objeto_ws.CodigoBanco;
                retorno.StrDocref = objeto_ws.DocumentoReferencia;
                retorno.StrTransref = objeto_ws.CodigoTransaccionReferencia;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;

                return retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a un objeto de servicio
        /// </summary>
        /// <param name="objeto_bd">objeto de tipo TblDocumentosPago</param>
        /// <returns></returns>
        public DocumentoDetallePago Convertir(TblDocumentosPago objeto_bd)
        {
            try
            {
                DocumentoDetallePago retorno = new DocumentoDetallePago();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "DocumentoDetallePago", "TblDocumentosPago"));

                retorno.IdDocumentoPago = objeto_bd.IdRegistro;
                retorno.NumeroDocumento = objeto_bd.IntDocumento;
                retorno.CodigoEmpresa = objeto_bd.IntEmpresa;
                retorno.CodigoFormaPago = objeto_bd.IntForPago;
                retorno.Puntos = objeto_bd.IntPuntos;
                retorno.CodigoTransaccion = objeto_bd.IntTransaccion;
                retorno.Valor = objeto_bd.IntValor;
                retorno.CodigoBanco = objeto_bd.StrBanco;
                retorno.DocumentoReferencia = objeto_bd.StrDocref;
                retorno.CodigoTransaccionReferencia = objeto_bd.StrTransref;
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
