using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Regimen
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public short Cesantias { get; set; }
        public short DiasCesantias { get; set; }
        public short PrimaServicios { get; set; }
        public short DiasPrimaServicios { get; set; }
        public short Vacaciones { get; set; }
        public short DiasVacaciones { get; set; }
        public bool SabadosFestivos { get; set; }
        public short PrimaVacaciones { get; set; }
        public short DiasPrimaVacaciones { get; set; }

    }
}
