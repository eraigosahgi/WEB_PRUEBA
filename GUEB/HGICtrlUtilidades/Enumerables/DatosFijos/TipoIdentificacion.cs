using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public enum TipoIdentificacion
	{
		[Description("NI - Numero de Identificación Tributaria")]
		NI = 0,

		[Description("CC - Cedula de Ciudadania")]
		CC = 1,

		[Description("CE - Cedula de Extranjería")]
		CE = 2,

		[Description("TI - Tarjeta de Identidad")]
		TI = 3,

		[Description("TE - Tarjeta de Extranjería")]
		TE = 4,

		[Description("RC - Registro Civil")]
		RC = 5,

		[Description("PA - Pasaporte")]
		PA = 6,

		[Description("CD - Carné Diplomatico")]
		CD = 7,

		[Description("DE - Tipo de Documento Extranjero")]
		DE = 8,

		[Description("DI - Uso definido por la DIAN")]
		DI = 9,

		[Description("PE - Permiso Especial de Permanencia")]
		PE = 10,
	}
}
