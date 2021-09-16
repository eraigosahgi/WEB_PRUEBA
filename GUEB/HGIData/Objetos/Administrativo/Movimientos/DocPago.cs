using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class DocPago
	{
		public int Origen { get; set; }
		public int Id { get; set; }
		public int Empresa { get; set; }
		public string TrPago { get; set; }
		public int DocumentoPago { get; set; }		
		public short ForPago { get; set; }
		public string Banco { get; set; }
		public string Transaccion { get; set; }
		public int Documento { get; set; }
		public int Cuota { get; set; }
		public int Cuotas { get; set; }
		public string Concepto { get; set; }
		public string Grupo { get; set; }
		public int Naturaleza { get; set; }
		public string DocRef { get; set; }
		public string Local { get; set; }
		public string Referencia { get; set; }
		public string Cuenta { get; set; }
		public string CuentaNIIF { get; set; }
		public string CuentaPCGA { get; set; }
		public decimal Base { get; set; }
		public string Sucursal { get; set; }
		public string SucursalDes { get; set; }
		public string CCosto { get; set; }
		public string CCostoDes { get; set; }
		public string SubCCosto { get; set; }
		public string SubCCostoDes { get; set; }
		public string Detalle { get; set; }
		public string BancoCon { get; set; }
		public string BancoConDes { get; set; }
		public decimal Valor { get; set; }
		public decimal Debito { get; set; }
		public decimal Credito { get; set; }
		public DateTime Fecha { get; set; }
		public DateTime FechaPago { get; set; }
		public string Observaciones { get; set; }
		public string Beneficiario { get; set; }
		public decimal Pago { get; set; }
		public string UsuarioGra { get; set; }
		public string Caja { get; set; }
		public string MontoEscrito { get; set; }
		public string MarcaAgua { get; set; }
		public string TerceroNombre { get; set; }
		public string Tercero { get; set; }
		public string Ciudad { get; set; }
		public string TerceroDireccion { get; set; }
		public string TerceroTelefono { get; set; }
		public string TerceroCuentaBanco { get; set; }
		public string TerceroTipoCuentaBanco { get; set; }
		public string TerceroBanco { get; set; }
		public string TerceroDato1 { get; set; }
		public string DependenciaCodigo { get; set; }
		public string DependenciaNombre { get; set; }
		public string DependenciaDireccion { get; set; }
		public string DependenciaTelefono { get; set; }
		public string DependenciaEan { get; set; }
		public string DependenciaCiudad { get; set; }
		public string DependenciaCiudadDes { get; set; }
		public string DependenciaVendedor { get; set; }
		public string DependenciaVendedorNom { get; set; }
		public string CuentaDes { get; set; }
		public string Entidad { get; set; }
		public string EntidadDes { get; set; }
		public string TerceroCiudadDes { get; set; }
		public string ForPagoDes { get; set; }
		public string EmpresaNombre { get; set; }
		public string EmpresaNit { get; set; }
		public string EmpresaLogo { get; set; }
		public string EmpresaDireccion { get; set; }
		public string EmpresaTelefono { get; set; }
		public string TransaccionDes { get; set; }
		public string TerceroDetalle { get; set; }
		public string TerceroDetalleNombre { get; set; }
		public string LocalDes { get; set; }
		public string LocalDireccion { get; set; }
		public string Arrendatario { get; set; }
		public string ArrendatarioNom { get; set; }
		public string TerceroSaldoCartera { get; set; }
		public string Usuario { get; set; }
		public string UsuarioNom { get; set; }
		public string Sector { get; set; }
		public string SectorDes { get; set; }
		public string TerParametro1 { get; set; }
		public string TerParametro1Des { get; set; }
		public string Referencia1 { get; set; }
		public string Referencia2 { get; set; }
		public string Referencia3 { get; set; }
	}
}
