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
    public class Ctrl_ReferenciaMarca : BaseObject<TblReferenciaMarca>
    {

        #region Constructores 

        public Ctrl_ReferenciaMarca(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblReferenciaMarca
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciaMarca Insertar(TblReferenciaMarca objeto)
        {
            TblReferenciaMarca objeto_retorno = null;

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
        /// Actualiza un registro existente en TblReferenciaMarca
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciaMarca Actualizar(TblReferenciaMarca objeto)
        {
            TblReferenciaMarca objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdReferenciaMarca);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdReferenciaMarca = objeto.StrIdReferenciaMarca;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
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
        /// Elimina un registro en TblReferenciaMarca
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReferenciaMarca Eliminar(TblReferenciaMarca objeto)
        {
            TblReferenciaMarca objeto_retorno = null;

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
        public List<TblReferenciaMarca> Consultar()
        {
            var datos = (from item in context.TblReferenciaMarca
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
                    resultado = DataSourceLoader.Load(context.TblReferenciaMarca, loadOptions);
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
        public TblReferenciaMarca Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblReferenciaMarca
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.StrIdReferenciaMarca == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Obtiene las marcas de referencia por código.
        /// </summary>
        /// <param name="codigo_marca_referencia">codigo_marca_referencia</param>
        /// <returns>las marcas de referencia por código</returns>
        public List<TblReferenciaMarca> ConsultarLista(string codigo_marca_referencia)
        {
            var datos = (from item in context.TblReferenciaMarca
                         where (item.StrIdReferenciaMarca.Equals(codigo_marca_referencia) || codigo_marca_referencia.Equals("*"))
                         && (item.StrDescripcion.Equals(codigo_marca_referencia) || codigo_marca_referencia.Equals("*"))
                         select item).ToList();
            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la marca referencia por codigo
        /// </summary>
        /// <param name="codigo_marca">codigo_marca</param>
        /// <returns>Marca referencia por codigo</returns>
        public MarcaReferencia Obtener(string codigo_marca)
        {
            try
            {
                MarcaReferencia marcas = (from marca in context.TblReferenciaMarca
                                          where (marca.StrIdReferenciaMarca.Equals(codigo_marca) || codigo_marca.Equals("*"))
                                          select new MarcaReferencia
                                          {
                                              CodigoMarcaReferencia = marca.StrIdReferenciaMarca,
                                              Descripcion = marca.StrDescripcion
                                          }).FirstOrDefault();

                return marcas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}

