using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Vacaciones
    {
        public short Contrato { get; set; }
        public short Periodo { get; set; }
        public short Secuencia { get; set; }
        public System.Nullable<System.DateTime> FechaInicialPeriodo { get; set; }
        public System.Nullable<System.DateTime> FechaFinalPeriodo { get; set; }
        public short DiasCausados { get; set; }
        public short DiasTotalesLiquidados { get; set; }
        public short DiasTotalesPendientes { get; set; }
        public short DiasDisfrutados { get; set; }
        public short DiasCompensados { get; set; }
        public System.Nullable<System.DateTime> FechaInicialDisfrutadas { get; set; }
        public System.Nullable<System.DateTime> FechaFinalDisfrutadas { get; set; }
        public decimal Valor { get; set; }

    }
}
