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

       
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="tbl_documentos" type="TblDocumentos">objeto de base de datos</param>
        /// <returns type="Documento">objeto de servicios</returns>
        public Documento Convertir(TblDocumentos objeto_bd)
		{
			try
			{
				Documento retorno = new Documento();
                Tercero tercero = new Tercero();
                Oportunidades oportunidades = new Oportunidades();
                DocumentoDetallePago documentoDetallePago = new DocumentoDetallePago();
                DocumentoDetalle documentoDetalle = new DocumentoDetalle();

                if ( objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, " objeto_bd", "TblDocumentos"));               

                retorno.Empresa =  objeto_bd.IntEmpresa;
                retorno.Transaccion =  objeto_bd.IntTransaccion;
                retorno.Numero =  objeto_bd.IntDocumento;
                retorno.Ano =  objeto_bd.IntAno;
                retorno.Periodo =  objeto_bd.IntPeriodo;
                retorno.Fecha =  objeto_bd.DatFecha;
                retorno.Vencimiento =  objeto_bd.DatVencimiento;
                retorno.Tercero = ( objeto_bd.StrTercero != null) ?  objeto_bd.StrTercero : "0";
                retorno.Vinculado =  objeto_bd.IntVinculado;
                retorno.TerceroAuxiliar =  objeto_bd.StrTerceroAux;
                retorno.Vendedor =  objeto_bd.StrDVendedor;
                retorno.Transportador =  objeto_bd.StrTransportador;
                retorno.BodegaDestino =  objeto_bd.IntBodegaDes;
                retorno.Bodega =  objeto_bd.IntBodega;
                retorno.Clase =  objeto_bd.StrClase;
                retorno.Moneda =  objeto_bd.StrMoneda;
                retorno.Sucursal =  objeto_bd.StrSucursal;
                retorno.CentroCosto =  objeto_bd.StrCCosto;
                retorno.SubcentroCosto =  objeto_bd.StrSubCCosto;
                retorno.DocumentoReferencia =  objeto_bd.IntDocRef;
                retorno.ProductoP =  objeto_bd.StrProductoP;
                retorno.CantidadP =  objeto_bd.IntCantidadP;
                retorno.BaseP =  objeto_bd.IntBaseP;
                retorno.TipoEvento =  objeto_bd.StrTipoEvento;
                retorno.TransaccionAuxiliar =  objeto_bd.IntTranAux;
                retorno.Local =  objeto_bd.StrLocal;
                retorno.Referencia =  objeto_bd.StrReferencia;
                retorno.Referencia1 =  objeto_bd.StrReferencia1;
                retorno.Referencia2 =  objeto_bd.StrReferencia2;
                retorno.Referencia3 =  objeto_bd.StrReferencia3;
                retorno.Plazo =  objeto_bd.StrPlazo;
                retorno.TipoDocumento =  objeto_bd.IntTipoDoc;
                retorno.Valor =  objeto_bd.IntValor;
                retorno.Subtotal =  objeto_bd.IntSubtotal;
                retorno.DescuentoTotalDocumento =  objeto_bd.IntDDescuento;
                retorno.Iva =  objeto_bd.IntIva;
                retorno.ValorImpuesto1 =  objeto_bd.IntVrImpuesto1;
                retorno.Fletes =  objeto_bd.IntFletes;
                retorno.Intereses =  objeto_bd.IntIntereses;
                retorno.OtrosCobros =  objeto_bd.IntOtrosCobros;
                retorno.Total =  objeto_bd.IntTotal;
                retorno.ReteFte =  objeto_bd.IntRetFte;
                retorno.ReteCREE =  objeto_bd.IntRetCree;
                retorno.ReteIVA =  objeto_bd.IntRetIva;
                retorno.ReteICA =  objeto_bd.IntRetIca;
                retorno.Neto =  objeto_bd.IntNeto;
                retorno.CostoAgregado =  objeto_bd.IntCostoAgregado;
                retorno.Pago =  objeto_bd.IntPago;
                retorno.Cambio =  objeto_bd.IntCambio;
                retorno.Observaciones =  objeto_bd.StrObservaciones.FormatString();
                retorno.PasoCupo =  objeto_bd.IntPasoCupo;
                retorno.Estado =  objeto_bd.IntEstado;
                retorno.Gestion =  objeto_bd.IntGestion;
                retorno.TotalesManual =  objeto_bd.IntTotalesManual;
                retorno.Impresiones =  objeto_bd.Impresiones;
                retorno.Pedido =  objeto_bd.IntPedido;
                retorno.PorcentajeDescuento =  objeto_bd.IntPorDescuento;
                retorno.PorcentajeDescuentoFinanciero =  objeto_bd.IntPorDescuentoFin;
                retorno.ValorDescuentoFinanciero =  objeto_bd.IntValDescuentoFin;
                retorno.FechaDescuentoFinanciero =  objeto_bd.DatFeclDescuentoFin;
                retorno.Registros =  objeto_bd.IntRegistros;
                retorno.Cartera =  objeto_bd.IntCartera;
                retorno.Cuotas =  objeto_bd.IntCuotas;
                retorno.IntervaloCuotas =  objeto_bd.IntIntervaloCuotas;
                retorno.Puntos =  objeto_bd.IntPuntos;
                retorno.Caja =  objeto_bd.IntCaja;
                retorno.Turno =  objeto_bd.IntTurno;
                retorno.TCantidad =  objeto_bd.IntTCantidad;
                retorno.Valor1 =  objeto_bd.IntValor1;
                retorno.Valor2 =  objeto_bd.IntValor2;
                retorno.Valor3 =  objeto_bd.IntValor3;
                retorno.Valor4 =  objeto_bd.IntValor4;
                retorno.Fecha1 =  objeto_bd.DatFecha1;
                retorno.Fecha2 =  objeto_bd.DatFecha2;
                retorno.Fecha3 =  objeto_bd.DatFecha3;
                retorno.Fecha4 =  objeto_bd.DatFecha4;
                retorno.ValorParametro1 =  objeto_bd.IntValorPar1;
                retorno.ValorParametro2 =  objeto_bd.IntValorPar2;
                retorno.ValorParametro3 =  objeto_bd.IntValorPar3;
                retorno.ValorParametro4 =  objeto_bd.IntValorPar4;
                retorno.FechaGraba =  objeto_bd.DatFechaGra;
                retorno.UsuarioGraba =  objeto_bd.StrUsuarioGra;
                retorno.PorIntereses =  objeto_bd.intPorIntereses;
                retorno.NombreVendedor = ( objeto_bd.TblVendedores != null) ?  objeto_bd.TblVendedores.StrNombre : "";
                retorno.NombreTercero = ( objeto_bd.TblTerceros != null) ?  objeto_bd.TblTerceros.StrNombre : "";
                retorno.DatosTercero = ( objeto_bd.TblTerceros != null) ? tercero.Convertir( objeto_bd.TblTerceros) : null;
                retorno.ParametroDocumento =  objeto_bd.StrParametroDoc;
                //retorno.MontoEscrito = Numero.EnLetras((double)retorno.Neto, "PESOS");
                retorno.PeriodoCartera =  objeto_bd.IntPeriodoCartera;
                retorno.AnyoCartera =  objeto_bd.IntAnoCartera;
                retorno.IdSeguridad = ( objeto_bd.IdSeguridad != null) ?  objeto_bd.IdSeguridad : Guid.Empty;
                retorno.ConceptoDocAdicional = (!string.IsNullOrWhiteSpace( objeto_bd.StrConceptoDocAdicional)) ?  objeto_bd.StrConceptoDocAdicional : "0";
                retorno.FormaPagoDIAN = (!string.IsNullOrWhiteSpace( objeto_bd.StrFormaDePagoDian)) ?  objeto_bd.StrFormaDePagoDian : "1";
                retorno.TipoCartera =  objeto_bd.StrFormaDePagoDian;
                retorno.CodigoOportunidad = ( objeto_bd.StrOportunidad != null) ?  objeto_bd.StrOportunidad : "0";
                retorno.DatosOportunidad = ( objeto_bd.TblOportunidades != null) ? oportunidades.Convertir( objeto_bd.TblOportunidades) : null;
                retorno.DependenciaAuxiliar = (!string.IsNullOrWhiteSpace( objeto_bd.IntDependenciaAux)) ?  objeto_bd.IntDependenciaAux : "0";
                retorno.TransaccionCostos = (!string.IsNullOrWhiteSpace( objeto_bd.StrTranCostos)) ?  objeto_bd.StrTranCostos : "0";
                retorno.DocumentoCostos = (!string.IsNullOrWhiteSpace( objeto_bd.StrDocCostos)) ?  objeto_bd.StrDocCostos : "0";

                if (string.IsNullOrWhiteSpace( objeto_bd.StrLoteP))
                    retorno.LoteP = "0";
                else
                    retorno.LoteP =  objeto_bd.StrLoteP;

                if (objeto_bd.TblDetalleDocumentos.Any())
                    retorno.DocumentoDetalle = (from documento_detalle in objeto_bd.TblDetalleDocumentos select documentoDetalle.Convertir(documento_detalle)).ToList();

                if (objeto_bd.TblDocumentosPago.Any())
                    retorno.FormaPago = (from forma_pago in objeto_bd.TblDocumentosPago select documentoDetallePago.Convertir(forma_pago)).ToList();

                return retorno;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="Documento">objeto de servicios</param>
        /// <returns type="TblDocumentos">objeto de base de datos</returns>
        public TblDocumentos Convertir(Documento objeto_ws)
        {
            try
            {
                TblDocumentos retorno = new TblDocumentos();

                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Documento"));

                // objeto_ws.Validar();

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                retorno.IntDocumento = objeto_ws.Numero;
                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.DatVencimiento = objeto_ws.Vencimiento;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.IntVinculado = objeto_ws.Vinculado;
                retorno.StrTerceroAux = objeto_ws.TerceroAuxiliar;
                retorno.StrDVendedor = objeto_ws.Vendedor;
                retorno.StrTransportador = objeto_ws.Transportador;
                retorno.IntBodegaDes = objeto_ws.BodegaDestino;
                retorno.IntBodega = objeto_ws.Bodega;
                retorno.StrClase = objeto_ws.Clase;
                retorno.StrMoneda = objeto_ws.Moneda;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.IntDocRef = (!string.IsNullOrWhiteSpace(objeto_ws.DocumentoReferencia)) ? objeto_ws.DocumentoReferencia : "0";
                retorno.StrProductoP = objeto_ws.ProductoP;
                retorno.IntCantidadP = objeto_ws.CantidadP;
                retorno.IntBaseP = objeto_ws.BaseP;
                retorno.StrTipoEvento = objeto_ws.TipoEvento;
                retorno.IntTranAux = objeto_ws.TransaccionAuxiliar;
                retorno.StrLocal = objeto_ws.Local;
                retorno.StrReferencia = objeto_ws.Referencia;
                retorno.StrReferencia1 = objeto_ws.Referencia1;
                retorno.StrReferencia2 = objeto_ws.Referencia2;
                retorno.StrReferencia3 = objeto_ws.Referencia3;
                retorno.StrPlazo = objeto_ws.Plazo.ToString();
                retorno.IntTipoDoc = (objeto_ws.TipoDocumento.HasValue) ? objeto_ws.TipoDocumento.Value : (short)0;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntSubtotal = objeto_ws.Subtotal;
                retorno.IntDDescuento = objeto_ws.DescuentoTotalDocumento;
                retorno.IntIva = objeto_ws.Iva;
                retorno.IntVrImpuesto1 = objeto_ws.ValorImpuesto1;
                retorno.IntFletes = objeto_ws.Fletes;
                retorno.IntIntereses = objeto_ws.Intereses;
                retorno.IntOtrosCobros = objeto_ws.OtrosCobros;
                retorno.IntTotal = objeto_ws.Total;
                retorno.IntRetFte = objeto_ws.ReteFte;
                retorno.IntRetCree = objeto_ws.ReteCREE;
                retorno.IntRetIva = objeto_ws.ReteIVA;
                retorno.IntRetIca = objeto_ws.ReteICA;
                retorno.IntNeto = objeto_ws.Neto;
                retorno.IntCostoAgregado = objeto_ws.CostoAgregado;
                retorno.IntPago = objeto_ws.Pago;
                retorno.IntCambio = objeto_ws.Cambio;
                retorno.StrObservaciones = objeto_ws.Observaciones.FormatString();
                retorno.IntPasoCupo = objeto_ws.PasoCupo;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntGestion = objeto_ws.Gestion;
                retorno.IntTotalesManual = objeto_ws.TotalesManual;
                retorno.Impresiones = objeto_ws.Impresiones;
                retorno.IntPedido = objeto_ws.Pedido;
                retorno.IntPorDescuento = objeto_ws.PorcentajeDescuento;
                retorno.IntPorDescuentoFin = objeto_ws.PorcentajeDescuentoFinanciero;
                retorno.IntValDescuentoFin = objeto_ws.ValorDescuentoFinanciero;
                retorno.DatFeclDescuentoFin = objeto_ws.FechaDescuentoFinanciero;
                retorno.IntRegistros = objeto_ws.Registros;
                retorno.IntCartera = objeto_ws.Cartera;
                retorno.IntCuotas = objeto_ws.Cuotas;
                retorno.IntIntervaloCuotas = objeto_ws.IntervaloCuotas;
                retorno.IntPuntos = objeto_ws.Puntos;
                retorno.IntCaja = objeto_ws.Caja;
                retorno.IntTurno = Convert.ToInt16(objeto_ws.Turno);
                retorno.IntTCantidad = objeto_ws.TCantidad;
                retorno.IntValor1 = objeto_ws.Valor1;
                retorno.IntValor2 = objeto_ws.Valor2;
                retorno.IntValor3 = objeto_ws.Valor3;
                retorno.IntValor4 = objeto_ws.Valor4;
                retorno.DatFecha1 = objeto_ws.Fecha1;
                retorno.DatFecha2 = objeto_ws.Fecha2;
                retorno.DatFecha3 = objeto_ws.Fecha3;
                retorno.DatFecha4 = objeto_ws.Fecha4;
                retorno.IntValorPar1 = objeto_ws.ValorParametro1;
                retorno.IntValorPar2 = objeto_ws.ValorParametro2;
                retorno.IntValorPar3 = objeto_ws.ValorParametro3;
                retorno.IntValorPar4 = objeto_ws.ValorParametro4;
                retorno.DatFechaGra = objeto_ws.FechaGraba;
                retorno.StrUsuarioGra = objeto_ws.UsuarioGraba;
                retorno.intPorIntereses = objeto_ws.PorIntereses;
                retorno.StrParametroDoc = objeto_ws.ParametroDocumento;
                retorno.IntPeriodoCartera = objeto_ws.PeriodoCartera;
                retorno.IntAnoCartera = objeto_ws.AnyoCartera;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.StrParametroDoc = "0";
                retorno.StrConceptoDocAdicional = (!string.IsNullOrWhiteSpace(objeto_ws.ConceptoDocAdicional)) ? objeto_ws.ConceptoDocAdicional : "0";
                retorno.StrFormaDePagoDian = (!string.IsNullOrWhiteSpace(objeto_ws.FormaPagoDIAN)) ? objeto_ws.FormaPagoDIAN : "1";
                retorno.StrTipoCartera = (!string.IsNullOrWhiteSpace(objeto_ws.TipoCartera)) ? objeto_ws.TipoCartera : string.Empty;
                retorno.StrOportunidad = (!string.IsNullOrWhiteSpace(objeto_ws.CodigoOportunidad)) ? objeto_ws.CodigoOportunidad : "0";
                retorno.IntCosto1 = (objeto_ws.Costo1 < 0) ? objeto_ws.Costo1 : 0;
                retorno.IntDependenciaAux = (!string.IsNullOrWhiteSpace(objeto_ws.DependenciaAuxiliar)) ? objeto_ws.DependenciaAuxiliar : "0";
                retorno.StrTranCostos = (!string.IsNullOrWhiteSpace(objeto_ws.TransaccionCostos)) ? objeto_ws.TransaccionCostos : "0";
                retorno.StrDocCostos = (!string.IsNullOrWhiteSpace(objeto_ws.DocumentoCostos)) ? objeto_ws.DocumentoCostos : "0";


                if (string.IsNullOrWhiteSpace(retorno.StrLoteP))
                    retorno.StrLoteP = "0";
                else
                    retorno.StrLoteP = retorno.StrLoteP;


                //if (_objeto_completo && objeto_ws.DocumentoDetalle.Any())
                //    retorno.TblDetalleDocumentos.AddRange(from documento_detalle in objeto_ws.DocumentoDetalle select DocumentoDetalleBD.Convertir(documento_detalle));

                return retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

    }
}
