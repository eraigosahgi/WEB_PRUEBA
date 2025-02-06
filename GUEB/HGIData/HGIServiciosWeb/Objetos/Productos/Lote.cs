using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Lote
    {
        public string CodigoProducto { get; set; }
        public string NumeroLote { get; set; }
        public string TallaCodigo { get; set; }
        public string TallaDescripcion { get; set; }
        public string ColorCodigo { get; set; }
        public string ColorDescripcion { get; set; }
        public DateTime FechaProducccion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Descripcion { get; set; }
        public string Ubicacion { get; set; }
        public string UltimaUbicacion { get; set; }
        public decimal Factor { get; set; }
        public string EAN { get; set; }
        public string SKU { get; set; }
        public decimal Precio { get; set; }
        public Error Error { get; set; }
        public string UsuarioUbico { get; set; }
    }
}
