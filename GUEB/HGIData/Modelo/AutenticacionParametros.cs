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
		public string RutaPlataformaServicios { get; set; }


		public AutenticacionParametros(short UsuarioCodigoEmpresa, short UsuarioAnyo, short UsuarioPeriodo, short UsuarioEstado, string UsuarioEstacion, DateTime UsuarioFechaUa)
		{
			this.UsuarioCodigoEmpresa = UsuarioCodigoEmpresa;
			this.UsuarioAnyo = UsuarioAnyo;
			this.UsuarioPeriodo = UsuarioPeriodo;
			this.UsuarioEstado = UsuarioEstado;
			this.UsuarioEstacion = UsuarioEstacion;
			this.UsuarioFechaUa = UsuarioFechaUa;
		}


		public AutenticacionParametros()
		{
		}

	}
}
