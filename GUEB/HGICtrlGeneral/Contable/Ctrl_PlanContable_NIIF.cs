using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Contable
{
	class Ctrl_PlanContable_NIIF : BaseObject<TblPlanContableNIIF>
	{
		#region Constructores 

		public Ctrl_PlanContable_NIIF(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

	}
}
