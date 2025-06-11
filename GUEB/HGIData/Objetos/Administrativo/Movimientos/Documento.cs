using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
	public class Documento
	{
		public int Empresa { get; set; }
		public string Transaccion { get; set; }
		public int Numero { get; set; }
		public DateTime Fecha { get; set; }
		public DateTime Vence { get; set; }
		public DateTime FechaDesFin { get; set; }
		public string Plazo { get; set; }

		/// <summary>
		/// TblDocumentos.StrTercero + '-' + cast(TblTerceros.IntDv as varchar)
		/// </summary>
		public string Tercero { get; set; }

		public decimal Valor { get; set; }
		public decimal Descuento { get; set; }
		public decimal DescuentoFin { get; set; }
		public decimal SubTotal { get; set; }
		public decimal Iva { get; set; }
		public decimal Impuesto1 { get; set; }
		public decimal RetFte { get; set; }
		public decimal RetCree { get; set; }
		public decimal RetIva { get; set; }
		public decimal RetIca { get; set; }
		public decimal Total { get; set; }
		public decimal Neto { get; set; }
		public decimal Pago { get; set; }
		public decimal Cambio { get; set; }
		public string Caja { get; set; }
		public decimal Intereses { get; set; }
		public decimal CostoAgregado { get; set; }
		public decimal Fletes { get; set; }
		public decimal PorDescuento { get; set; }
		public decimal PorDescuentoFin { get; set; }
		public string Observaciones { get; set; }
		public string Campo1 { get; set; }
		public string DocRef { get; set; }
		public int Impresiones { get; set; }
		public string Referencia1 { get; set; }
		public string Referencia2 { get; set; }
		public string Referencia3 { get; set; }
		public int NroPedido { get; set; }
		public decimal ValorPar1 { get; set; }
		public decimal ValorPar2 { get; set; }
		public decimal ValorPar3 { get; set; }
		public decimal ValorPar4 { get; set; }
		public DateTime FechaGra { get; set; }
		public string UsuarioGra { get; set; }
		public decimal Valor1 { get; set; }
		public decimal Valor2 { get; set; }
		public decimal Valor3 { get; set; }
		public decimal Valor4 { get; set; }
		public decimal Cuotas { get; set; }
		public DateTime Fecha1 { get; set; }
		public DateTime Fecha2 { get; set; }
		public DateTime Fecha3 { get; set; }
		public DateTime Fecha4 { get; set; }
		public int Cartera { get; set; }
		public short Estado { get; set; }
		public string FacturaECufe { get; set; }
		public decimal PCPuntos { get; set; }
		public DateTime PCFechavencPuntos { get; set; }
		public int PCSaldoPuntos { get; set; }
		public int PCPuntosPVenc { get; set; }
		public int PCTipoPuntos { get; set; }
		public string Codigo_QR { get; set; }
		public string MarcaAgua { get; set; }
		public int PuntosAc { get; set; }
		public string VenceTexto { get; set; }
		public string MontoEscrito { get; set; }
		public string MontoEscritoNeto { get; set; }

		/// <summary>
		/// TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar)
		/// </summary>
		public string EmpresaNit { get; set; }

		/// <summary>
		/// StrNit
		/// </summary>
		public string EmpresaNitSinDv { get; set; }
		public string EmpresaNombre { get; set; }
		public string EmpresaDireccion { get; set; }
		public string EmpresaEAN { get; set; }
		public string EmpresaTelefono { get; set; }
		public string EmpresaFax { get; set; }
		public byte[] EmpresaLogo { get; set; }
		public string EmpresaActividad { get; set; }
		public string EmpresaCiudadDes { get; set; }
		public string EmpresaMail { get; set; }
		public string EmpresaWeb { get; set; }
		public string TransaccionDes { get; set; }
		public string TransaccionResDian { get; set; }
		public string TransaccionPrefijo { get; set; }

		public string TerceroNombre { get; set; }
		public string TerceroNombreComercial { get; set; }
		public string TerceroDireccion { get; set; }
		public string TerceroDireccionAlterna { get; set; }
		public string TerceroTelefono { get; set; }
		public string TerceroCelular { get; set; }
		public string TerceroFax { get; set; }
		public string TerceroDato0 { get; set; }
		public string TerceroDato1 { get; set; }
		public string TerceroDato2 { get; set; }
		public string TerceroDato3 { get; set; }
		public string TerceroDato4 { get; set; }
		public string TerceroDato5 { get; set; }
		public string TerceroDato6 { get; set; }
		public string TerceroDato7 { get; set; }
		public string TerceroCodAux { get; set; }
		public string TerceroEMail { get; set; }
		public string TerceroEMailFE { get; set; }
		public string TerceroContactoComercial { get; set; }
		public string TerceroCuentaBanco { get; set; }
		public string TerceroTipoCuentaBanco { get; set; }
		public string TerceroBanco { get; set; }
		public string TerceroPlazo { get; set; }
		public string TerceroDescuento { get; set; }
		public string TerceroAux { get; set; }
		public string TerceroAuxNombre { get; set; }
		/// <summary>
		/// TblTercerosAux.StrIdTercero + '-' + cast(TblTercerosAux.IntDv as nvarchar)
		/// </summary>
		public string TerceroAuxNit { get; set; }
		public string TerceroAuxDireccion { get; set; }
		public string TerceroAuxTelefono { get; set; }
		public string TerceroAuxEMail { get; set; }
		public string TerParametro1 { get; set; }
		public string TerParametro1Des { get; set; }
		public string TerParametro2 { get; set; }
		public string TerParametro2Des { get; set; }
		public string TerParametro3 { get; set; }
		public string TerParametro3Des { get; set; }
		public string TerParametro4 { get; set; }
		public string TerParametro4Des { get; set; }
		public string TerParametro5 { get; set; }
		public string TerParametro5Des { get; set; }
		public string DependenciaCodigo { get; set; }
		public string DependenciaNombre { get; set; }
		public string DependenciaDireccion { get; set; }
		public string DependenciaTelefono { get; set; }
		public string DependenciaEan { get; set; }
		public string DependenciaContacto { get; set; }
		public string TerceroCiudad { get; set; }
		public string TerceroCiudadDes { get; set; }
		public string TerceroAuxCiudadDes { get; set; }
		public string DependenciaCiudad { get; set; }
		public string DependenciaCiudadDes { get; set; }
		public string TerceroZona { get; set; }
		public string TerceroZonaDes { get; set; }
		public string DependenciaZona { get; set; }
		public string DependenciaZonaDes { get; set; }
		public string TerceroBarrio { get; set; }
		public string TerceroBarrioDes { get; set; }
		public string DependenciaBarrio { get; set; }
		public string DependenciaBarrioDes { get; set; }
		public string TerceroSector { get; set; }
		public string TerceroSectorDes { get; set; }
		public string DependenciaSector { get; set; }
		public string DependenciaSectorDes { get; set; }
		public string TerceroRegimen { get; set; }
		public string TerceroRegimenDes { get; set; }
		public string Entidad { get; set; }
		public string EntidadDes { get; set; }
		public string Vendedor { get; set; }
		public string VendedorNom { get; set; }
		public string DependenciaVendedor { get; set; }
		public string DependenciaVendedorNom { get; set; }
		public string Sucursal { get; set; }
		public string SucursalDes { get; set; }
		public string CCosto { get; set; }
		public string CCostoDes { get; set; }
		public string SubCCosto { get; set; }
		public string SubCCostoDes { get; set; }
		public string Clase { get; set; }
		public string ClaseDes { get; set; }
		public string Bodegas { get; set; }
		public string BodegaDess { get; set; }
		public string BodegaAuxs { get; set; }
		public string BodegaAuxDess { get; set; }
		public string Referencias { get; set; }
		public string ReferenciaDess { get; set; }
		public string ReferenciaModelos { get; set; }
		public string ReferenciaMarcas { get; set; }
		public string ReferenciaMarcaDess { get; set; }
		public string ReferenciaLineas { get; set; }
		public string ReferenciaLineaDess { get; set; }
		public string Local { get; set; }
		public string LocalDes { get; set; }
		public string LocalDireccion { get; set; }
		public string LocalCaracteristicas { get; set; }
		public string LocalIncentivo1 { get; set; }
		public string LocalDias1 { get; set; }
		public string LocalIncentivo2 { get; set; }
		public string LocalDias2 { get; set; }
		public string LocalIncentivo3 { get; set; }
		public string LocalDias3 { get; set; }
		public string Arrendatario { get; set; }
		public string ArrendatarioNom { get; set; }
		public string Moneda { get; set; }
		public string MonedaDes { get; set; }
		public string TipoEvento { get; set; }
		public string TipoEventoDes { get; set; }
		public string Transportador { get; set; }
		public string TransportadorDes { get; set; }
		public string ProductoP { get; set; }
		public string ProductoPDes { get; set; }
		public string ParamDoc1 { get; set; }
		public string ParamDoc1Des { get; set; }
		public string Usuario { get; set; }
		public string UsuarioNom { get; set; }
		public decimal PuntosDisponibles { get; set; }
		public string Caso { get; set; }
		public string FpagoDian { get; set; }
		public string FpagoDianDes { get; set; }
		public string TranAuxPrefijo { get; set; }
		public string DocAuxCufe { get; set; }
		public DateTime DocAuxFecha { get; set; }
		public string ConceptosNotasDIAN { get; set; }
		public string ConceptosNotasDIANDes { get; set; }
		public short CodigoTipoDocumentoElectronico { get; set; }
		public string DesTipoDocumentoElectronico { get; set; }
		public string NombreComercialAdicional { get; set; }
		public string DireccionAdicional { get; set; }
		public string TelefonoAdicional { get; set; }
		public string CorreoAdicional { get; set; }
		public string CiudadAdicional { get; set; }
		public string DetalleAdicional1 { get; set; }
		public string DetalleAdicional2 { get; set; }
		public string DetalleAdicional3 { get; set; }
		public string DetalleAdicional4 { get; set; }
		public string DetalleAdicional5 { get; set; }

		public List<DocumentoDetalle> Detalles { get; set; }
	}
}
