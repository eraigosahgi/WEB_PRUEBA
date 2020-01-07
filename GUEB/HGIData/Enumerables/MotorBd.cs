using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Modelo
{
	/// <summary>
	/// enumeracion para los motores de base de datos
	/// </summary>
	public enum MotorBd
	{
		[Description("Sql")]
		Sql = 0,

		[Description("MongoDB")]
		MongoDB = 1,
	}

}
