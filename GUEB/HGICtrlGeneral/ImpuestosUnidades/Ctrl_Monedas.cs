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

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_Monedas : BaseObject<TblMonedas>
	{
		#region Constructores 

		public Ctrl_Monedas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblMonedas> Consultar()
		{
			var datos = (from item in context.TblMonedas
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblMonedas Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblMonedas
						 where item.StrIdMoneda.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// Obtener lista Monedas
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
                    resultado = DataSourceLoader.Load(context.TblMonedas, loadOptions);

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
        #endregion

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblMonedas Insertar(TblMonedas objeto)
		{
			TblMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblMonedas Actualizar(TblMonedas objeto, string codigo)
		{
			TblMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.StrIdMoneda;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@StrIdMoneda", objeto.StrIdMoneda),
					new SqlParameter("@StrDescripcion",Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
					new SqlParameter("@StrCodigoMonedaIso",Cl_FuncionesBD.ValidarDato(objeto.StrCodigoMonedaIso)),
				};

				string cambio_codigo = (codigo != objeto.StrIdMoneda) ? "StrIdMoneda = @StrIdMoneda," : string.Empty;

				string sql_script = string.Format("UPDATE TblMonedas set {0} StrDescripcion = @StrDescripcion, StrCodigoMonedaIso = @StrCodigoMonedaIso WHERE StrIdMoneda = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrIdMoneda);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblMonedas Eliminar(TblMonedas objeto)
		{
			TblMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}
	}
}
