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
		Documentos = 1,

		[Description("Pagos")]
		Pagos = 2,

		//[Description("Causaciones")]
		//Causaciones = 2
	}
}
