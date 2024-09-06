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


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_Caracteristicas : BaseObject<TblCaracteristicas>
    {

        #region Constructores 

        public Ctrl_Caracteristicas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblCaracteristicas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCaracteristicas Insertar(TblCaracteristicas objeto)
        {
            TblCaracteristicas objeto_retorno = null;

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
        /// Actualiza un registro existente en TblCaracteristicas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCaracteristicas Actualizar(TblCaracteristicas objeto)
        {
            TblCaracteristicas objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdCaracteristica);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                if ((objeto_retorno.StrLinea != objeto.StrLinea) && (objeto_retorno.IntItem != objeto.IntItem))
                {
                    this.Delete(objeto_retorno);
                    objeto_retorno = this.Add(objeto);
                } else
                {
                    //QUITAR CAMPOS NO DESEADOS
                    objeto_retorno.StrIdCaracteristica = objeto.StrIdCaracteristica;
                    objeto_retorno.StrLinea = objeto.StrLinea;
                    objeto_retorno.IntItem = objeto.IntItem;
                    objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                    objeto_retorno.IntCaracteristica = objeto.IntCaracteristica;
                    objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                    objeto_retorno = this.Edit(objeto_retorno);
                }
        
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Elimina un registro en TblCaracteristicas
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblCaracteristicas Eliminar(TblCaracteristicas objeto)
        {
            TblCaracteristicas objeto_retorno = null;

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

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
        /// <summary>
		/// Obtiene los datos de la categoría por código.
		/// </summary>
		/// <param name="StrIdCaracteristica"></param>
		/// <returns></returns>
		public TblCaracteristicas Consultar(string StrIdCaracteristica)
        {
            var datos = (from item in context.TblCaracteristicas
                         where item.StrIdCaracteristica.Equals(StrIdCaracteristica)
                         select item).FirstOrDefault();

            return datos;
        }
        /// <summary>
        /// Consultar por guid de seguridad
        /// </summary>
        /// <param name="StrIdCaracteristica"></param>
        /// <returns></returns>
        public TblCaracteristicas Consultar(Guid codigo)
        {
            var datos = (from item in context.TblCaracteristicas
                         where item.IdSeguridad.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
		/// Obtiene la lista de categorías de Base de datos.
		/// </summary>
		/// <returns></returns>
		public List<TblCaracteristicas> Consultar()
        {
            var datos = (from item in context.TblCaracteristicas
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblCaracteristicas, loadOptions);
                    return resultado;
                }
                catch (Exception e)
                {
                    throw new ApplicationException(e.Message, e.InnerException);
                }
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        ///// <summary>
        ///// Obtiene datos por cÃ³digo
        ///// </summary>
        ///// <param name="IdSeguridad">cÃ³digo</param>
        ///// <returns>datos</returns>
        //public TblCaracteristicas Consultar(Guid IdSeguridad)
        //{
        //    if (IdSeguridad == null)
        //        throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

        //    var datos = (from item in context.TblCaracteristicas
        //                     //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
        //                 where item.IdSeguridad == IdSeguridad
        //                 select item).FirstOrDefault();

        //    return datos;
        //}

        #endregion

    }
}

