using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoEcommerce : Producto
    {
        public decimal Peso { get; set; }
        public string DescripcionCorta { get; set; }
        public System.Nullable<System.DateTime> FechaInicialProductoHabilitado { get; set; }
        public System.Nullable<System.DateTime> FechaFinalProductoHabilitado { get; set; }
        public System.Nullable<System.DateTime> FechaInicialProductoNuevo { get; set; }
        public System.Nullable<System.DateTime> FechaFinalProductoNuevo { get; set; }
        public short Habilitar { get; set; }
        public short BajoPedido { get; set; }
        public short MostrarPedido { get; set; }
        public short Visibilidad { get; set; }
        public short Maximos { get; set; }
        public short Minimos { get; set; }
        public List<ProductoEquivalente> ProductosEquivalentes { get; set; }
        public List<ProductoCategoria> Categorias { get; set; }
        public string[] IdsCategorias { get; set; }
        public List<ProductoImagen> Imagenes { get; set; }

        //Los convertir están en Ctrl_Ecommerce

    }
}
