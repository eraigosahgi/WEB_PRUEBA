using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos.Nomina
{
	public class Planilla
	{
		/*public string Año { get; set; }
		public string Periodo { get; set; }
		public string Usuario { get; set; }
		public string UsuarioNom { get; set; }
		public string PeriodoFechaI { get; set; }
		public string PeriodoFechaF { get; set; }
		public short CodigoEmpresa { get; set; }
		public Empresa Empresa { get; set; }
		public EntidadFinanciera EntidadFinanciera { get; set; }
		public Neto Neto { get; set; }
		public List<Liquidacion> Detalles { get; set; }*/

		public short Año { get; set; }
		public decimal Cantidad { get; set; }
		public string Cargo { get; set; }
		public string CargoDes { get; set; }
		public string CCosto { get; set; }
		public string CCostoDes { get; set; }
		public string CCostoDesEmpl { get; set; }
		public string CCostoEmpl { get; set; }
		public string Concepto { get; set; }
		public string ConceptoDes { get; set; }
		public decimal ConceptoValor { get; set; }
		public decimal Ded { get; set; }
		public decimal Dev { get; set; }
		public int Documento { get; set; }
		public string EAN { get; set; }
		public string Empleado { get; set; }
		public short EmpleadoContrato { get; set; }
		public string EmpleadoCuenta { get; set; }
		public string EmpleadoDir { get; set; }
		public string EmpleadoIdentificacionAlt { get; set; }
		public string EmpleadoNombre { get; set; }
		public decimal EmpleadoSalario { get; set; }
		public string Empresa { get; set; }
		public string EmpresaDireccion { get; set; }
		public string EmpresaNit { get; set; }
		public string EmpresaNombre { get; set; }
		public string EmpresaTelefono { get; set; }
		public byte[] EmpresaLogo { get; set; }
		public string Entidad { get; set; }
		public string EntidadDes { get; set; }
		public DateTime Fecha { get; set; }
		public string FondoPension { get; set; }
		public string FondoPensionDes { get; set; }
		public string FondoSalud { get; set; }
		public string FondoSaludDes { get; set; }
		public decimal Horas { get; set; }
		public short Nomina { get; set; }
		public string Observacion { get; set; }
		public short Periodo { get; set; }
		public string PeriodoDescripcion { get; set; }
		public DateTime PeriodoFechaF { get; set; }
		public DateTime PeriodoFechaI { get; set; }
		public decimal SalarioPeriodo { get; set; }
		public decimal Saldo { get; set; }
		public short TipoConcepto { get; set; }
		public short TipoLiquida { get; set; }
		public string Unidad { get; set; }
		public string Usuario { get; set; }
		public string UsuarioNom { get; set; }
		public decimal Valor { get; set; }

	}
}
