using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TiempoLaborado
    {
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public string CodigoEmpleado { get; set; }
        public System.DateTime FechaHoraInicial { get; set; }
        public System.DateTime FechaHoraFinal { get; set; }
        public int Id { get; set; }
        public Error Error { get; set; }
        public Empleado Empleado { get; set; }

        //Los convertir están en Ctrl_TiempoLaborado
    }
}
