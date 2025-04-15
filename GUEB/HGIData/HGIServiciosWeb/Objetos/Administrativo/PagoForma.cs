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
    public class PagoForma
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public int Registro { get; set; }
        public short FormaPago { get; set; }
        public string Banco { get; set; }
        public string Caja { get; set; }
        public string DocumentoReferencia { get; set; }
        public decimal Valor { get; set; }
        public int Naturaleza { get; set; }
        public Error Error { get; set; }
        public string DescripcionFormaPago { get; set; }
        public System.Guid IdSeguridad { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="tbl_forma_pago" type="TblForPagos">objeto de base de datos</param>
		/// <returns type="PagoForma">objeto de servicios</returns>
		public PagoForma Convertir(TblForPagos objeto_bd)
        {
            try
            {
                PagoForma retorno = new PagoForma();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblForPagos"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Transaccion = objeto_bd.IntTipoRecibo;
                retorno.Documento = objeto_bd.IntRecibo;
                retorno.Registro = objeto_bd.IntRegistro;
                retorno.FormaPago = objeto_bd.IntForPago;
                retorno.Banco = objeto_bd.StrBanco;
                retorno.DocumentoReferencia = objeto_bd.StrDocumento;
                retorno.Valor = objeto_bd.IntValor;
                retorno.Naturaleza = objeto_bd.IntNaturaleza;
                retorno.DescripcionFormaPago = objeto_bd.TblFormasdePago.StrDescripcion.FormatString();
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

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
        /// <param name="_objeto_serv" type="PagoForma">objeto de servicios</param>
        /// <returns type="TblForPagos">objeto de base de datos</returns>
        public  TblForPagos Convertir(PagoForma objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "PagoForma"));

                // objeto_ws.Validar();

                TblForPagos retorno = new TblForPagos();

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTipoRecibo = objeto_ws.Transaccion;
                retorno.IntRecibo = objeto_ws.Documento;
                retorno.IntRegistro = objeto_ws.Registro;
                retorno.IntForPago = objeto_ws.FormaPago;
                retorno.StrBanco = objeto_ws.Banco;
                retorno.StrDocumento = objeto_ws.DocumentoReferencia;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntNaturaleza = objeto_ws.Naturaleza;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                //retorno.StrCaja = objeto_ws.Caja;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
