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
	public class Ctrl_TarifasRetenciones : BaseObject<TblRetencionFte>
	{

		#region Constructores 

		public Ctrl_TarifasRetenciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
		{
			try
			{
				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;
				try
				{
					resultado = DataSourceLoader.Load(context.TblRetencionFte, loadOptions);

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
		public List<TblRetencionFte> Consultar()
		{
			var datos = (from item in context.TblRetencionFte
						 select item).ToList();

			return datos;
		}

        /// <summary>
        /// ******* MÉTODO PARA ERP WEB - HAPPGI - SERVICIOS WEB *******
        /// Obtiene datos por código
        /// </summary>
        /// <param name="codigo">código</param>
        /// <returns>objeto</returns>
        public TblRetencionFte Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblRetencionFte
						 where (item.IntIdRetencion.Equals(codigo) || codigo.Equals("*"))
                         select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de tarifas de retención en la fuente o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblRetencionFte</returns>
        public List <TblRetencionFte> ConsultarLista(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblRetencionFte
                         where (item.IntIdRetencion.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblRetencionFte Insertar(TblRetencionFte objeto)
		{
			TblRetencionFte objeto_retorno = null;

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
		public TblRetencionFte Actualizar(TblRetencionFte objeto, string codigo)
		{
			TblRetencionFte objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.IntIdRetencion;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@IntIdRetencion", objeto.IntIdRetencion),
					new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
					new SqlParameter("@IntBase", objeto.IntBase),
					new SqlParameter("@IntPorcentaje", objeto.IntPorcentaje),
					new SqlParameter("@IntPorcentajePn", objeto.IntPorcentajePn),
					new SqlParameter("@IntBaseIca", objeto.IntBaseIca),
					new SqlParameter("@IntPorcentajeIca", objeto.IntPorcentajeIca)
				};
		
				string cambio_codigo = (codigo != objeto.IntIdRetencion) ? "IntIdRetencion = @IntIdRetencion," : string.Empty;

				string sql_script = string.Format("UPDATE TblRetencionFte set {0} StrDescripcion = @StrDescripcion, IntBase = @IntBase, IntPorcentaje = @IntPorcentaje, IntPorcentajePn = @IntPorcentajePn, IntBaseIca = @IntBaseIca, IntPorcentajeIca = @IntPorcentajeIca WHERE IntIdRetencion = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.IntIdRetencion);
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
		public TblRetencionFte Eliminar(TblRetencionFte objeto)
		{
			TblRetencionFte objeto_retorno = null;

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
