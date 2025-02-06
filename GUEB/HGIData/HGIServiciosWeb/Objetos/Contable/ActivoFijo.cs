using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActivoFijo
    {
        public short Empresa { get; set; }
        public string IdActivo { get; set; }
        public string Descripcion { get; set; }
        public string Tercero { get; set; }
        public System.DateTime Fecha { get; set; }
        public int ValorAdquisicion { get; set; }
        public string ActivoPrincipal { get; set; }
        public string Grupo { get; set; }
        public string Sucursal { get; set; }
        public string SubcentroCosto { get; set; }
        public string CentroCosto { get; set; }
        public string Serie { get; set; }
        public string Responsable { get; set; }
        public string Garantia { get; set; }
        public string Pignoracion { get; set; }
        public string Observaciones { get; set; }
        public string CuentaActivo { get; set; }
        public string CuentaDepreciacion { get; set; }
        public decimal ValorDepreciacion { get; set; }
        public string CuentaGasto { get; set; }
        public int Tiempo { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorDepreciacionPeriodo { get; set; }
        public decimal ValorPorDepreciar { get; set; }
        public string CuentaActivoNIIF { get; set; }
        public string CuentaDepreciacionNIIF { get; set; }
        public string CuentaGastoNIIF { get; set; }
        public string CuentaDesmantelamientoNIIF { get; set; }
        public string CuentaDesmantelamientoGastoNIIF { get; set; }
        public int MetodoNIIF { get; set; }
        public string VariableNIIF { get; set; }
        public int VidaUtilNIIF { get; set; }
        public decimal ValorNIIF { get; set; }
        public decimal ValorDepreciacionNIIF { get; set; }
        public decimal ValorDepreciacionPeriodoNIIF { get; set; }
        public decimal ValorPorDepreciarNIIF { get; set; }
        public decimal ValorResidualNIIF { get; set; }
        public decimal ValorDesmantelamientoNIIF { get; set; }

    }
}
