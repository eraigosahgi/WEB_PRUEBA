using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using System.Data.SqlClient;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Data;

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_TarifasImpto1 : BaseObject<TblImpuesto1>
	{

		#region Constructores 

		public Ctrl_TarifasImpto1(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
		{
			try
			{
				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;
				try
				{
					resultado = DataSourceLoader.Load(context.TblImpuesto1, loadOptions);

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
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblImpuesto1 Insertar(TblImpuesto1 objeto)
		{
			TblImpuesto1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.intValor = objeto.intValor;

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
		public TblImpuesto1 Actualizar(TblImpuesto1 objeto, string codigo)
		{
			TblImpuesto1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.IntIdCodigo;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@IntIdCodigo", objeto.IntIdCodigo),
					new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
					new SqlParameter("@intValor", objeto.intValor)
				};

				string cambio_codigo = (codigo != objeto.IntIdCodigo) ? "IntIdCodigo = @IntIdCodigo," : string.Empty;

				string sql_script = string.Format("UPDATE TblImpuesto1 set {0} StrDescripcion = @StrDescripcion, intValor = @intValor WHERE IntIdCodigo = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.IntIdCodigo);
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
		public TblImpuesto1 Eliminar(TblImpuesto1 objeto)
		{
			TblImpuesto1 objeto_retorno = null;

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

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblImpuesto1> Consultar()
		{
			var datos = (from item in context.TblImpuesto1
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblImpuesto1 Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblImpuesto1
						 where item.IntIdCodigo.Equals(codigo)
				select item).FirstOrDefault();

			return datos;
		}

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de TarifaImpuesto1 o uno especifico por código
        /// </summary>
        /// <param name="codigo">codigo</param>
        /// <returns>Lista de TblImpuesto1</returns>
        public List<TblImpuesto1> ConsultarCodigo(string codigo) 
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblImpuesto1
                         where (item.IntIdCodigo.Equals(codigo) || codigo.Equals("*"))
                         select item).ToList();

            return datos;
        }

    }
}
