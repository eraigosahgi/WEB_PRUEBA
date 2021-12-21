using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_Categorias : BaseObject<TblCategoriasProd>
	{

		#region Contructor
		public Ctrl_Categorias(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion


		#region Consultar

		/// <summary>
		/// Obtiene la lista de categorías de Base de datos.
		/// </summary>
		/// <returns></returns>
		public List<TblCategoriasProd> Consultar()
		{
			var datos = (from item in context.TblCategoriasProd
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene los datos de la categoría por código.
		/// </summary>
		/// <param name="StrIdCategoria"></param>
		/// <returns></returns>
		public TblCategoriasProd Consultar(string StrIdCategoria)
		{
			var datos = (from item in context.TblCategoriasProd
						 where item.StrIdCategoria.Equals(StrIdCategoria)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene la categoría por id de seguridad.
		/// </summary>
		/// <param name="IdSeguridad"></param>
		/// <returns></returns>
		public TblCategoriasProd Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblCategoriasProd
						 where item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();

			return datos;
		}

		public List<TblCategoriasProd> Consultar(bool estado, bool menu)
		{
			var datos = (from item in context.TblCategoriasProd
						 where item.IntEstado == estado
						 && item.IntMenu == menu
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene la lista de categorias asociadas a una especifica
		/// </summary>
		/// <param name="StrIdCategoriaPadre"></param>
		/// <returns></returns>
		public List<TblCategoriasProd> ConsultarDependencias(string StrIdCategoriaPadre)
		{
			try
			{
				var datos = (from categorias in context.TblCategoriasProd
							 where categorias.StrIdCategoriaPadre.Equals(StrIdCategoriaPadre)
							 select categorias).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

	}
}
