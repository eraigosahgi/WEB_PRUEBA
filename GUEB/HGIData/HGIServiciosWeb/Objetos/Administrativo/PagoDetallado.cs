using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PagoDetallado : DocumentoPagos
    {
        public Empresa Empresa { get; set; }
        public Tercero Tercero { get; set; }

        //Los convertir están en Ctrl_DocPagos
    }
}
