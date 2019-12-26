using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HGIWebApi.Objects
{
	/// <summary>
	/// Objeto que retorna la validación del token
	/// </summary>
	public class ObjTokenAuth
	{
		public string usuario { get; set; }
		public string clave { get; set; }
		public string cod_compania { get; set; }
		public string cod_empresa { get; set; }
		public string estado { get; set; }
		public string id_aplicativo { get; set; }
		public string id_aplicativo_peticion { get; set; }

	}

}