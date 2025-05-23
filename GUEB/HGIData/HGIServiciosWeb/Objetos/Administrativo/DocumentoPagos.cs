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
    public class DocumentoPagos
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public System.DateTime Fecha { get; set; }
        public string Tercero { get; set; }
        public string Vinculado { get; set; }
        public System.Nullable<decimal> Recibido { get; set; }
        public string Observaciones { get; set; }
        public System.Nullable<short> Estado { get; set; }
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public System.DateTime FechaPago { get; set; }
        public string Beneficiario { get; set; }
        public System.Nullable<decimal> Pago { get; set; }
        public System.Nullable<decimal> Diferencia { get; set; }
        public System.Nullable<short> Exportado { get; set; }
        public string Copia { get; set; }
        public System.Nullable<System.DateTime> FechaGraba { get; set; }
        public string UsuarioGraba { get; set; }
        public string Caja { get; set; }
        public System.Nullable<int> Impresiones { get; set; }
        public Error Error { get; set; }
        public List<PagoDetalle> PagoDetalle { get; set; }
        public List<PagoForma> PagoForma { get; set; }
        public Int16 FormaPagar { get; set; }
        public decimal Valor { get; set; }
        public string MontoEscrito { get; set; }
        public string DescripcionVinculado { get; set; }
        public System.Guid IdSeguridad { get; set; }
        public string Moneda { get; set; }
        public string ParametroDoc { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="tbl_pagos" type="TblDocPagos">objeto de base de datos</param>
		/// <returns type="DocumentoPagos">objeto de servicios</returns>
		public DocumentoPagos Convertir(TblDocPagos objeto_bd)
        {
            try
            {
                DocumentoPagos retorno = new DocumentoPagos();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocPagos", "DocumentoPagos"));



                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Transaccion = objeto_bd.IntTipoRecibo;
                retorno.Documento = objeto_bd.IntRecibo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Vinculado = objeto_bd.IntVinculado;
                retorno.Recibido = objeto_bd.IntPago.HasValue ? objeto_bd.IntRecibido.Value : 0;
                retorno.Observaciones = objeto_bd.StrObservaciones.FormatString();
                retorno.Estado = objeto_bd.IntEstado.HasValue ? objeto_bd.IntEstado.Value : (short)0;
                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.FechaPago = objeto_bd.DatFechaPago;
                retorno.Beneficiario = objeto_bd.StrBeneficiario;
                retorno.Pago = objeto_bd.IntPago.HasValue ? objeto_bd.IntPago.Value : 0;
                retorno.Diferencia = objeto_bd.IntDiferencia.HasValue ? objeto_bd.IntDiferencia.Value : 0;
                retorno.Exportado = objeto_bd.IntExportado.HasValue ? objeto_bd.IntExportado.Value : (short)0;
                retorno.Copia = objeto_bd.StrCopia;
                retorno.FechaGraba = objeto_bd.DatFechaGra.Value;
                retorno.UsuarioGraba = objeto_bd.StrUsuarioGra;
                retorno.Caja = objeto_bd.IntCaja;
                retorno.Impresiones = objeto_bd.Impresiones.HasValue ? objeto_bd.Impresiones.Value : 0;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                //if (retorno.Pago.Value > 0)
                //    retorno.MontoEscrito = objeto_bd.IntPago.HasValue ? Numero.EnLetras((double)retorno.Pago.Value, "PESOS") : "";

                //retorno.ParametroDoc = (!string.IsNullOrWhiteSpace(objeto_bd.StrParametroDoc)) ? objeto_bd.StrParametroDoc : "0";

                //if (objeto_bd.TblDetallePagos != null || objeto_bd.TblDetallePagos.Count > 0 && _obj_completo)
                //    retorno.PagoDetalle = (from detalle_pago in objeto_bd.TblDetallePagos select PagoDetalleBD.Convertir(detalle_pago)).ToList();

                //if (objeto_bd.TblForPagos.Any() && _obj_completo)
                //    retorno.PagoForma = (from forma_pago in objeto_bd.TblForPagos select PagoFormaBD.Convertir(forma_pago)).ToList();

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
        /// <param name="cargo" type="DocumentoPagos">objeto de servicios</param>
        /// <param name="_objeto_ws" >indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns type="TblDocPagos">objeto de base de datos</returns>
        public TblDocPagos Convertir(DocumentoPagos objeto_ws)
        {
            try
            {
                TblDocPagos retorno = new TblDocPagos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "DocumentoPagos", "DocumentoPagos"));

                //objeto_ws.Validar();
                PagoDetalle pagoDetalle = new PagoDetalle();
                PagoForma pagoForma = new PagoForma();

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntTipoRecibo = objeto_ws.Transaccion;
                retorno.IntRecibo = objeto_ws.Documento;
                retorno.DatFecha = objeto_ws.Fecha.Date;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.IntVinculado = objeto_ws.Vinculado;
                retorno.IntRecibido = objeto_ws.Recibido;
                retorno.StrObservaciones = objeto_ws.Observaciones.FormatString();
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFechaPago = objeto_ws.FechaPago.Date;
                retorno.StrBeneficiario = objeto_ws.Beneficiario;
                retorno.IntPago = objeto_ws.Pago;
                retorno.IntDiferencia = objeto_ws.Diferencia;
                retorno.IntExportado = objeto_ws.Exportado;
                retorno.StrCopia = objeto_ws.Copia;
                retorno.DatFechaGra = objeto_ws.FechaGraba;
                retorno.StrUsuarioGra = objeto_ws.UsuarioGraba;
                retorno.IntCaja = objeto_ws.Caja;
                retorno.Impresiones = objeto_ws.Impresiones;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.StrMoneda = (!string.IsNullOrEmpty(objeto_ws.Moneda) ? objeto_ws.Moneda : "0");
                retorno.StrParametroDoc = (!string.IsNullOrEmpty(objeto_ws.ParametroDoc)) ? objeto_ws.ParametroDoc : "0";
                retorno.IntPosFechado = 0;

                if (objeto_ws.PagoDetalle.Any())
                {
                    foreach (var detalle_pago in objeto_ws.PagoDetalle)
                    {
                        retorno.TblDetallePagos.Add(pagoDetalle.Convertir(detalle_pago));
                    }
                }

                if (objeto_ws.PagoForma.Any())
                {
                    foreach (var forma_pago in objeto_ws.PagoForma)
                    {
                        retorno.TblForPagos.Add(pagoForma.Convertir(forma_pago));
                    }
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
