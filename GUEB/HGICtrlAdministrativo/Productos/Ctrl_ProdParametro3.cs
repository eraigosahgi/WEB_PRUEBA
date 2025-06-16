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

namespace HGICtrlGeneral.Terceros
{
    public class Ctrl_ProdParametro3 : BaseObject<TblProdParametro3>
    {

        #region Constructores 

        public Ctrl_ProdParametro3(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblProdParametro3> Consultar()
        {
            var datos = (from item in context.TblProdParametro3
                         select item).ToList();

            return datos;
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
                    resultado = DataSourceLoader.Load(context.TblProdParametro3, loadOptions);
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
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblProdParametro3 Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblProdParametro3
                         where item.StrIdPParametro.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblProdParametro3
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProdParametro3 Insertar(TblProdParametro3 objeto)
        {
            TblProdParametro3 objeto_retorno = null;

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
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualiza un registro existente en TblProdParametro3
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblProdParametro3 Actualizar(TblProdParametro3 objeto)
        {
            TblProdParametro3 objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdPParametro);
                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrIdPParametro = objeto.StrIdPParametro;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;

                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region
        /// <summary>
		/// Elimina registros en TblProdParametro3
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblProdParametro3 Eliminar(TblProdParametro3 objeto)
        {
            TblProdParametro3 objeto_retorno = null;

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

        #endregion
        
        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos del Maestro de Parametro 3 de los Productos.        
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Datos del Maestro de Parametro 3 de los Productos.</returns>
        public List<TblProdParametro3> ObtenerTodo(string codigo)
        {
            var _retorno = (from item in context.TblProdParametro3
                            where (item.StrIdPParametro.Equals(codigo) || codigo.Equals("*"))
                            select item).ToList();

            return _retorno;
        }

        #endregion

    }
}


