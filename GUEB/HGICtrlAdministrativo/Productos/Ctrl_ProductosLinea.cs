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
	public class Ctrl_ProductosLinea : BaseObject<TblLineas>
	{

		#region Constructores 

		public Ctrl_ProductosLinea(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblLineas Insertar(TblLineas objeto)
		{
			TblLineas objeto_retorno = null;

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

		#endregion Insertar

		#region Actualizar


		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblLineas Actualizar(TblLineas objeto)
		{
			TblLineas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdLinea);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.IntUVT = objeto.IntUVT;
                objeto_retorno.IntDescuento = objeto.IntDescuento;
                objeto_retorno.IntDescuentoMax = objeto.IntDescuentoMax;

                objeto_retorno = this.Edit(objeto_retorno);

			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}

		#endregion Actualizar

		#region Eliminar
		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblLineas Eliminar(TblLineas objeto)
		{
			TblLineas objeto_retorno = null;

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

		#endregion Eliminar

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblLineas> Consultar()
		{
			var datos = (from item in context.TblLineas
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblLineas Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblLineas
						 where item.StrIdLinea.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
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
					resultado = DataSourceLoader.Load(context.TblLineas, loadOptions);

                    if (todos)
                    {
                        var todosItem = new
                        {
                            StrIdLinea = "*",
                            StrDescripcion = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                            Imagen = (string)null,
                            IntDescuento = 0,
                            IntDescuentoMax = 0,
                            IntPorcentaje = 0,
                            IntUVT = 0,
                            IntVendedorDetalle = 0,
                            IntVerGrupo = 0,
                            TblListaChequeo = new List<object>(),  
                            TblProductos = new List<object>()
                        };

                        var lineasList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        lineasList.Insert(0, todosItem);

                        resultado.data = lineasList;
                        resultado.totalCount = lineasList.Count;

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
        #endregion Consular

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la información del Maestro de Lineas
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Maestro de Lineas</returns>
        public List<TblLineas> ObtenerTodo(string codigo)
        {
            try
            {
                var datos = (from item in context.TblLineas
                             where (item.StrIdLinea.Equals(codigo) || codigo.Equals("*"))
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
