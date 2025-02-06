using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoVacaciones
    {
        public Empleado Empleado { get; set; }
        public List<Vacaciones> Vacaciones { get; set; }
    }
}
