using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlCrm
{
    public class Ctrl_EstadosXTipoEvento : BaseObject<TblEstadosXTipoEvento>
	{

		#region Constructores 

		public Ctrl_EstadosXTipoEvento(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblEstadosXTipoEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblEstadosXTipoEvento Insertar(TblEstadosXTipoEvento objeto)
		{
			TblEstadosXTipoEvento objeto_retorno = null;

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
        /// Actualiza un registro existente en TblEstadosXTipoEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblEstadosXTipoEvento Actualizar(TblEstadosXTipoEvento objeto)
		{
			TblEstadosXTipoEvento objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                //Se crea lista de parametros
                List<SqlParameter> sql_parametros = new List<SqlParameter>()
                {
                    new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                    new SqlParameter("@StrTipoEvento", objeto.StrTipoEvento),
                    new SqlParameter("@StrEstado", objeto.StrEstado),
                    new SqlParameter("@IntOrden", objeto.IntOrden),

                };

                string sql_script = string.Format("UPDATE TblEstadosXTipoEvento set ")
                + "StrTipoEvento = @StrTipoEvento, "
                + "StrEstado = @StrEstado, "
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
		/// Elimina un registro en TblEstadosXTipoEvento
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblEstadosXTipoEvento Eliminar(Guid StrIdSeguridad)
		{
			TblEstadosXTipoEvento objeto_retorno = null;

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
		public List<TblEstadosXTipoEvento> Consultar()
		{
			var datos = (from item in context.TblEstadosXTipoEvento
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblEstadosXTipoEvento Consultar(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblEstadosXTipoEvento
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
                    resultado = DataSourceLoader.Load(context.TblEstadosXTipoEvento, loadOptions);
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
        public TblEstadosXTipoEvento Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblEstadosXTipoEvento
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }

		#endregion		
	
	}
}

