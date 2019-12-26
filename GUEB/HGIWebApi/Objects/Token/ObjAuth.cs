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
		public string usuario { get; set; }
		public string clave { get; set; }
		public string cod_compania { get; set; }
		public int cod_empresa { get; set; }
		public short estado { get; set; }
		public int id_aplicativo { get; set; }
		public int id_aplicativo_peticion { get; set; }
	}

}