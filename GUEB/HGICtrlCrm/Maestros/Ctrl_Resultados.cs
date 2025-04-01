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
    public class Ctrl_Resultados : BaseObject<TblResultados>
    {

        #region Constructores 

        public Ctrl_Resultados(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblResultados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblResultados Insertar(TblResultados objeto)
        {
            TblResultados objeto_retorno = null;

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
        /// Actualiza un registro existente en TblResultados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblResultados Actualizar(TblResultados objeto)
        {
            TblResultados objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.IdResultado);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.IdResultado = objeto.IdResultado;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntTipo = objeto.IntTipo;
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
        /// Elimina un registro en TblResultados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblResultados Eliminar(TblResultados objeto)
        {
            TblResultados objeto_retorno = null;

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
        public List<TblResultados> Consultar()
        {
            var datos = (from item in context.TblResultados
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
                    resultado = DataSourceLoader.Load(context.TblResultados, loadOptions);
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
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblResultados Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblResultados
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA 
                         where item.IdResultado == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el resultado por Código
        /// </summary>
        /// <param name="codigo_resultado">codigo_resultado</param>
        /// <returns>Resutaldos</returns>
        public Resultado ObtenerResultado(string codigo_resultado)
        {
            try
            {
                Resultado resultados = (from _resultado in context.TblResultados
                                        where _resultado.IdResultado.Equals(codigo_resultado)
                                        select new Resultado
                                        {
                                            CodigoResultado = _resultado.IdResultado,
                                            Descripcion = _resultado.StrDescripcion
                                        }).FirstOrDefault();

                return resultados;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos del resultados por código
        /// </summary>
        /// <param name="codigo_resultado">codigo_resultado</param>
        /// <returns>Resultados por código</returns>
        public List<TblResultados> ConsultarLista(string codigo_resultado)
        {
            try
            {
                var datos = (from item in context.TblResultados
                             where (item.IdResultado.Equals(codigo_resultado) || codigo_resultado.Equals("*"))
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

