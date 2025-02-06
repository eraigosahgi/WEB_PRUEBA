using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CasosBase
    {
        public int Codigo { get; set; }
        public short Empresa { get; set; }
        public DateTime Fecha { get; set; }
        public string Solicito { get; set; }
        public Nullable<DateTime> FechaSolucion { get; set; }
        public string Descripcion { get; set; }
        public Nullable<DateTime> FechaDiagnostico { get; set; }
        public Nullable<DateTime> FechaCerro { get; set; }
        public Nullable<DateTime> FechaUltimaActividad { get; set; }
        public Nullable<DateTime> FechaProyectada { get; set; }
        public Nullable<DateTime> FechaProyectada2 { get; set; }
        public string Solucion { get; set; }
        public string Tiempo { get; set; }
        public Nullable<decimal> Valor { get; set; }
        public Nullable<short> Actualizado { get; set; }
        public short Prioridad { get; set; }
        public short RequiereAccion { get; set; }
        public int Accion { get; set; }
        public short Satisfaccion { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }
    }
}
