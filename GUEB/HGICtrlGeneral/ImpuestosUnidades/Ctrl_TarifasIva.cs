using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosIva
{
	public class Ctrl_TarifasIva : BaseObject<TblIvas>
	{

		#region Constructores 

		public Ctrl_TarifasIva(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblIvas> Obtener()
		{
			var datos = (from item in context.TblIvas
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblIvas Obtener(string codigo)
		{
			var datos = (from item in context.TblIvas
						 where item.IntIdIva.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblIvas Crear(TblIvas objeto)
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
		public TblIvas Editar(TblIvas objeto, string codigo)
		{
			List<SqlParameter> sql_parametros = new List<SqlParameter>()
			{
				new SqlParameter("@IntIdIva", objeto.IntIdIva),
				new SqlParameter("@StrDescripcion", objeto.StrDescripcion),
				new SqlParameter("@intValor", objeto.intValor),
				new SqlParameter("@intValor2", objeto.intValor2)
			};

			string sql_script = "UPDATE TblIvas set IntIdIva = @IntIdIva, StrDescripcion = @StrDescripcion, intValor = @intValor, intValor2 = @intValor2 WHERE IntIdIva = @IntIdIva";

			var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros);

			TblIvas objeto_actual = Obtener(objeto.IntIdIva);

			return objeto_actual;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblIvas Eliminar(TblIvas objeto)
		{
			this.Delete(objeto);

			return objeto;
		}


	}
}
