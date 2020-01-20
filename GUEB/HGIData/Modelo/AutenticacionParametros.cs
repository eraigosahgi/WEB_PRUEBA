using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Modelo
{
	public class AutenticacionParametros
	{
		public short UsuarioCodigoEmpresa { get; set; }
		public short UsuarioAnyo { get; set; }
		public short UsuarioPeriodo { get; set; }
		public short UsuarioEstado { get; set; }
		public string UsuarioEstacion { get; set; }
		public DateTime UsuarioFechaUa { get; set; }
	}
}
