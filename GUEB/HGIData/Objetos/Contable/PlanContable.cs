using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class PlanContable
	{
		public string IdCuenta { get; set; }

		public string Descripcion { get; set; }

		public int  Tercero { get; set; }

		public int SaldoTercero { get; set; }

		public int Tercero2 { get; set; }

		public int SaldoTercero2 { get; set; }

		public int Referencia { get; set; }

		public int SaldoRef { get; set; }

		public int Sucursal { get; set; }

		public int SubCCosto { get; set; }

		public int CCosto { get; set; }

		public int ActivoFijo { get; set; }

		public int Base { get; set; }

		public decimal Porcentaje { get; set; }

		public int Base2 { get; set; }

		public int Estado { get; set; }

		public string CuentaEQ { get; set; }

		/// <summary>
		/// Modo contable: 0 - PCGA, 1 - NIIF
		/// </summary>
		public int Modo { get; set; }

		/// <summary>
		/// Indica si es una cuenta para hacer movimiento(cuenta detalle)
		/// </summary>
		public bool CuentaMovimiento { get; set; }

	}
}
