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

namespace HGICtrlGeneral.Terceros
{
	public class Ctrl_Parametro1Terceros : BaseObject<TblTerParametro1>
	{

		#region Constructores 

		public Ctrl_Parametro1Terceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Intersar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Insertar(TblTerParametro1 objeto)
		{
			TblTerParametro1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				//string mensaje_adicional = string.Empty;

                throw new ApplicationException(e.Message, e.InnerException);
                //if (objeto != null)
                //	mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdParametro);

                //ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

			return objeto_retorno;
		}
        #endregion

        #region Actualizar
        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <param name="codigo">código actual</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Actualizar(TblTerParametro1 objeto)
		{
			TblTerParametro1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(objeto.StrIdParametro);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrIdParametro = objeto.StrIdParametro;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.IdSeguridad = objeto.IdSeguridad;

                objeto_retorno = this.Edit(objeto_retorno);

                ////if (string.IsNullOrEmpty(codigo))
                ////	codigo = objeto.StrIdParametro;

                ////Se crea lista de parametros	
                //List<SqlParameter> sql_parametros = new List<SqlParameter>()
                //{
                //	//new SqlParameter("@codigo", codigo),
                //                new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
                //                new SqlParameter("@StrIdParametro", objeto.StrIdParametro),
                //	new SqlParameter("@StrDescripcion", objeto.StrDescripcion),

                //};

                ////string cambio_codigo = (codigo != objeto.StrIdParametro) ? "StrIdParametro = @StrIdParametro," : string.Empty;

                //string sql_script = string.Format("UPDATE TblTerParametro1 set ")
                //+ "StrIdParametro = @StrIdParametro, "
                //            + "StrDescripcion = @StrDescripcion "			
                //+ "WHERE IdSeguridad = @IdSeguridad";

                //var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

                ////objeto_retorno = Consultar(objeto.StrIdParametro);

            }
			catch (Exception e)
			{
				//string mensaje_adicional = string.Empty;

                throw new ApplicationException(e.Message, e.InnerException);
                //if (objeto != null)
                //	mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdParametro);

                //ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

			return objeto_retorno;
		}
        #endregion

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Eliminar(TblTerParametro1 objeto)
		{
			TblTerParametro1 objeto_retorno = null;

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
                //string mensaje_adicional = string.Empty;

                //if (objeto != null)
                //	mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdParametro);

                //ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
            }

			return objeto_retorno;
		}
        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblTerParametro1> Consultar()
		{
			var datos = (from item in context.TblTerParametro1
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// Obtiene la lista de los tipos de terceros.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblTerParametro1, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblTerParametro1 Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTerParametro1
						 where item.StrIdParametro.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// Obtiene datos por cÃ³digo
        /// </summary>
        /// <param name="codigo">cÃ³digo</param>
        /// <returns>datos</returns>
        public TblTerParametro1 Consultar(Guid codigo)
        {
            if (codigo == null)
                throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

            var datos = (from item in context.TblTerParametro1
                         where item.IdSeguridad == codigo
                         select item).FirstOrDefault();

            return datos;
        }
        #endregion

    }
}
