using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_Fuentes : BaseObject<TblFuentes>
    {

        #region Constructores 

        public Ctrl_Fuentes(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblFuentes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblFuentes Insertar(TblFuentes objeto)
        {
            TblFuentes objeto_retorno = null;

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
        /// Actualiza un registro existente en TblFuentes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblFuentes Actualizar(TblFuentes objeto)
        {
            TblFuentes objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdFuente);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IdFuente = objeto.IdFuente;
                objeto_retorno.Descripcion = objeto.Descripcion;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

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
        /// Elimina un registro en TblFuentes
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblFuentes Eliminar(TblFuentes objeto)
        {
            TblFuentes objeto_retorno = null;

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
        public List<TblFuentes> Consultar()
        {
            var datos = (from item in context.TblFuentes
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
                    resultado = DataSourceLoader.Load(context.TblFuentes, loadOptions);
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

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblFuentes Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblFuentes
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdFuente == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la fuente por Código
        /// </summary>
        /// <param name="codigo_fuente">codigo_fuente</param>
        /// <returns>Fuentes</returns>
        public Fuente ObtenerFuente(string codigo_fuente)
        {
            try
            {
                Fuente fuentes = (from _fuentes in context.TblFuentes
                                  where _fuentes.IdFuente.Equals(codigo_fuente)
                                  select new Fuente
                                  {
                                      CodigoFuente = _fuentes.IdFuente,
                                      Descripcion = _fuentes.Descripcion
                                  }).FirstOrDefault();

                return fuentes;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        ///  ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la fuente por Código
        /// </summary>
        /// <param name="codigo_fuente">codigo_fuente</param>
        /// <returns>Fuente por Código</returns>
        public List<TblFuentes> ConsultarLista(string codigo_fuente)
        {
            try
            {
                var datos = (from item in context.TblFuentes
                                  where (item.IdFuente.Equals(codigo_fuente) || codigo_fuente.Equals("*"))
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

