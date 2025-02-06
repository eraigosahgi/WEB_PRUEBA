using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PlanContable
    {
        public string Cuenta { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
        public short Tercero { get; set; }
        public short SaldoTercero { get; set; }
        public short Tercero2 { get; set; }
        public short SaldoTercero2 { get; set; }
        public short Referencia { get; set; }
        public short SaldoReferencia { get; set; }
        public short Sucursal { get; set; }
        public short SubCentroCosto { get; set; }
        public short CentroCosto { get; set; }
        public short ActivoFijo { get; set; }
        public short Base1 { get; set; }
        public decimal Porcentaje { get; set; }
        public short Base2 { get; set; }
        public short Estado { get; set; }
        public string CuentaEquivalente { get; set; }

    }
}
