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

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblEmpresas">objeto de base de datos</param>
        /// <returns type="Empresa">objeto de servicios</returns>
        public Empresa Convertir(TblEmpresas objeto_bd)
        {
            try
            {
                Empresa retorno = new Empresa();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblEmpresas", "Empresa"));

                retorno.IdEmpresa = objeto_bd.IntIdEmpresa;
                retorno.Nombre = objeto_bd.StrEmpresa;
                retorno.TipoId = objeto_bd.StrTipoId;
                retorno.Nit = objeto_bd.StrNit;
                retorno.Dv = objeto_bd.StrDV;
                retorno.NombreComercial = objeto_bd.StrNombreComercial;
                retorno.Direccion = objeto_bd.StrDireccion;
                retorno.Telefono = objeto_bd.StrTelefono;
                retorno.Fax = objeto_bd.StrFax;
                retorno.Mail = objeto_bd.StrMail;
                retorno.Web = objeto_bd.StrWeb;
                retorno.Ean = objeto_bd.StrEan;
                retorno.Regimen = objeto_bd.IntRegimen;
                retorno.TipoPersona = objeto_bd.IntTipoPersona;
                retorno.ActividadCaso = objeto_bd.TblActividadDef;
                retorno.Sucursal = objeto_bd.TblSucursalesDef;
                retorno.CentroCosto = objeto_bd.TblCCostoDef;
                retorno.SubCentroCosto = objeto_bd.TblSubCCostoDef;
                retorno.Concepto = objeto_bd.TblConceptosPagoDef;
                retorno.FormaPago = objeto_bd.TblFormasDePAgoDef;
                retorno.FechaActualizacion = (objeto_bd.DatFechaAct.HasValue) ? objeto_bd.DatFechaAct.Value : new DateTime(1990, 1, 1);
                retorno.FechaConsulta = (objeto_bd.DatFechaSmart.HasValue) ? objeto_bd.DatFechaSmart.Value : new DateTime(1990, 1, 1);
                retorno.FormaPagoPSE = objeto_bd.TblFormaDefPagoPSE;
                retorno.FormaPagoTarjetaCredito = objeto_bd.TblFormaDefPagoTaCredito;
                retorno.PersonalizacionPh = objeto_bd.IntPh;
                retorno.ProductoDescripcionPrm1 = objeto_bd.StrProductoParametro1;

                retorno.TransaccionDocEcommerce = objeto_bd.StrTransaccionDocEcommerce;
                retorno.BodegaDocEcommerce = objeto_bd.StrBodegaDocEcommerce;
                retorno.VendedorDocEcommerce = objeto_bd.StrVendedorDocEcommerce;
                retorno.TerceroDocEcommerce = objeto_bd.StrTerceroDocEcommerce;

                retorno.TransaccionDocCRM = objeto_bd.StrTransaccionDocCRM;
                retorno.SeguridadEnCampos = objeto_bd.IntSeguridadEnCampos;

                retorno.NotificaVendedorEcommerce = objeto_bd.IntNotificaVendedorEcommerce;
                retorno.ResumenCompraEcommerce = objeto_bd.IntResumenCompraEcommerce;

                string imgBase64 = string.Empty;
                if (objeto_bd.Logo != null)
                {
                    imgBase64 = Convert.ToBase64String(objeto_bd.Logo.ToArray());
                }
                retorno.Logo = imgBase64;

                /*EJEMPLOS DE SOLUCIÓN PARA RELLENAR ESTOS DATOS
                Api/Empresas/Obtener
                */

                // valida la existencia de la ciudad
                //if (!string.IsNullOrWhiteSpace(objeto_bd.StrCiudad))
                {
                    //CiudadBD _ciudad = new CiudadBD();
                    //_ciudad.Model_db = this.Model_db;

                    //TblCiudades ciudad = this.Obtener<TblCiudades>("StrIdCiudad", objeto_bd.StrCiudad);

                    //if (ciudad == null)
                    //    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la ciudad", objeto_bd.StrCiudad));

                    //retorno.Ciudad = CiudadBD.Convertir(ciudad);
                }

                // valida la existencia de la actividad económica
                //  if (string.IsNullOrWhiteSpace(objeto_bd.StrActividad))
                {
                    //ActividadEconomicaBD act_econ = new ActividadEconomicaBD();
                    //act_econ.Model_db = this.Model_db;

                    //TblActividadEco actividad_economica = this.Obtener<TblActividadEco>("StrIdActividadEco", objeto_bd.StrActividad);

                    //if (actividad_economica == null)
                    //    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la actividad económica", objeto_bd.StrActividad));

                    //retorno.ActividadEconomica = act_econ.Convertir(actividad_economica);
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Empresa">objeto de servicios</param>
        /// <returns type="TblEmpresas">objeto de base de datos</returns>
        public TblEmpresas Convertir(Empresa objeto_ws)
        {
            try
            {
                TblEmpresas retorno = new TblEmpresas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Empresa", "TblEmpresas"));

                //objeto_ws.Validar();
                retorno.IntIdEmpresa = objeto_ws.IdEmpresa;
                retorno.StrEmpresa = objeto_ws.Nombre;
                //retorno.StrTipoId = objeto_ws.TipoId;
                retorno.StrNit = objeto_ws.Nit;
                retorno.StrDV = objeto_ws.Dv;
                retorno.StrNombreComercial = objeto_ws.NombreComercial;
                retorno.StrDireccion = objeto_ws.Direccion;
                retorno.StrTelefono = objeto_ws.Telefono;
                retorno.StrFax = objeto_ws.Fax;
                retorno.StrMail = objeto_ws.Mail;
                retorno.StrWeb = objeto_ws.Web;
                retorno.StrEan = objeto_ws.Ean;
                //retorno.IntRegimen = objeto_ws.Regimen;
                //retorno.IntTipoPersona = objeto_ws.TipoPersona;
                retorno.TblActividadDef = objeto_ws.ActividadCaso;
                retorno.TblSucursalesDef = objeto_ws.Sucursal;
                retorno.TblCCostoDef = objeto_ws.CentroCosto;
                retorno.TblSubCCostoDef = objeto_ws.SubCentroCosto;
                retorno.TblConceptosPagoDef = objeto_ws.Concepto;
                retorno.TblFormasDePAgoDef = objeto_ws.FormaPago;
                retorno.DatFechaAct = objeto_ws.FechaActualizacion;
                retorno.DatFechaSmart = objeto_ws.FechaConsulta;
                retorno.IntInvColor = objeto_ws.InventarioManejaColor;
                retorno.StrInvDesColor = objeto_ws.InventarioDescripcionColor;
                retorno.IntInvTalla = objeto_ws.InventarioManejaTalla;
                retorno.StrInvDesTalla = objeto_ws.InventarioDescripcionTalla;
                retorno.IntInventarioLote = objeto_ws.InventarioManejaLote;
                retorno.StrNombreLote = objeto_ws.InventarioDescripcionLote;
                retorno.TblFormaDefPagoPSE = objeto_ws.FormaPagoPSE;
                retorno.TblFormaDefPagoTaCredito = objeto_ws.FormaPagoTarjetaCredito;
                retorno.IntPh = objeto_ws.PersonalizacionPh;

                retorno.StrTransaccionDocEcommerce = objeto_ws.TransaccionDocEcommerce;
                retorno.StrBodegaDocEcommerce = objeto_ws.BodegaDocEcommerce;
                retorno.StrVendedorDocEcommerce = objeto_ws.VendedorDocEcommerce;
                retorno.StrTerceroDocEcommerce = objeto_ws.TerceroDocEcommerce;

                retorno.StrTransaccionDocCRM = objeto_ws.TransaccionDocCRM;
                retorno.IntNotificaVendedorEcommerce = objeto_ws.NotificaVendedorEcommerce;
                retorno.IntResumenCompraEcommerce = objeto_ws.ResumenCompraEcommerce;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
