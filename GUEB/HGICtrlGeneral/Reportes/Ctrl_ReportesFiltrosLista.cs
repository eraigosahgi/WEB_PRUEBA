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
    public class Ctrl_ReportesFiltrosLista : BaseObject<TblReportesFiltrosLista>
    {

        #region Constructores 

        public Ctrl_ReportesFiltrosLista(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblReportesFiltrosLista
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesFiltrosLista Insertar(TblReportesFiltrosLista objeto)
        {
            TblReportesFiltrosLista objeto_retorno = null;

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
        /// Actualiza un registro existente en TblReportesFiltrosLista
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesFiltrosLista Actualizar(TblReportesFiltrosLista objeto)
        {
            TblReportesFiltrosLista objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrIdReporte", objeto.StrIdReporte),
                    new SqlParameter("@StrCampoFiltro", objeto.StrCampoFiltro),
                    new SqlParameter("@StrValor", objeto.StrValor),
                    new SqlParameter("@StrDescripcion", objeto.StrDescripcion),                    
                };

                string sql_script = string.Format("UPDATE TblReportesFiltrosLista set ")
                + "StrIdReporte = @StrIdReporte, "
                + "StrCampoFiltro = @StrCampoFiltro, "
                + "StrValor = @StrValor, "
                + "StrDescripcion = @StrDescripcion "                
                + "WHERE IdSeguridad = @IdSeguridad";

                var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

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
        /// Elimina un registro en TblReportesFiltrosLista
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesFiltrosLista Eliminar(TblReportesFiltrosLista objeto)
        {
            TblReportesFiltrosLista objeto_retorno = null;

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
        public List<TblReportesFiltrosLista> Consultar()
        {
            var datos = (from item in context.TblReportesFiltrosLista
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        public List<TblReportesFiltrosLista> Consultar(string reporte)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblReportesFiltrosLista.Include("TblReportesFiltrosListaLista")
                         where item.StrIdReporte == reporte
                         select item).ToList();

            return datos;
        }


        public List<TblReportesFiltrosLista> ConsultarXIdSeguridad(Guid plantilla)
        {
            var datos = (from item in context.TblReportesFiltrosLista
                         where item.IdSeguridad == plantilla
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
                    resultado = DataSourceLoader.Load(context.TblReportesFiltrosLista, loadOptions);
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
        /// Consulta Generica por devexpress de filtros y paginacion
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>resultado</returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, string reporte)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblReportesFiltrosLista.Where(item => item.StrIdReporte.Equals(reporte)), loadOptions);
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
        public TblReportesFiltrosLista Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblReportesFiltrosLista
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        ///// <summary>
        ///// Obtiene el id del origen de datos(Reporte), segun el grupo
        ///// </summary>
        ///// <param name="grupo">StrGrupo</param>
        ///// <returns>StrIdReporte</returns>
        //public string ConsultarReporteSubXGrupo(string grupo)
        //{
        //    var datos = (from item in context.TblReportesFiltrosLista
        //                 where item.StrSubGrupo.Equals(grupo)
        //                 select item.StrIdReporte).FirstOrDefault();

        //    return datos;
        //}

        ///// <summary>
        ///// Obtiene la lista de guid de Reportes aplicativos por Subgrupo
        ///// </summary>
        ///// <param name="subgrupo">subgrupo</param>
        ///// <returns>List<Guid></returns>
        //public List<Guid> ObtenerXSubGrupo(string subgrupo)
        //{
        //    List<Guid> datos = (from item in context.TblReportesFiltrosLista
        //                        where item.StrSubGrupo.Equals(subgrupo)
        //                        select item.IdSeguridadPlantilla).ToList();
        //    return datos;
        //}

        #endregion

    }
}

