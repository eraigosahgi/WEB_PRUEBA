using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Documento
    {
        public Tercero DatosTercero { get; set; }
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Numero { get; set; }
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public System.DateTime Fecha { get; set; }
        public System.DateTime Vencimiento { get; set; }
        public string Tercero { get; set; }
        public string Vinculado { get; set; }
        public string TerceroAuxiliar { get; set; }
        public string Vendedor { get; set; }
        public string Transportador { get; set; }
        public string BodegaDestino { get; set; }
        public string Bodega { get; set; }
        public string Clase { get; set; }
        public string Moneda { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string ProductoP { get; set; }
        public decimal CantidadP { get; set; }
        public decimal BaseP { get; set; }
        public string TipoEvento { get; set; }
        public string TransaccionAuxiliar { get; set; }
        public string DocumentoReferencia { get; set; }
        public string Local { get; set; }
        public string Referencia { get; set; }
        public string Referencia1 { get; set; }
        public string Referencia2 { get; set; }
        public string Referencia3 { get; set; }
        public string Plazo { get; set; }
        public System.Nullable<short> TipoDocumento { get; set; }
        public decimal Valor { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DescuentoTotalDocumento { get; set; }
        public decimal Iva { get; set; }
        public decimal ValorImpuesto1 { get; set; }
        public decimal Fletes { get; set; }
        public decimal Intereses { get; set; }
        public decimal OtrosCobros { get; set; }
        public decimal Total { get; set; }
        public decimal ReteFte { get; set; }
        public decimal ReteCREE { get; set; }
        public decimal ReteIVA { get; set; }
        public decimal ReteICA { get; set; }
        public decimal Neto { get; set; }
        public decimal CostoAgregado { get; set; }
        public decimal Pago { get; set; }
        public decimal Cambio { get; set; }
        public string Observaciones { get; set; }
        public int PasoCupo { get; set; }
        public short Estado { get; set; }
        public short Gestion { get; set; }
        public short TotalesManual { get; set; }
        public int Impresiones { get; set; }
        public int Pedido { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal PorcentajeDescuentoFinanciero { get; set; }
        public decimal ValorDescuentoFinanciero { get; set; }
        public System.Nullable<System.DateTime> FechaDescuentoFinanciero { get; set; }
        public short Registros { get; set; }
        public short Cartera { get; set; }
        public int Cuotas { get; set; }
        public int IntervaloCuotas { get; set; }
        public decimal Puntos { get; set; }
        public string Caja { get; set; }
        public int Turno { get; set; }
        public decimal TCantidad { get; set; }
        public decimal Valor1 { get; set; }
        public decimal Valor2 { get; set; }
        public decimal Valor3 { get; set; }
        public decimal Valor4 { get; set; }
        public System.Nullable<System.DateTime> Fecha1 { get; set; }
        public System.Nullable<System.DateTime> Fecha2 { get; set; }
        public System.Nullable<System.DateTime> Fecha3 { get; set; }
        public System.Nullable<System.DateTime> Fecha4 { get; set; }
        public decimal ValorParametro1 { get; set; }
        public decimal ValorParametro2 { get; set; }
        public decimal ValorParametro3 { get; set; }
        public decimal ValorParametro4 { get; set; }
        public System.Nullable<System.DateTime> FechaGraba { get; set; }
        public string UsuarioGraba { get; set; }
        public Error Error { get; set; }
        public List<DocumentoDetalle> DocumentoDetalle { get; set; }
        public string NombreVendedor { get; set; }
        public decimal PorIntereses { get; set; }
        public string NombreTercero { get; set; }
        public List<Cuotas> CuotasDocumento { get; set; }
        public string ParametroDocumento { get; set; }
        public string MontoEscrito { get; set; }
        public List<DocumentoDetallePago> FormaPago { get; set; }
        public short PeriodoCartera { get; set; }
        public short AnyoCartera { get; set; }
        public short EnviaEmail { get; set; }
        public Guid IdSeguridad { get; set; }
        public string LoteP { get; set; }
        public string CodigoCompania { get; set; }
        public string ClaveUsuario { get; set; }
        public string ConceptoDocAdicional { get; set; }
        public string FormaPagoDIAN { get; set; }
        public string TipoCartera { get; set; }
        public string CodigoOportunidad { get; set; }
        public Oportunidades DatosOportunidad { get; set; }
        public decimal Costo1 { get; set; }
        public List<SeguimientoGps> TrazasGPS { get; set; }
        public bool EnviarDIAN { get; set; }
        public bool EnvioDianAsincrono { get; set; }
        public string GestionDescripcion { get; set; }
        public string GestionColor { get; set; }
        public string DependenciaAuxiliar { get; set; }
        public string TransaccionCostos { get; set; }
        public string DocumentoCostos { get; set; }

        //Los convertir están en el Ctrl_Documentos
    }
}
