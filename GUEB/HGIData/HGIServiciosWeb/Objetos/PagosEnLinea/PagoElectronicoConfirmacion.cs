using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PagoElectronicoConfirmacion
    {
        public string IdPagoePlataforma { get; set; }
        public string IdPagoeHgi { get; set; }
        public string Campo1 { get; set; }
        public string Campo2 { get; set; }
        public string Campo3 { get; set; }
        public Nullable<int> CicloTransaccion { get; set; }
        public string CodigoBanco { get; set; }
        public Nullable<int> CodigoServicio { get; set; }
        public string TransaccionPagoE { get; set; }
        public Nullable<int> EstadoPago { get; set; }
        public string NombreEstado { get; set; }
        public string NombreEstadoVerificacion { get; set; }
        public short EstadoVerificacion { get; set; }
        public DateTime Fecha { get; set; }
        public Nullable<DateTime> FechaVerificacion { get; set; }
        public int NumeroPago { get; set; }
        private string _codigoFranquicia;
        private string _franquiciaDescripcion;
        public string FranquiciaDescripcion
        {
            get { return _franquiciaDescripcion; }
            set { _franquiciaDescripcion = value; }
        }
        public string CodigoFranquicia
        {
            get { return _codigoFranquicia; }
            set
            {
                _codigoFranquicia = value;

                switch (value)
                {
                    case "CR_CR":
                        FranquiciaDescripcion = "Credencial";
                        break;
                    case "CR_DN":
                        FranquiciaDescripcion = "Diners";
                        break;
                    case "CR_AM":
                        FranquiciaDescripcion = "American Express";
                        break;
                    case "CR_VS":
                        FranquiciaDescripcion = "Visa";
                        break;
                    case "RM_MC":
                        FranquiciaDescripcion = "Master Card";
                        break;
                    default:
                        FranquiciaDescripcion = "No definida.";
                        break;
                }
            }
        }
        public string CodigoBancoPago { get; set; }
        public string NombreBanco { get; set; }
        public string Cliente { get; set; }
        public string NombreCliente { get; set; }
        public string TicketID { get; set; }
        public Nullable<decimal> ValorPago { get; set; }
        public short Empresa { get; set; }
        private Nullable<int> forma_pago;
        private string forma_pago_descripcion;
        public string FormaPagoDescripcion
        {
            get { return forma_pago_descripcion; }
            set { forma_pago_descripcion = value; }
        }
        public Nullable<int> FormaPago
        {
            get { return forma_pago; }
            set
            {
                forma_pago = value;

                switch (value)
                {
                    case 29: FormaPagoDescripcion = "Pago PSE, débito desde su cuenta corriente o de ahorro."; break;

                    case 31: FormaPagoDescripcion = "Pago realizado por tarjeta de crédito en línea."; break;

                    case 32: FormaPagoDescripcion = "Pago realizado por tarjeta de crédito en línea."; break;

                    default: FormaPagoDescripcion = "No definida."; break;
                }
            }
        }
        public string Mensaje { get; set; }
        public string TransaccionPago { get; set; }
        public Error Error { get; set; }
        public Guid IdRegistro { get; set; }
        public byte[] DatosPeticion { get; set; }
        public short TipoPago { get; set; }

        /// <summary>
		/// Convierte un objeto de servicio a un objeto de base de  datos.
		/// </summary>
		/// <param name="objeto_ws"></param>
		/// <returns></returns>
		public TblEncabezadoPagosE ConvertirEncabezado(PagoElectronicoConfirmacion objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "pagos", "pagos"));

                TblEncabezadoPagosE retorno = new TblEncabezadoPagosE();

                retorno.StrCampo1 = objeto_ws.Campo1;
                retorno.StrCampo2 = objeto_ws.Campo2;
                retorno.StrCampo3 = objeto_ws.Campo3;
                retorno.IntCicloTransaccion = objeto_ws.CicloTransaccion;
                retorno.StrCliente = objeto_ws.Cliente;
                retorno.StrCodigoBanco = objeto_ws.CodigoBanco;
                retorno.StrDescripcionBanco = objeto_ws.NombreBanco;
                retorno.StrCodigoFranquicia = objeto_ws.CodigoFranquicia;
                retorno.IntCodigoServicio = objeto_ws.CodigoServicio;
                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntEstadoPago = objeto_ws.EstadoPago;
                retorno.IntEstadoVerificacion = objeto_ws.EstadoVerificacion;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.DatFechaVerificacion = objeto_ws.FechaVerificacion;
                retorno.StrIdHgi = objeto_ws.IdPagoeHgi;
                retorno.StrTicketId = objeto_ws.TicketID;
                retorno.StrTransaccionPago = objeto_ws.TransaccionPagoE;
                retorno.IntValorPago = objeto_ws.ValorPago;
                retorno.IntFormaPago = objeto_ws.FormaPago;
                retorno.StrMensaje = objeto_ws.Mensaje;
                retorno.StrCodigoBancoPago = objeto_ws.CodigoBancoPago;
                retorno.IntDocPago = objeto_ws.NumeroPago;
                retorno.StrTransDocPago = objeto_ws.TransaccionPago;
                retorno.StrIdRegistro = objeto_ws.IdRegistro;
                retorno.IntTipoPago = objeto_ws.TipoPago;
                retorno.StrIdPlataforma = objeto_ws.IdPagoePlataforma;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a un objeto de servicio.
        /// </summary>
        /// <param name="objeto_bd"></param>
        /// <returns></returns>
        public PagoElectronicoConfirmacion ConvertirEncabezado(TblEncabezadoPagosE objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "pagos", "pagos"));

                PagoElectronicoConfirmacion retorno = new PagoElectronicoConfirmacion();

                retorno.Campo1 = objeto_bd.StrCampo1;
                retorno.Campo2 = objeto_bd.StrCampo2;
                retorno.Campo3 = objeto_bd.StrCampo3;
                retorno.CicloTransaccion = objeto_bd.IntCicloTransaccion;
                retorno.Cliente = objeto_bd.StrCliente;
                retorno.CodigoBanco = objeto_bd.StrCodigoBanco;
                retorno.NombreBanco = objeto_bd.StrDescripcionBanco;
                retorno.CodigoFranquicia = objeto_bd.StrCodigoFranquicia;
                retorno.CodigoServicio = objeto_bd.IntCodigoServicio;
                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.EstadoPago = objeto_bd.IntEstadoPago;
                retorno.EstadoVerificacion = (objeto_bd.IntEstadoVerificacion.HasValue) ? objeto_bd.IntEstadoVerificacion.Value : (short)0;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.FechaVerificacion = objeto_bd.DatFechaVerificacion;
                retorno.IdPagoeHgi = objeto_bd.StrIdHgi;
                retorno.TicketID = objeto_bd.StrTicketId;
                retorno.TransaccionPagoE = objeto_bd.StrTransaccionPago;
                retorno.ValorPago = objeto_bd.IntValorPago;
                retorno.FormaPago = objeto_bd.IntFormaPago;
                retorno.Mensaje = objeto_bd.StrMensaje;
                retorno.CodigoBancoPago = objeto_bd.StrCodigoBancoPago;
                retorno.NumeroPago = (objeto_bd.IntDocPago.HasValue) ? objeto_bd.IntDocPago.Value : 0;
                retorno.TransaccionPago = objeto_bd.StrTransDocPago;
                retorno.IdRegistro = objeto_bd.StrIdRegistro;
                retorno.DatosPeticion = objeto_bd.StrPeticionInicio.ToArray();
                retorno.TipoPago = (objeto_bd.IntTipoPago.HasValue) ? objeto_bd.IntTipoPago.Value : (short)-1;
                retorno.IdPagoePlataforma = objeto_bd.StrIdPlataforma;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
