using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class DocumentoDetalle
	{
		public int Id { get; set; }
		public int Empresa { get; set; }
		public string Transaccion { get; set; }
		public int Documento { get; set; }
		/// <summary>
		/// StrDescripcion1
		/// </summary>
		public string Detalle { get; set; }

		/// <summary>
		/// IntCantidadDoc
		/// </summary>
		public decimal Cantidad { get; set; }

		/// <summary>
		/// IntCantidad
		/// </summary>
		public decimal CantidadK { get; set; }
		public decimal Factor { get; set; }
		public decimal VrUnitario { get; set; }
		public decimal VrTotal { get; set; }
		public decimal VrIva { get; set; }
		public decimal VrImpuesto1 { get; set; }
        public decimal VrImpuesto2 { get; set; }
        public decimal VrDescuento { get; set; }
		public decimal PorDescuento { get; set; }
		public decimal VrCostoAgregado { get; set; }
		public decimal VrCosto { get; set; }
		public string Serie { get; set; }
		public string Serie1 { get; set; }
		public string Serie2 { get; set; }
		public string DocRef { get; set; }

		/// <summary>
		/// IntSaldoF
		/// </summary>
		public decimal Existencia { get; set; }
		public DateTime Fecha1 { get; set; }
		public DateTime Fecha2 { get; set; }

		/// <summary>
		/// (TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva)
		/// </summary>
		public decimal VrTotalMasIva { get; set; }

		/// <summary>
		/// (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva)
		/// </summary>
		public decimal VrTotalMenDesMasIva { get; set; }

		/// <summary>
		/// TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntControl
		/// </summary>
		public decimal Control { get; set; }

		/// <summary>
		/// TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntPeso
		/// </summary>
		public decimal Peso { get; set; }

		/*TblDocumentos --> IntValorPar1, IntValorPar2, IntValorPar3, IntValorPar4, IntPorDescuento*/
		public decimal ValorPar1 { get; set; }
		public decimal ValorPar2 { get; set; }
		public decimal ValorPar3 { get; set; }
		public decimal ValorPar4 { get; set; }
		public decimal DocumentoPorDescuento { get; set; }
		public string Producto { get; set; }
		public string ProductoPpal { get; set; }
		public string ProductoPpalDesc { get; set; }
		public string ProductoDes { get; set; }
		public string ProductoEAN { get; set; }
		public byte[] ProductoFoto { get; set; }
		public string ProductoParam1 { get; set; }
		public string ProductoParam2 { get; set; }
		public string ProductoParam3 { get; set; }
		public short ProductoMarcado { get; set; }
		public string ProductoCodigoAlterno { get; set; }
		public string ProductoDescuento { get; set; }
		public decimal Precio1 { get; set; }
		public decimal Precio2 { get; set; }
		public decimal Precio3 { get; set; }
		public decimal Precio4 { get; set; }
		public decimal Precio5 { get; set; }
		public decimal Precio6 { get; set; }
		public decimal Precio7 { get; set; }
		public decimal Precio8 { get; set; }
		public string PorDesc1 { get; set; }
		public string PorDesc2 { get; set; }
		public string PorDesc3 { get; set; }
		public string PorDesc4 { get; set; }
		public string PorDesc5 { get; set; }
		public string PorDesc6 { get; set; }
		public string PorDesc7 { get; set; }
		public string PorDesc8 { get; set; }
		public string Bodega { get; set; }
		public string BodegaDescripcion { get; set; }
		public string Linea { get; set; }
		public string LineaDescripcion { get; set; }
		public string LineaDescuento { get; set; }
		public string Grupo { get; set; }
		public string GrupoDescripcion { get; set; }
		public string GrupoTexto { get; set; }
		public decimal GrupoDescuento { get; set; }
		public string Clase { get; set; }
		public string ClaseDescripcion { get; set; }
		public decimal TarifaIva { get; set; }
		public string TarifaIvaDes { get; set; }
		public decimal TarifaIvaPorcentaje { get; set; }
		public string Tipo { get; set; }
		public string TipoDescripcion { get; set; }
		public string Lote { get; set; }
		public DateTime LoteFecProd { get; set; }
		public DateTime LoteFecVence { get; set; }
		public string EANLote { get; set; }
		public string LoteSKU { get; set; }
		public string Tercero { get; set; }
		public string TerceroNombre { get; set; }
		public string TerceroDescuento { get; set; }
		public string Proveedor { get; set; }
		public string ProveedorNombre { get; set; }
		public string Vendedor { get; set; }
		public string VendedorNombre { get; set; }
		public string Unidad { get; set; }
		public string UnidadDescripcion { get; set; }
		public string Dependencia { get; set; }
		public string DependenciaDescripcion { get; set; }
		public string Ubicacion { get; set; }
		public string Sucursal { get; set; }
		public string SucursalDet { get; set; }
		public string CCosto { get; set; }
		public string CCostoDet { get; set; }
		public string SubCCosto { get; set; }
		public string SubCCostoDet { get; set; }
		public string Color { get; set; }
		public string ColorDes { get; set; }
		public string Talla { get; set; }
		public string TallaDes { get; set; }
		public string RetencionFte { get; set; }
		public string RetencionFteDes { get; set; }
	}
}
