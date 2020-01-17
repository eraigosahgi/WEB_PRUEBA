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
			var datos = (from item in context.TblUnidades
						 where item.StrIdUnidad.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblUnidades Insertar(TblUnidades objeto)
		{
			try
			{
				var datos = this.Add(objeto);

				return datos;
			}
			catch (Exception e)
			{
				if (e.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY constraint"))
				{
					throw new ApplicationException("Registro ya existe");
				}
				else
				{
					throw e;
				}
			}
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblUnidades Actualizar(TblUnidades objeto, string codigo)
		{

			try
			{
				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
			{
				new SqlParameter("@codigo", codigo),
				new SqlParameter("@StrIdUnidad", objeto.StrIdUnidad),
				new SqlParameter("@StrDescripcion",Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
				new SqlParameter("@StrCodigoDIAN",Cl_FuncionesBD.ValidarDato(objeto.StrCodigoDIAN)),
			};

				string cambio_codigo = (codigo != objeto.StrIdUnidad) ? "StrIdUnidad = @StrIdUnidad," : string.Empty;

				string sql_script = string.Format("UPDATE TblUnidades set {0}   StrDescripcion = @StrDescripcion, StrCodigoDIAN = @StrCodigoDIAN WHERE StrIdUnidad = @codigo", cambio_codigo);

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				TblUnidades objeto_actual = Consultar(objeto.StrIdUnidad);

				return objeto_actual;
			}
			catch (Exception e)
			{
				if (e.Message.Contains("Violation of PRIMARY KEY constraint"))
				{
					throw new ApplicationException("Registro ya existe");
				}
				if (e.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY constraint"))
				{
					throw new ApplicationException("Registro ya existe");
				}
				else
				{
					throw e;
				}
			}
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblUnidades Eliminar(TblUnidades objeto)
		{
			this.Delete(objeto);

			return objeto;
		}


	}
}
