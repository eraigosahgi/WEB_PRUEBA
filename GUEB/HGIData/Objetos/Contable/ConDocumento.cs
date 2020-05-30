using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class ConDocumentos
	{
		public short CodigoEmpresa { get; set; }
		public string Comprobante { get; set; }
		public int Documento { get; set; }
		public DateTime Fecha { get; set; }
		public short Estado { get; set; }


		//Relaciones
		public List<ConDetalleDocumento> Detalles { get; set; }
		public Tercero Tercero { get; set; }
		public Sucursal Sucursal { get; set; }
		public CentroCosto CentroCosto { get; set; }
		public ActivoContable ActivoContable { get; set; }
		public PlanContable PlanContable { get; set; }
		public Empresa Empresa { get; set; }
	}
}
