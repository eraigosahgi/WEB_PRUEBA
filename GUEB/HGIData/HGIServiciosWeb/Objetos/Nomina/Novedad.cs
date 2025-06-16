using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Novedad
    {
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public string CodigoEmpleado { get; set; }
        public int Contrato { get; set; }
        public string CodigoConcepto { get; set; }
        public int Documento { get; set; }
        public System.DateTime Fecha { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public decimal HorasW { get; set; }
        public decimal Horas { get; set; }
        public decimal Valor { get; set; }
        public decimal Acumula { get; set; }
        public short Origen { get; set; }
        public string Observaciones { get; set; }
        public string Tipo { get; set; }
        public Error Error { get; set; }
        public Empleado Empleado { get; set; }
        public Concepto Concepto { get; set; }

        //Los convertir están en el controlador Ctrl_NovedadesG

    }
}
