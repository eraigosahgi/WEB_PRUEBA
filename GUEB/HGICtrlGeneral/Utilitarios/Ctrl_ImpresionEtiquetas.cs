using HGICtrlGeneral.HGIErp_Funciones;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Utilitarios
{
	public class ProductoInfoDTO
	{
		public bool Seleccion { get; set; }   
		public string CodigoProducto { get; set; }
		public string Nombre { get; set; }
		public string Linea { get; set; }
		public string Grupo { get; set; }
		public decimal Cantidad { get; set; }
	}
	public class Ctrl_ImpresionEtiquetas
	{
		#region Constructor

		private ModeloAutenticacion auth;

		public Ctrl_ImpresionEtiquetas(ModeloAutenticacion auth)

		{
			this.auth = auth;
		}

		#endregion

		public List<ProductoInfoDTO> ObtenerDatosProductoLista(string codigoProducto, decimal cantidad, int tipoCodigo = 0)
		{
			Cl_FuncionesBDErp _bderp = new Cl_FuncionesBDErp(auth);
			DataTable productoInfo = _bderp.GetProductoData(codigoProducto, true, tipoCodigo);

			var lista = new List<ProductoInfoDTO>();
			var seleccion = false;

			if (codigoProducto == "Todos" || tipoCodigo == 3)
			{
				seleccion = true;
			}

			if (productoInfo == null || productoInfo.Rows.Count == 0)
				return lista;

			foreach (DataRow row in productoInfo.Rows)
			{
				var producto = new ProductoInfoDTO
				{
					Seleccion = seleccion,
					CodigoProducto = row["StrIdProducto"]?.ToString(),
					Nombre = row["StrDescripcion"]?.ToString(),
					Linea = row["StrLinea"]?.ToString(),
					Grupo = row["StrGrupo"]?.ToString(),
					Cantidad = cantidad
				};
				lista.Add(producto);
			}

			return lista;
		}

		public List<ProductoInfoDTO> ObtenerDatosPorLineaGrupo(string codigoProducto, decimal cantidad, string codigoLinea, string CodigoGrupo)
		{
			Cl_FuncionesBDErp _bderp = new Cl_FuncionesBDErp(auth);
			DataTable productoInfo = _bderp.GetProductoData(codigoProducto, false,0, codigoLinea, CodigoGrupo);

			// Si no hay filas, devolvemos lista vacía
			if (productoInfo.Rows.Count == 0)
				return new List<ProductoInfoDTO>();

			List<ProductoInfoDTO> listaProductos = new List<ProductoInfoDTO>();

			foreach (DataRow row in productoInfo.Rows)
			{
				var producto = new ProductoInfoDTO
				{
					Seleccion = false,
					CodigoProducto = row["StrIdProducto"].ToString(),
					Nombre = row["StrDescripcion"].ToString(),
					Linea = row["StrLinea"].ToString(),
					Grupo = row["StrGrupo"].ToString(),
					Cantidad = cantidad
				};

				listaProductos.Add(producto);
			}

			return listaProductos;
		}

		public List<TblDetalleDocumentos> agruparPorProducto(List<TblDetalleDocumentos> lista)
		{
			Dictionary<string, TblDetalleDocumentos> agrupados = new Dictionary<string, TblDetalleDocumentos>();

			foreach (var detalle in lista)
			{
				if (agrupados.ContainsKey(detalle.StrProducto))
				{
					// Si ya existe el producto, sumar la cantidad
					agrupados[detalle.StrProducto].IntCantidadDoc += detalle.IntCantidadDoc;
				}
				else
				{
					// Clonar el registro actual (para no modificar la lista original)
					var nuevo = new TblDetalleDocumentos
					{
						IntDocumento = detalle.IntDocumento,
						StrProducto = detalle.StrProducto,
						IntCantidadDoc = detalle.IntCantidadDoc,
						StrLote = detalle.StrLote,
						StrTalla = detalle.StrTalla,
						StrColor = detalle.StrColor,
						IntBodega = detalle.IntBodega
						// Agrega aquí los demás campos que quieras conservar
					};

					agrupados.Add(detalle.StrProducto, nuevo);
				}
			}

			return agrupados.Values.ToList();
		}

	}
}
