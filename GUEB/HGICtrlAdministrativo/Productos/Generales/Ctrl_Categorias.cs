using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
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

        /// <summary>
		/// Consulta Generica por devexpress de filtros y paginacion
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblCategoriasProd, loadOptions);
                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblCategoriasProd Insertar(TblCategoriasProd objeto)
		{
			TblCategoriasProd objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				#region Validar Edición 
				//Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
				//es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
				//if (autenticacion.App_Edicion_Codigo < 1)
				//{
				objeto.StrIdCategoria = objeto.StrIdCategoria;
				objeto.StrDescripcion = objeto.StrDescripcion;
				objeto.StrIdCategoriaPadre = objeto.StrIdCategoriaPadre;
				objeto.IntEstado = objeto.IntEstado;
				objeto.IntMenu = objeto.IntMenu;
				objeto.IdSeguridad = Guid.NewGuid();

				//}
				#endregion


				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdCategoria);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblCategoriasProd Actualizar(TblCategoriasProd objeto)
		{
			TblCategoriasProd objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");



				objeto_retorno = Consultar(objeto.StrIdCategoria);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");


				#region Validar Edición 
				//Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
				//es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
				//if (autenticacion.App_Edicion_Codigo >= 1)
				//{
				objeto_retorno.IntEstado = objeto.IntEstado;

				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.StrIdCategoriaPadre = objeto.StrIdCategoriaPadre;
				objeto_retorno.IntMenu = objeto.IntMenu;
				objeto_retorno.IdSeguridad = objeto.IdSeguridad;

				//}

				#endregion




				objeto_retorno = this.Edit(objeto_retorno);



			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdCategoria);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCategoriasProd Eliminar(TblCategoriasProd objeto)
		{
			TblCategoriasProd objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdCategoria);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


	}
}
