using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.Enumerables.DatosFijos
{
	public enum AceptacionAdquiriente
	{
		[Description("Pendiente")]
		Pendiente = 0,

		[Description("Aprobado")]
		Aprobado = 1,

		[Description("Rechazo")]
		Rechazo = 2,

		[Description("Aprobado tácito")]
		Aprobadotacito = 3,
	}
}
