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
	public class Ctrl_Unidades : BaseObject<TblUnidades>
	{

		#region Constructores 

		public Ctrl_Unidades(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
		{
			try
			{
				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;
				try
				{
					resultado = DataSourceLoader.Load(context.TblUnidades, loadOptions);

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
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblUnidades> Consultar()
		{
			var datos = (from item in context.TblUnidades						 
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblUnidades Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblUnidades
						 where item.StrIdUnidad.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de unidades o una especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblUnidades</returns>
        public List<TblUnidades> ConsultarCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblUnidades
                         where (item.StrIdUnidad.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblUnidades Insertar(TblUnidades objeto)
		{
			TblUnidades objeto_retorno = null;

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

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblUnidades Actualizar(TblUnidades objeto, string codigo)
		{
			TblUnidades objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.StrIdUnidad;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@StrIdUnidad", objeto.StrIdUnidad),
					new SqlParameter("@StrDescripcion",Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
					new SqlParameter("@StrCodigoDIAN",Cl_FuncionesBD.ValidarDato(objeto.StrCodigoDIAN)),
                    new SqlParameter("@IntDivideLecturaTicket",Cl_FuncionesBD.ValidarDato(objeto.IntDivideLecturaTicket)),
                };

				string cambio_codigo = (codigo != objeto.StrIdUnidad) ? "StrIdUnidad = @StrIdUnidad," : string.Empty;

				string sql_script = string.Format("UPDATE TblUnidades set {0}   StrDescripcion = @StrDescripcion, StrCodigoDIAN = @StrCodigoDIAN, IntDivideLecturaTicket = @IntDivideLecturaTicket WHERE StrIdUnidad = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrIdUnidad);

			}
			catch (Exception e)
			{
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblUnidades Eliminar(TblUnidades objeto)
		{
			TblUnidades objeto_retorno = null;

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
	}
}
