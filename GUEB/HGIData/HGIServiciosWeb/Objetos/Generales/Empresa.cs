using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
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
        private string _tipo_id;
        public string TipoId
        {
            get { return _tipo_id; }
            set
            {
                _tipo_id = value;

                switch (value)
                {
                    case "NI": TipoIdTexto = "Número de Identificación Tributaria"; break;
                    case "CC": TipoIdTexto = "Cédula de Ciudadanía"; break;
                    case "CE": TipoIdTexto = "Cédula de Extranjería"; break;
                    case "TI": TipoIdTexto = "Tarjeta de Identidad"; break;
                    case "TE": TipoIdTexto = "Tarjeta de Extranjería"; break;
                    case "RC": TipoIdTexto = "Registro Civil"; break;
                    case "PA": TipoIdTexto = "Pasaporte"; break;
                    case "CD": TipoIdTexto = "Carné Diplomático"; break;
                    case "DE": TipoIdTexto = "Tipo de Documento Extranjero"; break;
                    case "DI": TipoIdTexto = "Uso definido por la DIAN"; break;
                    default: TipoIdTexto = ""; break;
                }
            }
        }
        public string Nit { get; set; }
        public System.Nullable<short> Dv { get; set; }
        public string NombreComercial { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
        public string Mail { get; set; }
        public string Web { get; set; }
        public string Ean { get; set; }
        private short _regimen;
        public short Regimen
        {
            get { return _regimen; }
            set
            {
                _regimen = value;

                switch (value)
                {
                    case 1: RegimenTexto = "12 - Ventas Régimen Simplificado"; break;
                    case 2: RegimenTexto = "11 - Ventas Régimen Común"; break;
                    case 3: RegimenTexto = "00 - Régimen Especial"; break;
                    case 4: RegimenTexto = "16 - Obligación a facturar por ingresos, bienes y/o servicios excluidos"; break;
                    case 0: RegimenTexto = "00 - Ninguno"; break;
                    default: RegimenTexto = ""; break;
                }
            }
        }
        private short _tipo_persona;
        public short TipoPersona
        {
            get { return _tipo_persona; }
            set
            {
                _tipo_persona = value;

                switch (value)
                {
                    case 1: TipoPersonaTexto = "Natural"; break;
                    case 2: TipoPersonaTexto = "Jurídica"; break;
                    default: TipoPersonaTexto = ""; break;
                }
            }
        }
        private string _tipo_id_texto;
        public string TipoIdTexto
        {
            get { return _tipo_id_texto; }
            set { _tipo_id_texto = value; }
        }
        private string _regimen_texto;
        public string RegimenTexto
        {
            get { return _regimen_texto; }
            set { _regimen_texto = value; }
        }
        private string _tipo_persona_texto;
        public string TipoPersonaTexto
        {
            get { return _tipo_persona_texto; }
            set { _tipo_persona_texto = value; }
        }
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

        // Los convertir están en Ctrl_Empresas

    }
}
