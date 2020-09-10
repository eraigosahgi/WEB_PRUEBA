using HGICtrlGeneral.Contable;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Ecommerce
{
	public class Ctrl_EcommerceDoc : BaseObject<TblEcommerceDoc>
	{

		#region Constructores		
		public Ctrl_EcommerceDoc(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblEcommerceDoc> Consultar()
		{
			var datos = (from item in context.TblEcommerceDoc
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene el ecommerce doc segun el id de seguridad
		/// </summary>
		/// <param name="id_seguridad">id de seguridad</param>
		/// <returns>TblEcommerceDoc</returns>
		public TblEcommerceDoc Consultar(Guid id_seguridad)
		{
			var datos = (from item in context.TblEcommerceDoc
						 where item.Guid == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}











		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceDoc Insertar(TblEcommerceDoc objeto)
		{
			TblEcommerceDoc objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.Guid = Guid.NewGuid();
				objeto.DatFecha = Cl_Fecha.GetFecha();
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto_retorno = this.Add(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



		/// <summary>
		/// Obtiene un TblDocumento desde el id de seguridad de TblEcommerceDoc
		/// </summary>
		/// <param name="id_seguridad">Id de seguridad</param>
		/// <returns>TblDocumento</returns>
		public List<TblDetalleDocumentos> ObtenerDocumentoEcommerceDoc(Guid id_seguridad)
		{

			Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

			TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

			if (tabla_doc == null)
				throw new ApplicationException("No se encontro documento con el id indicado");

			List<ObjCarroCompras> carro_de_compras = JsonConvert.DeserializeObject<List<ObjCarroCompras>>(tabla_doc.StrDataCarroCompras);

			List<TblDetalleDocumentos> lista_detalle = ConvertirDetalleDocumento(carro_de_compras);

			return lista_detalle;
		}



		/// <summary>
		/// Convierte un carro de compras en una lista de detalle de documentos
		/// </summary>
		/// <param name="carro_de_compras">ObjCarroCompras</param>
		/// <returns>List<TblDetalleDocumentos></returns>
		public List<TblDetalleDocumentos> ConvertirDetalleDocumento(List<ObjCarroCompras> carro_de_compras)
		{
			List<TblDetalleDocumentos> lista_detalles = new List<TblDetalleDocumentos>();
			foreach (var item_carro in carro_de_compras)
			{
				TblDetalleDocumentos detalle = new TblDetalleDocumentos();
				detalle.IdSeguridad = item_carro.IdSeguridad;
				detalle.StrProducto = item_carro.CodigoProducto;
				detalle.IntValorDescuento = item_carro.ValorDescuento;
				detalle.IntCantidad = item_carro.CantidadProducto;
				detalle.IntValorIva = item_carro.ValorIva;
				detalle.IntValorUnitario = item_carro.PrecioBase;
				detalle.IntValorTotal = item_carro.PrecioTotal;

				//Completar con el administrativo


				lista_detalles.Add(detalle);
			}

			return lista_detalles;
		}


		/// <summary>
		/// Objeto carro de compras
		/// </summary>
		public class ObjCarroCompras
		{
			public string CodigoControl { get; set; }
			public string CodigoProducto { get; set; }
			public string DescripcionProducto { get; set; }
			public string ImagenPresentacion { get; set; }
			public decimal PorcentajeIva { get; set; }
			public decimal PrecioBase { get; set; }
			public decimal PrecioProducto { get; set; }
			public decimal ValorDescuento { get; set; }
			public decimal ValorIva { get; set; }
			public int CantidadProducto { get; set; }
			public decimal PrecioTotal { get; set; }
			public string CodigoUnidadPrincipal { get; set; }
			public Guid IdSeguridad { get; set; }

		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Actualiza la información en base de datos
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblEcommerceDoc Actualizar(TblEcommerceDoc objeto)
		{
			TblEcommerceDoc objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.Guid);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

	}
}
