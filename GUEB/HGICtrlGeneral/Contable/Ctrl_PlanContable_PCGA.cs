using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Contable
{
	class Ctrl_PlanContable_PCGA : BaseObject<TblPlanContablePCGA>
	{
		#region Constructores 

		public Ctrl_PlanContable_PCGA(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

	}
}
