using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Liquidacion
    {
        public string CodigoConcepto { get; set; }
        public int Documento { get; set; }
        public DateTime Fecha { get; set; }
        public decimal HorasW { get; set; }
        public decimal Horas { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public decimal Cuota { get; set; }
        public decimal SaldoAnterior { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public decimal Base { get; set; }
        public decimal Acumulado { get; set; }
        public decimal Tasa { get; set; }
        public short Origen { get; set; }
        public string Observaciones { get; set; }
        public Error Error { get; set; }
        public Concepto Concepto { get; set; }

        //Los convertir están en Ctrl_LiquidacionNom
    }
}
