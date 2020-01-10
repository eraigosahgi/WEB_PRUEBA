using HGICtrlUtilidades;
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
		public DateTime PasswordExpiration { get; set; }
		public Notificacion Notificacion { get; set; }
	}
}