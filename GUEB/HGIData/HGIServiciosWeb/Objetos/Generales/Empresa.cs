using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Empresa
    {
        public short IdEmpresa { get; set; }
        public string Nombre { get; set; }
        public string Nit { get; set; }
        public System.Nullable<short> Dv { get; set; }
        public string NombreComercial { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
        public string Mail { get; set; }
        public string Web { get; set; }
        public string Ean { get; set; }
        public string TipoIdTexto { get; set; }
        public string RegimenTexto { get; set; }
        public string TipoPersonaTexto { get; set; }
        public Ciudad Ciudad { get; set; }
        public ActividadEconomica ActividadEconomica { get; set; }
        public string ActividadCaso { get; set; }
        public string Logo { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubCentroCosto { get; set; }
        public string Concepto { get; set; }
        public string FormaPago { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime FechaConsulta { get; set; }
        public short InventarioManejaTalla { get; set; }
        public string InventarioDescripcionTalla { get; set; }
        public short InventarioManejaColor { get; set; }
        public string InventarioDescripcionColor { get; set; }
        public short InventarioManejaLote { get; set; }
        public string InventarioDescripcionLote { get; set; }
        public string FormaPagoPSE { get; set; }
        public string FormaPagoTarjetaCredito { get; set; }
        public short PersonalizacionPh { get; set; }
        public string ProductoDescripcionPrm1 { get; set; }
        public string TransaccionDocEcommerce { get; set; }
        public string BodegaDocEcommerce { get; set; }
        public string TerceroDocEcommerce { get; set; }
        public string VendedorDocEcommerce { get; set; }
        public string TransaccionDocCRM { get; set; }
        public short SeguridadEnCampos { get; set; }
        public bool NotificaVendedorEcommerce { get; set; }
        public bool ResumenCompraEcommerce { get; set; }
    }
}
