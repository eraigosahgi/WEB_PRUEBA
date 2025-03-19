using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_ActividadTipoEvento : BaseObject<TblActividadTipoEvento>
	{

		#region Constructores 

		public Ctrl_ActividadTipoEvento(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblActividadTipoEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblActividadTipoEvento Insertar(TblActividadTipoEvento objeto)
		{
			TblActividadTipoEvento objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                if(objeto.IntOrden == null)
                {
                    objeto.IntOrden = 0;
                }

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
        /// Actualiza un registro existente en TblActividadTipoEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblActividadTipoEvento Actualizar(TblActividadTipoEvento objeto)
		{
			TblActividadTipoEvento objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTipoEvento", objeto.StrTipoEvento),
                    new SqlParameter("@StrActividad", objeto.StrActividad),
                    new SqlParameter("@IntOrden", objeto.IntOrden),

                };

                string sql_script = string.Format("UPDATE TblActividadTipoEvento set ")
                + "StrTipoEvento = @StrTipoEvento, "
                + "StrActividad = @StrActividad, "
                + "IntOrden = @IntOrden "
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
		/// Elimina un registro en TblActividadTipoEvento
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblActividadTipoEvento Eliminar(Guid StrIdSeguridad)
		{
			TblActividadTipoEvento objeto_retorno = null;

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

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>datos</returns>
		public List<TblActividadTipoEvento> Consultar()
		{
			var datos = (from item in context.TblActividadTipoEvento
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblActividadTipoEvento Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblActividadTipoEvento
                         where item.StrTipoEvento.Equals(codigo)
                         select item).FirstOrDefault();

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
                    resultado = DataSourceLoader.Load(context.TblActividadTipoEvento, loadOptions);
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
        public TblActividadTipoEvento Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblActividadTipoEvento
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Actividades por Tipo de Evento
        /// </summary>
        /// <param name="tipo_evento">tipo_evento</param>

        /// <returns>Actividades por tipo Evento</returns>
        public List<ActividadesTipoEvento> ConsultarLista(string tipo_evento)
        {
            try
            {
                List<ActividadesTipoEvento> datos = (from actividad in context.TblActividadTipoEvento
                                                           join evento in context.TblTiposEvento on actividad.StrTipoEvento equals evento.StrIdTipo
                                                           join act in context.TblActividades on actividad.StrActividad equals act.StrIdActividad
                                                           where (actividad.StrTipoEvento == tipo_evento || tipo_evento.Equals("*"))
                                                           orderby actividad.IntOrden ascending
                                                           select new ActividadesTipoEvento
                                                           {
                                                               TipoEvento = actividad.StrTipoEvento,
                                                               DescripcionEvento = evento.StrDescripcion,
                                                               Actividad = actividad.StrActividad,
                                                               DescripcionActividad = act.StrDescripcion,
                                                               Orden = actividad.IntOrden
                                                           }).ToList();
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

