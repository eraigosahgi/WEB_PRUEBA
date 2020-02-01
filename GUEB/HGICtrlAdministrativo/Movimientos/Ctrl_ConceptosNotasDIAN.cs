using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_ConceptosNotasDIAN : BaseObject<TblConceptosNotasDIAN>
	{
		#region Constructores 

		public Ctrl_ConceptosNotasDIAN(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene la lista de Notas DIAN según el tipo de documento
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblConceptosNotasDIAN> Consultar(int tipo_documento)
		{
			var datos = (from item in context.TblConceptosNotasDIAN
						 where item.IntTipo== tipo_documento							
						 select item).ToList();

			return datos;
		}
	}
}
