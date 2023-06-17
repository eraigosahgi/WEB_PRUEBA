using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HGIWebApi.Objects
{
	/// <summary>
	/// Objeto para validación de la información del Token
	/// </summary>
	public class ObjAuth
	{
		public string IdentificacionEmpresa { get; set; }
		public string CodigoUsuario { get; set; }
		public string ClaveUsuario { get; set; }
		public string ServidorBd { get; set; }
		public string BaseDatos { get; set; }
		public string ClaveBd { get; set; }
		public string UsuarioBd { get; set; }
		public int CodigoAplicativo { get; set; }
		public int EdicionAplicativo { get; set; }
		public string IpServicios { get; set; }
		public string CodigoCia { get; set; }
		public short UsuarioCodigoEmpresa { get; set; }
		public short UsuarioAnyo { get; set; }
		public short UsuarioPeriodo { get; set; }
		public short UsuarioEstado { get; set; }
		public string UsuarioEstacion { get; set; }
		public DateTime UsuarioFechaUa { get; set; }
		public string UsuarioToken { get; set; }
		public short UsuarioModulo { get; set; }
		public int NumeroAccesosApp { get; set; }
		public int NumeroEmpresasApp { get; set; }
		public int NumeroCompaniasApp { get; set; }
        public bool PeriodoDeGracia { get; set; }
    }
}