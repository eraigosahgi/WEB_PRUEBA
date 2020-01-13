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
		public List<TblUnidades> Obtener()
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
		public TblUnidades Obtener(string codigo)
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
		public TblUnidades Crear(TblUnidades objeto)
		{
			var datos = this.Add(objeto);

			return datos;
		}

		/// <summary>
		/// Editar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblUnidades Editar(TblUnidades objeto, string codigo)
		{
			List<SqlParameter> sql_parametros = new List<SqlParameter>()
			{
				new SqlParameter("@StrIdUnidad", objeto.StrIdUnidad),
				new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
				new SqlParameter("@StrCodigoDIAN", objeto.StrCodigoDIAN)
			};

			string sql_script = "UPDATE TblUnidades set StrIdUnidad = @StrIdUnidad, StrDescripcion = @StrDescripcion, StrCodigoDIAN = @StrCodigoDIAN WHERE StrIdUnidad = @StrIdUnidad";
			
			var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

			TblUnidades objeto_actual = Obtener(objeto.StrIdUnidad);

			return objeto_actual;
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
