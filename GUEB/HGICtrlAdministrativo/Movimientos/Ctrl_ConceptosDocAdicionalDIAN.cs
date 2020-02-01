using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_ConceptosDocAdicionalDIAN : BaseObject<TblConceptosDocAdicionalDIAN>
	{
		#region Constructores 

		public Ctrl_ConceptosDocAdicionalDIAN(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene la lista de Conceptos Adicionales Notas DIAN
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblConceptosDocAdicionalDIAN> Consultar()
		{
			var datos = (from item in context.TblConceptosDocAdicionalDIAN						 
						 select item).ToList();

			return datos;
		}
	}
}
