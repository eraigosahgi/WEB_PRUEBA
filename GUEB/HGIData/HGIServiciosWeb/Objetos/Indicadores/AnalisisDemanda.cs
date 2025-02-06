using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AnalisisDemanda
    {
        public string CodigoBusqueda { get; set; }
        public string Descripcion { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockPromedio { get; set; }
        public decimal CantidadVentas { get; set; }
        public decimal CantidadCompras { get; set; }
        public decimal Calificacion { get; set; }
        public int ValorCriticidad { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime FechaUltimoInforme { get; set; }
        public int CantidadClics { get; set; }
        public int CantidadClicsDisponibles { get; set; }
        public string UltimaBusqueda { get; set; }

    }
}
