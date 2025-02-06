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
        public string FranquiciaDescripcion { get; set; }
        public string CodigoFranquicia { get; set; }
        public string CodigoBancoPago { get; set; }
        public string NombreBanco { get; set; }
        public string Cliente { get; set; }
        public string NombreCliente { get; set; }
        public string TicketID { get; set; }
        public Nullable<decimal> ValorPago { get; set; }
        public short Empresa { get; set; }
        public string FormaPagoDescripcion { get; set; }
        public Nullable<int> FormaPago { get; set; }
        public string Mensaje { get; set; }
        public string TransaccionPago { get; set; }
        public Error Error { get; set; }
        public Guid IdRegistro { get; set; }
        public byte[] DatosPeticion { get; set; }
        public short TipoPago { get; set; }

    }
}
