using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoImagen
    {
        public int IdImagen { get; set; }
        public string Tabla { get; set; }
        public string CodigoProducto { get; set; }
        public string Descripcion { get; set; }
        public int Orden { get; set; }
        //public System.Data.Linq.Binary Imagen { get; set; }
        public string Archivo { get; set; }
        public string NombreArchivo { get; set; }
        public short CodigoEmpresa { get; set; }

    }
}
