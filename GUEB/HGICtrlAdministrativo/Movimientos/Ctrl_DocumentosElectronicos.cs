using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using System.Configuration;
using HGICtrlGeneral;
using HGInetFeAPI.ServicioDocumento;
using HGICtrlUtilidades.ManejoDatos;
using System.Data;
using FworkHgi;
using System.IO;
using System.Net;
using HGInetFeAPI;

namespace HGICtrlAdministrativo.Movimientos
{
    public class Ctrl_DocumentosElectronicos : BaseObject<TblFacturaE>
    {
        #region Constructores 

        public Ctrl_DocumentosElectronicos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion


        public List<TblFacturaE> Enviar_FE(List<Guid> list_id_documento, string idtransaccion, bool valida_trx_DIAN = false, int formato_FE = 0, TblTransacciones transaccion = null, TblEmpresas empresa = null)
        {
            List<TblFacturaE> objeto_retorno = null;

            try
            {
                //Si la transaccion viene null, entonces la consultamos nuevamente. esto es para evitar estar consultando tantas veces la base de datos
                if (transaccion == null)
                {
                    Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
                    transaccion = _transaccion.Consultar(idtransaccion);
                }

                if (valida_trx_DIAN)
                {
                    if (transaccion.IntTipoDocumentoElectronico == 0)
                        throw new ApplicationException("La Transacción no tiene configurado un Tipo de Documento Electrónico.");
                }

                Ctrl_Documentos Enviar_documentos = new Ctrl_Documentos(autenticacion);
                Enviar_documentos.Fe_Enviar(list_id_documento, transaccion, formato_FE, empresa);

                objeto_retorno = Consultar(list_id_documento);

                if (objeto_retorno.Count() == 1)
                {
                    var item = objeto_retorno[0];
                    if (item.IntEstado == 300 && transaccion.IntOpcionImpresion == 2)
                    {
                        try
                        {
                            string urlPdf = item.StrRutaPDF;
                            string nombreArchivo = $"Factura_{item.IdSeguridad}.pdf";
                            string carpetaDestino = context.TblEmpresas.Where(x => x.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).Select(x => x.StrRutaDocumentos).FirstOrDefault();
                            string ruta = String.Format(@"{0}\{1}\{2}\cia{3}\emp{4}\{5}\{6}\{7}", carpetaDestino, "dms", autenticacion.Empresa_Identificacion, autenticacion.Codigo_Cia, autenticacion.App_Parametros.UsuarioCodigoEmpresa, "documentos", autenticacion.App_Usuario, transaccion.IntFormatoFactura);

                            // Verificar y crear la carpeta si no existe
                            if (!Directory.Exists(ruta))
                            {
                                Directory.CreateDirectory(ruta);
                            }

                            string rutaDestino = Path.Combine(ruta, nombreArchivo);

                            using (WebClient client = new WebClient())
                            {
                                client.DownloadFile(urlPdf, rutaDestino);
                            }
                        }
                        catch (Exception)
                        {

                        }
                    }
                }

            }
            catch (Exception e)
            {
                try
                {
                    Cl_RegistroLog.Guardar(string.Format(list_id_documento.FirstOrDefault().ToString()), "documentos", e.Message, "");
                }
                catch (Exception)
                { }

                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblFacturaE Insertar(TblDocumentos objeto)
        {
            TblFacturaE objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Convertir(objeto);

                objeto_retorno = this.Add(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto.IntTransaccion, objeto.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", objeto.IntTransaccion, objeto.IntDocumento), "documentos", e.Message, e.InnerException.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }

        public TblFacturaE Convertir(TblDocumentos documento)
        {

            if (documento == null)
                throw new ApplicationException("No se encontraron datos.");

            TblFacturaE objeto = new TblFacturaE();

            try
            {
                objeto.IntProceso = 0;
                objeto.IntEstado = 0;
                objeto.IntEstadoFacturaE = 0;
                objeto.IdSeguridad = (Guid)documento.IdSeguridad;
                objeto.IntTransaccion = documento.IntTransaccion;
                objeto.IntDocumento = documento.IntDocumento;
                objeto.IntEmpresa = documento.IntEmpresa;
                objeto.IntVersionFe = 2;
                objeto.IntEnviar = true;


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", documento.IntTransaccion, documento.IntDocumento);

                Cl_RegistroLog.Guardar(string.Format("{0}-{1}", documento.IntTransaccion, documento.IntDocumento), "documentos", e.Message, e.InnerException.Message);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto;
        }


        /// <summary>
        /// Actualizar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public void Actualizar(object respuesta, TblTransacciones transaccion, string error_mensaje = "")
        {
            if (respuesta == null)
                throw new ApplicationException("No se encontraron datos.");

            var respuesta_Fe = (dynamic)null;

            TblFacturaE objeto_bd = null;
            string cufe = string.Empty;

            respuesta_Fe = respuesta;

            bool Actualizar = false;

            try
            {
                //foreach (HGInetFeAPI.ServicioFactura.DocumentoRespuesta item in respuesta_Fe)
                foreach (var item in respuesta_Fe)
                {
                    objeto_bd = ConsultarPorCodigo(Guid.Parse(item.CodigoRegistro));

                    if (objeto_bd == null)
                    {
                        //Busco en la BD si el documento existe pero con otros criterios
                        Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);
                        TblDocumentos doc_bd = _documento.ConsultarPorCodigo(transaccion.IntIdTransaccion, (int)item.Documento);
                        bool coincide = false;
                        //if (doc_bd != null)
                        //{
                        //	string numero_resolucion = transaccion.StrNumResolucion;
                        //	//Las notas no tienen resolucion y la plataforma es la que la crea, si este es el caso los dos parametros de actualizacion sera identificacion y prefijo del documento
                        //	if (item.DocumentoTipo == TipoDocumentoElectronico.NotaCredito.GetHashCode() || item.DocumentoTipo == TipoDocumentoElectronico.NotaDebito.GetHashCode())
                        //	{
                        //		numero_resolucion = item.NumeroResolucion;
                        //	}
                        //	if (doc_bd.StrTercero.Equals(item.Identificacion) && transaccion.StrPrefijo.Equals(item.Prefijo) && numero_resolucion.Equals(item.NumeroResolucion))
                        //	{
                        //		//Obtengo el documento de TblFacturaE con el Idseguridad que esta en la BD local
                        //		objeto_bd = ConsultarPorCodigo(doc_bd.IdSeguridad);

                        //		//Actualizo el Idseguridad de TblDocumentos con el que fue enviado a plataforma
                        //		doc_bd.IdSeguridad = Guid.Parse(item.CodigoRegistro);
                        //		try
                        //		{
                        //			//Si pasa correcto se incrementa las impresiones en el documento
                        //			if ((item.IdProceso > 2 && item.IdProceso < 92) || item.IdProceso > 96)
                        //			{
                        //				doc_bd.Impresiones += 1;
                        //			}

                        //			//Actualizar url de archivos
                        //			_documento.Edit(doc_bd);
                        //		}
                        //		catch (Exception)
                        //		{
                        //			throw new ApplicationException("No se actualizó registro en la base de datos");
                        //		}

                        //		//Actualizo el Idseguridad de TblFacturaE con el que fue enviado a plataforma
                        //		try
                        //		{
                        //			objeto_bd.IdSeguridad = Guid.Parse(item.CodigoRegistro);
                        //			objeto_bd = this.Edit(objeto_bd);
                        //		}
                        //		catch (Exception)
                        //		{
                        //			throw new ApplicationException("No se actualizó registro en la base de datos");
                        //		}
                        //		coincide = true;
                        //	}
                        //}

                        //if (coincide == false)
                        //{
                        if (item.Error != null)
                        {
                            error_mensaje = item.Error.Mensaje.Replace("'", "");
                            objeto_bd = ConsultarPorCodigo(doc_bd.IdSeguridad);
                        }
                        //throw new ApplicationException("No se encontraron datos para actualizar en FactuaE.");
                        //}
                        //}
                    }


                    //Se valida si genero error el proceso antes de enviar para que solo actualice el mensaje que genero
                    if (!string.IsNullOrEmpty(error_mensaje))
                    {
                        Actualizar = true;
                        if (item.IdProceso == 94 || item.IdProceso == 95)
                        {
                            objeto_bd.IntProceso = item.IdProceso;
                        }
                        else
                        {
                            objeto_bd.IntProceso = 0;
                        }
                        objeto_bd.IntEstado = 0;
                        objeto_bd.Strmensaje = error_mensaje;

                    }
                    else
                    {
                        if ((item.IdProceso > 2 && item.IdProceso < 92) || item.IdProceso == 94 || item.IdProceso == 95 || item.IdProceso > 96)
                        {
                            Actualizar = true;
                        }

                        if (Actualizar == false)
                        {
                            if (item.Error == null)
                            {
                                //Se valida si llega la repsuesta con ese estado o el documento en bd lo estaba
                                if ((item.IdProceso == 94 || objeto_bd.IntProceso == 94) || (item.IdProceso == 95 || objeto_bd.IntProceso == 95))
                                {
                                    objeto_bd.IntProceso = item.IdProceso;
                                    objeto_bd.Strmensaje = error_mensaje;
                                    Actualizar = true;
                                }

                            }
                            else
                            {
                                Actualizar = true;
                                objeto_bd.IntProceso = 0;
                                objeto_bd.IntEstado = 0;
                                objeto_bd.Strmensaje = item.Error.Mensaje.Replace("'", ""); //item.Error.Mensaje.Replace("'", "");
                                if (item.IdProceso == 94 || item.IdProceso == 95)
                                    objeto_bd.IntProceso = item.IdProceso;
                            }
                        }
                        else
                        {
                            objeto_bd.DatFechaEnvio = item.FechaRecepcion;
                            objeto_bd.DatFechaProceso = item.FechaUltimoProceso;
                            objeto_bd.StrFacturaEGuid = item.IdDocumento;
                            objeto_bd.IntProceso = item.IdProceso;
                            objeto_bd.IntEstado = (short)item.IdEstado;
                            objeto_bd.StrProcesoDes = item.DescripcionProceso;
                            objeto_bd.IntAceptacionAdquiriente = item.Aceptacion;
                            objeto_bd.StrMotivoRechazo = item.MotivoRechazo;
                            objeto_bd.StrRutaXML = item.UrlXmlUbl;
                            objeto_bd.StrRutaPDF = item.UrlPdf;
                            objeto_bd.StrUrlAnexos = item.UrlAnexo;
                            objeto_bd.IntVersionFe = (short)item.IdVersionDian;
                            cufe = item.Cufe;

                            if (!string.IsNullOrEmpty(item.UrlAuditoria))
                                objeto_bd.StrUrlAuditoria = item.UrlAuditoria;

                            objeto_bd.IntProcesoFinalizado = item.ProcesoFinalizado;

                            if (item.Error == null && !string.IsNullOrEmpty(objeto_bd.Strmensaje))
                            {
                                if (item.IdProceso > 5)
                                {
                                    objeto_bd.Strmensaje = string.Empty;
                                    if (item.EstadoDian != null)
                                    {
                                        objeto_bd.Strmensaje = string.Format("Respuesta DIAN: {0} - Cod. {1}", item.EstadoDian.Descripcion, item.EstadoDian.CodigoRespuesta);
                                    }

                                }

                            }
                            else
                            {
                                if (item.EstadoDian != null)
                                    objeto_bd.Strmensaje = string.Format("Respuesta DIAN: {0} - Cod. {1}", item.EstadoDian.Descripcion, item.EstadoDian.CodigoRespuesta);
                            }

                        }

                    }

                    if (Actualizar == true)
                    {
                        objeto_bd = this.Edit(objeto_bd);

                        if (objeto_bd.IntProceso > 2 && objeto_bd.IntProceso < 92)
                        {
                            //Actualiza documento el CUFE
                            try
                            {
                                Ctrl_Documentos _doc = new Ctrl_Documentos(autenticacion);
                                TblDocumentos obj_doc = _doc.ConsultarPorCodigo(objeto_bd.IdSeguridad);
                                if (string.IsNullOrEmpty(obj_doc.StrFacturaECufe) || !obj_doc.StrFacturaECufe.Equals(cufe))
                                {
                                    obj_doc.StrFacturaECufe = cufe;
                                    _doc.Edit(obj_doc);
                                }
                            }
                            catch (Exception)
                            {
                            }
                        }
                    }


                    //Actualizar url por el proceso de blog
                    ///Si la URL local es diferente a la url de HGIDocs, entonces actualizamos el documento.
                    if (objeto_bd.StrRutaXML != item.UrlXmlUbl || objeto_bd.StrRutaPDF != item.UrlPdf)
                    {
                        objeto_bd.StrRutaXML = item.UrlXmlUbl;
                        objeto_bd.StrRutaPDF = item.UrlPdf;
                        objeto_bd.StrUrlAnexos = item.UrlAnexo;
                        objeto_bd = this.Edit(objeto_bd);
                    }

                }

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto_bd != null)
                {
                    mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto_bd.IntTransaccion, objeto_bd.IntDocumento);
                }
                else
                {
                    mensaje_adicional = e.Message;
                }

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
        }


        /// <summary>
        /// Obtiene todos los documentos Pendientes por Enviar
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFacturaE> ConsultarPendientes(string codigo_transaccion)
        {
            var datos = (from item in context.TblFacturaE.AsNoTracking()
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && item.IntTransaccion.Equals(codigo_transaccion)
                      && (item.IntProceso == 0 || (item.IntProceso > 91 && item.IntProceso < 95))
                      && (item.IntEstado == 0)
                         //&& (item.TblDocumentos.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo)
                         //&& (item.TblDocumentos.DatFecha.Month >)
                         select item).OrderBy(x => x.IntDocumento).ToList();

            return datos;
        }


        /// <summary>
        /// Obtiene todos los documentos Pendientes por Enviar
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFacturaE> ConsultarPorFechas(string codigo_transaccion, DateTime fecha_ini, DateTime fecha_fin)
        {

            fecha_ini = fecha_ini.Date;

            fecha_fin = new DateTime(fecha_fin.Year, fecha_fin.Month, fecha_fin.Day, 23, 59, 59, 999);

            var datos = (from item in context.TblFacturaE.AsNoTracking()
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && (item.IntProceso > 0)
                               && (item.IntEstado > 0)
                             //&& (item.TblDocumentos.IntAno == this.autenticacion.App_Parametros.UsuarioAnyo)
                             && (item.TblDocumentos.DatFecha >= fecha_ini && item.TblDocumentos.DatFecha <= fecha_fin)
                         select item).OrderByDescending(x => x.IntDocumento).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public List<TblFacturaE> Consultar()
        {
            var datos = (from item in context.TblFacturaE.AsNoTracking()
                         select item).ToList();

            return datos;
        }

        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public TblFacturaE ConsultarPorCodigo(string codigo_transaccion, int documento)
        {
            var datos = (from item in context.TblFacturaE
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IntTransaccion.Equals(codigo_transaccion)
                               && item.IntDocumento == documento
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene un documento por guid de seguridad
        /// </summary>
        /// <param name="id_seguridad">Guid de seguridad</param>
        /// <returns>TblDocumentos</returns>
        public TblFacturaE ConsultarPorCodigo(Guid id_seguridad)
        {
            var datos = (from item in context.TblFacturaE
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            return datos;
        }

        /// <summary>
        /// Obtiene los datos por una lista de Guids
        /// </summary>
        /// <param name="list_id_seguridad"></param>
        /// <returns></returns>
        public List<TblFacturaE> Consultar(List<Guid> list_id_seguridad)
        {
            List<TblFacturaE> datos = (from item in context.TblFacturaE.AsNoTracking()
                                       where list_id_seguridad.Contains(item.IdSeguridad)
                                       select item).ToList();

            return datos;
        }


        public List<TblFacturaE> ActualizarEstadoDocumento(List<Guid> list_id_documento, string idtransaccion, bool actualizapdf = false)
        {
            List<TblFacturaE> objeto_retorno = null;
            int cant_doc_peticion = 100;
            List<Guid> paquete_peticion = null;
            int LotePeticion = 0;

            try
            {
                List<TblFacturaE> list_doc_enviados = Consultar(list_id_documento);

                List<Guid> list_doc_consulta = new List<Guid>();

                if (!actualizapdf)
                {
                    list_doc_consulta = list_doc_enviados.Where(v => v.IntProceso != 99 && v.IntProcesoFinalizado == 0).Select(x => x.IdSeguridad).ToList();
                }
                else
                {
                    list_doc_consulta = list_doc_enviados.Select(x => x.IdSeguridad).ToList();
                }

                if (list_doc_consulta.Count > 0)
                {
                    if (list_doc_consulta.Count <= cant_doc_peticion)
                    {
                        ConsultarEstadoFE(list_doc_consulta, idtransaccion);
                    }
                    else
                    {
                        foreach (Guid item in list_doc_consulta)
                        {
                            LotePeticion += 1;
                            paquete_peticion.Add(item);
                            if (paquete_peticion.Count == cant_doc_peticion)
                            {
                                ConsultarEstadoFE(paquete_peticion, idtransaccion);
                                paquete_peticion = new List<Guid>();

                            }
                            else if (LotePeticion == list_doc_consulta.Count)
                            {
                                ConsultarEstadoFE(paquete_peticion, idtransaccion);
                            }
                        }
                    }
                }
                else
                {
                    throw new ApplicationException("No se encontraron datos para actualizar en FactuaE.");
                }

                objeto_retorno = Consultar(list_id_documento);


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                //if (objeto_retorno != null)
                //	mensaje_adicional = string.Format("Transaccion '{0}' - Documento '{1}'", objeto_retorno.IntTransaccion, objeto_retorno.IntDocumento);

                try
                {
                    Cl_RegistroLog.Guardar(idtransaccion, "documentos_electronicos", e.Message, e.InnerException.Message);
                }
                catch (Exception)
                {

                    Cl_RegistroLog.Guardar(idtransaccion, "documentos_electronicos", e.Message, e.Message);
                }

                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }


        public void ConsultarEstadoFE(List<Guid> list_id_documento, string idtransaccion, bool compra_electronica = false, Guid id_compra_guid = new Guid(), string nit_tercero = "")
        {
            //List<TblFacturaE> objeto_respuesta = null;

            List<DocumentoRespuesta> respuesta_Fe = new List<DocumentoRespuesta>();

            var obeto_respuesta_Fe = (dynamic)null;
            int tipo_doc = 1;

            Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(autenticacion);
            TblTransacciones transaccion = _transaccion.Consultar(idtransaccion);


            if (transaccion.IntTipoDocumentoElectronico != 6)
            {
                if (transaccion == null || transaccion.IntTipoDocumentoElectronico == 0 || transaccion.IntEstadoFacturaE == 0)
                    throw new ApplicationException("Transacción mal parametrizada");
            }

            //Obtengo el serial de FE de la empresa
            Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);
            TblEmpresas empresa = _empresa.Consultar(this.autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            if (empresa == null || string.IsNullOrEmpty(empresa.StrSerialFacturaE))
                throw new ApplicationException("No se encontro Serial de FE configurado en la Empresa");

            //Proceso para validar que tipo de documento se va a enviar
            if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.DocumentoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.FacturaExportacion.GetHashCode())
            {
                tipo_doc = TipoDocumentoElectronico.Factura.GetHashCode();
            }
            else
            {
                if (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode())
                {
                    tipo_doc = TipoDocumentoElectronico.NotaCredito.GetHashCode();
                }
                else
                {
                    tipo_doc = transaccion.IntTipoDocumentoElectronico == 6 ? 1 : transaccion.IntTipoDocumentoElectronico;
                }
            }

            //Proceso para Obtener ruta de la plataforma segun el ambiente configurado en la transaccion
            AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(transaccion.IntEstadoFacturaE);

            // obtiene el parámetro de configuración para consultar la URL de Plataforma
            string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

            Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
            string url_plataforma = clase_configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 1);

            //Convierto el listado de guid a un string separado por comas
            string list_doc_peticion = Cl_Coleccion.ConvertirListGuidToString(list_id_documento, ",");

            //objeto_respuesta = Actualizar(obeto_respuesta_Fe, transaccion);
            if (compra_electronica)
            {
                List<HGInetFeAPI.ServicioFactura.FacturaConsulta> respuesta_consulta = new List<HGInetFeAPI.ServicioFactura.FacturaConsulta>();

                respuesta_consulta = Ctl_Factura.ObtenerPorIdSeguridadAdquiriente(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, list_doc_peticion);
                obeto_respuesta_Fe = respuesta_consulta;

                if (obeto_respuesta_Fe.Count != 0)
                    ActualizarDocAdquiriente(id_compra_guid, obeto_respuesta_Fe);
            }
            else
            {
                respuesta_Fe = HGInetFeAPI.Ctl_Documentos.ObtenerPorCodigoRegistro(url_plataforma, empresa.StrSerialFacturaE, empresa.StrNit, list_doc_peticion, tipo_doc);
                obeto_respuesta_Fe = respuesta_Fe;
                Actualizar(obeto_respuesta_Fe, transaccion);
            }

            //return objeto_respuesta;
        }

        public void ActualizarDocAdquiriente(Guid codigo, object obj_respuesta_Fe)
        {
            if (obj_respuesta_Fe == null)
                throw new ApplicationException("No se encontraron datos.");

            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            //Guid new_codigo = new Guid(codigo);

            var respuesta_Fe = (dynamic)null;

            respuesta_Fe = obj_respuesta_Fe;

            TblDocumentosAdquiriente doc = null;

            foreach (var item in respuesta_Fe)
            {
                doc = context.TblDocumentosAdquiriente.Where(x => x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && x.IdSeguridad == codigo).FirstOrDefault();

                if (doc != null)
                {
                    string Strsql = "Update TblDocumentosAdquiriente set StrRutaXML = '" + item.UrlXmlUbl + "'" + Environment.NewLine;
                    Strsql += "WHERE TblDocumentosAdquiriente.IntEmpresa = '" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + "'" + Environment.NewLine;
                    Strsql += "AND TblDocumentosAdquiriente.IdSeguridad = '" + codigo + "'" + Environment.NewLine;
                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }

            }


        }


        /// <summary>
        /// Obtiene un documento por guid de seguridad para retorna la ruta PDF
        /// </summary>
        /// <param name="id_seguridad">Guid de seguridad</param>
        /// <returns>ruta PDF</returns>
        public string ConsultarPdf(Guid id_seguridad)
        {
            var datos = (from item in context.TblFacturaE
                         where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
                               && item.IdSeguridad == id_seguridad
                         select item).FirstOrDefault();

            if (datos != null)
            {
                return datos.StrRutaPDF;
            }
            else
            {
                return null;
            }


        }


        #region Adquiriente


        public string ConsultarRutaAdquriente(int documento, string doc_ref, string tercero, string transaccion)
        {

            List<Guid> guids = new List<Guid>();

            try
            {
                string ruta_pdf = "";
                string ruta_xml = "";
                Guid IdRegistro = new Guid();
                Guid IdSeguridad = new Guid();
                TblDocumentosAdquiriente doc_adquiriente = context.TblDocumentosAdquiriente.Where(x => x.IntDocAdquiriente == doc_ref && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && x.StrTercero == tercero && x.IntTransaccion == transaccion && x.IntDocumento == documento).FirstOrDefault();

                if (doc_adquiriente != null)
                {
                    ruta_xml = doc_adquiriente.StrRutaXML;
                    IdRegistro = new Guid(doc_adquiriente.StrIdRegistro);
                    IdSeguridad = doc_adquiriente.IdSeguridad;
                }

                if (!string.IsNullOrEmpty(ruta_xml))
                {
                    ruta_pdf = ruta_xml.Replace(".xml", ".pdf");

                    try
                    {
                        if (ruta_pdf.Contains("mifacturaenlinea") || ruta_pdf.Contains("files.hgidocs"))
                        {
                            throw new ApplicationException("Ir a actualizar HGIDocs");
                        }

                        HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format(ruta_pdf));

                        request.Method = "GET";

                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                        HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            return ruta_pdf;
                        }
                    }
                    catch (Exception)
                    {
                        guids.Add(IdRegistro);
                        ConsultarEstadoFE(guids, transaccion, true, IdSeguridad, tercero);

                        ruta_xml = context.TblDocumentosAdquiriente.Where(x => x.IntDocAdquiriente == doc_ref && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa && x.StrTercero == tercero && x.IntTransaccion == transaccion && x.IntDocumento == documento).Select(x => x.StrRutaXML).FirstOrDefault();
                        if (!string.IsNullOrEmpty(ruta_xml))
                        {
                            ruta_pdf = ruta_xml.Replace(".xml", ".pdf");
                        }
                        else
                        {
                            ruta_pdf = "";
                        }
                    }
                }
                else
                {
                    throw new ApplicationException("No se encuentra PDF almacenado para este documento");
                }

                return ruta_pdf;

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public DataTable Adquiriente(int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado, string url_fe)
        {
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();
                Ctrl_Documentos _ctrl_docfe = new Ctrl_Documentos(autenticacion);
                _ctrl_docfe.Adquiriente(tipo_documento, fecha_inicio, fecha_fin, estado, url_fe);

                //Consulta
                Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(autenticacion);
                DataTable dt = ctrl_documento.ConsultaDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin, 1);

                return dt;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public DataTable ConsultaDocAdquiriente(int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado)
        {
            try
            {
                Ctrl_Documentos _ctrl_docfe = new Ctrl_Documentos(autenticacion);
                string sql_select = _ctrl_docfe.SqlConsultaDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin.AddDays(1), estado);

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

                dt = CMD.SelectSqlDataSet(sql_select, "TB1").Tables[0];

                return dt;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public DataTable ConsultaGestionDocAdquiriente(int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin, int estado)
        {
            try
            {
                Ctrl_Documentos _ctrl_docfe = new Ctrl_Documentos(autenticacion);
                string sql_select = _ctrl_docfe.SqlConsultaGestionDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin.AddDays(1), estado);

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

                dt = CMD.SelectSqlDataSet(sql_select, "TB1").Tables[0];

                return dt;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void EliminarConsultadosAdquiriente(DataTable Datos)
        {
            try
            {
                string Strsql = "";
                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                foreach (DataRow row in Datos.Rows)
                {
                    string strIdDocumento = row["IdDocumento"].ToString();

                    Strsql = "delete from TblDocumentosAdquiriente" + Environment.NewLine;
                    Strsql += " where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                    Strsql += "AND StrIdRegistro = '" + strIdDocumento + "';";

                    HGICtrlUtilidades.Funciones.Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool ProcesarDocumentosAdquiriente(DataTable datos, string codigo_transaccion)
        {
            try
            {
                Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                if (datos_empresa != null)
                {
                    if (string.IsNullOrWhiteSpace(datos_empresa.StrSerialFacturaE))
                        throw new ApplicationException("La empresa no tiene configurada facturación electrónica");
                }

                string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                Cl_Configuraciones _configuraciones = new Cl_Configuraciones();

                AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(1);
                string url_fe = _configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, 2);

                if (string.IsNullOrWhiteSpace(url_fe))
                    throw new ApplicationException("La empresa no tiene configurada facturación electrónica");

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                FworkHgi.Cl_VariablesGlobales.StrUrlProvFacturaE = url_fe;
                FworkHgi.Cl_Versiones.EstablecerConfiguracionRegional();

                HGIFe.Ctrl_FacturaE.CrearDocumento(datos, codigo_transaccion, false, ref obj_variables_globales);

                return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public DataTable MarcarDocsProcesadosAdquiriente(DataTable datos, int tipo_documento, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

                Ctrl_Documentos ctrl_DocFe = new Ctrl_Documentos(autenticacion);


                if (datos.Rows.Count > 0)
                {
                    for (int i = 0; i <= datos.Rows.Count - 1; i++)
                        //HGIFe.Ctrl_FacturaE.ActualizaDocAdquiernte(datos.Rows[i]["IdDocumento"].ToString(), "0", 0, string.Empty,1,ref obj_variables_globales);
                        ctrl_DocFe.ActualizaDocAdquiriente(datos.Rows[i]["IdDocumento"].ToString(), "0", "0", string.Empty, 1);

                }

                //Consulta
                Ctrl_DocumentosElectronicos ctrl_documento = new Ctrl_DocumentosElectronicos(autenticacion);
                DataTable dt = ctrl_documento.ConsultaDocAdquiriente(tipo_documento, fecha_inicio, fecha_fin, 1);

                return dt;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion


    }
}
