using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos.Administrativo.Movimientos
{
	public class DocumentoDetalleGastos
	{
		public short IntEmpresa { get; set; }
		public string IntTransaccion { get; set; }
		public int IntDocumento { get; set; }
		public int IntRegistro { get; set; }
		public string StrCuentaNIIF { get; set; }
		public string StrCuentaPCGA { get; set; }
		public string StrSucursal { get; set; }
		public string StrCcosto { get; set; }
		public string StrSubCcosto { get; set; }
		public string StrTercero { get; set; }
		public string StrTercero2 { get; set; }
		public string StrActivo { get; set; }
		public string StrReferencia { get; set; }
		public decimal IntValor { get; set; }
		public decimal IntBase { get; set; }
		public decimal IntBase2 { get; set; }
		public string IntTRet { get; set; }
		public decimal IntVrRet { get; set; }
		public string IntTIva { get; set; }
		public decimal IntVrIva { get; set; }
		public string IntTRIva { get; set; }
		public decimal IntVrRIva { get; set; }
		public int IntNaturaleza { get; set; }
		public string StrDetalle { get; set; }
		public System.Guid IdSeguridad { get; set; }
	}
}
