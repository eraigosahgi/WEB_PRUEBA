using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DetallesResumenEcommerce
    {
        public string Parametro1Codigo { get; set; }
        public string Parametro1Descripcion { get; set; }
        public List<ProductoCategoria> Categorias { get; set; }
        private List<ProductoImagenUrl> productos_imagen_url;
        public string CodigoUnidadPrincipal { get; set; }
        public decimal CantidadExistencia { get; set; }
        public decimal CantidadProducto { get; set; }
        public string CodigoControl { get; set; }
        public string CodigoProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public decimal PrecioBase { get; set; }
        public decimal PrecioProducto { get; set; }
        public string ImagenPrincipalUrl { get; set; }
        public decimal IvaProducto { get; set; }
        public List<ProductoImagenUrl> ProductosImagenUrl { get; set; }
        public decimal ValorIva { get; set; }
        public double ValorDescuento { get; set; }

    }
}
