using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoContableDetalle
    {
        public short Empresa { get; set; }
        public string IdComprobante { get; set; }
        public int Documento { get; set; }
        public int Id { get; set; }
        public string CuentaPCGA { get; set; }
        public string CuentaNIIF { get; set; }
        public string Referencia { get; set; }
        public string Tercero { get; set; }
        public string Tercero2 { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string Activo { get; set; }
        public System.Nullable<System.DateTime> Fecha { get; set; }
        public string Detalle { get; set; }
        public System.Nullable<decimal> SaldoAnterior { get; set; }
        public decimal Debito { get; set; }
        public decimal Credito { get; set; }
        public decimal Base { get; set; }
        public decimal Base2 { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto" type="TblConDetalleDocumentos">objeto de base de datos</param>
		/// <returns type="ComprobanteDetalle">objeto de servicios</returns>
		public  DocumentoContableDetalle Convertir(TblConDetalleDocumentos objeto_bd)
        {
            try
            {
                DocumentoContableDetalle retorno = new DocumentoContableDetalle();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblConDetalleDocumentos", "ComprobanteDetalle"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.IdComprobante = objeto_bd.StrComprobante;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Id = objeto_bd.IntId;
                retorno.CuentaPCGA = objeto_bd.StrCuentaPCGA;
                retorno.CuentaNIIF = objeto_bd.StrCuentaNIIF;
                retorno.Referencia = objeto_bd.StrReferencia;
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Tercero2 = objeto_bd.StrTercero2;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.Activo = objeto_bd.StrActivo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Detalle = objeto_bd.StrDetalle;
                retorno.SaldoAnterior = objeto_bd.IntSaldoAnt;
                retorno.Debito = objeto_bd.IntDebito;
                retorno.Credito = objeto_bd.IntCredito;
                retorno.Base = objeto_bd.IntBase;
                retorno.Base2 = objeto_bd.IntBase2;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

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
        /// <param name="_objeto_serv" type="ComprobanteDetalle">objeto de servicios</param>
        /// <returns type="TblConDetalleDocumentos">objeto de base de datos</returns>
        public TblConDetalleDocumentos Convertir(DocumentoContableDetalle objeto_ws)
        {
            try
            {
                TblConDetalleDocumentos retorno = new TblConDetalleDocumentos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "ComprobanteDetalle", "TblConDetalleDocumentos"));

                //objeto_ws.Validar();

                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.StrComprobante = objeto_ws.IdComprobante;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntId = objeto_ws.Id;
                retorno.StrCuentaPCGA = objeto_ws.CuentaPCGA;
                retorno.StrCuentaNIIF = objeto_ws.CuentaNIIF;
                retorno.StrReferencia = objeto_ws.Referencia;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.StrTercero2 = objeto_ws.Tercero2;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.StrActivo = objeto_ws.Activo;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.StrDetalle = objeto_ws.Detalle;
                retorno.IntSaldoAnt = objeto_ws.SaldoAnterior;
                retorno.IntDebito = objeto_ws.Debito;
                retorno.IntCredito = objeto_ws.Credito;
                retorno.IntBase = objeto_ws.Base;
                retorno.IntBase2 = objeto_ws.Base2;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;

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
        /// <param name="_objeto" type="TblInterfaz">objeto de base de datos</param>
        /// <returns type="DocumentoContableDetalle">objeto de servicios</returns>
        public DocumentoContableDetalle Convertir(TblInterfaz objeto_bd)
        {
            try
            {
                DocumentoContableDetalle retorno = new DocumentoContableDetalle();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Interfaz", "TblInterfaz"));

                retorno.Empresa = (short)objeto_bd.IntEmpresa.Value;
                retorno.IdComprobante = objeto_bd.StrComprobante;
                retorno.Documento = objeto_bd.IntDocumento.Value;
                retorno.Id = objeto_bd.IntId;
                retorno.CuentaPCGA = objeto_bd.StrCuentaPCGA;
                retorno.CuentaNIIF = objeto_bd.StrCuentaNIIF;
                retorno.Referencia = objeto_bd.StrDocRef;
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Tercero2 = objeto_bd.StrTercero2;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.Activo = objeto_bd.StrActivo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Detalle = objeto_bd.StrDetalle;
                retorno.SaldoAnterior = 0;

                if (objeto_bd.IntNaturaleza.Value == 1)
                {
                    retorno.Debito = objeto_bd.IntValor.Value;
                    retorno.Credito = 0;
                }
                else if (objeto_bd.IntNaturaleza.Value == 2)
                {
                    retorno.Debito = 0;
                    retorno.Credito = objeto_bd.IntValor.Value;
                }

                retorno.Base = objeto_bd.IntBase.Value;
                retorno.Base2 = objeto_bd.IntBase2.Value;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
