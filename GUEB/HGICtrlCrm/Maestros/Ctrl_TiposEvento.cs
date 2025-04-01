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
    public class Ctrl_TiposEvento : BaseObject<TblTiposEvento>
	{

		#region Constructores 

		public Ctrl_TiposEvento(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblTiposEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblTiposEvento Insertar(TblTiposEvento objeto)
		{
			TblTiposEvento objeto_retorno = null;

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
        /// Actualiza un registro existente en TblTiposEvento
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblTiposEvento Actualizar(TblTiposEvento objeto)
		{
			TblTiposEvento objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrIdTipo);
				
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");
				
				//QUITAR CAMPOS NO DESEADOS
				objeto_retorno.StrIdTipo = objeto.StrIdTipo;
objeto_retorno.StrDescripcion = objeto.StrDescripcion;
objeto_retorno.IntTipo = objeto.IntTipo;
objeto_retorno.IntControl = objeto.IntControl;
objeto_retorno.IntValor = objeto.IntValor;
objeto_retorno.IntEstado = objeto.IntEstado;
objeto_retorno.IntVisibilidad = objeto.IntVisibilidad;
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
		/// Elimina un registro en TblTiposEvento
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblTiposEvento Eliminar(TblTiposEvento objeto)
		{
			TblTiposEvento objeto_retorno = null;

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
		public List<TblTiposEvento> Consultar()
		{
			var datos = (from item in context.TblTiposEvento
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
                    resultado = DataSourceLoader.Load(context.TblTiposEvento, loadOptions);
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
        /// Consulta lista de tipos de caso compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns>Lista con tipos de casos</returns>
        public LoadResult ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                // Declarar variable
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;

                resultado = DataSourceLoader.Load(context.TblTiposEvento, loadOptions);
                return resultado;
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
        public TblTiposEvento Consultar(string codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblTiposEvento
						//MODIFICAR LA PRIMARY KEY SEGUN LA TABLA
                         where item.StrIdTipo == codigo
                         select item).FirstOrDefault();

            return datos;
        }

        #endregion

        #region Servicios web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los tipos de Evento por Visibilidad.
        /// </summary>
        /// <param name="codigo_tipo_evento">codigo_tipo_evento</param>
        /// <param name="visibilidad">visibilidad</param>
        /// <returns>Tipos de Evento por Visibilidad</returns>
        public List<TipoEvento> ConsultarLista(string codigo_tipo_evento, string visibilidad)
        {
            try
            {

                short tipo_visibilidad = -1;
                short.TryParse(visibilidad, out tipo_visibilidad);

                List<TipoEvento> datos = (from item in context.TblTiposEvento
                                                  where (item.StrIdTipo.Equals(codigo_tipo_evento) || codigo_tipo_evento.Equals("*"))
                                                  && (item.IntVisibilidad == tipo_visibilidad || visibilidad.Equals("*"))
                                                  select new TipoEvento
                                                  {
                                                      CodigoTipoEvento = item.StrIdTipo,
                                                      Descripcion = item.StrDescripcion,
                                                      Estado = item.IntEstado,
                                                      Visibilidad = item.IntVisibilidad
                                                  }).ToList();

                return datos;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el Tipo de Evento por con Código
        /// </summary>
        /// <param name="evento">evento</param>
        /// <returns>Tipo de Evento</returns>
        public TipoEvento Obtener(string evento)
        {
            try
            {
                TipoEvento _reporte = (from _evento in context.TblTiposEvento
                                       where _evento.StrIdTipo.Equals(evento)
                                       select new TipoEvento
                                       {
                                           CodigoTipoEvento = _evento.StrIdTipo,
                                           Descripcion = _evento.StrDescripcion,
                                           Estado = _evento.IntEstado,
                                           Visibilidad = _evento.IntVisibilidad
                                       }).FirstOrDefault();

                return _reporte;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion
    }
}

