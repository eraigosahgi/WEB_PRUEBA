using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
    //Definir la tabla
    //TblDocumentosPago
    //TblDetallePagos
    public class Ctrl_DocumentoDetallePago : BaseObject<TblDocumentosPago>
    {
        public Ctrl_DocumentoDetallePago(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #region Servicios web

        #region Obtener
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las formas de pago de los documentos.
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Formas de Pago de los Documentos</returns>
        public List<TblDocumentosPago> Obtener(string codigo_transaccion, string numero_documento)
        {
            try
            {
                int numero_doc = -1;
                int.TryParse(numero_documento, out numero_doc);

                var lista_documentos = from documento in context.TblDocumentosPago
                                       where (documento.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                       && (documento.IntDocumento == numero_doc || numero_documento.Equals("*"))
                                       && (documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                       select documento;

                return lista_documentos.ToList();

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las formas de pago de los documentos.
        /// </summary>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Formas de Pago de los Documentos</returns>
        public List<DocumentoDetallePago> ObtenerDocumentos(string codigo_transaccion, string numero_documento)
        {
            try
            {
                List<TblDocumentosPago> lista_documentos = Obtener(codigo_transaccion, numero_documento);
                List<DocumentoDetallePago> retorno = new List<DocumentoDetallePago>();
                Ctrl_Bancos banco = new Ctrl_Bancos(autenticacion);
                Ctrl_FormasPago ctrl_FormasPago = new Ctrl_FormasPago(autenticacion);
                DocumentoDetallePago Doc_detalle_Pago = new DocumentoDetallePago();


                foreach (TblDocumentosPago item in lista_documentos)
                {
                    DocumentoDetallePago datos = Doc_detalle_Pago.Convertir(item);
                    datos.DescripcionFormaPago = ctrl_FormasPago.Consultar(item.IntForPago).StrDescripcion;
                    datos.DescripcionBanco = banco.Consultar(item.StrBanco).StrDescripcion;
                    retorno.Add(datos);
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        public DocumentoDetallePago Validar(DocumentoDetallePago forma_pago, Crud operacion)
        {
            Ctrl_FormasPago ctrl_FormasPago = new Ctrl_FormasPago(autenticacion);
            ctrl_FormasPago.ValidarExistenciaFormaPago(forma_pago.CodigoFormaPago);

            Ctrl_Bancos ctrl_Bancos = new Ctrl_Bancos(autenticacion);
            ctrl_Bancos.ValidarExistenciaBanco(forma_pago.CodigoBanco);

            forma_pago.CodigoEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            if (operacion == Crud.Actualizar)
            {
                ValidarExistenciaFormaPagoDetalle(forma_pago.CodigoEmpresa, forma_pago.CodigoTransaccion, forma_pago.NumeroDocumento, forma_pago.CodigoFormaPago, forma_pago.DocumentoReferencia);
            }
            return forma_pago;
        }

        public TblDocumentosPago ConsultarFormaPagoDetalle(short codigo_empresa, string codigo_transaccion, int numero_Documento, short codigo_formapago, string documento_referencia)
        {
            var existe = (from item in context.TblDocumentosPago
                          where item.IntEmpresa == codigo_empresa
                                && (item.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (item.IntDocumento == numero_Documento || numero_Documento.Equals("*"))
                                && item.IntForPago == codigo_formapago
                                && (item.StrDocref.Equals(documento_referencia) || documento_referencia.Equals("*"))
                          select item).FirstOrDefault();

            return existe;

        }       

        public bool ValidarExistenciaFormaPagoDetalle(short codigo_empresa, string codigo_transaccion, int numero_Documento, short codigo_formapago, string documento_referencia)
        {
            if (codigo_empresa < 0)
                throw new ApplicationException("No se encontró el Código de la Empresa.");
            if (string.IsNullOrEmpty(codigo_transaccion))
                throw new ApplicationException("No se encontró el código de la Transacción.");
            if (numero_Documento < 0)
                throw new ApplicationException("No se encontró el Número del Documento.");
            if (codigo_formapago < 0)
                throw new ApplicationException("No se encontró el código de la Forma de Pago.");
            if (string.IsNullOrEmpty(documento_referencia))
                throw new ApplicationException("No se encontró el Documento Referencia.");

            var forma_pago_Detalle = ConsultarFormaPagoDetalle(codigo_empresa, codigo_transaccion, numero_Documento, codigo_formapago, documento_referencia);

            if (forma_pago_Detalle != null)
                return true;
            else
                throw new ApplicationException("La Forma de Pago no existe.");
        }



        #endregion
    }
}
