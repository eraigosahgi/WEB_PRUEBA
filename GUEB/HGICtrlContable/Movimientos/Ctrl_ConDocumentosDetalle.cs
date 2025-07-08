using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Contable;
using HGIData.Objetos;
using HGICtrlGeneral;
using HGIData.HGIServiciosWeb;
using HGICtrlUtilidades.Recursos;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
using HGICtrlContable.ActivosFijos;

namespace HGICtrlContable.Movimientos
{
    public class Ctrl_ConDocumentosDetalle : BaseObject<TblConDetalleDocumentos>
    {

        #region Constructores 

        public Ctrl_ConDocumentosDetalle(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConDetalleDocumentos Insertar(TblConDetalleDocumentos objeto)
        {
            TblConDetalleDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");
                HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(autenticacion);
                TblConDocumentos documento = _documento.ConsultarPorCodigo(objeto.StrComprobante, objeto.IntDocumento);

                if (_documento.Validar(documento, 0, 2) == true)
                {
                    //Obtenemos el modo de la empresa
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    objeto = Convertir(objeto, datos_empresa.IntModoGral);
                    //objeto = CalcularValores(objeto);
                    objeto.IdSeguridad = Guid.NewGuid();

                    objeto_retorno = this.Add(objeto);
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }
        
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConDetalleDocumentos Eliminar(TblConDetalleDocumentos objeto)
        {
            TblConDetalleDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        /// <summary>
        /// agrega el detalle de un comprobante a otro
        /// </summary>
        /// <returns>objetos</returns>
        public TblConDocumentos DuplicarComprobante(string codigo_comprobante, int documento_real, string comprobante_referencia, int documento_referencia)
        {

            //Consulto los detalles
            var datos = (from item in context.TblConDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                            && item.StrComprobante.Equals(comprobante_referencia)
                            && item.IntDocumento == documento_referencia
                         select item).ToList();


            Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);

            TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);
            
            //Se agregan los detalles al documento real
            foreach (var item in datos)
            {

                try
                {
                    TblConDetalleDocumentos detalle = new TblConDetalleDocumentos();
                    detalle.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                    detalle.IntDocumento = documento_real;
                    detalle.StrComprobante = codigo_comprobante;
                    detalle.StrCuentaNIIF = item.StrCuentaNIIF;
                    detalle.StrCuentaPCGA = item.StrCuentaPCGA;
                    detalle.StrDetalle = item.StrDetalle;
                    detalle.StrReferencia = item.StrReferencia;
                    detalle.StrTercero = item.StrTercero;
                    detalle.IntDebito = item.IntDebito;
                    detalle.IntCredito = item.IntCredito;
                    detalle.IntBase = item.IntBase;

                    detalle = Convertir(detalle, datos_empresa.IntModoGral);
                    //HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(autenticacion);

                    //if (_documento.Validar(detalle, 0, 1) == true)
                    //{
                    //	objeto_retorno = this.Add(objeto);
                    //}

                    Insertar(detalle);
                }
                catch (Exception e)
                {
                    Cl_RegistroLog.Guardar(string.Format("codigo_comprobante: {0}- codigo_comprobante: {1}- documento_referencia: {2}", codigo_comprobante, documento_real, documento_referencia), "Duplicar Comprobante", e.Message, e.InnerException.Message);
                }
            }

            //Se consulta nuevamente el documento, ya con los detalles agregados
            var resultado = (from item in context.TblConDocumentos.Include("TblConDetalleDocumentos").Include("TblComprobantes")
                             where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                && item.StrComprobante.Equals(codigo_comprobante)
                                && item.IntDocumento == documento_real
                             select item).FirstOrDefault();

            return resultado;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="detalle">Tabla</param>
        /// <param name="modo_operacion_empresa">Indica el Modo general: 0 - Solo PCGA, 1 - Solo NIIF, 2 - Mixto</param>
        /// <returns></returns>
        public TblConDetalleDocumentos Convertir(TblConDetalleDocumentos detalle, int modo_operacion_empresa)
        {
            //Va indicar que plan de cuenta buscar llenado primero por la empresa si no por el usuario
            int modo_operacion_usuario = 0;

            TblConDetalleDocumentos objeto = new TblConDetalleDocumentos();

            try
            {
                if (detalle == null)
                    throw new ApplicationException("No se encontraron datos.");

                string cuenta_doc = string.Empty;
                if (modo_operacion_empresa == 0)
                {
                    if (string.IsNullOrEmpty(detalle.StrCuentaPCGA))
                        throw new ApplicationException("No se encontró cuenta.");

                    cuenta_doc = detalle.StrCuentaPCGA;
                }
                else if (modo_operacion_empresa == 1)
                {
                    if (string.IsNullOrEmpty(detalle.StrCuentaNIIF))
                        throw new ApplicationException("No se encontró cuenta.");

                    cuenta_doc = detalle.StrCuentaNIIF;
                    modo_operacion_usuario = modo_operacion_empresa;
                }
                else
                {
                    if (autenticacion.App_Parametros.UsuarioModoContable == 0)
                    {
                        if (string.IsNullOrEmpty(detalle.StrCuentaPCGA))
                            throw new ApplicationException("No se encontró cuenta.");

                        cuenta_doc = detalle.StrCuentaPCGA;
                        modo_operacion_usuario = autenticacion.App_Parametros.UsuarioModoContable;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(detalle.StrCuentaNIIF))
                            throw new ApplicationException("No se encontró cuenta.");

                        cuenta_doc = detalle.StrCuentaNIIF;
                        modo_operacion_usuario = autenticacion.App_Parametros.UsuarioModoContable;
                    }

                }

                objeto = detalle;

                //***** obtener la cuenta del plan contable y validar si tiene base marcado y el porcentaje es mayor a 0
                Ctrl_PlanContable _cuenta = new Ctrl_PlanContable(autenticacion);
                HGIData.Objetos.PlanContable cuenta = _cuenta.Consultar(cuenta_doc, modo_operacion_usuario);

                if (cuenta.Base > 0 && cuenta.Porcentaje > 0)
                    objeto.IntBase = (objeto.IntCredito > 0) ? (objeto.IntCredito / cuenta.Porcentaje) : (objeto.IntDebito / cuenta.Porcentaje);

                //***** se hace validacion primero por empresa y luego por usuario 
                if (modo_operacion_empresa == 2)
                {
                    if (modo_operacion_usuario == 1 && string.IsNullOrEmpty(objeto.StrCuentaPCGA) && !string.IsNullOrEmpty(cuenta.CuentaEQ))
                    {
                        objeto.StrCuentaPCGA = cuenta.CuentaEQ;
                    }
                    else if (string.IsNullOrEmpty(objeto.StrCuentaPCGA))
                    {
                        objeto.StrCuentaPCGA = "0";
                    }

                    if (modo_operacion_usuario == 0 && string.IsNullOrEmpty(objeto.StrCuentaNIIF) && !string.IsNullOrEmpty(cuenta.CuentaEQ))
                    {
                        objeto.StrCuentaNIIF = cuenta.CuentaEQ;
                    }
                    else if (string.IsNullOrEmpty(objeto.StrCuentaPCGA))
                    {
                        objeto.StrCuentaNIIF = "0";
                    }
                }
                else
                {
                    if (modo_operacion_empresa == 1)
                    {
                        objeto.StrCuentaPCGA = "0";
                    }

                    if (modo_operacion_empresa == 0)
                    {
                        objeto.StrCuentaNIIF = "0";
                    }
                }



                //Estos campos no estan activos para happgi
                objeto.StrTercero2 = "0";
                objeto.StrSucursal = "0";
                objeto.StrCCosto = "0";
                objeto.StrSubCCosto = "0";
                objeto.StrActivo = "0";
                objeto.IntBase2 = 0;
                objeto.IntSaldoAnt = 0;

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto;
        }

        /// <summary>
        /// Actualiza el detalle y los totales del documento
        /// </summary>
        /// <param name="objeto">Objeto Tbl del detalle que tiene modificacion</param>
        /// <returns>Objeto Tbl del documento con totales Actualizados</returns>
        public TblConDocumentos ActualizarDocumentoDet(TblConDetalleDocumentos objeto)
        {

            TblConDocumentos documento = new TblConDocumentos();

            try
            {
                Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(autenticacion);
                documento = _documento.ConsultarPorCodigo(objeto.StrComprobante, objeto.IntDocumento);

                if (_documento.Validar(documento, 1, 2) == true)
                {


                    if (objeto == null)
                        throw new ApplicationException("No se encontraron datos para actualizar.");

                    //Eliminar(objeto_bd);

                    //Obtenemos el modo de la empresa
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                    objeto = Convertir(objeto, datos_empresa.IntModoGral);
                    TblConDetalleDocumentos objeto_bd = new TblConDetalleDocumentos();

                    objeto_bd = ConsultarPorCodigo(objeto.IdSeguridad);

                    objeto_bd.StrCuentaNIIF = objeto.StrCuentaNIIF;
                    objeto_bd.StrCuentaPCGA = objeto.StrCuentaPCGA;
                    objeto_bd.StrDetalle = objeto.StrDetalle;
                    objeto_bd.StrTercero = objeto.StrTercero;
                    objeto_bd.StrReferencia = objeto.StrReferencia;
                    objeto_bd.IntDebito = objeto.IntDebito;
                    objeto_bd.IntCredito = objeto.IntCredito;
                    objeto_bd.IntBase = objeto.IntBase;
                    objeto_bd.IntSaldoAnt = 0;

                    objeto_bd = this.Edit(objeto_bd);



                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                /*if (string.IsNullOrEmpty(e.Message))
				{
					if (objeto != null)
						mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

					Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
				}
				else
				{
					mensaje_adicional = e.Message;
				}*/
                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.StrComprobante, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return documento;

        }
        
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConDetalleDocumentos> Consultar(string codigo_comprobante, int codigo_documento)
        {
            var datos = (from item in context.TblConDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.StrComprobante.Equals(codigo_comprobante)
                               && item.IntDocumento == codigo_documento
                         select item).ToList();

            return datos;
        }
        
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblConDetalleDocumentos ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblConDetalleDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de los detalles de documentos contables en la base de datos
        /// </summary>
        /// <param name="detalles_contables">detalles_contables</param>
        /// <returns>Datos de los detalles de documentos contables creados</returns>
        public List<DocumentoContableDetalle> Agregar(List<DocumentoContableDetalle> detalles_contables)
        {
            try
            {
                List<DocumentoContableDetalle> retorno = new List<DocumentoContableDetalle>();
                DocumentoContableDetalle documento_contableDetalle = new DocumentoContableDetalle();

                foreach (var item in detalles_contables)
                {
                    try
                    {
                        TblConDetalleDocumentos tmp_detalle_contable = Agregar(item);
                        retorno.Add(documento_contableDetalle.Convertir(tmp_detalle_contable));
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;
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
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega un detalle de documento contable en la base de datos
        /// </summary>
        /// <param name="detalle"></param>
        /// <returns>TblConDetalleDocumentos</returns>
        public TblConDetalleDocumentos Agregar(DocumentoContableDetalle detalle)
        {
            try
            {
                DocumentoContableDetalle documento_contableDetalle = new DocumentoContableDetalle();

                // valida que el objeto no contenga error
                if (detalle.Error != null)
                    return documento_contableDetalle.Convertir(detalle);

                // valida los datos del detalle documento contable
                detalle = Validar(detalle, Crud.Insertar);

                // convertir el objeto a base de datos
                TblConDetalleDocumentos detalle_documento_contable = documento_contableDetalle.Convertir(detalle);

                // inserta el documento en la base de datos
                this.Add(detalle_documento_contable);


                List<TblConDetalleDocumentos> detalles = ConsultarLista(detalle.IdComprobante, detalle.Documento).OrderByDescending(x => x.IntId).ToList();

                if (detalles != null && detalles.Count > 0)
                    detalle_documento_contable = detalles.FirstOrDefault();

                return detalle_documento_contable;
            }
            catch (Exception excepcion)
            {
                // ErrorEjecucion(excepcion);
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el número del documento contable en los detalles
        /// </summary>
        /// <param name="numero_documento">numero_documento</param>
        /// <param name="detalles_contables">detalles_contables</param>
        /// <returns>Datos de los detalles de documentos contables</returns>
        public List<DocumentoContableDetalle> ActualizarNumeroDetalles(int numero_documento, List<DocumentoContableDetalle> detalles_contables)
        {
            try
            {
                foreach (var item in detalles_contables)
                {
                    try
                    {
                        if (numero_documento < 0)
                            throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "numero_documento", numero_documento));
                        else if (numero_documento > 0 && item.Documento == 0)
                            item.Documento = numero_documento;
                        else if (numero_documento > 0 && item.Documento != numero_documento)
                            throw new ApplicationException("El número del documento en el detalle documento contable no corresponde al mismo del encabezado.");
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.VALIDACION, excepcion);
                        item.Error = error;
                    }
                }

                return detalles_contables;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los detalles de documentos contables en la base de datos
        /// </summary>
        /// <param name="detalles_contables">detalles_contables</param>
        /// <returns>Datos de los detalles de documentos contables creados</returns>       
        public List<DocumentoContableDetalle> Actualizar(List<DocumentoContableDetalle> detalles_contables)
        {
            try
            {
                foreach (var item in detalles_contables)
                {
                    try
                    {
                        TblConDetalleDocumentos tmp_detalle_contable = Actualizar(item);
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;
                    }
                }

                return detalles_contables;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualizar un detalle de documento contable en la base de datos
        /// </summary>
        /// <param name="detalle">datos del detalle documento contable</param>
        /// <returns>datos del detalle documento contable creado</returns>       
        public TblConDetalleDocumentos Actualizar(DocumentoContableDetalle detalle)
        {
            try
            {   // valida que el objeto no contenga error
                DocumentoContableDetalle documento_con_detalle = new DocumentoContableDetalle();

                if (detalle.Error != null)
                    return documento_con_detalle.Convertir(detalle);

                // valida los datos del detalle documento contable
                detalle = Validar(detalle, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblConDetalleDocumentos detalle_documento_contable = documento_con_detalle.Convertir(detalle);

                // actualiza el documento en la base de datos
                //this.Edit(detalle_documento_contable);
                
                return detalle_documento_contable;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el documento contable detallado
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="comprobante">comprobante</param>
        /// <param name="documento">documento</param>
        /// <param name="id">id</param>
        /// <returns>Documento contable detallado</returns>
        TblConDetalleDocumentos Consultar(short empresa, string comprobante, int documento, int id)
        {
            try
            {
                TblConDetalleDocumentos datos = (from item in context.TblConDetalleDocumentos
                                                 where item.IntEmpresa == empresa
                                                     && (item.StrComprobante.Equals(comprobante) || comprobante.Equals("*"))
                                                     && item.IntDocumento == documento
                                                     && item.IntId == id
                                                 select item).FirstOrDefault();

                return datos;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException("Error al consultar el detalle del documento.", excepcion);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de comprobantes
        /// </summary>
        /// <param name="codigo_comprobante">codigo_comprobante</param>
        /// <param name="numero_documento">numero_documento</param>
        /// <returns>Lista de comprobantes</returns>
        public List<TblConDetalleDocumentos> ConsultarLista(string codigo_comprobante, int numero_documento)
        {

            List<TblConDetalleDocumentos> _informe = (from doc_comprobante in context.TblConDetalleDocumentos
                                                      where doc_comprobante.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                                      && doc_comprobante.StrComprobante.Equals(codigo_comprobante)
                                                      && doc_comprobante.IntDocumento == numero_documento
                                                      orderby doc_comprobante.StrComprobante
                                                      select doc_comprobante).ToList();

            return _informe.OrderByDescending(x => x.IntId).ToList();
        }

        #region Validaciones
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos del objeto
        /// </summary>
        /// <param name="detalle_documento">detalle documento contable</param>
        /// <param name="operacion">indica el tipo de operación en base de datos</param>
        /// <returns>detalle documento contable</returns>
        public DocumentoContableDetalle Validar(DocumentoContableDetalle detalle_documento, Crud operacion)
        {
            // validar objeto recibido
            if (detalle_documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "detalle documento", "DocumentoContableDetalle"));

            // validar sólo un valor en débito o crédito
            if (detalle_documento.Debito > 0 && detalle_documento.Credito > 0)
                throw new ArgumentException("El detalle contable sólo puede contener un valor en débito o crédito.");

            // valida la existencia del encabezado
            Ctrl_ConDocumentos _documento = new Ctrl_ConDocumentos(autenticacion);
            TblConDocumentos documento = _documento.Consultar(detalle_documento.Empresa, detalle_documento.IdComprobante, detalle_documento.Documento);

            if (documento == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento contable", detalle_documento.Documento));

            // valida si la operación es actualizar			
            if (operacion == Crud.Actualizar)
            {
                if (detalle_documento.Id <= 0)
                    throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "Id del documento contable", detalle_documento.Id));

                TblConDetalleDocumentos detalle_validar = Consultar(detalle_documento.Empresa, detalle_documento.IdComprobante, detalle_documento.Documento, detalle_documento.Id);

                if (detalle_validar == null)
                    throw new ApplicationException("El detalle contable no correponde con los datos indicados.");

                if (detalle_validar.IdSeguridad == null || detalle_validar.IdSeguridad == Guid.Empty)
                    detalle_documento.IdSeguridad = Guid.NewGuid();
            }

            if (operacion == Crud.Insertar)
                detalle_documento.IdSeguridad = Guid.NewGuid();

            // valida la existencia del centro de costo
            Ctrl_CentrosCostos ctrl_CentrosCostos = new Ctrl_CentrosCostos(autenticacion);
            ctrl_CentrosCostos.ValidarExistenciaCentroCosto(detalle_documento.CentroCosto);

            // valida la existencia del subcentro de costo
            Ctrl_SubcentrosCostos ctrl_SubcentrosCostos = new Ctrl_SubcentrosCostos(autenticacion);
            ctrl_SubcentrosCostos.ValidarExistenciaSubcentrosCostos(detalle_documento.SubcentroCosto);

            Ctrl_Sucursales ctrl_Sucursales = new Ctrl_Sucursales(autenticacion);
            ctrl_Sucursales.ValidarExistenciaSucursales(detalle_documento.Sucursal);

            // valida la existencia del activo fijo
            Ctrl_Activos _activo_fijo = new Ctrl_Activos(autenticacion);
            _activo_fijo.ValidarExistenciaActivoFijo(detalle_documento.Empresa, detalle_documento.Activo);

            // valida la existencia y estado del tercero    
            Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);
            ctrl_Terceros.ValidarExistenciaTercero(detalle_documento.Tercero);

            // valida la existencia y estado del tercero 2
            if (!string.IsNullOrWhiteSpace(detalle_documento.Tercero2) && !detalle_documento.Tercero2.Equals("0"))
            {
                ctrl_Terceros.ValidarExistenciaTercero(detalle_documento.Tercero);
            }

            if (string.IsNullOrWhiteSpace(detalle_documento.CuentaPCGA) && string.IsNullOrWhiteSpace(detalle_documento.CuentaNIIF))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentNullError, "cuenta PCGA y NIIF", "string"));

            // obtiene la cuenta PCGA con el código y el estado
            Ctrl_PlanContable _pcontable_pcga = new Ctrl_PlanContable(autenticacion);
            TblPlanContablePCGA puc_pcga = _pcontable_pcga.ValidarExistenciaPCGA(detalle_documento.CuentaPCGA, Convert.ToInt16(1));

            // valida la existencia y estado de la cuenta contable PCGA
            if (puc_pcga == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la cuenta PCGA", detalle_documento.CuentaPCGA));
            
            //ARREGLAR TABLA 333
            //// valida el nivel detalle de la cuenta PCGA
            //if (!_pcontable_pcga.ValidarNivelDetalle(detalle_documento.CuentaPCGA))
            //    throw new ApplicationException(string.Format("La cuenta PCGA {0} no tiene nivel de detalle.", detalle_documento.CuentaPCGA));

            // obtiene la cuenta NIIF con el código y el estado
            Ctrl_PlanContable _pcontable_niif = new Ctrl_PlanContable(autenticacion);          
            TblPlanContableNIIF puc_niif = _pcontable_niif.ValidarExistenciaNIIF(detalle_documento.CuentaNIIF, Convert.ToInt16(1));

            // valida la existencia y estado de la cuenta contable NIIF
            if (puc_niif == null)
                throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el código de la cuenta NIIF", detalle_documento.CuentaNIIF));
            
            //ARREGLAR TABLA 333
            //// valida el nivel detalle de la cuenta NIIF
            //if (!_pcontable_pcga.ValidarNivelDetalle(detalle_documento.CuentaNIIF))
            //    throw new ApplicationException(string.Format("La cuenta NIIF {0} no tiene nivel de detalle.", detalle_documento.CuentaNIIF));

            // obtener los parámetros de configuración general
            Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
            General parametros_general = _empresa.ObtenerParametrosGeneral();
            HGIData.HGIServiciosWeb.PlanContable new_plan_contable = new HGIData.HGIServiciosWeb.PlanContable();

            // validar que el objeto no permita datos en cero
            if (parametros_general.IntPermiteDatoCero == 0)
            {
                if (parametros_general.IntModoGral == 0 || parametros_general.IntModoGral > 2)
                    ValidarDatosCero(detalle_documento, new_plan_contable.Convertir(puc_pcga));
                else
                    ValidarDatosCero(detalle_documento, new_plan_contable.Convertir(puc_niif));
            }

            detalle_documento.Fecha = documento.DatFecha;

            return detalle_documento;
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida los datos que no pueden estar con valor cero en la cuenta contable PCGA o NIIF
        /// </summary>
        /// <param name="detalle_documento">detalle_documento</param>
        /// <param name="cuenta_contable">cuenta_contable</param>
        public void ValidarDatosCero(DocumentoContableDetalle detalle_documento, HGIData.HGIServiciosWeb.PlanContable cuenta_contable)
        {
            if (cuenta_contable.Sucursal == 1 && detalle_documento.Sucursal.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "sucursal", detalle_documento.Sucursal));

            if (cuenta_contable.CentroCosto == 1 && detalle_documento.CentroCosto.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "centro de costo", detalle_documento.CentroCosto));

            if (cuenta_contable.SubCentroCosto == 1 && detalle_documento.SubcentroCosto.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "subcentro de costo", detalle_documento.SubcentroCosto));

            /** FALTA VALIDACIÓN DE BASE Y BASE 2  **/

            if (cuenta_contable.Tercero == 1 && detalle_documento.Tercero.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "tercero", detalle_documento.Tercero));

            if (cuenta_contable.Tercero2 == 1 && detalle_documento.Tercero2.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "tercero 2", detalle_documento.Tercero2));

            if (cuenta_contable.ActivoFijo == 1 && detalle_documento.Activo.Equals("0"))
                throw new ApplicationException(string.Format(RecursoMensajes.ArgumentTypeError, "activo", detalle_documento.Activo));
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia del documento contable detallado
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="comprobante">comprobante</param>
        /// <param name="documento">documento</param>
        /// <param name="id">id</param>
        /// <returns>Bool</returns>
        public bool ValidarExistenciaDoConDetalle(short empresa, string comprobante, int documento, int id)
        {
            if (string.IsNullOrEmpty(comprobante))
                throw new ApplicationException("No se encontró el código del tercero.");

            var DoConDetalle_validado = Consultar(empresa, comprobante, documento, id);

            if (DoConDetalle_validado != null)
                return true;
            else
                throw new ApplicationException("El tercero no existe o no está activo.");
        }

        #endregion

        #endregion

    }
}
