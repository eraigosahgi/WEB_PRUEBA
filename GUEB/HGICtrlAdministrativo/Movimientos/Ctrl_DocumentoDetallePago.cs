using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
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
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de documentos detalle pago
        /// </summary>
        /// <param name="forma_pago">forma_pago</param>
        /// <returns>Lista de documentos detalle pago</returns>
        public List<DocumentoDetallePago> Agregar(List<DocumentoDetallePago> forma_pago)
        {
            try
            {
                foreach (var item in forma_pago)
                {
                    try
                    {
                        TblDocumentosPago tmp_detalle_doc = Agregar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return forma_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el objeto a la tabla 
        /// </summary>
        /// <param name="forma_pago">forma_pago</param>
        /// <returns>TblDocumentosPago</returns>
        public TblDocumentosPago Agregar(DocumentoDetallePago forma_pago)
        {
            try
            {   // valida que el objeto no contenga error
                DocumentoDetallePago doc_detalle_pago = new DocumentoDetallePago(); 

                if (forma_pago.Error != null)
                    return doc_detalle_pago.Convertir(forma_pago);

                //valida los datos del detalle documento
                forma_pago = Validar(forma_pago, Crud.Insertar);

                // convertir el objeto a base de datos
                TblDocumentosPago registro = doc_detalle_pago.Convertir(forma_pago);

                // inserta  la forma de pago del documento en la base de datos
                this.Add(registro);
                     
                //Actualiza el valor de pago en el documento.
                List<TblDocumentosPago> pagos_doc = Obtener(forma_pago.CodigoTransaccion, forma_pago.NumeroDocumento.ToString());
                decimal vlr_pago_doc = 0;
                foreach (var item in pagos_doc)
                {
                    vlr_pago_doc += item.IntValor;
                }

                Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);              
                TblDocumentos documento = _documento.ObtenerDocumento(forma_pago.CodigoEmpresa, forma_pago.CodigoTransaccion, forma_pago.NumeroDocumento);

                if (documento == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", forma_pago.NumeroDocumento));

                documento.IntPago = vlr_pago_doc;

                context.SaveChanges();

                return registro;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega las formas de pago de los documentos.
        /// </summary>
        /// <param name="transaccion">transaccion</param>
        /// <param name="documento">documento</param>
        /// <param name="forma_pago">forma_pago</param>
        /// <returns>La lista de los documentos detalle pago</returns>
        public List<DocumentoDetallePago> Agregar(string transaccion, int documento, List<DocumentoDetallePago> forma_pago)
        {
            try
            {
                foreach (var item in forma_pago)
                {
                    try
                    {
                        // genera el id de seguridad si no lo envían
                        if (item.IdSeguridad == null || item.IdSeguridad == Guid.Empty)
                            item.IdSeguridad = Guid.NewGuid();

                        item.NumeroDocumento = documento;
                        item.CodigoTransaccion = transaccion;

                        TblDocumentosPago tmp_detalle_doc = Agregar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
                        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
                    }
                }

                return forma_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza las formas de pago del documento.
        /// </summary>
        /// <param name="formas_pago">formas_pago</param>
        /// <returns>Lista con las formas de pago actualizadas</returns>
        public List<DocumentoDetallePago> Actualizar(List<DocumentoDetallePago> formas_pago)
        {
            try
            {
                foreach (var item in formas_pago)
                {
                    try
                    {
                        TblDocumentosPago tmp_detalle = Actualizar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return formas_pago;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los detalles de documentos en la base de datos
        /// </summary>
        /// <param name="forma_pago">forma_pago</param>
        /// <returns>Detalles de documentos actualizados</returns>
        public TblDocumentosPago Actualizar(DocumentoDetallePago forma_pago)
        {
            try
            {
                // valida que el objeto no contenga error
                DocumentoDetallePago documento_detallePago = new DocumentoDetallePago();

                if (forma_pago.Error != null)
                    return documento_detallePago.Convertir(forma_pago);

                // valida los datos de la forma de pago
                forma_pago = Validar(forma_pago, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblDocumentosPago doc = documento_detallePago.Convertir(forma_pago);

                // actualiza el documento en la base de datos
                this.Edit(doc);

                return doc;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Elimina las formas de pago del documento por transacción, numero documento y empresa.
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista sin lo eliminado</returns>
        public List<TblDocumentosPago> Eliminar(string codigo_transaccion, int numero_documento, int forma_pago, string documento_referencia)
        {
            try
            {
                List<TblDocumentosPago> obj = Obtener(numero_documento.ToString(), codigo_transaccion).Where(datos => datos.IntForPago == forma_pago && datos.StrDocref.Equals(documento_referencia)).ToList();

                if (obj != null)
                {
                    foreach (TblDocumentosPago item in obj)
                    {
                        try
                        {
                            var flag_datos = item; 
                            //this.Delete(item);  
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
                else
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la forma de pago del documento", numero_documento));

                // obtiene nuevamente la información
                obj = Obtener(numero_documento.ToString(), codigo_transaccion);

                return obj;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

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

        /// <summary>
        /// *******MÉTODO SERVICIOS WEB *******
        /// Obtiene la forma de pago detallada
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="numero_Documento">numero_Documento</param>
        /// <param name="codigo_formapago">codigo_formapago</param>
        /// <param name="documento_referencia">documento_referencia</param>
        /// <returns>Forma de pago detallada</returns>
        public TblDocumentosPago ConsultarFormaPagoDetalle(short codigo_empresa, string codigo_transaccion, int numero_Documento, short codigo_formapago, string documento_referencia)
        {
            var existe = (from item in context.TblDocumentosPago
                          where item.IntEmpresa == codigo_empresa
                                && (item.IntTransaccion.Equals(codigo_transaccion) || codigo_transaccion.Equals("*"))
                                && (item.IntDocumento == numero_Documento)
                                && item.IntForPago == codigo_formapago
                                && (item.StrDocref.Equals(documento_referencia) || documento_referencia.Equals("*"))
                          select item).FirstOrDefault();

            return existe;

        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Validar la existencia del banco
        /// </summary>
        /// <param name="forma_pago">forma_pago</param>
        /// <param name="operacion">operacion</param>
        /// <returns>Existencia del banco</returns>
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
        
        #endregion
    }
}
