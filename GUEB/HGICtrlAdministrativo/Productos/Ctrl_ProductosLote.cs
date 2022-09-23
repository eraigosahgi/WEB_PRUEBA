using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_ProductosLote : BaseObject<TblLotes>
	{

		#region Constructores 

		public Ctrl_ProductosLote(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblLotes Insertar(TblLotes objeto)
		{
			TblLotes objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//objeto.StrUndCompra = "0";
				//objeto.StrProveedor = "0";
				//objeto.StrMoneda = "0";

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrProducto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		#region Consultar
		public List<TblLotes> Consultar()
		{
			var datos = (from item in context.TblLotes
						 select item).ToList();

			return datos;
		}

		public List<TblLotes> Consultar(string codigo_producto)
		{
			var datos = (from item in context.TblLotes
						 where item.StrProducto.Equals(codigo_producto)
						 select item).ToList();

			return datos;
		}

		public TblLotes Consultar(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
		{
			var datos = (from item in context.TblLotes
						 where (item.StrProducto.Equals(codigo_producto))
						 && (item.StrLote.Equals(codigo_lote) || codigo_lote.Equals("*"))
						 && (item.StrTalla.Equals(codigo_talla) || codigo_talla.Equals("*"))
						 && (item.StrColor.Equals(codigo_color) || codigo_color.Equals("*"))
						 select item).OrderByDescending(x => x.IntPrecio);

			return datos.FirstOrDefault();
		}

		public decimal PrecioLoteProducto(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
		{
			try
			{
				decimal precio = 0;

				TblLotes lote = Consultar(codigo_producto, codigo_lote, codigo_talla, codigo_color);

				if (lote != null)
				{
					if (lote.IntPrecio > 0)
						precio = lote.IntPrecio;
				}
				else
				{
					Ctrl_Productos ctrl_producto = new Ctrl_Productos(autenticacion);
					TblProductos producto = ctrl_producto.Consultar(codigo_producto);

					if (producto != null)
						precio = ctrl_producto.PrecioPorLista(producto);
				}

				return precio;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		#endregion

	}
}
