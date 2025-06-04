using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Productos
{
    public class ValoresProducto
    {
            public double PrecioBase { get; set; }
            public decimal ValorIva { get; set; }
            public double ValorDescuento { get; set; }
            public double PrecioFinal { get; set; }
            public double PorcentajeDescuento { get; set; }
            public decimal ValorImpuesto1 { get; set; }
            public decimal ValorImpuesto2 { get; set; }

        //Los convertir están en Ctrl_Productos
    }
}
