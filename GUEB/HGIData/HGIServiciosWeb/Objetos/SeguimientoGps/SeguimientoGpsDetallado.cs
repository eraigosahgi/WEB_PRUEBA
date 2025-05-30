using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class SeguimientoGpsDetallado : SeguimientoGps
    {
        public Tercero TerceroDatos { get; set; }
        public Documento DocumentoDatos { get; set; }
        public Transaccion TransaccionDatos { get; set; }
        public Usuario UsuarioDatos { get; set; }

        //El convertir esta en Ctrl_SeguimientoGps region convertir
    }
}
