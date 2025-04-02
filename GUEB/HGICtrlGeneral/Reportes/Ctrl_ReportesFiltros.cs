using DevExpress.DataAccess.Sql;
using DevExpress.DataAccess.ConnectionParameters;
using System.Xml.Linq;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
    public class Ctrl_ReportesFiltros : BaseObject<TblReportesFiltros>
    {

        #region Constructores 

        public Ctrl_ReportesFiltros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblReportesFiltros
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesFiltros Insertar(TblReportesFiltros objeto)
        {
            TblReportesFiltros objeto_retorno = null;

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
        /// Actualiza un registro existente en TblReportesFiltros
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesFiltros Actualizar(TblReportesFiltros objeto)
        {
            TblReportesFiltros objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros	
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                  
                    new SqlParameter("@StrCampoFiltro", objeto.StrCampoFiltro),
                    new SqlParameter("@StrTipoFiltro", objeto.StrTipoFiltro),
                    new SqlParameter("@StrFiltroTabla", objeto.StrFiltroTabla),
                    new SqlParameter("@StrFiltroCampoValor", objeto.StrFiltroCampoValor),
                    new SqlParameter("@StrFiltroCampoDescripcion", objeto.StrFiltroCampoDescripcion)                    
                };

                string sql_script = string.Format("UPDATE TblReportesFiltros set ")                
                + "StrCampoFiltro = @StrCampoFiltro, "
                + "StrTipoFiltro = @StrTipoFiltro, "
                + "StrFiltroTabla = @StrFiltroTabla, "
                + "StrFiltroCampoValor = @StrFiltroCampoValor, "
                + "StrFiltroCampoDescripcion = @StrFiltroCampoDescripcion "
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
        /// Elimina un registro en TblReportesFiltros
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblReportesFiltros Eliminar(TblReportesFiltros objeto)
        {
            TblReportesFiltros objeto_retorno = null;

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
        public List<TblReportesFiltros> Consultar()
        {
            var datos = (from item in context.TblReportesFiltros
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reporte"></param>
        /// <returns></returns>
        public List<TblReportesFiltros> Consultar(string reporte)
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblReportesFiltros.Include("TblReportesFiltrosLista")
                         where item.StrIdReporte == reporte
                         select item).ToList();

            return datos;
        }

       


        public List<TblReportesFiltros> ConsultarXIdSeguridad(Guid plantilla)
        {
            var datos = (from item in context.TblReportesFiltros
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
                    resultado = DataSourceLoader.Load(context.TblReportesFiltros, loadOptions);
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
                    resultado = DataSourceLoader.Load(context.TblReportesFiltros.Where(item => item.StrIdReporte.Equals(reporte)), loadOptions);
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
        public TblReportesFiltros Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblReportesFiltros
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
        //    var datos = (from item in context.TblReportesFiltros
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
        //    List<Guid> datos = (from item in context.TblReportesFiltros
        //                        where item.StrSubGrupo.Equals(subgrupo)
        //                        select item.IdSeguridadPlantilla).ToList();
        //    return datos;
        //}
        public class TablaMetadataDto
        {
            public string NombreTabla { get; set; }
        }
        public LoadResult ObtenerTablasEF6(DataSourceLoadOptions loadOptions)
        {
            var objectContext = ((IObjectContextAdapter)context).ObjectContext;

            var query = objectContext.MetadataWorkspace
                .GetItems<EntityContainer>(DataSpace.SSpace)
                .SelectMany(c => c.BaseEntitySets)
                .Where(s => s.BuiltInTypeKind == BuiltInTypeKind.EntitySet)
                .Select(s => new TablaMetadataDto
                {
                    NombreTabla = s.Table ?? s.Name
                })
                .AsQueryable(); // ⬅ Esto es clave

            return DataSourceLoader.Load(query, loadOptions); // ⬅ Aplica filtros, ordenamiento, etc.
        }


        public class CampoMetadataDto
        {
            public string NombreColumna { get; set; }           
        }

        public LoadResult ObtenerCamposDeTabla(string tabla, DataSourceLoadOptions loadOptions)
        {
            var query = context.Database.SqlQuery<CampoMetadataDto>(
                @"SELECT COLUMN_NAME AS NombreColumna                
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @p0", tabla)
                .AsQueryable(); // Para que DataSourceLoader pueda aplicar filtros

            return DataSourceLoader.Load(query, loadOptions);
        }

        public LoadResult ObtenerCamposDeTabla2( DataSourceLoadOptions loadOptions)
        {
            var query = context.Database.SqlQuery<CampoMetadataDto>(
                @"SELECT COLUMN_NAME AS NombreColumna                
                FROM INFORMATION_SCHEMA.COLUMNS")
                .AsQueryable(); // Para que DataSourceLoader pueda aplicar filtros

            return DataSourceLoader.Load(query, loadOptions);
        }
      
        public List<CampoMetadataDto> ObtenerParametros(string script_sql, ModeloAutenticacion auth)
        {


            MsSqlConnectionParameters connectionParameters = new MsSqlConnectionParameters(auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, MsSqlAuthorizationType.SqlServer);

            DevExpress.DataAccess.Sql.SqlDataSource ds = new DevExpress.DataAccess.Sql.SqlDataSource(connectionParameters);

            List<CampoMetadataDto> lista = new List<CampoMetadataDto>();


            ///***************************************************************               
            if (!string.IsNullOrEmpty(script_sql))
            {
                ds.LoadFromXml(XElement.Parse(script_sql));
                SelectQuery query = ds.Queries[0] as SelectQuery;

                var lista_parametros = query.Parameters;

                foreach (DevExpress.DataAccess.Sql.QueryParameter item in lista_parametros)
                {

                    if (item.Name != "" && item.Name != "Empresa" && item.Name != "FechaDesde" && item.Name != "FechaHasta")
                    {
                        CampoMetadataDto campo = new CampoMetadataDto();
                        campo.NombreColumna = item.Name;
                        lista.Add(campo);
                    }
                }

                return lista;
            }

            return lista;

        }

        #endregion

    }
}

