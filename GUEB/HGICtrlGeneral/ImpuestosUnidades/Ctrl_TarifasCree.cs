using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_TarifasCree : BaseObject<TblTarifasCree>
	{
		#region Constructores 
		public Ctrl_TarifasCree(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTarifasCree> Consultar()
		{
			var datos = (from item in context.TblTarifasCree
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTarifasCree Consultar(int codigo)
		{
			if (codigo == null)
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTarifasCree
						 where item.IntIdTarifaCree == codigo
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

	}
}
