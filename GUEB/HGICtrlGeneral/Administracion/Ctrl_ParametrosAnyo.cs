using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
	public class Ctrl_ParametrosAnyo : BaseObject<TblAnos>
	{
		public Ctrl_ParametrosAnyo(ModeloAutenticacion autenticacion) : base(autenticacion) { }


		#region Consultar

		/// <summary>
		/// Obtiene la lista de registros de año.
		/// </summary>
		/// <returns></returns>
		public List<TblAnos> Consultar()
		{
			try
			{
				var datos = (from item in context.TblAnos
							 select item).ToList();

				return datos;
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
		public TblAnos Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblAnos
						 where item.IntIdAno.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

	}
}
