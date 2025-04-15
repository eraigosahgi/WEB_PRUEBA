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
    public class Ctrl_ReportesAplicacion : BaseObject<TblReportesAplicacion>
    {

        #region Constructores 

        public Ctrl_ReportesAplicacion(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblReportesAplicacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesAplicacion Insertar(TblReportesAplicacion objeto)
        {
            TblReportesAplicacion objeto_retorno = null;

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
        /// Actualiza un registro existente en TblReportesAplicacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesAplicacion Actualizar(TblReportesAplicacion objeto)
        {
            TblReportesAplicacion objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrIdReporte", objeto.StrIdReporte),
                    new SqlParameter("@Aplicacion", objeto.Aplicacion),
                    new SqlParameter("@StrGrupo", objeto.StrGrupo),
                    new SqlParameter("@StrSubGrupo", objeto.StrSubGrupo),
                    new SqlParameter("@IntEdicion", objeto.IntEdicion)
                };

                string sql_script = string.Format("UPDATE TblReportesAplicacion set ")
                + "StrIdReporte = @StrIdReporte, "
                + "Aplicacion = @Aplicacion, "
                + "StrGrupo = @StrGrupo, "
                + "StrSubGrupo = @StrSubGrupo, "
                + "IntEdicion = @IntEdicion "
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
        /// Elimina un registro en TblReportesAplicacion
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesAplicacion Eliminar(TblReportesAplicacion objeto)
        {
            TblReportesAplicacion objeto_retorno = null;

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
        public List<TblReportesAplicacion> Consultar()
        {
            var datos = (from item in context.TblReportesAplicacion
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        public List<TblReportesAplicacion> Consultar(string reporte)
        {
            var datos = (from item in context.TblReportesAplicacion
                         where item.StrIdReporte == reporte
                         select item).ToList();

            return datos;
        }


        public List<TblReportesAplicacion> ConsultarXIdSeguridad(Guid plantilla)
        {
            var datos = (from item in context.TblReportesAplicacion
                         where item.IdSeguridadPlantilla == plantilla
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
                    resultado = DataSourceLoader.Load(context.TblReportesAplicacion, loadOptions);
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
                    resultado = DataSourceLoader.Load(context.TblReportesAplicacion.Where(item => item.StrIdReporte.Equals(reporte)), loadOptions);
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
        public TblReportesAplicacion Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblReportesAplicacion
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene el id del origen de datos(Reporte), segun el grupo
        /// </summary>
        /// <param name="grupo">StrGrupo</param>
        /// <returns>StrIdReporte</returns>
        public string ConsultarReporteSubXGrupo(string grupo)
        {
            var datos = (from item in context.TblReportesAplicacion
                         where item.StrSubGrupo.Equals(grupo)
                         select item.StrIdReporte).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene la lista de guid de Reportes aplicativos por Subgrupo
        /// </summary>
        /// <param name="subgrupo">subgrupo</param>
        /// <returns>List<Guid></returns>
        public List<Guid> ObtenerXSubGrupo(string subgrupo, int edicion)
        {
            List<Guid> datos = (from item in context.TblReportesAplicacion
                                where item.StrSubGrupo.Equals(subgrupo)
                                && item.IntEdicion <= edicion
                                select item.IdSeguridadPlantilla).ToList();
            return datos;
        }

        #endregion

    }
}

