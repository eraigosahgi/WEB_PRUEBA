using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Calendario : BaseObject<TblCalendarioAdm>
	{
		public Ctrl_Calendario(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#region Consultar


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblCalendarioAdm> Consultar()
		{
			var datos = (from item in context.TblCalendarioAdm
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public List<TblCalendarioAdm> Consultar(short anyo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el anyo.");

			var datos = (from item in context.TblCalendarioAdm
						 where item.IntAno == anyo
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblCalendarioAdm Consultar(short anyo, short periodo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el anyo.");
			if (periodo == null || periodo == 0)
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblCalendarioAdm
						 where item.IntAno == anyo
						 && item.IntPeriodo == periodo
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

	}
}
