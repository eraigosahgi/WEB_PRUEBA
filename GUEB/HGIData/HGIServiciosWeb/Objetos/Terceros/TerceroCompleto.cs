using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Terceros
{
    public class TerceroCompleto : Tercero
    {
        public Nullable<DateTime> FechaNac { get; set; }
        public string telefonoContacto { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string IdContacto { get; set; }
        public List<TerceroContacto> Contactos { get; set; }

        public TerceroCompleto ConvertirCompleto(TblTerceros _objeto, bool objeto_completo = false, string codigo_vinculado = "*", string codigo_vendedor_vinculado = "*", string codigo_ciudad_vinculado = "*")
        {
            try
            {
                if (_objeto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto", "TblTerceros"));

                TerceroCompleto retorno = new TerceroCompleto();

                retorno.NumeroIdentificacion = _objeto.StrIdTercero;
                retorno.Nombre = _objeto.StrNombre;
                retorno.TipoIdentificacion = _objeto.StrTipoId;
                retorno.CodigoAuxiliar = _objeto.IntIdentificacion;
                retorno.DigitoVerificacion = (_objeto.IntDv.HasValue) ? _objeto.IntDv.Value : (short)0;
                retorno.Apellido1 = _objeto.StrApellido1;
                retorno.Apellido2 = _objeto.StrApellido2;
                retorno.Nombre1 = _objeto.StrNombre1;
                retorno.Nombre2 = _objeto.StrNombre2;
                retorno.NombreComercial = _objeto.StrNombreComercial;
                retorno.Direccion = _objeto.StrDireccion;
                retorno.DireccionAlterna = _objeto.StrDireccion2;
                retorno.Telefono = _objeto.StrTelefono;
                retorno.Celular = _objeto.StrCelular;
                retorno.Fax = _objeto.StrFax;
                retorno.CodigoTipoTercero = _objeto.IntTipoTercero;
                retorno.Plazo = (_objeto.IntPlazo.HasValue) ? _objeto.IntPlazo.Value : (short)0;
                retorno.CodigoVendedor = _objeto.StrVendedor;
                retorno.CodigoCiudad = _objeto.StrCiudad;
                retorno.DescripcionCiudad = _objeto.TblCiudades.StrDescripcion;
                retorno.CodigoBarrio = _objeto.StrBarrio;
                retorno.CodigoSector = _objeto.StrSector;
                retorno.CodigoSucursal = _objeto.StrSucursal;
                retorno.CodigoActividadEconomica = _objeto.StrActividadEco;
                retorno.CodigoTipoPersona = _objeto.IntTipoPersona;
                retorno.CodigoRegimenTributario = _objeto.IntRegimen;
                retorno.Responsabilidad05 = _objeto.IntResp05;
                retorno.Responsabilidad07 = _objeto.IntResp07;
                retorno.Responsabilidad09 = _objeto.IntResp09;
                retorno.Responsabilidad35 = _objeto.IntResp35;
                retorno.AutoRetenedor = (_objeto.IntAutoRetenedor.HasValue) ? _objeto.IntAutoRetenedor.Value : (short)0;
                retorno.RepresentanteLegal = _objeto.StrRepLegal;
                retorno.ContactoComercial = _objeto.StrContactoComercal;
                retorno.ContactoCartera = _objeto.StrContactoCartera;
                retorno.Email = _objeto.StrMail;
                retorno.PaginaWeb = _objeto.StrWeb;
                retorno.Cupo = (_objeto.IntCupo.HasValue) ? _objeto.IntCupo.Value : 0;
                retorno.Descuento = _objeto.IntDescuento;
                retorno.Contacto1 = _objeto.StrContactoTecnico1;
                retorno.Contacto2 = _objeto.StrContactoTecnico2;
                retorno.Estado = (_objeto.IntTEstado.HasValue) ? _objeto.IntTEstado.Value : (short)0;
                retorno.FechaIngreso = (_objeto.DatFechaIngreso.HasValue) ? _objeto.DatFechaIngreso.Value : new DateTime();
                retorno.FechaUltimaNegociacion = (_objeto.DatFechaUNegocio.HasValue) ? _objeto.DatFechaUNegocio.Value : new DateTime();
                retorno.ManejaBaseRteFte = (_objeto.IntNoManejaBases.HasValue) ? _objeto.IntNoManejaBases.Value : (short)0;
                retorno.ManejaBaseRteIva = (_objeto.IntNoManejaBasesReteIva.HasValue) ? _objeto.IntNoManejaBasesReteIva.Value : (short)0;
                retorno.CodigoTipoCuentaBancaria = (_objeto.IntTipoCuenta.HasValue) ? _objeto.IntTipoCuenta.Value : (short)0;
                retorno.NumeroCuentaBancaria = _objeto.StrCuenta;
                retorno.CodigoEntidadBancaria = _objeto.StrEntidad;
                retorno.ManejaRteIca = (_objeto.IntRetenedorIca.HasValue) ? _objeto.IntRetenedorIca.Value : (short)0;
                retorno.CodigoParametro1 = _objeto.StrParametro1;
                retorno.CodigoParametro2 = _objeto.StrParametro2;
                retorno.Puntos = _objeto.InTPuntos;
                retorno.Marcado = (_objeto.IntMarcado.HasValue) ? _objeto.IntMarcado.Value : (short)0;
                retorno.DatoN1 = _objeto.IntDato1;
                retorno.DatoN2 = _objeto.IntDato2;
                retorno.DatoTexto0 = _objeto.StrDato0;
                retorno.DatoTexto1 = _objeto.StrDato1;
                retorno.DatoTexto2 = _objeto.StrDato2;
                retorno.DatoTexto3 = _objeto.StrDato3;
                retorno.DatoTexto4 = _objeto.StrDato4;
                retorno.DatoTexto5 = _objeto.StrDato5;
                retorno.DatoTexto6 = _objeto.StrDato6;
                retorno.DatoTexto7 = _objeto.StrDato7;
                retorno.ActualizaNombre = (_objeto.IntActualizaNombre.HasValue) ? _objeto.IntActualizaNombre.Value : (short)0;
                retorno.CodigoRepresentanteLegal = _objeto.StrRepresentante;
                retorno.CodigoEan = _objeto.StrEan;
                retorno.Observaciones = _objeto.StrOtrosDatos;
                retorno.DescuentoAuxiliar = _objeto.IntPorGenDocAux;

                retorno.FechaRetiro = _objeto.DatFechaRetiro;
                retorno.CodigoCausaRetiro = _objeto.StrCausaRetiro;
                retorno.FechaActualizacion = _objeto.DatFechaAct;
                retorno.CategoriaPuntos = _objeto.StrCategoriaPuntos;

                retorno.CodigoPostal = (_objeto.StrCodPostal != null) ? _objeto.StrCodPostal : string.Empty;
                retorno.EmailFacturaElectronica = (_objeto.StrMailFE != null) ? _objeto.StrMailFE : string.Empty;
                retorno.ContratoEstabilidad = (_objeto.IntContratoEstabilidad.HasValue) ? _objeto.IntContratoEstabilidad.Value : (short)0;

                //if (_objeto.TblVinculados.Any() && objeto_completo == true)
                //{

                //    Ctrl_Vinculados ctrl_vinculado = new Ctrl_Vinculados();
                //    ctrl_vinculado.Model_db = this.Model_db;

                //    // filtro para los vinculados del tercero
                //    if (!codigo_vinculado.Equals("*") || !codigo_ciudad_vinculado.Equals("*") || !codigo_vendedor_vinculado.Equals("*"))
                //    {
                //        List<TblVinculados> vinculados_filtro = _objeto.TblVinculados.Where(_filtro => (_filtro.IntIdVinculado.Equals(codigo_vinculado) || codigo_vinculado.Equals("*") || codigo_vinculado.Equals("0")) && (_filtro.StrVendedor.Equals(codigo_vendedor_vinculado) || codigo_vendedor_vinculado.Equals("*") || codigo_vendedor_vinculado.Equals("0")) && (_filtro.StrZona.Equals(codigo_ciudad_vinculado) || codigo_ciudad_vinculado.Equals("*") || codigo_ciudad_vinculado.Equals("0"))).ToList();

                //        retorno.Vinculados = (from vinculado in vinculados_filtro select ctrl_vinculado.ConvertirCompleto(vinculado)).ToList();
                //    }
                //    else
                //        // carga todos los vinculados del tercero sin filtro
                //        retorno.Vinculados = (from vinculado in _objeto.TblVinculados select ctrl_vinculado.ConvertirCompleto(vinculado)).ToList();
                //}

                //if (_objeto.TblContactos.Any() && objeto_completo == true)
                //{
                //    // carga todos los vinculados del tercero sin filtro
                //    retorno.Contactos = (from contacto in _objeto.TblContactos select ContactoBD.Convertir(contacto)).ToList();
                //}

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }

}
