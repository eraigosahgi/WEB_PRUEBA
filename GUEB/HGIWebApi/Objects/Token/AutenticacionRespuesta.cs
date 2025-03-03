using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HGIWebApi.Objects
{
	public class AutenticacionRespuesta
	{
		public string JwtToken { get; set; }
		public string Menu { get; set; }
		public string DatosUsuario { get; set; }
		public string ListadoEmpresas { get; set; }
		public string ListadoModulos { get; set; }
		public DateTime PasswordExpiration { get; set; }
		public Notificacion Notificacion { get; set; }
	}

	public class AutenticacionRespuestaWS
	{
		public string JwtToken { get; set; }
		public DateTime PasswordExpiration { get; set; }
		public Notificacion Notificacion { get; set; }
	}
}