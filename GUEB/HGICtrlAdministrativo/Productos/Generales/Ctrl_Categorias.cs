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

                objeto.StrIdCategoria = objeto.StrIdCategoria;
                objeto.StrDescripcion = objeto.StrDescripcion;
                objeto.StrIdCategoriaPadre = objeto.StrIdCategoriaPadre;
                objeto.IntEstado = objeto.IntEstado;
                objeto.IntMenu = objeto.IntMenu;
                objeto.IdSeguridad = Guid.NewGuid();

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

                objeto_retorno.IntEstado = objeto.IntEstado;

                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrIdCategoriaPadre = objeto.StrIdCategoriaPadre;
                objeto_retorno.IntMenu = objeto.IntMenu;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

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
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de la categoría del producto o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblCategoriasProd</returns>
        public List<TblCategoriasProd> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblCategoriasProd
                         where (item.StrIdCategoria.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de la categoría del estado, menu o uno especifico por código
        /// </summary>
        /// <param name="codigo">estado, menu</param>
        /// <returns>Lista de TblCategoriasProd</returns>
        public List<TblCategoriasProd> ConsultarPorEstadoMenu(string estado, string menu)
        {
            if (string.IsNullOrEmpty(estado))
                throw new ApplicationException("No se encontró el código.");

            bool _estado = false;
            bool.TryParse(estado, out _estado);

            if (estado.Equals("1"))
                _estado = true;
            else if (estado.Equals("0"))
                _estado = false;

            // estado = IntEstado (0:inactivo - 1:activo)				
            bool _menu = false;
            bool.TryParse(estado, out _menu);

            if (menu.Equals("1"))
                _menu = true;
            else if (menu.Equals("0"))
                _menu = false;

            var datos = (from item in context.TblCategoriasProd
                         where (item.IntEstado == _estado || estado.Equals("*"))
                         && (item.IntMenu == _menu || menu.Equals("*"))
                         orderby item.StrIdCategoria ascending
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las dependencias de una categoría
        /// </summary>
        /// <param name="codigo_categoria">codigo_categoria</param>
        /// <returns>Dependencias de una categoría</returns>
        public List<TblCategoriasProd> ObtenerDependencias(string codigo_categoria)
        {
            try
            {
                var lista_dependencias = (from categorias in context.TblCategoriasProd
                                         where categorias.StrIdCategoriaPadre.Equals(codigo_categoria)
                                         select categorias).ToList();

                return lista_dependencias;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #endregion
    }
}
