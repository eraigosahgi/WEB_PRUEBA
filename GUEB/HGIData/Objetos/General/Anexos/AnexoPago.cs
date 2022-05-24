using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class AnexoPago
	{

		public string ForPagoCod { get; set; }
		public string DocRef { get; set; }
		public decimal Valor { get; set; }
		public string ForPagoDes { get; set; }
		public string Observaciones { get; set; }
	}
}
