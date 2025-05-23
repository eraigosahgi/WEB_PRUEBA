using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Drawing;
using HGIData.HGIServiciosWeb;
using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades.Funciones;



//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_AgendaEstados : BaseObject<TblAgendaEstados>
    {

        #region Constructores 

        public Ctrl_AgendaEstados(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblAgendaEstados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblAgendaEstados Insertar(TblAgendaEstados objeto)
        {
            TblAgendaEstados objeto_retorno = null;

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
        /// Actualiza un registro existente en TblAgendaEstados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblAgendaEstados Actualizar(TblAgendaEstados objeto)
        {
            TblAgendaEstados objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrIdArea", objeto.StrIdArea),
                    new SqlParameter("@IntTipo", objeto.IntTipo),
                    new SqlParameter("@IntCodigo", objeto.IntCodigo),
                    new SqlParameter("@StrNombre", objeto.StrNombre),
                    new SqlParameter("@StrValor", objeto.StrValor),

                };

                string sql_script = string.Format("UPDATE TblAgendaEstados set ")
                + "StrIdArea = @StrIdArea, "
                + "IntTipo = @IntTipo, "
                + "IntCodigo = @IntCodigo, "
                + "StrNombre = @StrNombre, "
                + "StrValor = @StrValor "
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
        /// Elimina un registro en TblAgendaEstados
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
        public TblAgendaEstados Eliminar(Guid StrIdSeguridad)
        {
            TblAgendaEstados objeto_retorno = null;

            try
            {
                objeto_retorno = Consultar(StrIdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar relacionados
        /// <summary>
		/// Elimina un registro en TblCajas
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblAgendaEstados EliminarRelacionados(TblAgendaEstados objeto)
        {
            TblAgendaEstados objeto_retorno = null;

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
        public List<TblAgendaEstados> Consultar()
        {
            var datos = (from item in context.TblAgendaEstados
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>datos</returns>
        public TblAgendaEstados Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblAgendaEstados
                         where item.StrIdArea.Equals(codigo)
                         select item).FirstOrDefault();

            return datos;
        }


        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public List<TblAgendaEstados> ConsultarArea(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblAgendaEstados
                         where item.StrIdArea.Equals(codigo)
                         select item).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene datos por area y tipo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public List<TblAgendaEstados> ConsultarAreaTipo(string codigo, int tipo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblAgendaEstados
                         where item.StrIdArea.Equals(codigo)
                         && item.IntTipo == tipo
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
                    resultado = DataSourceLoader.Load(context.TblAgendaEstados, loadOptions);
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
        public LoadResult ObtenerListas(DataSourceLoadOptions loadOptions, string area, int tipo)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblAgendaEstados.Where(x => x.StrIdArea.Equals(area) && x.IntTipo == tipo), loadOptions);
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
        public TblAgendaEstados Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblAgendaEstados
                             //MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la Area Estados por codigo
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <param name="codigo_area">codigo_area</param>
        /// <returns>Area Estados por codigo</returns>

        public AreaEstados ObtenerEstadoPorArea(string codigo, string codigo_area)
        {
            try
            {
                Cl_Colores cl_Colores = new Cl_Colores();

                short codigoarea_new = 0;
                short.TryParse(codigo, out codigoarea_new);

                AreaEstados area_estado = (from _estado in context.TblAgendaEstados
                                           where (_estado.IntCodigo == codigoarea_new || codigo.Equals("*"))
                                           && (_estado.IntTipo == 2)
                                           && (_estado.StrIdArea.Equals(codigo_area) || codigo_area.Equals("*"))
                                           select _estado)
                                            .AsEnumerable()
                                            .Select(_estado => new AreaEstados
                                            {
                                                Codigo = _estado.IntCodigo,
                                                CodigoArea = _estado.StrIdArea,
                                                Tipo = _estado.IntTipo,
                                                Nombre = _estado.StrNombre,
                                                Color = _estado.StrValor,
                                                ColorRgba = cl_Colores.ConvertirColor(_estado.StrValor)
                                            }).FirstOrDefault();

                return area_estado;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las areas clasificacion del area por codigo
        /// </summary>
        /// <param name="codigo"></param>
        /// <param name="codigo_area"></param>
        /// <returns>Clasificacion del area por codigo</returns>
        public AreaClasificacion ObtenerClasificacionPorArea(string codigo, string codigo_area)
        {
            try
            {
                Cl_Colores cl_Colores = new Cl_Colores();

                short codigoclacificacion_new = 0;

                short.TryParse(codigo, out codigoclacificacion_new);

                AreaClasificacion area_clasificacion = (from _clasificacion in context.TblAgendaEstados
                                                        where (_clasificacion.IntCodigo == codigoclacificacion_new || codigo.Equals("*"))
                                                        && (_clasificacion.IntTipo == 1)
                                                        && (_clasificacion.StrIdArea.Equals(codigo_area) || codigo_area.Equals("*"))
                                                        select _clasificacion)
                                                       .AsEnumerable()
                                                       .Select(_clasificacion => new AreaClasificacion
                                                       {
                                                           Codigo = _clasificacion.IntCodigo,
                                                           CodigoArea = _clasificacion.StrIdArea,
                                                           Tipo = _clasificacion.IntTipo,
                                                           Nombre = _clasificacion.StrNombre,
                                                           Color = _clasificacion.StrValor,
                                                           ColorRgba = cl_Colores.ConvertirColor(_clasificacion.StrValor)
                                                       }).FirstOrDefault();

                return area_clasificacion;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene clasificaciones por código y por área
        /// </summary>
        /// <param name="codigo_clasificacion">codigo_clasificacion</param>
        /// <param name="codigo_area">codigo_area</param>
        /// <returns>clasificaciones por código y por área</returns>
        public List<TblAgendaEstados> ConsultarLista(string codigo_clasificacion, string codigo_area)
        {
            try
            {
                short codigo = 0;
                short.TryParse(codigo_clasificacion, out codigo);

                var datos = (from clasificacion in context.TblAgendaEstados
                             join areas in context.TblAreas on clasificacion.StrIdArea equals areas.StrIdArea
                             where (clasificacion.StrIdArea.Equals(codigo_area) || codigo_area.Equals("*"))
                             && (clasificacion.IntCodigo == codigo || codigo_clasificacion.Equals("*"))
                             && clasificacion.IntTipo == 1
                             select clasificacion).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Estado por código y por área
        /// </summary>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <param name="codigo_area">"codigo_area</param>
        /// <returns>Estado por código y por área</returns>
        public List<TblAgendaEstados> ConsultarListaAreaEstado(string codigo_estado, string codigo_area)
        {
            try
            {
                short codigo = 0;
                short.TryParse(codigo_estado, out codigo);

                var datos = (from estado in context.TblAgendaEstados
                             join areas in context.TblAreas on estado.StrIdArea equals areas.StrIdArea
                             where (estado.StrIdArea.Equals(codigo_area) || codigo_area.Equals("*"))
                             && (estado.IntCodigo == codigo || codigo_estado.Equals("*"))
                             && estado.IntTipo == 2
                             select estado).ToList();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los Estados del Área
        /// </summary>
        /// <param name="codigo_area">codigo_area</param>
        /// <returns>Estados del Área</returns>
        public List<TblAgendaEstados> ObtenerPorArea(string codigo_area)
        {
            try
            {
                var datos = (from estado in context.TblAgendaEstados
                             join areas in context.TblAreas on estado.StrIdArea equals areas.StrIdArea
                             where (estado.StrIdArea.Equals(codigo_area) || codigo_area.Equals("*"))
                             && estado.IntTipo == 2
                             select estado).ToList();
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

