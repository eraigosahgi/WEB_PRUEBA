using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGIData.ControllerSql;
using HGICtrlUtilidades;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_ProductosCategoria : BaseObject<TblProductosXCategoria>
	{

		#region Constructores 

		public Ctrl_ProductosCategoria(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblProductosXCategoria Insertar(TblProductosXCategoria objeto)
		{
			TblProductosXCategoria objeto_retorno = null;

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


		#region Actualizar


		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblProductosXCategoria Actualizar(TblProductosXCategoria objeto)
		{
			TblProductosXCategoria objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrProducto, objeto.StrCategoria);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno.IntValor = objeto.IntValor;

				objeto_retorno = this.Edit(objeto_retorno);

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}

		#endregion Actualizar

		#region Consultar

		public List<TblProductosXCategoria> Consultar(string StrProducto)
		{
			var datos = (from item in context.TblProductosXCategoria
						 where item.StrProducto.Equals(StrProducto)
						 && item.IntValor == true
						 select item).ToList();

			return datos;
		}

		public TblProductosXCategoria Consultar(string StrProducto, string StrCategoria)
		{
			var datos = (from item in context.TblProductosXCategoria
						 where item.StrProducto.Equals(StrProducto)
						 && item.StrCategoria.Equals(StrCategoria)
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

		#region Eliminar

		/// <summary>
		/// Elimina las categorias asociadas a un producto
		/// </summary>
		/// <param name="codigo_producto">código del producto</param>
		/// <returns></returns>
		public bool EliminarPorProducto(string codigo_producto)
		{
			try
			{
				List<TblProductosXCategoria> categorias_producto = Consultar(codigo_producto);

				foreach (var item in categorias_producto)
				{
					this.Delete(item);
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
			return true;
		}

		#endregion

	}
}
