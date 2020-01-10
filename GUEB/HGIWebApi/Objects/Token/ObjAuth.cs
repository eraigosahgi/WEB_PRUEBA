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
		public string PermisosUsuario { get; set; }
		public string ServidorBd { get; set; }
		public string BaseDatos { get; set; }
		public string ClaveBd { get; set; }
		public string UsuarioBd { get; set; }
		public int EdicionAplicativo { get; set; }
	}

}