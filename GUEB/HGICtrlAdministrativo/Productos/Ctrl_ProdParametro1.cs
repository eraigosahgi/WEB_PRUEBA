using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_ProdParametro1 : BaseObject<TblProdParametro1>
	{

		#region Constructores 

		public Ctrl_ProdParametro1(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblProdParametro1 Insertar(TblProdParametro1 objeto)
		{
			TblProdParametro1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}


		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblProdParametro1 Actualizar(TblProdParametro1 objeto)
		{
			TblProdParametro1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdPParametro1);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno.StrDescripcion = objeto.StrDescripcion;

				objeto_retorno = this.Edit(objeto_retorno);

			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblProdParametro1 Eliminar(TblProdParametro1 objeto)
		{
			TblProdParametro1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblProdParametro1> Consultar()
		{
			var datos = (from item in context.TblProdParametro1
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblProdParametro1 Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblProdParametro1
						 where item.StrIdPParametro1.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		public List<TblProdParametro1> ConsultarPorProductos(string lista_productos)
		{
			try
			{
				List<string> list_productos = Cl_Coleccion.ConvertirLista(lista_productos, ',');

				var datos = (from item in context.TblProdParametro1
							 join producto in context.TblProductos on item.StrIdPParametro1 equals producto.StrPParametro1
							 where (lista_productos != "*") ? list_productos.Contains(producto.StrIdProducto) : item.StrIdPParametro1 != null
							 select item).Distinct().ToList();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblProdParametro1, loadOptions);


                    if (todos && loadOptions.Skip == 0)
                    {
                        var todosItem = new
                        {
                            StrIdPParametro1 = "*",
                            StrDescripcion = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                        };

                        var prodparam1List = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        prodparam1List.Insert(0, todosItem);

                        resultado.data = prodparam1List;
                        resultado.totalCount = prodparam1List.Count;

                    }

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

        #region Servicio web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos del Maestro de Parametro 1 de los Productos.
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Maestro de Parametro 1 de los Productos</returns>
        public List<TblProdParametro1> ObtenerTodo(string codigo)
        {
            try
            {
                var datos = (from item in context.TblProdParametro1
                             where (item.StrIdPParametro1.Equals(codigo) || codigo.Equals("*"))
                             select item).ToList();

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
