using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public enum TipoDocElectronicoFormato
	{
		[Description("No Aplica")]
		NoAplica = 0,

		[Description("Factura Electrónica de Venta")]
		Factura = 1,

		[Description("Nota Débito de Factura Electrónica de Venta")]
		NotaDebito = 2,

		[Description("Nota Crédito de Factura Electrónica de Venta")]
		NotaCredito = 3,

		[Description("Acuse de Recibo")]
		AcuseRecibo = 4,

		[Description("Attached de Recibo")]
		Attached = 5,

		[Description("Documento Soporte de Pago de Nómina Electrónica")]
		Nomina = 10,

		[Description("Nota de Ajuste de Documento Soporte de Pago de Nómina Electrónica")]
		NominaAjuste = 11
	}
}
