using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Agenda
    {
        public string Usuario { get; set; }
        public string CodigoTercero { get; set; }
        public string CodigoOportunidad { get; set; }
        public string CodigoActividad { get; set; }
        public short CodigoEstado { get; set; }
        public int CodigoClasificacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public string ColorRgbaEstado { get; set; }
        public string ColorRgbaClasificacion { get; set; }
        public Error Error { get; set; }
    }
}
