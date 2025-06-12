using HGICtrlUtilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Saldo
    {
        public short CodigoEmpresa { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoBodega { get; set; }
        public string Lote { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Costo { get; set; }
        public int Anyo { get; set; }
        public int Periodo { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public string SKU { get; set; }
        public string EAN { get; set; }
        public string TallaDescripcion { get; set; }
        public string ColorDescripcion { get; set; }
        public DateTime VencimientoLote { get; set; }

        public Saldo() { }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Constructor del objeto
        /// </summary>
        public Saldo(short codigo_empresa, string codigo_producto, string codigo_bodega, string lote, int anyo, int periodo, string codigo_talla, string codigo_color, decimal cantidad = 0, decimal costo = 0, string sku = "", string ean = "", string talla_descripcion = "", string color_descripcion = "", DateTime vencimiento_lote = new DateTime())
        {
            this.CodigoEmpresa = codigo_empresa;
            this.CodigoProducto = codigo_producto.FormatString();
            this.CodigoBodega = codigo_bodega.FormatString();
            this.Lote = lote.FormatString();
            this.Cantidad = cantidad;
            this.Costo = costo;
            this.Anyo = anyo;
            this.Periodo = periodo;
            this.Talla = codigo_talla;
            this.Color = codigo_color;
            this.VencimientoLote = vencimiento_lote;
            this.SKU = sku;
            this.EAN = ean;
            this.TallaDescripcion = talla_descripcion;
            this.ColorDescripcion = color_descripcion;
        }

    }
}
