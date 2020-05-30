using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class ConDetalleDocumento
	{
		public short Id { get; set; }
		public string Cuenta { get; set; }
		public string CuentaNIIF { get; set; }
		public string CuentaPCGA { get; set; }
		public string Referencia { get; set; }
		public string Sucursal { get; set; }
		public string CCosto { get; set; }
		public string SubCCosto { get; set; }
		public string Activo { get; set; }
		public string Detalle { get; set; }
		public decimal Debito { get; set; }
		public decimal Credito { get; set; }
		public decimal Valor { get; set; }
		public decimal Base { get; set; }
	}
}
