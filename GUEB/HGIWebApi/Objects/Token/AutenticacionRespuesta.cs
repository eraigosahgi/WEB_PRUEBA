using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HGIWebApi.Objects
{
	public class AutenticacionRespuesta
	{
		public string JwtToken { get; set; }

		public DateTime PasswordExpiration { get; set; }

		//public Error Error { get; set; }
	}
}