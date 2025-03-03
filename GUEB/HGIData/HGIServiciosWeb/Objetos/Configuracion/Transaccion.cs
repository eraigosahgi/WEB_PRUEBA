using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Transaccion
    {
        public short Empresa { get; set; }
        public string Codigo { get; set; }
        public short Estado { get; set; }
        public string Descripcion { get; set; }
        public short TipoTransaccion { get; set; }
        public short IvaIncluido { get; set; }
        public short Descuento { get; set; }
        public short ImprimeCantidad0 { get; set; }
        public short CapturaDescuento { get; set; }
        public short CapturaPorDescuento { get; set; }
        public short ValidaPorDescuento { get; set; }
        public string Resolucion { get; set; }
        public string Observaciones { get; set; }
        public int ObservacionTercero { get; set; }
        public short ManejaConsecutivo { get; set; }
        public short Visible { get; set; }
        public short Fletes { get; set; }
        public short IvaFlete { get; set; }
        public string BodegaDefecto { get; set; }
        public string TerceroDefecto { get; set; }
        public short ControlaFecha { get; set; }
        public int Cuadre { get; set; }
        public short BloqueoFecha { get; set; }
        public string Prefijo { get; set; }
        public System.Nullable<System.DateTime> FechaResolucion { get; set; }
        public int DocumentoInicial { get; set; }
        public int DocumentoFinal { get; set; }
        public short ControlRangos { get; set; }
        public int ControlExistencias { get; set; }
        public int PlazoDocumento { get; set; }
        public TransaccionOpcionExtra PermisoTransaccion { get; set; }
        public short CuentaPorCobrar { get; set; }
        public short CarteraPredeterminada { get; set; }
        public short PrecioUnitario { get; set; }
        public int CalculoIva { get; set; }
        public string TipoReciboPago { get; set; }
        public short OrigenConceptoPago { get; set; }
        public short TerceroRefCia { get; set; }
        public string NombreTerceroRef { get; set; }
        public string FactorDescripcion { get; set; }
        public short FactorHabilita { get; set; }
        public short FactorValidaCantidad { get; set; }
        public short FactorTotalCantidad { get; set; }
        public short FactorNoCantidad { get; set; }
        public short FactorCalculoSeries { get; set; }
        public short Ajuste { get; set; }
        public short PuntoVenta { get; set; }
        public short ValidaDocRef { get; set; }
        public short ManejaPuntos { get; set; }
        public short BodegaDetalle { get; set; }
        public short VinculadoDetalle { get; set; }
        public short EncBodega { get; set; }
        public short DetDescripcion1 { get; set; }
        public short DetLote { get; set; }
        public short DetTalla { get; set; }
        public short DetColor { get; set; }
        public short DetAutoincrementaSerie { get; set; }
        public short DetSerie { get; set; }
        public short DetSerie1 { get; set; }
        public short DetSerie2 { get; set; }
        public short DetSerie3 { get; set; }
        public short ManejaCuotas { get; set; }
        public short SmartPdfAdjunto { get; set; }
        public string CampaniaMail { get; set; }
        public int ValorUnitarioProduccion { get; set; }
        public short DocVendedorUsuario { get; set; }
        public short DocVendedor { get; set; }
        public short ManejaProductoGratis { get; set; }
        public short FormatoMovil { get; set; }
        public bool PosicionTextoFormatoMovil { get; set; }
        public string TextoFormatoMovil { get; set; }
        public short ManejaMenudeo { get; set; }
        public short OrigenPrecioUnitario { get; set; }
        public short ManejaImpuesto1 { get; set; }
        public short ManejaImpuesto2 { get; set; }

        public static Transaccion Convertir(TblTransacciones objeto_bd, string usuario = null)
        {
            try
            {

                Transaccion retorno = new Transaccion();
                //TransaccionBD _transaccion = new TransaccionBD();
                //_transaccion.Model_db = this.Model_db;
                //TransaccionOpcionExtraBD _permisotransaccion = new TransaccionOpcionExtraBD();
                //_permisotransaccion.Model_db = this.Model_db;

                if (retorno == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblTransacciones", "Transacción"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Codigo = objeto_bd.IntIdTransaccion;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.TipoTransaccion = objeto_bd.IntCausacion;
                retorno.IvaIncluido = objeto_bd.IntIvaIncluido;
                retorno.Descuento = objeto_bd.IntDescuento;
                retorno.ImprimeCantidad0 = objeto_bd.IntImprimeCant0;
                retorno.CapturaDescuento = objeto_bd.IntCapturaDescuento;
                retorno.CapturaPorDescuento = objeto_bd.IntCapPorDescuento;
                retorno.ValidaPorDescuento = objeto_bd.IntValidaPorDescuento;
                retorno.Resolucion = objeto_bd.StrResolucion;
                retorno.Observaciones = objeto_bd.StrObservaciones;
                retorno.ObservacionTercero = objeto_bd.IntObservacionTercero;
                retorno.ManejaConsecutivo = objeto_bd.IntManConsecutivo;
                retorno.Visible = objeto_bd.IntVisible;
                retorno.Fletes = objeto_bd.IntFletes;
                retorno.IvaFlete = objeto_bd.IntFleteNoBases;
                retorno.BodegaDefecto = objeto_bd.StrBodegaDef;
                retorno.TerceroDefecto = objeto_bd.StrTerceroDef;
                retorno.ControlaFecha = objeto_bd.IntContFecha;
                retorno.Cuadre = objeto_bd.IntCuadre;
                retorno.BloqueoFecha = objeto_bd.IntBloqueoFecha;
                retorno.Prefijo = objeto_bd.StrPrefijo;
                retorno.FechaResolucion = objeto_bd.DatFechaResol;
                retorno.DocumentoInicial = objeto_bd.IntDocI;
                retorno.DocumentoFinal = objeto_bd.IntDocF;
                retorno.ControlRangos = objeto_bd.IntControlRangos;
                retorno.ControlExistencias = objeto_bd.IntControlExistencias;
                retorno.PlazoDocumento = objeto_bd.IntPlazoDoc;
                retorno.CuentaPorCobrar = objeto_bd.IntCxC;
                retorno.CarteraPredeterminada = objeto_bd.IntDefaultCartera;
                retorno.PrecioUnitario = objeto_bd.IntPrecioUnitario;
                retorno.CalculoIva = objeto_bd.IntIva;
                retorno.TipoReciboPago = objeto_bd.IntTipoReciboPago;
                retorno.OrigenConceptoPago = objeto_bd.IntOrigenConceptoPago;
                retorno.TerceroRefCia = objeto_bd.IntTerceroRfcia;
                retorno.NombreTerceroRef = objeto_bd.StrNombreTerceroRef;
                retorno.FactorDescripcion = objeto_bd.StrFactorTexto;
                retorno.FactorHabilita = objeto_bd.IntManFactor;
                retorno.FactorValidaCantidad = objeto_bd.IntValidaCantidadFactor;
                retorno.FactorNoCantidad = objeto_bd.IntNoCantidadFactor;
                retorno.FactorTotalCantidad = objeto_bd.IntTotalCantidadXFactor;
                retorno.FactorCalculoSeries = objeto_bd.IntCalculoFactor;
                retorno.Ajuste = objeto_bd.IntAjuste;
                retorno.PuntoVenta = objeto_bd.IntPuntoVenta;
                retorno.ValidaDocRef = objeto_bd.IntValidaDocRef;
                retorno.ManejaPuntos = objeto_bd.IntManejaPuntos;
                retorno.BodegaDetalle = objeto_bd.IntBodegaDet;
                retorno.VinculadoDetalle = objeto_bd.IntVinculadoDet;
                retorno.EncBodega = objeto_bd.IntBodega;
                retorno.DetDescripcion1 = objeto_bd.IntCargaDescripcion1;
                retorno.DetLote = (objeto_bd.IntLote.HasValue) ? objeto_bd.IntLote.Value : (short)0;
                retorno.DetTalla = (objeto_bd.IntTalla.HasValue) ? objeto_bd.IntTalla.Value : (short)0;
                retorno.DetColor = (objeto_bd.IntColor.HasValue) ? objeto_bd.IntColor.Value : (short)0;
                retorno.DetAutoincrementaSerie = objeto_bd.IntIncrementaSerie;
                retorno.DetSerie = objeto_bd.IntManSerie;
                retorno.DetSerie1 = objeto_bd.IntManSerie1;
                retorno.DetSerie2 = objeto_bd.IntManSerie2;
                retorno.DetSerie3 = objeto_bd.IntManSerie3;
                retorno.ManejaCuotas = objeto_bd.IntManCuotas;
                retorno.ValorUnitarioProduccion = objeto_bd.IntVrUnitarioProduccion;
                retorno.DocVendedor = objeto_bd.IntVendedor;
                retorno.DocVendedorUsuario = objeto_bd.IntVendedorUsuario;
                retorno.ManejaProductoGratis = (objeto_bd.IntGratis.HasValue) ? objeto_bd.IntGratis.Value : (short)0;
                retorno.FormatoMovil = objeto_bd.IntFormatoMovil;
                retorno.TextoFormatoMovil = objeto_bd.StrTextoFormatoMovil;
                retorno.PosicionTextoFormatoMovil = objeto_bd.IntPosicionTextoFormatoMovil;
                retorno.ManejaMenudeo = objeto_bd.IntManMenudeo;
                retorno.OrigenPrecioUnitario = objeto_bd.IntOrigenPrecioUnitario;
                retorno.ManejaImpuesto1 = objeto_bd.IntManImpuesto1;
                retorno.ManejaImpuesto2 = objeto_bd.IntManImpuesto2;

                //if (objeto_bd_completo && usuario != null)
                //    retorno.PermisoTransaccion = _permisotransaccion.ObtenerPorUsuario(usuario, retorno.Empresa.ToString()).Where(x => x.Codigo.Equals(retorno.Codigo)).FirstOrDefault();

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objeto_ws" type="Linea">objeto de servicios</param>
        /// <returns type="TblLineas">objeto de base de datos</returns>
        public TblTransacciones Convertir(Transaccion objeto_ws)
        {
            try
            {
                TblTransacciones retorno = new TblTransacciones();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblTransacciones", "Transacción"));

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntIdTransaccion = objeto_ws.Codigo;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntCausacion = objeto_ws.TipoTransaccion;
                retorno.IntIvaIncluido = objeto_ws.IvaIncluido;
                retorno.IntDescuento = objeto_ws.Descuento;
                retorno.IntImprimeCant0 = objeto_ws.ImprimeCantidad0;
                retorno.IntCapturaDescuento = objeto_ws.CapturaDescuento;
                retorno.IntCapPorDescuento = objeto_ws.CapturaPorDescuento;
                retorno.IntValidaPorDescuento = objeto_ws.ValidaPorDescuento;
                retorno.StrResolucion = objeto_ws.Resolucion;
                retorno.StrObservaciones = objeto_ws.Observaciones;
                retorno.IntObservacionTercero = objeto_ws.ObservacionTercero;
                retorno.IntManConsecutivo = objeto_ws.ManejaConsecutivo;
                retorno.IntVisible = objeto_ws.Visible;
                retorno.IntFletes = objeto_ws.Fletes;
                retorno.IntFleteNoBases = objeto_ws.IvaFlete;
                retorno.StrBodegaDef = objeto_ws.BodegaDefecto;
                retorno.StrTerceroDef = objeto_ws.TerceroDefecto;
                retorno.IntContFecha = objeto_ws.ControlaFecha;
                retorno.IntCuadre = objeto_ws.Cuadre;
                retorno.IntBloqueoFecha = objeto_ws.BloqueoFecha;
                retorno.StrPrefijo = objeto_ws.Prefijo;
                retorno.DatFechaResol = objeto_ws.FechaResolucion;
                retorno.IntDocI = objeto_ws.DocumentoInicial;
                retorno.IntDocF = objeto_ws.DocumentoFinal;
                retorno.IntControlRangos = objeto_ws.ControlRangos;
                retorno.IntControlExistencias = objeto_ws.ControlExistencias;
                retorno.IntPlazoDoc = objeto_ws.PlazoDocumento;
                retorno.IntCxC = objeto_ws.CuentaPorCobrar;
                retorno.IntDefaultCartera = objeto_ws.CarteraPredeterminada;
                retorno.IntPrecioUnitario = objeto_ws.PrecioUnitario;
                retorno.IntIva = objeto_ws.CalculoIva;
                retorno.IntTipoReciboPago = (objeto_ws.TipoReciboPago != null) ? objeto_ws.TipoReciboPago : "";
                retorno.IntOrigenConceptoPago = objeto_ws.OrigenConceptoPago;
                retorno.IntTerceroRfcia = objeto_ws.TerceroRefCia;
                retorno.StrNombreTerceroRef = (objeto_ws.NombreTerceroRef != null) ? objeto_ws.NombreTerceroRef : "";
                retorno.StrFactorTexto = objeto_ws.FactorDescripcion;
                retorno.IntManFactor = objeto_ws.FactorHabilita;
                retorno.IntValidaCantidadFactor = objeto_ws.FactorValidaCantidad;
                retorno.IntNoCantidadFactor = objeto_ws.FactorNoCantidad;
                retorno.IntTotalCantidadXFactor = objeto_ws.FactorTotalCantidad;
                retorno.IntCalculoFactor = objeto_ws.FactorCalculoSeries;
                retorno.IntAjuste = objeto_ws.Ajuste;
                retorno.IntPuntoVenta = objeto_ws.PuntoVenta;
                retorno.IntValidaDocRef = objeto_ws.ValidaDocRef;
                retorno.IntManejaPuntos = objeto_ws.ManejaPuntos;
                retorno.IntBodegaDet = objeto_ws.BodegaDetalle;
                retorno.IntVinculadoDet = objeto_ws.VinculadoDetalle;
                retorno.IntBodega = objeto_ws.EncBodega;
                retorno.IntCargaDescripcion1 = objeto_ws.DetDescripcion1;
                retorno.IntLote = objeto_ws.DetLote;
                retorno.IntTalla = objeto_ws.DetTalla;
                retorno.IntColor = objeto_ws.DetColor;
                retorno.IntIncrementaSerie = objeto_ws.DetAutoincrementaSerie;
                retorno.IntManSerie = objeto_ws.DetSerie;
                retorno.IntManSerie1 = objeto_ws.DetSerie1;
                retorno.IntManSerie2 = objeto_ws.DetSerie2;
                retorno.IntManSerie3 = objeto_ws.DetSerie3;
                retorno.IntManCuotas = objeto_ws.ManejaCuotas;
                retorno.IntVrUnitarioProduccion = objeto_ws.ValorUnitarioProduccion;
                retorno.IntGratis = objeto_ws.ManejaProductoGratis;
                retorno.IntFormatoMovil = objeto_ws.FormatoMovil;
                retorno.StrTextoFormatoMovil = objeto_ws.TextoFormatoMovil;
                retorno.IntPosicionTextoFormatoMovil = objeto_ws.PosicionTextoFormatoMovil;
                retorno.IntManMenudeo = objeto_ws.ManejaMenudeo;
                retorno.IntOrigenPrecioUnitario = objeto_ws.OrigenPrecioUnitario;
                retorno.IntManImpuesto1 = objeto_ws.ManejaImpuesto1;
                retorno.IntManImpuesto2 = objeto_ws.ManejaImpuesto2;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
