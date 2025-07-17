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
    public class  Ctrl_ProductosTipos : BaseObject<TblTipos>
    {

        #region Constructores 

        public  Ctrl_ProductosTipos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTipos Insertar(TblTipos objeto)
        {
            TblTipos objeto_retorno = null;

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
        public TblTipos Actualizar(TblTipos objeto)
        {
            TblTipos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdTipo);
                if (objeto_retorno == null)

                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrIdTipo = objeto.StrIdTipo;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrConcepto = objeto.StrConcepto;
                objeto_retorno.StrConceptoAux = objeto.StrConceptoAux;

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
        public TblTipos Eliminar(TblTipos objeto)
        {
            TblTipos objeto_retorno = null;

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

		public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool todos = false)
		{
			try
			{
				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;
				try
				{
					resultado = DataSourceLoader.Load(context.TblTipos, loadOptions);

                    if (todos && loadOptions.Skip == 0)
                    {
                        var todosItem = new
                        {
                            StrIdTipo = "*",
                            StrDescripcion = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                        };

                        var tiposList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        tiposList.Insert(0, todosItem);

                        resultado.data = tiposList;
                        resultado.totalCount = tiposList.Count;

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

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTipos> Consultar()
        {
            var datos = (from item in context.TblTipos
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTipos Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTipos
                         where item.StrIdTipo.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista datos por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns></returns>
        public List<TblTipos> ConsultarLista(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblTipos
                         where (item.StrIdTipo.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        #endregion Consular

    }
}
