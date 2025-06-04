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
    public class DocumentoPagos
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public System.DateTime Fecha { get; set; }
        public string Tercero { get; set; }
        public string Vinculado { get; set; }
        public System.Nullable<decimal> Recibido { get; set; }
        public string Observaciones { get; set; }
        public System.Nullable<short> Estado { get; set; }
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public System.DateTime FechaPago { get; set; }
        public string Beneficiario { get; set; }
        public System.Nullable<decimal> Pago { get; set; }
        public System.Nullable<decimal> Diferencia { get; set; }
        public System.Nullable<short> Exportado { get; set; }
        public string Copia { get; set; }
        public System.Nullable<System.DateTime> FechaGraba { get; set; }
        public string UsuarioGraba { get; set; }
        public string Caja { get; set; }
        public System.Nullable<int> Impresiones { get; set; }
        public Error Error { get; set; }
        public List<PagoDetalle> PagoDetalle { get; set; }
        public List<PagoForma> PagoForma { get; set; }
        public Int16 FormaPagar { get; set; }
        public decimal Valor { get; set; }
        public string MontoEscrito { get; set; }
        public string DescripcionVinculado { get; set; }
        public System.Guid IdSeguridad { get; set; }
        public string Moneda { get; set; }
        public string ParametroDoc { get; set; }

        //Los convertir están en Ctrl_DocPagos
    }
}
