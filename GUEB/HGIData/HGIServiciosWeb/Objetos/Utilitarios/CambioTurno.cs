using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CambioTurno
    {
        public int CodigoEmpresa { get; set; }
        public DateTime Fecha { get; set; }
        public int CodigoTurno { get; set; }
        public string Caja { get; set; }
        public string Dispensador { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoVendedor { get; set; }
        public decimal Inicial { get; set; }
        public decimal Final { get; set; }
        public decimal Calibracion { get; set; }
        public decimal Cantidad { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public int IdTurno { get; set; }
        public short Cargar { get; set; }
        public short Cerrado { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

    }
}
