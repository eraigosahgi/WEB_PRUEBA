using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoContable
    {
        public short Empresa { get; set; }
        public string IdComprobante { get; set; }
        public int Documento { get; set; }
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public System.DateTime Fecha { get; set; }
        public short Tipo { get; set; }
        public decimal Valor { get; set; }
        public short Estado { get; set; }
        public Error Error { get; set; }
        public List<DocumentoContableDetalle> ComprobanteDetalle { get; set; }
        public Guid IdSeguridad { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios completo
		/// </summary>
		/// <param name="_objeto" type="TblConDocumentos">objeto de base de datos</param>
		/// <returns type="Comprobante">objeto de servicios</returns>
		public DocumentoContable Convertir(TblConDocumentos objeto_bd)
        {
            try
            {
                DocumentoContable retorno = new DocumentoContable();
                DocumentoContableDetalle doc_contable_detalle = new DocumentoContableDetalle();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Comprobante", "TblConDocumentos"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.IdComprobante = objeto_bd.StrComprobante;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Tipo = objeto_bd.IntTipo;
                retorno.Valor = objeto_bd.IntValor;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                if (objeto_bd.TblConDetalleDocumentos != null && objeto_bd.TblConDetalleDocumentos.Any())
                    retorno.ComprobanteDetalle = (from comprobante_detalle in objeto_bd.TblConDetalleDocumentos select doc_contable_detalle.Convertir(comprobante_detalle)).ToList();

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
        /// <param name="_objeto_serv">objeto de servicios</param>
        /// <param name="_objeto_completo" >indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns type="TblConDocumentos">objeto de base de datos</returns>
        public TblConDocumentos Convertir(DocumentoContable objeto_ws)
        {
            try
            {
                TblConDocumentos retorno = new TblConDocumentos();
                DocumentoContableDetalle documento_contable_detalle = new DocumentoContableDetalle();

                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Comprobante", "TblConDocumentos"));

                //objeto_ws.Validar();
                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.StrComprobante = objeto_ws.IdComprobante;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.IntTipo = objeto_ws.Tipo;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;

                if (objeto_ws.ComprobanteDetalle != null && objeto_ws.ComprobanteDetalle.Any())
                {
                    foreach (var comprobante_detalle in objeto_ws.ComprobanteDetalle)
                    {
                        retorno.TblConDetalleDocumentos.Add(documento_contable_detalle.Convertir(comprobante_detalle));
                    }
                }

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
        /// <param name="_objeto" type="TblConDocumentos">objeto de base de datos</param>
        /// <returns type="Comprobante">objeto de servicios</returns>
        public DocumentoContable ConvertirWS(TblConDocumentos objeto_bd, bool _objeto_completo)
        {
            try
            {
                DocumentoContable retorno = new DocumentoContable();
                DocumentoContableDetalle doc_contable_detalle = new DocumentoContableDetalle();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Comprobante", "TblConDocumentos"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.IdComprobante = objeto_bd.StrComprobante;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Ano = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Tipo = objeto_bd.IntTipo;
                retorno.Valor = objeto_bd.IntValor;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                if (_objeto_completo && objeto_bd.TblConDetalleDocumentos != null && objeto_bd.TblConDetalleDocumentos.Any())
                    retorno.ComprobanteDetalle = (from comprobante_detalle in objeto_bd.TblConDetalleDocumentos select doc_contable_detalle.Convertir(comprobante_detalle)).ToList();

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
        /// <param name="_objeto_serv">objeto de servicios</param>
        /// <param name="_objeto_completo" >indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns type="TblConDocumentos">objeto de base de datos</returns>
        public TblConDocumentos ConvertirWS(DocumentoContable objeto_ws, bool _objeto_completo)
        {
            try
            {
                TblConDocumentos retorno = new TblConDocumentos();
                DocumentoContableDetalle documento_contable_detalle = new DocumentoContableDetalle();

                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Comprobante", "TblConDocumentos"));

                //objeto_ws.Validar();
                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.StrComprobante = objeto_ws.IdComprobante;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntAno = objeto_ws.Ano;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.IntTipo = objeto_ws.Tipo;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;

                if (_objeto_completo &&  objeto_ws.ComprobanteDetalle != null && objeto_ws.ComprobanteDetalle.Any())
                {
                    foreach (var comprobante_detalle in objeto_ws.ComprobanteDetalle)
                    {
                        retorno.TblConDetalleDocumentos.Add(documento_contable_detalle.Convertir(comprobante_detalle));
                    }
                }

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
        /// <returns type="Comprobante">objeto de servicios</returns>
        public DocumentoContable Convertir(TblInterfaz objeto_bd)
        {
            try
            {
                DocumentoContable retorno = new DocumentoContable();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Interfaz", "TblInterfaz"));

                retorno.Empresa = (short)objeto_bd.IntEmpresa.Value;
                retorno.IdComprobante = objeto_bd.StrComprobante;
                retorno.Documento = objeto_bd.IntDocumento.Value;
                retorno.Ano = (short)objeto_bd.IntAno.Value;
                retorno.Periodo = (short)objeto_bd.IntPeriodo.Value;
                retorno.Fecha = objeto_bd.DatFecha.Value;
                retorno.Tipo = 1;
                retorno.Valor = objeto_bd.IntValor.Value;
                retorno.Estado = 0;
                retorno.ComprobanteDetalle = new List<DocumentoContableDetalle>();

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
