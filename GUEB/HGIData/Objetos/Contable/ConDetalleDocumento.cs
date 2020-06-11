using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class ConDetalleDocumento
	{
		public int Id { get; set; }
		public string Cuenta { get; set; }
		public string CuentaDescripcion { get; set; }
		public string CuentaNIIF { get; set; }
		public string CuentaPCGA { get; set; }
		public string Referencia { get; set; }
		public string Detalle { get; set; }
		public decimal Debito { get; set; }
		public decimal Credito { get; set; }
		public decimal Valor { get; set; }
		public decimal Base { get; set; }

		//Relaciones
		public Tercero Tercero { get; set; }
		public Sucursal Sucursal { get; set; }
		public CentroCosto CentroCosto { get; set; }
		public SubcentroCosto SubcentroCosto { get; set; }
		public ActivoContable ActivoContable { get; set; }
	}
}
