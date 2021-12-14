using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_ProductosTercero : BaseObject<TblProductosTercero>
	{
		#region Constructores 

		public Ctrl_ProductosTercero(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblProductosTercero Insertar(TblProductosTercero objeto, bool completar = false)
		{
			TblProductosTercero objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();

				if (completar)
					objeto = Completar(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}
		#endregion

		#region Actualizar

		public TblProductosTercero Actualizar(TblProductosTercero objeto, bool completar = false)
		{
			try
			{
				Eliminar(objeto.IdSeguridad);
				objeto = Insertar(objeto, completar);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}
			return objeto;
		}

		public TblProductosTercero Actualizar(TblProductosTercero objeto)
		{
			TblProductosTercero objeto_retorno = null;
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}
			return objeto_retorno;
		}
		#endregion

		#region Eliminar
		public TblProductosTercero Eliminar(Guid IdSeguridad)
		{
			TblProductosTercero objeto_retorno = null;
			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (IdSeguridad != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
			}
			return objeto_retorno;
		}
		#endregion

		#region Consultar
		public List<TblProductosTercero> Consultar()
		{
			var datos = (from item in context.TblProductosTercero
						 select item).ToList();

			return datos;
		}

		public List<TblProductosTercero> Consultar(string codigo_tercero, string codigo_producto)
		{
			var datos = (from item in context.TblProductosTercero
						 where (item.StrTercero.Equals(codigo_tercero) || codigo_tercero.Equals("*"))
						 && (item.StrProducto.Equals(codigo_producto) || codigo_producto.Equals("*"))
						 select item).ToList();

			return datos;
		}

		public TblProductosTercero Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblProductosTercero
						 where item.IdSeguridad.Equals(IdSeguridad)
						 select item).ToList();

			return datos.FirstOrDefault();
		}
		#endregion

		#region Completar

		public TblProductosTercero Completar(TblProductosTercero objeto)
		{
			try
			{
				objeto.StrLinea = "*";
				objeto.StrGrupo = "*";
				objeto.StrVinculado = "0";
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return objeto;
		}

		#endregion


	}
}
