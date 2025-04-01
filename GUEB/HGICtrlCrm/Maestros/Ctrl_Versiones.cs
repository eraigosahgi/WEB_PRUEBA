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
    public class Ctrl_Versiones : BaseObject<TblVersiones>
    {

        #region Constructores 

        public Ctrl_Versiones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblVersiones
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblVersiones Insertar(TblVersiones objeto)
        {
            TblVersiones objeto_retorno = null;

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
        /// Actualiza un registro existente en TblVersiones
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblVersiones Actualizar(TblVersiones objeto)
        {
            TblVersiones objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdVersion);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                //QUITAR CAMPOS NO DESEADOS
                objeto_retorno.StrIdVersion = objeto.StrIdVersion;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IntEstado = objeto.IntEstado;
                objeto_retorno.IntVisibilidad = objeto.IntVisibilidad;
                objeto_retorno.DatFecha = objeto.DatFecha;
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
        /// Elimina un registro en TblVersiones
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblVersiones Eliminar(TblVersiones objeto)
        {
            TblVersiones objeto_retorno = null;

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
        public List<TblVersiones> Consultar()
        {
            var datos = (from item in context.TblVersiones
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
                    resultado = DataSourceLoader.Load(context.TblVersiones, loadOptions);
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
        public TblVersiones Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblVersiones
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.StrIdVersion == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Versiones por Código
        /// </summary>
        /// <param name="codigo_version">codigo_version</param>
        /// <returns>Versiones por Código</returns>
        public List<TblVersiones> ConsultarLista(string codigo_version)
        {
            if (codigo_version == null)
                throw new ApplicationException("No se encontró el codigo_version.");

            var datos = (from item in context.TblVersiones
                         where (item.StrIdVersion.Equals(codigo_version) || codigo_version.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las Versiones por el Código
        /// </summary>
        /// <param name="codigo_version">codigo_version</param>
        /// <returns>Versiones por el Código</returns>
        public Versiones Obtener(string codigo_version)
        {
            Versiones datos = (from item in context.TblVersiones
                                  where item.StrIdVersion.Equals(codigo_version) || codigo_version.Equals("*")
                                  select new Versiones
                                  {
                                      CodigoVersion = item.StrIdVersion,
                                      Descripcion = item.StrDescripcion,
                                      Estado = item.IntEstado,
                                      Visibilidad = item.IntVisibilidad
                                  }).FirstOrDefault();

            return datos;
        }

        #endregion

    }
}

