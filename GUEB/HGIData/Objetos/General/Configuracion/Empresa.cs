using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class Empresa
	{
		public short Id { get; set; }
		public string Nombre { get; set; }
		public string Nit { get; set; }
		public short Dv { get; set; }
		public string Direccion { get; set; }
		public string Telefono { get; set; }
		public string Email { get; set; }
		public string EAN { get; set; }
		public byte[] Logo { get; set; }
	}
}
