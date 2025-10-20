using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Contable;
using HGIData.Objetos;
using HGIData.HGIServiciosWeb;
using HGICtrlUtilidades.Recursos;

namespace HGICtrlContable.Movimientos
{
    public partial class Ctrl_ConDocumentos : BaseObject<TblConDocumentos>
    {

        #region Constructores 

        public Ctrl_ConDocumentos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblConDocumentos> Consultar(string codigo_comprobante)
        {
            var datos = (from item in context.TblConDocumentos
                    .Include("TblConDetalleDocumentos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.StrComprobante.Equals(codigo_comprobante)
                         select item).ToList();

            return datos;
        }


        public List<TblConDocumentos> ConsultarGeneral(string codigo_comprobante, DateTime fecha_inicial, DateTime fecha_final, string numero_documento)
        {

            long num_doc = -1;
            long.TryParse(numero_documento, out num_doc);



            List<string> LstComprobantes = null;
            if (string.IsNullOrEmpty(codigo_comprobante))
            {
                codigo_comprobante = "*";
                LstComprobantes = Cl_Coleccion.ConvertirLista(codigo_comprobante, ',');
            }
            else
            {
                LstComprobantes = Cl_Coleccion.ConvertirLista(codigo_comprobante, ',');
            }

            fecha_inicial = fecha_inicial.Date;

            fecha_final = new DateTime(fecha_final.Year, fecha_final.Month, fecha_final.Day, 23, 59, 59, 999);

            if (num_doc > 0)
            {
                var datos_Documento = (from Doc in context.TblConDocumentos.Include("TblConDetalleDocumentos")//.Include("TblDocumentosPago")
                                       where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                                        && Doc.IntDocumento == num_doc
                                         && (LstComprobantes.Contains(Doc.StrComprobante.ToString()) || codigo_comprobante.Equals("*"))
                                       select Doc).OrderByDescending(x => x.DatFecha).OrderByDescending(x => x.IntDocumento).ToList();

                return datos_Documento;
            }



            var datos = (from Doc in context.TblConDocumentos.Include("TblConDetalleDocumentos")//.Include("TblDocumentosPago")
                         where Doc.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         && (Doc.DatFecha >= fecha_inicial && Doc.DatFecha <= fecha_final)
                         && (LstComprobantes.Contains(Doc.StrComprobante.ToString()) || codigo_comprobante.Equals("*"))

                         select Doc).OrderByDescending(x => x.DatFecha).OrderByDescending(x => x.IntDocumento).ToList();

            return datos;
        }

        public int ConsultarDocumentoConsecutivo(string codigo_comprobante)
        {

            var datos = (from item in context.TblConDocumentos
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                        && item.StrComprobante.Equals(codigo_comprobante)
                         select item).OrderByDescending(x => x.IntDocumento).Take(1).FirstOrDefault();

            if (datos != null)
            {
                return datos.IntDocumento;
            }
            else
            {
                return 0;
            }

        }

        /// <summary>
        /// Obtiene los datos por comprobante y documento
        /// </summary>
        /// <returns>objetos</returns>
        public TblConDocumentos ConsultarPorCodigo(string codigo_comprobante, int documento)
        {
            var datos = (from item in context.TblConDocumentos.Include("TblConDetalleDocumentos").Include("TblComprobantes")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && item.StrComprobante.Equals(codigo_comprobante)
                      && item.IntDocumento == documento
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene los datos por idseguridad
        /// </summary>
        /// <returns>objetos</returns>
        public TblConDocumentos ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblConDocumentos.Include("TblConDetalleDocumentos")
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }
        
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConDocumentos Insertar(TblConDocumentos objeto)
        {
            TblConDocumentos objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
                TblComprobantes comprobante = _comprobante.Consultar(objeto.StrComprobante);

                objeto = Convertir(objeto);

                if (Validar(objeto, 0, 1) == true)
                {
                    objeto_retorno = this.Add(objeto);
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);
                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        public TblConDocumentos Convertir(TblConDocumentos objeto)
        {

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;//1;
                objeto.IntAno = this.autenticacion.App_Parametros.UsuarioAnyo;
                objeto.IntPeriodo = this.autenticacion.App_Parametros.UsuarioPeriodo;
                objeto.IntTipo = 0;
                objeto.IntValor = 0;
                objeto.IntEstado = 0;
                objeto.Impresiones = 0;
                objeto.IntGestion = 0;
                objeto.IdSeguridad = Guid.NewGuid();

                Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
                int maneja_consecutivo = (int)_comprobante.Consultar(objeto.StrComprobante).IntManConsecutivo;

                if (maneja_consecutivo == 1 || objeto.IntDocumento == 0)
                {
                    objeto.IntDocumento = ConsultarDocumentoConsecutivo(objeto.StrComprobante) + 1;
                }


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;


                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto;
        }


        /// <summary>
        /// Valida que el documento pueda tener modificaciones.
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="operacion">Proceso que se va hacer: 0 - Insertar, 1 - Editar, 2 - Eliminar</param>
        /// <param name="seccion">1 - Encabezado, 2 - Detalle</param>
        /// <returns></returns>
        public bool Validar(TblConDocumentos documento, int operacion, int seccion)
        {

            try
            {
                if (documento == null)
                    throw new ApplicationException("No se encontraron datos");

                //Valida que la fecha del documento este en el periodo del usuario
                Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
                TblCalendarioAdm calendario = _calendario.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);
                if (documento.DatFecha.Month != Convert.ToDateTime(calendario.DatFechaFinal).Month)
                {
                    throw new ApplicationException("Fecha del documento no pertenece al periodo");
                }

                //valida si el periodo esta guardado
                Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(autenticacion);
                TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Codigo);
                if (calendarioestado != null)
                {
                    if (calendarioestado.IntCerrado == 1)
                        throw new ApplicationException("El periodo se encuentra cerrado");
                }

                Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
                TblComprobantes comprobante = _comprobante.Consultar(documento.StrComprobante);

                if (comprobante.IntManConsecutivo == 1 && seccion == 1)
                {
                    int consecutivo = ConsultarDocumentoConsecutivo(documento.StrComprobante);
                    if (consecutivo + 1 != documento.IntDocumento && operacion == 0)
                    {
                        throw new ApplicationException("Consecutivo Invalido");
                    }

                    //if (consecutivo != documento.IntDocumento && operacion == 2)
                    //{
                    //    throw new ApplicationException("Accion no permitida con el documento por el control del consecutivo");
                    //}

                }


            }
            catch (Exception e)
            {
                throw e;
            }

            return true;

        }

        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblConDocumentos Actualizar(TblConDocumentos objeto)
        {

            TblConDocumentos objeto_bd = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");


                objeto_bd = ConsultarPorCodigo(objeto.StrComprobante, objeto.IntDocumento);

                if (objeto_bd == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validar(objeto, 1, 1) == true)
                {
                    objeto_bd.DatFecha = objeto.DatFecha;

                    objeto_bd = this.Edit(objeto_bd);

                }


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }


            return objeto_bd;
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void Eliminar(TblConDocumentos objeto)
        {
            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                if (Validar(objeto, 2, 1) == true)
                {
                    this.Delete(objeto);
                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Comprobante '{0}' - Documento '{1}'", objeto.StrComprobante, objeto.IntDocumento);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

        }

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega la lista de documentos contables en la base de datos
        /// </summary>
        /// <param name="documentos_contables">documentos_contables</param>
        /// <returns>Lista de documentos contables</returns>
        public List<DocumentoContable> Agregar(List<DocumentoContable> documentos_contables)
        {
            try
            {
                foreach (var item in documentos_contables)
                {
                    try
                    {
                        // agrega el encabezado del documento contable
                        TblConDocumentos tmp_documento_contable = Agregar(item);

                        // actualiza el número consecutivo del documento contable
                        item.Documento = tmp_documento_contable.IntDocumento;

                        // agrega los detalles del documento contable
                        if (item.ComprobanteDetalle != null && item.ComprobanteDetalle.Any())
                        {
                            Ctrl_ConDocumentosDetalle _detalle_documento = new Ctrl_ConDocumentosDetalle(autenticacion);

                            // actualiza los detalles si se genera consecutivo automático
                            item.ComprobanteDetalle = _detalle_documento.ActualizarNumeroDetalles(item.Documento, item.ComprobanteDetalle);

                            // agrega los detalles del documento contable
                            item.ComprobanteDetalle = _detalle_documento.Agregar(item.ComprobanteDetalle);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_AGREGAR, excepcion);
                        item.Error = error;

                        // agrega el error en los detalles del documento contable
                        if (item.ComprobanteDetalle != null && item.ComprobanteDetalle.Any())
                        {
                            foreach (var itemDetalle in item.ComprobanteDetalle)
                            {
                                itemDetalle.Error = error;
                            }
                        }
                    }
                }

                return documentos_contables;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Agrega el documento contable en la base de datos
        /// </summary>
        /// <param name="documento">documento</param>
        /// <returns>TblConDocumentos</returns>
        public TblConDocumentos Agregar(DocumentoContable documento)
        {
            try
            {
                // valida que el objeto no contenga error
                DocumentoContable documento_contable = new DocumentoContable();

                if (documento.Error != null)
                    return documento_contable.ConvertirWS(documento, false);

                // valida los datos del documento contable
                documento = Validar(documento, Crud.Insertar);

                // convertir el objeto a base de datos
                TblConDocumentos documento_contables = documento_contable.ConvertirWS(documento, false);

                // inserta el documento en la base de datos
                this.Add(documento_contables);

                return documento_contables;
            }
            catch (Exception excepcion)
            {
               // ErrorEjecucion(excepcion);
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualizar los documentos contables en la base de datos
        /// </summary>
        /// <param name="documentos_contables">documentos_contables</param>
        /// <returns>Datos del documentos contables creados</returns>       
        public List<DocumentoContable> Actualizar(List<DocumentoContable> documentos_contables)
        {
            try
            {
                foreach (var item in documentos_contables)
                {
                    try
                    {
                        // actualiza el encabezado del documento contable
                        TblConDocumentos tmp_documento_contable = Actualizar(item);

                        // actualiza el número consecutivo del documento contable
                        item.Documento = tmp_documento_contable.IntDocumento;

                        // actualiza los detalles del documento contable
                        if (item.ComprobanteDetalle != null && item.ComprobanteDetalle.Any())
                        {
                            Ctrl_ConDocumentosDetalle ctrl_ConDocumentosDetalle = new Ctrl_ConDocumentosDetalle(autenticacion);                 

                            // actualiza el número de los detalles
                            item.ComprobanteDetalle = ctrl_ConDocumentosDetalle.ActualizarNumeroDetalles(item.Documento, item.ComprobanteDetalle);

                            // actualiza los detalles del documento contable
                            item.ComprobanteDetalle = ctrl_ConDocumentosDetalle.Actualizar(item.ComprobanteDetalle);
                        }
                    }
                    catch (Exception excepcion)
                    {
                        Error error = new Error(Error.CodigoError.ERROR_EDITAR, excepcion);
                        item.Error = error;

                        // agrega el error en los detalles del documento contable
                        if (item.ComprobanteDetalle != null && item.ComprobanteDetalle.Any())
                        {
                            foreach (var itemDetalle in item.ComprobanteDetalle)
                            {
                                itemDetalle.Error = error;
                            }
                        }
                    }
                }

                return documentos_contables;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualizar el documento contable en la base de datos
        /// </summary>
        /// <param name="documento">datos del documento contable</param>
        /// <returns>datos del documento contable creado</returns>
        public TblConDocumentos Actualizar(DocumentoContable documento)
        {
            try
            {
                // valida que el objeto no contenga error
                DocumentoContable documentos_contable = new DocumentoContable();

                if (documento.Error != null)
                    return documentos_contable.ConvertirWS(documento, false);

                // valida los datos del documento contable
                documento = Validar(documento, Crud.Actualizar);

                // convertir el objeto a base de datos
                TblConDocumentos documento_contable = documentos_contable.ConvertirWS(documento, true);

                // actualiza el documento en la base de datos
                this.Edit(documento_contable);

                return documento_contable;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los documentos contables por empresa, comprobante, documento y fecha inicial y final
        /// </summary>
        /// <param name="empresa">empresa</param>
        /// <param name="comprobante">comprobante</param>
        /// <param name="documento">documento</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Lista de tipo tabla TblConDocumentos</returns>
        public List<TblConDocumentos> ConsultarDocumentoContable(string empresa, string comprobante, string documento, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                short _empresa = 0;
                short.TryParse(empresa, out _empresa);

                int _documento = 0;
                int.TryParse(documento, out _documento);

                DateTime fecha_final_inclusive = fecha_final.Date.AddDays(1);


                var _informe = (from doc_comprobante in context.TblConDocumentos
                                join detalle in context.TblConDetalleDocumentos on doc_comprobante.StrComprobante equals detalle.StrComprobante
                                where (doc_comprobante.IntEmpresa == _empresa || empresa.Equals("*"))
                                && (doc_comprobante.StrComprobante.Equals(comprobante) || comprobante.Equals("*"))
                                && (doc_comprobante.IntDocumento == _documento || documento.Equals("*"))
                                && doc_comprobante.DatFecha >= fecha_inicial.Date
                                && doc_comprobante.DatFecha < fecha_final_inclusive
                                orderby doc_comprobante.StrComprobante
                                select doc_comprobante).Distinct().ToList();

                return _informe;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los comprobantes contables
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_comprobante">codigo_comprobante</param>
        /// <param name="documento">documento</param>
        /// <returns>Documento contable</returns>
        public TblConDocumentos Consultar(int codigo_empresa, string codigo_comprobante, int documento)
        {
            try
            {
                var _informe = from doc_comprobante in context.TblConDocumentos
                               where doc_comprobante.IntEmpresa == codigo_empresa
                               && doc_comprobante.StrComprobante.Equals(codigo_comprobante)
                               && doc_comprobante.IntDocumento == documento
                               orderby doc_comprobante.StrComprobante
                               select doc_comprobante;

                return _informe.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el próximo consecutivo del comprobante contable
        /// </summary>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <param name="codigo_comprobante">codigo_comprobante</param>
        /// <param name="documento">documento</param>
        /// <returns>Próximo consecutivo del comprobante contable</returns>
        public int ObtenerConsecutivo(int codigo_empresa, string codigo_comprobante)
        {
            try
            {
                var _informe = from doc_comprobante in context.TblConDocumentos
                               where doc_comprobante.IntEmpresa.Equals(codigo_empresa)
                               && doc_comprobante.StrComprobante.Equals(codigo_comprobante)
                               orderby doc_comprobante.IntDocumento descending
                               select doc_comprobante;

                return _informe.FirstOrDefault().IntDocumento + 1;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Validar datos
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Validar la información del documento contable
        /// </summary>
        /// <param name="documento">datos del documento contable</param>
        /// <param name="operacion">indica el tipo de operación en base de datos</param>
        /// <returns>Datos Validados</returns>
        public DocumentoContable Validar(DocumentoContable documento, Crud operacion)
        {   // validar objeto recibido
            if (documento == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "documento", "DocumentoContable"));

            // validar el número del documento
            if (documento.Documento < 0)
                throw new ApplicationException(string.Format("El número consecutivo del comprobante {0} debe ser mayor a cero; el documento no se creó.", documento.IdComprobante));

            // valida periodo (año y mes)
            if (documento.Fecha.Month != documento.Periodo || documento.Fecha.Year != documento.Ano)
                throw new ArgumentException(string.Format("La fecha no corresponde con el periodo indicado."));

            // valida la empresa del comprobante con respecto a la empresa de autenticación
            if (documento.Empresa != autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                throw new ArgumentException(string.Format("La empresa del comprobante no corresponde con la empresa de autenticación."));

            // validar la existencia del comprobante
            Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(autenticacion);
         
            TblComprobantes comprobante = _comprobante.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.IdComprobante);

            if (comprobante == null)
                throw new ArgumentException(string.Format(RecursoMensajes.ObjectNullError, "Comprobante", documento.IdComprobante));

            // validar el periodo del documento abierto (0)
            Ctrl_Calendario _calendario = new Ctrl_Calendario(autenticacion);
           
            if (_calendario.PeriodoGuardado(autenticacion.App_Parametros.UsuarioCodigoEmpresa, documento.Ano, documento.Periodo, (short)Cl_Version.ObtenerIdAplicacion("HGInet Contable")))
                throw new ApplicationException(string.Format("El periodo {0} de {1} se encuentra guardado; el documento no se creó.", documento.Periodo, documento.Ano));

            // valida el estado del documento
            if (documento.Estado < 0 || documento.Estado > 2)
                throw new ApplicationException(string.Format("No se encontró el estado {0}; el documento no se creó.", documento.Estado));

            // documento contable para validación
            TblConDocumentos documento_validar = null;

            // valida la operación en base de datos
            if (operacion == Crud.Insertar)
            {
                short maneja_consecutivo = (comprobante.IntManConsecutivo.HasValue) ? comprobante.IntManConsecutivo.Value : (short)0;

                // valida si el comprobante controla consecutivo y el número del comprobante es 0
                if (maneja_consecutivo == 1 && documento.Documento == 0)
                {   // obtiene el próximo consecutivo
                    documento.Documento = ObtenerConsecutivo(documento.Empresa, documento.IdComprobante);
                }
                else if (maneja_consecutivo == 1 && documento.Documento > 0)
                    throw new ApplicationException(string.Format("El número consecutivo del comprobante {0} es generado automáticamente por el sistema; el documento no se creó.", documento.IdComprobante));

                // validar la existencia del documento contable
                documento_validar = Consultar(documento.Empresa, documento.IdComprobante, documento.Documento);

                if (documento_validar != null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectExistError, "el documento", documento.Documento));

                documento.IdSeguridad = Guid.NewGuid();
            }
            else if (operacion == Crud.Actualizar)
            {   // validar la existencia del documento contable
                documento_validar = Consultar(documento.Empresa, documento.IdComprobante, documento.Documento);

                if (documento_validar == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ObjectNotExistError, "el documento", documento.Documento));

                if (documento_validar.IdSeguridad == null || documento_validar.IdSeguridad == Guid.Empty)
                    documento.IdSeguridad = Guid.NewGuid();
            }

            return documento;
        }

        #endregion

        #endregion

    }
}
