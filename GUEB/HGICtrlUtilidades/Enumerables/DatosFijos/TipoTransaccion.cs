using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Enumerables.DatosFijos
{
	public enum TipoTransaccion
	{
		[Description("Documentos")]
		Documentos = 0,

		[Description("Pagos")]
		Pagos = 1,

		//[Description("Causaciones")]
		//Causaciones = 2
	}
}
