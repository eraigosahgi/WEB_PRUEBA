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
   public  class PagoDetalle
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public int Registro { get; set; }
        public string TransaccionCartera { get; set; }
        public int DocumentoCartera { get; set; }
        public string Cuota { get; set; }
        public string Concepto { get; set; }
        public string Grupo { get; set; }
        public string TipoCartera { get; set; }
        public decimal Pago { get; set; }
        public string DocumentoReferencia { get; set; }
        public string Tercero { get; set; }
        public string Tercero2 { get; set; }
        public int Naturaleza { get; set; }
        public string CuentaNIIF { get; set; }
        public string CuentaPCGA { get; set; }
        public decimal Base { get; set; }
        public decimal Base2 { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string Detalle { get; set; }
        public Error Error { get; set; }
        public bool Autocompletar { get; set; }
        public string DescripcionConceptoPago { get; set; }
        public string Local { get; set; }
        public System.Guid IdSeguridad { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblDetallePagos">objeto de base de datos</param>
		/// <returns type="PagoDetalle">objeto de servicios</returns>
		public  PagoDetalle Convertir(TblDetallePagos objeto_bd)
        {
            try
            {

                PagoDetalle objeto = new PagoDetalle();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDetallePagos", "PagoDetalle"));

                objeto.Empresa = objeto_bd.IntEmpresa;
                objeto.Transaccion = objeto_bd.IntTipoRecibo;
                objeto.Documento = objeto_bd.IntRecibo;
                objeto.Registro = objeto_bd.IntRegistro;
                objeto.TransaccionCartera = objeto_bd.IntTransaccion;
                objeto.DocumentoCartera = objeto_bd.IntDocumento;
                objeto.Cuota = (objeto_bd.IntCuota != null) ? objeto_bd.IntCuota.ToString() : "0";
                objeto.Concepto = objeto_bd.StrConcepto;
                objeto.Grupo = objeto_bd.StrGrupo;
                objeto.TipoCartera = objeto_bd.StrTipoCartera;
                objeto.Pago = objeto_bd.IntPago;
                objeto.DocumentoReferencia = objeto_bd.IntDocRef;
                objeto.Tercero = objeto_bd.StrTercero;
                objeto.Tercero2 = objeto_bd.StrTercero2;
                objeto.Naturaleza = objeto_bd.IntNaturaleza;
                objeto.CuentaNIIF = objeto_bd.StrCuentaNIIF;
                objeto.CuentaPCGA = objeto_bd.StrCuentaPCGA;
                objeto.Base = objeto_bd.IntBase;
                objeto.Base2 = objeto_bd.IntBase2;
                objeto.Sucursal = objeto_bd.StrSucursal;
                objeto.CentroCosto = objeto_bd.StrCCosto;
                objeto.SubcentroCosto = objeto_bd.StrSubCCosto;
                objeto.Detalle = objeto_bd.StrDetalle.FormatString();
                objeto.DescripcionConceptoPago = (objeto_bd.TblConceptosPago != null) ? objeto_bd.TblConceptosPago.StrDescripcion.ToString() : string.Empty;
                objeto.Local = (objeto_bd.TblDocumentos != null) ? objeto_bd.TblDocumentos.StrLocal : string.Empty;
                objeto.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                return objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="PagoDetalle">objeto de servicios</param>
        /// <returns type="TblDetallePagos">objeto de base de datos</returns>
        public TblDetallePagos Convertir(PagoDetalle objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "PagoDetalle", "PagoDetalle"));

               // objeto_ws.Validar();

                TblDetallePagos tbl_detalle_pago = new TblDetallePagos();

                tbl_detalle_pago.IntEmpresa = objeto_ws.Empresa;
                tbl_detalle_pago.IntTipoRecibo = objeto_ws.Transaccion;
                tbl_detalle_pago.IntRecibo = objeto_ws.Documento;
                tbl_detalle_pago.IntRegistro = objeto_ws.Registro;
                tbl_detalle_pago.IntTransaccion = objeto_ws.TransaccionCartera;
                tbl_detalle_pago.IntDocumento = objeto_ws.DocumentoCartera;
                tbl_detalle_pago.IntCuota = Convert.ToInt32(objeto_ws.Cuota);
                tbl_detalle_pago.StrConcepto = objeto_ws.Concepto;
                tbl_detalle_pago.StrGrupo = objeto_ws.Grupo;
                tbl_detalle_pago.StrTipoCartera = objeto_ws.TipoCartera;
                tbl_detalle_pago.IntPago = objeto_ws.Pago;
                tbl_detalle_pago.StrGrupo = (!string.IsNullOrWhiteSpace(objeto_ws.Grupo)) ? objeto_ws.Grupo : string.Empty;
                tbl_detalle_pago.IntDocRef = objeto_ws.DocumentoReferencia;
                tbl_detalle_pago.StrTercero = objeto_ws.Tercero;
                tbl_detalle_pago.StrTercero2 = objeto_ws.Tercero2;
                tbl_detalle_pago.IntNaturaleza = objeto_ws.Naturaleza;
                tbl_detalle_pago.StrCuentaNIIF = objeto_ws.CuentaNIIF;
                tbl_detalle_pago.StrCuentaPCGA = objeto_ws.CuentaPCGA;
                tbl_detalle_pago.IntBase = objeto_ws.Base;
                tbl_detalle_pago.IntBase2 = objeto_ws.Base2;
                tbl_detalle_pago.StrSucursal = objeto_ws.Sucursal;
                tbl_detalle_pago.StrCCosto = objeto_ws.CentroCosto;
                tbl_detalle_pago.StrSubCCosto = objeto_ws.SubcentroCosto;
                tbl_detalle_pago.StrDetalle = objeto_ws.Detalle.FormatString();
                tbl_detalle_pago.IdSeguridad = objeto_ws.IdSeguridad;

                return tbl_detalle_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
