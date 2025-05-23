using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb.Objetos.Terceros;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Tercero
    {
        public List<TerceroProducto> ProductosPrecios { get; set; }
        public string NumeroIdentificacion { get; set; }
        public string CodigoAuxiliar { get; set; }
        public string Nombre { get; set; }
        public string TipoIdentificacion { get; set; }
        public short DigitoVerificacion { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Nombre1 { get; set; }
        public string Nombre2 { get; set; }
        public string NombreComercial { get; set; }
        public string Direccion { get; set; }
        public string DireccionAlterna { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Fax { get; set; }
        public string CodigoTipoTercero { get; set; }
        public short Plazo { get; set; }
        public string CodigoVendedor { get; set; }
        public string CodigoCiudad { get; set; }
        public string DescripcionCiudad { get; set; }
        public string CodigoBarrio { get; set; }
        public string CodigoSector { get; set; }
        public string CodigoSucursal { get; set; }
        public string CodigoActividadEconomica { get; set; }
        public short CodigoTipoPersona { get; set; }
        public short CodigoRegimenTributario { get; set; }
        public short Responsabilidad05 { get; set; }
        public short Responsabilidad07 { get; set; }
        public short Responsabilidad09 { get; set; }
        public short Responsabilidad35 { get; set; }
        public short AutoRetenedor { get; set; }
        public short GranContribuyente { get; set; }
        public string RepresentanteLegal { get; set; }
        public string ContactoComercial { get; set; }
        public string ContactoCartera { get; set; }
        public string Email { get; set; }
        public string PaginaWeb { get; set; }
        public long Cupo { get; set; }
        public decimal Descuento { get; set; }
        public decimal DescuentoAuxiliar { get; set; }
        public string Contacto1 { get; set; }
        public string Contacto2 { get; set; }
        public short Estado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaUltimaNegociacion { get; set; }
        public short ManejaBaseRteFte { get; set; }
        public short ManejaBaseRteIva { get; set; }
        public short CodigoTipoCuentaBancaria { get; set; }
        public string NumeroCuentaBancaria { get; set; }
        public string CodigoEntidadBancaria { get; set; }
        public short ManejaRteIca { get; set; }
        public string CodigoParametro1 { get; set; }
        public string CodigoParametro2 { get; set; }
        public decimal Puntos { get; set; }
        public short Marcado { get; set; }
        public decimal DatoN1 { get; set; }
        public decimal DatoN2 { get; set; }
        public string DatoTexto0 { get; set; }
        public string DatoTexto1 { get; set; }
        public string DatoTexto2 { get; set; }
        public string DatoTexto3 { get; set; }
        public string DatoTexto4 { get; set; }
        public string DatoTexto5 { get; set; }
        public string DatoTexto6 { get; set; }
        public string DatoTexto7 { get; set; }
        public short ActualizaNombre { get; set; }
        public string CodigoRepresentanteLegal { get; set; }
        public string CodigoEan { get; set; }
        public DateTime? FechaRetiro { get; set; }
        public string CodigoCausaRetiro { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public List<TerceroVinculado> Vinculados { get; set; }
        public Error Error { get; set; }
        public string Observaciones { get; set; }
        public string CategoriaPuntos { get; set; }
        public string ProveedorTecnologico { get; set; }
        public Guid IdSeguridad { get; set; }
        public DateTime? FechaCambioEstado { get; set; }
        public string CodigoPostal { get; set; }
        public string EmailFacturaElectronica { get; set; }
        public short ContratoEstabilidad { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblTerceros">objeto de base de datos</param>
        /// <param name="objeto_bd" type="bool">objeto de base de datos</param>
        /// <returns type="Tercero">objeto de servicios</returns>
        public Tercero Convertir(TblTerceros objeto_bd, bool objeto_completo = false, string codigo_vinculado = "*", string codigo_vendedor_vinculado = "*", string codigo_ciudad_vinculado = "*", Vendedor obj_vendedor = null)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Terceros", "TblTerceros"));

                Tercero retorno = new Tercero();
                TerceroVinculado tercero_vinculado = new TerceroVinculado();

                retorno.NumeroIdentificacion = objeto_bd.StrIdTercero.FormatString();
                retorno.Nombre = objeto_bd.StrNombre.FormatString();
                retorno.TipoIdentificacion = objeto_bd.StrTipoId.FormatString();
                retorno.CodigoAuxiliar = objeto_bd.IntIdentificacion.FormatString();
                retorno.DigitoVerificacion = (objeto_bd.IntDv.HasValue) ? objeto_bd.IntDv.Value : (short)0;
                retorno.Apellido1 = objeto_bd.StrApellido1.FormatString();
                retorno.Apellido2 = objeto_bd.StrApellido2.FormatString();
                retorno.Nombre1 = objeto_bd.StrNombre1.FormatString();
                retorno.Nombre2 = objeto_bd.StrNombre2.FormatString();
                retorno.NombreComercial = objeto_bd.StrNombreComercial.FormatString();
                retorno.Direccion = objeto_bd.StrDireccion.FormatString();
                retorno.DireccionAlterna = objeto_bd.StrDireccion2.FormatString();
                retorno.Telefono = objeto_bd.StrTelefono.FormatString();
                retorno.Celular = objeto_bd.StrCelular.FormatString();
                retorno.Fax = objeto_bd.StrFax.FormatString();
                retorno.CodigoTipoTercero = objeto_bd.IntTipoTercero.FormatString();
                retorno.Plazo = (objeto_bd.IntPlazo.HasValue) ? objeto_bd.IntPlazo.Value : (short)0;
                retorno.CodigoVendedor = objeto_bd.StrVendedor.FormatString();
                retorno.CodigoCiudad = objeto_bd.StrCiudad.FormatString();
                retorno.CodigoBarrio = objeto_bd.StrBarrio.FormatString();
                retorno.CodigoSector = objeto_bd.StrSector.FormatString();
                retorno.CodigoActividadEconomica = objeto_bd.StrActividadEco.FormatString();
                retorno.CodigoTipoPersona = objeto_bd.IntTipoPersona;
                retorno.CodigoRegimenTributario = objeto_bd.IntRegimen;
                retorno.Responsabilidad05 = objeto_bd.IntResp05;
                retorno.Responsabilidad07 = objeto_bd.IntResp07;
                retorno.Responsabilidad09 = objeto_bd.IntResp09;
                retorno.Responsabilidad35 = objeto_bd.IntResp35;
                retorno.AutoRetenedor = (objeto_bd.IntAutoRetenedor.HasValue) ? objeto_bd.IntAutoRetenedor.Value : (short)0;
                retorno.RepresentanteLegal = objeto_bd.StrRepLegal.FormatString();
                retorno.ContactoComercial = objeto_bd.StrContactoComercal.FormatString();
                retorno.ContactoCartera = objeto_bd.StrContactoCartera.FormatString();
                retorno.Email = objeto_bd.StrMail.FormatString();
                retorno.PaginaWeb = objeto_bd.StrWeb.FormatString();
                retorno.Cupo = (objeto_bd.IntCupo.HasValue) ? objeto_bd.IntCupo.Value : 0;
                retorno.Descuento = objeto_bd.IntDescuento;
                retorno.Contacto1 = objeto_bd.StrContactoTecnico1.FormatString();
                retorno.Contacto2 = objeto_bd.StrContactoTecnico2.FormatString();
                retorno.Estado = (objeto_bd.IntTEstado.HasValue) ? objeto_bd.IntTEstado.Value : (short)0;
                retorno.FechaIngreso = (objeto_bd.DatFechaIngreso.HasValue) ? objeto_bd.DatFechaIngreso.Value : new DateTime();
                retorno.FechaUltimaNegociacion = (objeto_bd.DatFechaUNegocio.HasValue) ? objeto_bd.DatFechaUNegocio.Value : new DateTime();
                retorno.ManejaBaseRteFte = (objeto_bd.IntNoManejaBases.HasValue) ? objeto_bd.IntNoManejaBases.Value : (short)0;
                retorno.ManejaBaseRteIva = (objeto_bd.IntNoManejaBasesReteIva.HasValue) ? objeto_bd.IntNoManejaBasesReteIva.Value : (short)0;
                retorno.CodigoTipoCuentaBancaria = (objeto_bd.IntTipoCuenta.HasValue) ? objeto_bd.IntTipoCuenta.Value : (short)0;
                retorno.NumeroCuentaBancaria = objeto_bd.StrCuenta.FormatString();
                retorno.CodigoEntidadBancaria = objeto_bd.StrEntidad.FormatString();
                retorno.ManejaRteIca = (objeto_bd.IntRetenedorIca.HasValue) ? objeto_bd.IntRetenedorIca.Value : (short)0;
                retorno.CodigoParametro1 = objeto_bd.StrParametro1.FormatString();
                retorno.CodigoParametro2 = objeto_bd.StrParametro2.FormatString();
                retorno.Puntos = objeto_bd.InTPuntos;
                retorno.Marcado = (objeto_bd.IntMarcado.HasValue) ? objeto_bd.IntMarcado.Value : (short)0;
                retorno.DatoN1 = objeto_bd.IntDato1;
                retorno.DatoN2 = objeto_bd.IntDato2;
                retorno.DatoTexto0 = objeto_bd.StrDato0.FormatString();
                retorno.DatoTexto1 = objeto_bd.StrDato1.FormatString();
                retorno.DatoTexto2 = objeto_bd.StrDato2.FormatString();
                retorno.DatoTexto3 = objeto_bd.StrDato3.FormatString();
                retorno.DatoTexto4 = objeto_bd.StrDato4.FormatString();
                retorno.DatoTexto5 = objeto_bd.StrDato5.FormatString();
                retorno.DatoTexto6 = objeto_bd.StrDato6.FormatString();
                retorno.DatoTexto7 = objeto_bd.StrDato7.FormatString();
                retorno.ActualizaNombre = (objeto_bd.IntActualizaNombre.HasValue) ? objeto_bd.IntActualizaNombre.Value : (short)0;
                retorno.CodigoRepresentanteLegal = objeto_bd.StrRepresentante.FormatString();
                retorno.CodigoEan = objeto_bd.StrEan.FormatString();
                retorno.Observaciones = objeto_bd.StrOtrosDatos.FormatString();
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.FechaCambioEstado = objeto_bd.DatFechaActEstado;

                retorno.CodigoPostal = (objeto_bd.StrCodPostal != null) ? objeto_bd.StrCodPostal : string.Empty;
                retorno.EmailFacturaElectronica = (objeto_bd.StrMailFE != null) ? objeto_bd.StrMailFE : string.Empty;

                if (objeto_bd.TblCiudades != null)
                    retorno.DescripcionCiudad = objeto_bd.TblCiudades.StrDescripcion.FormatString();

                retorno.FechaRetiro = objeto_bd.DatFechaRetiro;
                retorno.CodigoCausaRetiro = objeto_bd.StrCausaRetiro.FormatString();
                retorno.FechaActualizacion = objeto_bd.DatFechaAct;
                retorno.CategoriaPuntos = objeto_bd.StrCategoriaPuntos.FormatString();
                retorno.DescuentoAuxiliar = objeto_bd.IntPorGenDocAux;
                retorno.ContratoEstabilidad = (objeto_bd.IntContratoEstabilidad.HasValue) ? objeto_bd.IntContratoEstabilidad.Value : (short)0;
                retorno.GranContribuyente = (objeto_bd.IntGranContribuyente.HasValue) ? objeto_bd.IntGranContribuyente.Value : (short)0;

                if (!codigo_vendedor_vinculado.Equals("*") && obj_vendedor != null && obj_vendedor.Dato1.Equals("*"))
                    codigo_vendedor_vinculado = "*";

                if (objeto_bd.TblVinculados.Any() && objeto_completo == true)
                {
                    // filtro para los vinculados del tercero
                    if (!codigo_vinculado.Equals("*") || !codigo_ciudad_vinculado.Equals("*") || !codigo_vendedor_vinculado.Equals("*"))
                    {
                        List<TblVinculados> vinculados_filtro = objeto_bd.TblVinculados.Where(_filtro =>
                        (_filtro.IntIdVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*") || codigo_vinculado.Equals("0"))
                        && (_filtro.StrVendedor.Equals(codigo_vendedor_vinculado) || _filtro.StrVendedor.Equals("0") || codigo_vendedor_vinculado.Equals("*") || codigo_vendedor_vinculado.Equals("0"))
                        && (_filtro.StrZona.Equals(codigo_ciudad_vinculado) || codigo_ciudad_vinculado.Equals("*") || codigo_ciudad_vinculado.Equals("0"))).ToList();

                        retorno.Vinculados = (from vinculado in vinculados_filtro select tercero_vinculado.Convertir(vinculado)).ToList();
                    }
                    else
                        // carga todos los vinculados del tercero sin filtro
                        retorno.Vinculados = (from vinculado in objeto_bd.TblVinculados select tercero_vinculado.Convertir(vinculado)).ToList();
                }

                // convierte los precios del tercero
                if (objeto_bd.TblProductosTercero != null && objeto_bd.TblProductosTercero.Any() && objeto_completo == true)
                {
                    retorno.ProductosPrecios = (from prod in objeto_bd.TblProductosTercero select TerceroProducto.Convertir(prod)).ToList();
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
        /// <param name="objeto_ws" type="Tercero">objeto de servicios</param>
        /// <returns type="TblTerceros">objeto de base de datos</returns>
        public TblTerceros Convertir(Tercero objeto_ws, bool objeto_completo = false)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Tercero", "Tercero"));

                //objeto_ws.Validar();

                TblTerceros retorno = new TblTerceros();

                retorno.StrIdTercero = objeto_ws.NumeroIdentificacion.FormatString();
                retorno.StrNombre = objeto_ws.Nombre.FormatString();
                retorno.StrTipoId = objeto_ws.TipoIdentificacion.FormatString();
                retorno.IntIdentificacion = objeto_ws.CodigoAuxiliar.FormatString();
                retorno.IntDv = objeto_ws.DigitoVerificacion;
                retorno.StrApellido1 = objeto_ws.Apellido1.FormatString();
                retorno.StrApellido2 = objeto_ws.Apellido2.FormatString();
                retorno.StrNombre1 = objeto_ws.Nombre1.FormatString();
                retorno.StrNombre2 = objeto_ws.Nombre2.FormatString();
                retorno.StrNombreComercial = objeto_ws.NombreComercial.FormatString();
                retorno.StrDireccion = objeto_ws.Direccion.FormatString();
                retorno.StrDireccion2 = objeto_ws.DireccionAlterna.FormatString();
                retorno.StrTelefono = objeto_ws.Telefono.FormatString();
                retorno.StrCelular = objeto_ws.Celular.FormatString();
                retorno.StrFax = objeto_ws.Fax.FormatString();
                retorno.IntTipoTercero = objeto_ws.CodigoTipoTercero.FormatString();
                retorno.IntPlazo = objeto_ws.Plazo;
                retorno.StrVendedor = objeto_ws.CodigoVendedor.FormatString();
                retorno.StrCiudad = objeto_ws.CodigoCiudad.FormatString();
                retorno.StrBarrio = objeto_ws.CodigoBarrio.FormatString();
                retorno.StrSector = objeto_ws.CodigoSector.FormatString();
                retorno.StrSucursal = objeto_ws.CodigoSucursal.FormatString();
                retorno.StrActividadEco = objeto_ws.CodigoActividadEconomica.FormatString();
                retorno.IntTipoPersona = objeto_ws.CodigoTipoPersona;
                retorno.IntRegimen = objeto_ws.CodigoRegimenTributario;
                retorno.IntResp05 = objeto_ws.Responsabilidad05;
                retorno.IntResp07 = objeto_ws.Responsabilidad07;
                retorno.IntResp09 = objeto_ws.Responsabilidad09;
                retorno.IntResp35 = objeto_ws.Responsabilidad35;
                retorno.IntAutoRetenedor = objeto_ws.AutoRetenedor;
                retorno.StrRepLegal = objeto_ws.RepresentanteLegal.FormatString();
                retorno.StrContactoComercal = objeto_ws.ContactoComercial.FormatString();
                retorno.StrContactoCartera = objeto_ws.ContactoCartera.FormatString();
                retorno.StrMail = objeto_ws.Email.FormatString();
                retorno.StrWeb = objeto_ws.PaginaWeb.FormatString();
                retorno.IntCupo = objeto_ws.Cupo;
                retorno.IntDescuento = objeto_ws.Descuento;
                retorno.StrContactoTecnico1 = objeto_ws.Contacto1.FormatString();
                retorno.StrContactoTecnico2 = objeto_ws.Contacto2.FormatString();
                retorno.IntTEstado = objeto_ws.Estado;
                retorno.DatFechaIngreso = objeto_ws.FechaIngreso;
                retorno.DatFechaUNegocio = objeto_ws.FechaUltimaNegociacion;
                retorno.IntNoManejaBases = objeto_ws.ManejaBaseRteFte;
                retorno.IntNoManejaBasesReteIva = objeto_ws.ManejaBaseRteIva;
                retorno.IntTipoCuenta = objeto_ws.CodigoTipoCuentaBancaria;
                retorno.StrCuenta = objeto_ws.NumeroCuentaBancaria.FormatString();
                retorno.StrEntidad = objeto_ws.CodigoEntidadBancaria.FormatString();
                retorno.IntRetenedorIca = objeto_ws.ManejaRteIca;
                retorno.StrParametro1 = objeto_ws.CodigoParametro1.FormatString();
                retorno.StrParametro2 = objeto_ws.CodigoParametro2.FormatString();
                retorno.InTPuntos = objeto_ws.Puntos;
                retorno.IntMarcado = objeto_ws.Marcado;
                retorno.IntDato1 = objeto_ws.DatoN1;
                retorno.IntDato2 = objeto_ws.DatoN2;
                retorno.StrDato0 = objeto_ws.DatoTexto0.FormatString();
                retorno.StrDato1 = objeto_ws.DatoTexto1.FormatString();
                retorno.StrDato2 = objeto_ws.DatoTexto2.FormatString();
                retorno.StrDato3 = objeto_ws.DatoTexto3.FormatString();
                retorno.StrDato4 = objeto_ws.DatoTexto4.FormatString();
                retorno.StrDato5 = objeto_ws.DatoTexto5.FormatString();
                retorno.StrDato6 = objeto_ws.DatoTexto6.FormatString();
                retorno.StrDato7 = objeto_ws.DatoTexto7.FormatString();
                retorno.IntActualizaNombre = objeto_ws.ActualizaNombre;
                retorno.StrRepresentante = objeto_ws.CodigoRepresentanteLegal.FormatString();
                retorno.StrEan = objeto_ws.CodigoEan.FormatString();
                retorno.DatFechaRetiro = objeto_ws.FechaRetiro;
                retorno.StrCausaRetiro = objeto_ws.CodigoCausaRetiro.FormatString();
                retorno.DatFechaAct = objeto_ws.FechaActualizacion;
                retorno.StrOtrosDatos = objeto_ws.Observaciones.FormatString();
                retorno.StrCategoriaPuntos = (string.IsNullOrEmpty(objeto_ws.CategoriaPuntos)) ? (objeto_ws.CategoriaPuntos) : "0";
                retorno.IntPorGenDocAux = objeto_ws.DescuentoAuxiliar;
                retorno.StrProvTecnologico = (!string.IsNullOrEmpty(objeto_ws.ProveedorTecnologico)) ? (objeto_ws.ProveedorTecnologico) : "0";
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.DatFechaActEstado = objeto_ws.FechaCambioEstado;
                retorno.IntContratoEstabilidad = (objeto_ws.ContratoEstabilidad != null) ? objeto_ws.ContratoEstabilidad : (short)0;

                retorno.StrCodPostal = (!string.IsNullOrEmpty(objeto_ws.CodigoPostal)) ? objeto_ws.CodigoPostal : string.Empty;
                retorno.StrMailFE = (!string.IsNullOrEmpty(objeto_ws.EmailFacturaElectronica)) ? objeto_ws.EmailFacturaElectronica : string.Empty;
                retorno.IntGranContribuyente = (objeto_ws.GranContribuyente != null) ? objeto_ws.GranContribuyente : (short)0;

                //if (objeto_ws.Vinculados != null && objeto_ws.Vinculados.Count() > 0)
                //    retorno.TblVinculados.AddRange(from vinculado in objeto_ws.Vinculados select VinculadoBD.Convertir(vinculado));

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblTerceros">objeto de base de datos</param>
        /// <param name="_objeto" type="bool">objeto de base de datos</param>
        /// <returns type="Tercero">objeto de servicios</returns>
        //public  TerceroCompleto ConvertirCompleto(TblTerceros objeto_bd, bool objeto_completo = false, string codigo_vinculado = "*", string codigo_vendedor_vinculado = "*", string codigo_ciudad_vinculado = "*")
        //{
        //    try
        //    {
        //        if (objeto_bd == null)
        //            throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblTerceros"));

        //        TerceroCompleto retorno = new TerceroCompleto();

        //        retorno.NumeroIdentificacion = objeto_bd.StrIdTercero;
        //        retorno.Nombre = objeto_bd.StrNombre;
        //        retorno.TipoIdentificacion = objeto_bd.StrTipoId;
        //        retorno.CodigoAuxiliar = objeto_bd.IntIdentificacion;
        //        retorno.DigitoVerificacion = (objeto_bd.IntDv.HasValue) ? objeto_bd.IntDv.Value : (short)0;
        //        retorno.Apellido1 = objeto_bd.StrApellido1;
        //        retorno.Apellido2 = objeto_bd.StrApellido2;
        //        retorno.Nombre1 = objeto_bd.StrNombre1;
        //        retorno.Nombre2 = objeto_bd.StrNombre2;
        //        retorno.NombreComercial = objeto_bd.StrNombreComercial;
        //        retorno.Direccion = objeto_bd.StrDireccion;
        //        retorno.DireccionAlterna = objeto_bd.StrDireccion2;
        //        retorno.Telefono = objeto_bd.StrTelefono;
        //        retorno.Celular = objeto_bd.StrCelular;
        //        retorno.Fax = objeto_bd.StrFax;
        //        retorno.CodigoTipoTercero = objeto_bd.IntTipoTercero;
        //        retorno.Plazo = (objeto_bd.IntPlazo.HasValue) ? objeto_bd.IntPlazo.Value : (short)0;
        //        retorno.CodigoVendedor = objeto_bd.StrVendedor;
        //        retorno.CodigoCiudad = objeto_bd.StrCiudad;
        //        retorno.DescripcionCiudad = objeto_bd.TblCiudades.StrDescripcion;
        //        retorno.CodigoBarrio = objeto_bd.StrBarrio;
        //        retorno.CodigoSector = objeto_bd.StrSector;
        //        retorno.CodigoSucursal = objeto_bd.StrSucursal;
        //        retorno.CodigoActividadEconomica = objeto_bd.StrActividadEco;
        //        retorno.CodigoTipoPersona = objeto_bd.IntTipoPersona;
        //        retorno.CodigoRegimenTributario = objeto_bd.IntRegimen;
        //        retorno.Responsabilidad05 = objeto_bd.IntResp05;
        //        retorno.Responsabilidad07 = objeto_bd.IntResp07;
        //        retorno.Responsabilidad09 = objeto_bd.IntResp09;
        //        retorno.Responsabilidad35 = objeto_bd.IntResp35;
        //        retorno.AutoRetenedor = (objeto_bd.IntAutoRetenedor.HasValue) ? objeto_bd.IntAutoRetenedor.Value : (short)0;
        //        retorno.RepresentanteLegal = objeto_bd.StrRepLegal;
        //        retorno.ContactoComercial = objeto_bd.StrContactoComercal;
        //        retorno.ContactoCartera = objeto_bd.StrContactoCartera;
        //        retorno.Email = objeto_bd.StrMail;
        //        retorno.PaginaWeb = objeto_bd.StrWeb;
        //        retorno.Cupo = (objeto_bd.IntCupo.HasValue) ? objeto_bd.IntCupo.Value : 0;
        //        retorno.Descuento = objeto_bd.IntDescuento;
        //        retorno.Contacto1 = objeto_bd.StrContactoTecnico1;
        //        retorno.Contacto2 = objeto_bd.StrContactoTecnico2;
        //        retorno.Estado = (objeto_bd.IntTEstado.HasValue) ? objeto_bd.IntTEstado.Value : (short)0;
        //        retorno.FechaIngreso = (objeto_bd.DatFechaIngreso.HasValue) ? objeto_bd.DatFechaIngreso.Value : new DateTime();
        //        retorno.FechaUltimaNegociacion = (objeto_bd.DatFechaUNegocio.HasValue) ? objeto_bd.DatFechaUNegocio.Value : new DateTime();
        //        retorno.ManejaBaseRteFte = (objeto_bd.IntNoManejaBases.HasValue) ? objeto_bd.IntNoManejaBases.Value : (short)0;
        //        retorno.ManejaBaseRteIva = (objeto_bd.IntNoManejaBasesReteIva.HasValue) ? objeto_bd.IntNoManejaBasesReteIva.Value : (short)0;
        //        retorno.CodigoTipoCuentaBancaria = (objeto_bd.IntTipoCuenta.HasValue) ? objeto_bd.IntTipoCuenta.Value : (short)0;
        //        retorno.NumeroCuentaBancaria = objeto_bd.StrCuenta;
        //        retorno.CodigoEntidadBancaria = objeto_bd.StrEntidad;
        //        retorno.ManejaRteIca = (objeto_bd.IntRetenedorIca.HasValue) ? objeto_bd.IntRetenedorIca.Value : (short)0;
        //        retorno.CodigoParametro1 = objeto_bd.StrParametro1;
        //        retorno.CodigoParametro2 = objeto_bd.StrParametro2;
        //        retorno.Puntos = objeto_bd.InTPuntos;
        //        retorno.Marcado = (objeto_bd.IntMarcado.HasValue) ? objeto_bd.IntMarcado.Value : (short)0;
        //        retorno.DatoN1 = objeto_bd.IntDato1;
        //        retorno.DatoN2 = objeto_bd.IntDato2;
        //        retorno.DatoTexto0 = objeto_bd.StrDato0;
        //        retorno.DatoTexto1 = objeto_bd.StrDato1;
        //        retorno.DatoTexto2 = objeto_bd.StrDato2;
        //        retorno.DatoTexto3 = objeto_bd.StrDato3;
        //        retorno.DatoTexto4 = objeto_bd.StrDato4;
        //        retorno.DatoTexto5 = objeto_bd.StrDato5;
        //        retorno.DatoTexto6 = objeto_bd.StrDato6;
        //        retorno.DatoTexto7 = objeto_bd.StrDato7;
        //        retorno.ActualizaNombre = (objeto_bd.IntActualizaNombre.HasValue) ? objeto_bd.IntActualizaNombre.Value : (short)0;
        //        retorno.CodigoRepresentanteLegal = objeto_bd.StrRepresentante;
        //        retorno.CodigoEan = objeto_bd.StrEan;
        //        retorno.Observaciones = objeto_bd.StrOtrosDatos;
        //        retorno.DescuentoAuxiliar = objeto_bd.IntPorGenDocAux;

        //        retorno.FechaRetiro = objeto_bd.DatFechaRetiro;
        //        retorno.CodigoCausaRetiro = objeto_bd.StrCausaRetiro;
        //        retorno.FechaActualizacion = objeto_bd.DatFechaAct;
        //        retorno.CategoriaPuntos = objeto_bd.StrCategoriaPuntos;

        //        retorno.CodigoPostal = (objeto_bd.StrCodPostal != null) ? objeto_bd.StrCodPostal : string.Empty;
        //        retorno.EmailFacturaElectronica = (objeto_bd.StrMailFE != null) ? objeto_bd.StrMailFE : string.Empty;
        //        retorno.ContratoEstabilidad = (objeto_bd.IntContratoEstabilidad.HasValue) ? objeto_bd.IntContratoEstabilidad.Value : (short)0;

        //        if (objeto_bd.TblVinculados.Any() && objeto_completo == true)
        //        {

        //            VinculadoBD ctrl_vinculado = new VinculadoBD();
        //            ctrl_vinculado.Model_db = this.Model_db;

        //            // filtro para los vinculados del tercero
        //            if (!codigo_vinculado.Equals("*") || !codigo_ciudad_vinculado.Equals("*") || !codigo_vendedor_vinculado.Equals("*"))
        //            {
        //                List<TblVinculados> vinculados_filtro = objeto_bd.TblVinculados.Where(_filtro => (_filtro.IntIdVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*") || codigo_vinculado.Equals("0")) && (_filtro.StrVendedor.Equals(codigo_vendedor_vinculado) || codigo_vendedor_vinculado.Equals("*") || codigo_vendedor_vinculado.Equals("0")) && (_filtro.StrZona.Equals(codigo_ciudad_vinculado) || codigo_ciudad_vinculado.Equals("*") || codigo_ciudad_vinculado.Equals("0"))).ToList();

        //                retorno.Vinculados = (from vinculado in vinculados_filtro select ctrl_vinculado.ConvertirCompleto(vinculado)).ToList();
        //            }
        //            else
        //                // carga todos los vinculados del tercero sin filtro
        //                retorno.Vinculados = (from vinculado in objeto_bd.TblVinculados select ctrl_vinculado.ConvertirCompleto(vinculado)).ToList();
        //        }

        //        if (objeto_bd.TblContactos.Any() && objeto_completo == true)
        //        {
        //            // carga todos los vinculados del tercero sin filtro
        //            retorno.Contactos = (from contacto in objeto_bd.TblContactos select ContactoBD.Convertir(contacto)).ToList();
        //        }

        //        return retorno;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }


        //}
    }
}