using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class VacacionesDetalle
    {
        public string CodigoEmpleado { get; set; }
        public short Contrato { get; set; }
        public short Periodo { get; set; }
        public int Secuencia { get; set; }
        public System.Nullable<System.DateTime> FechaInicialDisfrutadas { get; set; }
        public System.Nullable<System.DateTime> FechaFinalDisfrutadas { get; set; }
        public System.Nullable<System.DateTime> FechaRegreso { get; set; }
        public short DiasDisfrutados { get; set; }
        public short DiasCompensados { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorActual { get; set; }
        public decimal ValorAnterior { get; set; }
        public decimal ValorDisfrutados { get; set; }
        public decimal ValorCompensados { get; set; }
        public decimal ValorPrimaVacaciones { get; set; }
        public decimal ValorPeriodoDisfrutado1 { get; set; }
        public decimal ValorPeriodoDisfrutado2 { get; set; }
        public decimal ValorPeriodoDisfrutado3 { get; set; }
        public decimal ValorPeriodoCompensado1 { get; set; }
        public decimal ValorPeriodoCompensado2 { get; set; }
        public decimal ValorPeriodoCompensado3 { get; set; }
        public decimal Base { get; set; }

    }
}
