using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using static HGICtrlGeneral.HGIErp_Funciones.Cl_FuncionesBDErp;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocPagosApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Pagos };

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosDocumentos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.DocumentosPagos; //Permiso administrativo
                    break;
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultaGeneral")]
		public HttpResponseMessage ConsultaGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                List<TblDocPagos> documentos = _documento.ConsultarGeneral(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero);

                object resultado;

                //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                //obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                //Resultado de validación con permisos
                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = documentos.Select(d => new
                    {
                        d.IdSeguridad,
                        IntTransaccion = string.Format("{0}-{1}", d.IntTipoRecibo, d.TblTransacciones.StrDescripcion),
                        StrTransaccion = d.IntTipoRecibo,
                        d.IntRecibo,
                        d.DatFecha,
                        d.StrTercero,
                        Nombre_Tercero = (d.TblTerceros != null) ? d.TblTerceros.StrNombre : "",
                        IntBanco = _documento.GetPagoTotalBanco(d.IntTipoRecibo, d.IntRecibo),
                        IntPago = _documento.GetPagoTotalDetalle(d.IntTipoRecibo, d.IntRecibo),
                        //IntBanco = Cl_FuncionesBD.GetPagoTotalBanco(d.IntTipoRecibo, d.IntRecibo, ref obj_variables_globales),
                        //IntPago = Cl_FuncionesBD.GetPagoTotalDetalle(d.IntTipoRecibo, d.IntRecibo, ref obj_variables_globales),
                        //IntDiferencia = (Cl_FuncionesBD.GetPagoTotalBanco(d.IntTipoRecibo, d.IntRecibo, ref obj_variables_globales) - Cl_FuncionesBD.GetPagoTotalDetalle(d.IntTipoRecibo, d.IntRecibo, ref obj_variables_globales))
                    })
                };
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        // GET: api/DocumentosApi
        //[JwtAuthentication]
        //[HttpGet]
        //[Route("api/DocPagos/ConsultarPorDocumento")]
        //public HttpResponseMessage ConsultarPorDocumento(Guid id_seguridad)
        //{
        //	try
        //	{
        //		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

        //		Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

        //		TblDocPagos documento = _documento.ConsultarPorCodigo(id_seguridad);

        //		if (documento == null)
        //			throw new ApplicationException("Documento no encontrado");

        //		//Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
        //		//**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
        //		//Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
        //		var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


        //		var resultado = Convertir(documento, string.Empty, auth, habilitar_documento);

        //		//Respuesta exitosa
        //		return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //	}
        //	catch (ExcepcionHgi e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //	}
        //	catch (Exception e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //	}


        //}

		// GET: api/DocumentosApi
		
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultarPorDocumento")]
		public HttpResponseMessage ConsultarPorDocumento(string codigo_transaccion, int codigo_documento)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                TblDocPagos documento = _documento.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

                if (documento == null)
                    throw new ApplicationException("Documento no encontrado");

                var habilitar_documento = validar_documento(documento, auth);

                var resultado = Convertir(documento, string.Empty, auth, habilitar_documento, null);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultarCarteraTercero")]
		public HttpResponseMessage ConsultarCarteraTercero(string codigo_transaccion, int codigo_documento, string codigo_tercero, bool valida_permiso = true)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Transacciones _Transacciones = new Ctrl_Transacciones(auth);
                TblTransacciones transaccion = _Transacciones.Consultar(codigo_transaccion);
                Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(auth);

                List<ResumenCartera> cart = _ProcesosAdmin.ObtenerCarteraPago(auth, transaccion, codigo_tercero, 1);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, cart);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultarPagoConsecutivo")]
		public HttpResponseMessage ConsultarPagoConsecutivo(string codigo_transaccion)
		{
			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                int consecutivo = _documento.ConsultarPagoConsecutivo(codigo_transaccion);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, consecutivo);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocPagos/Insertar")]
        public HttpResponseMessage Insertar(TblDocPagos documento)
        {

			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(auth);

                Ctrl_Transacciones ctrl_T = new Ctrl_Transacciones(auth);
                int maneja_consecutivo = ctrl_T.Consultar(documento.IntTipoRecibo).IntManConsecutivo;

                if (maneja_consecutivo == 1 || documento.IntRecibo == 0)
                {
                    documento.IntRecibo = _documento.ConsultarPagoConsecutivo(documento.IntTipoRecibo) + 1;
                }

                documento.IdSeguridad = Guid.NewGuid();
                documento.IntVinculado = "0";

                //Se realiza validacion para saber si la vista de pagos se esta usando desde el POS o el admin
                if (auth.App_Codigo != 26)
                {
                    documento.IntCaja = "0";
                }


                //SE AGREGA TEMPORAL MIENTRAS SE AGREGA FUNCIONALIDAD DE MANEJO DE MONEDA EN PAGOS
                documento.StrMoneda = (string.IsNullOrEmpty(documento.StrMoneda)) ? "0" : documento.StrMoneda;

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                bool Guardo = _ProcesosAdmin.GuardarPago(documento, obj_variables_globales);

                if (!Guardo)
                {
                }

                TblDocPagos pago = _documento.ConsultarPorCodigo(documento.IntTipoRecibo, documento.IntRecibo);

                if (pago == null)
                    throw new ApplicationException("Documento no encontrado");

                try
                {
                    //pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo, ref obj_variables_globales));
                    pago.IntPago = Convert.ToDecimal(_documento.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                pago = _documento.Actualizar(pago);


                var resultado = Convertir(pago, "", auth, true, obj_variables_globales);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/DocPagos/Actualizar")]
        public HttpResponseMessage Actualizar(TblDocPagos documento)
        {

			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                TblDocPagos pago = new TblDocPagos();

                //pago = _documento.ConsultarPorCodigo(documento.IdSeguridad, true);
                pago = _documento.ConsultarPorClave(documento.IntTipoRecibo, documento.IntRecibo, true);

                pago.DatFecha = documento.DatFecha;
                pago.DatFechaPago = documento.DatFechaPago;
                pago.StrObservaciones = documento.StrObservaciones;
                pago.IdSeguridad = documento.IdSeguridad;
                pago.StrTercero = documento.StrTercero;

                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                try
                {
                    //pago.IntPago = Convert.ToDecimal(Cl_FuncionesBD.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo, ref obj_variables_globales));
                    pago.IntPago = Convert.ToDecimal(_documento.GetPagoTotalBanco(pago.IntTipoRecibo, pago.IntRecibo));

                    //Cl_RegistroLog.Guardar("Pagos", "Pagos", "pago.IntPago ", pago.IntPago.ToString());
                }
                catch (Exception ex)
                {
                    throw ex;
                }

                pago = _documento.Actualizar(pago);

                if (pago == null)
                    throw new ApplicationException("Documento no encontrado");

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                //guarda el mensaje de excepcion si genera la contabilidad
                string msg_excep = string.Empty;

                //Proceso de Contabilizacion en Linea
                if (empresa.IntInterfazLinea == 1)
                {
                    try
                    {
                        Cl_Contabilizacion.ProcesoHappgi_web(documento.IntRecibo, documento.IntTipoRecibo, auth, ref msg_excep, ref obj_variables_globales);
                    }
                    catch (Exception e)
                    {
                        msg_excep = e.Message;
                    }
                }

                var habilitar_documento = validar_documento(documento, auth);

                var resultado = Convertir(pago, msg_excep, auth, habilitar_documento, obj_variables_globales);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        //[JwtAuthentication]
        //[HttpPut]
        //[Route("api/Documentos/Actualizar")]
        //public HttpResponseMessage Actualizar(TblDocumentos TblDocumentos)
        //{

        //	try
        //	{
        //		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

        //		HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

        //		//Guardamos registro
        //		TblDocumentos documento = _documento.Actualizar(TblDocumentos);

        //		HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
        //		TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
        //		//HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

        //		//guarda el mensaje de excepcion si genera la contabilidad
        //		string msg_excep = string.Empty;

        //		//Proceso de Contabilizacion en Linea
        //		if (empresa.IntInterfazLinea == 1)
        //		{
        //			try
        //			{
        //				FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(documento.IntDocumento, documento.IntTransaccion, auth, ref msg_excep);
        //			}
        //			catch (Exception e)
        //			{
        //				msg_excep = e.Message;
        //			}
        //		}


        //		var resultado = Convertir(documento, msg_excep, auth, true);
        //		//Respuesta correcta
        //		return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //	}
        //	catch (ExcepcionHgi e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //	}
        //	catch (Exception e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //	}

        //}

        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DocPagos/Eliminar")]
        public HttpResponseMessage Eliminar(Guid doc_idSeguridad)
        {

			try
			{
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                TblDocPagos documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

                _documento.Eliminar(documento);

                string mensaje = "Documento Eliminado con Exito";

                return Request.CreateResponse(HttpStatusCode.OK, mensaje);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        /// <summary>
        /// Convertir la respuesta de documentos
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="msg_excep"></param>
        /// <param name="auth"></param>
        /// <returns></returns>
        public static object Convertir(TblDocPagos documento, string msg_excep, ModeloAutenticacion auth, bool habilitar_documento, ObjVariablesGlobales obj_variables_globales)
        {

            if (documento == null)
            {
                throw new ApplicationException("No se encontro documento");
            }
            Ctrl_Transacciones _Transacciones = new Ctrl_Transacciones(auth);
            TblTransacciones transaccion = _Transacciones.Consultar(documento.IntTipoRecibo);
            Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(auth);
            Ctrl_DocPagos _docpagos = new Ctrl_DocPagos(auth);

            List<ResumenCartera> datos = _ProcesosAdmin.ObtenerCarteraPago(auth, transaccion, documento.StrTercero, 1);

            decimal total_pago = 0;
            decimal total_banco = 0;
            decimal total_diferencia = 0;

            try
            {
                HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();

                if (obj_variables_globales == null)
                {
                    obj_variables_globales = new ObjVariablesGlobales();
                    obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");
                }

                //total_banco = Cl_FuncionesBD.GetPagoTotalBanco(documento.IntTipoRecibo, documento.IntRecibo, ref obj_variables_globales);
                total_banco = _docpagos.GetPagoTotalBanco(documento.IntTipoRecibo, documento.IntRecibo);

                //total_pago = Cl_FuncionesBD.GetPagoTotalDetalle(documento.IntTipoRecibo, documento.IntRecibo, ref obj_variables_globales);
                total_pago = _docpagos.GetPagoTotalDetalle(documento.IntTipoRecibo, documento.IntRecibo);

                total_diferencia = (total_banco - total_pago);
            }
            catch (Exception)
            {

                throw;
            }

            try
            {
                //************ Se valida que no venga en null el concepto ya que genera error si viene de esa forma			
                foreach (var item in documento.TblDetallePagos)
                {
                    if (item.StrConcepto == null)
                    {
                        item.StrConcepto = "";
                    }
                }
                //************
            }

            catch (Exception)
            {
            }

            if (auth.App_Opcion_Usuario.Gestion == false && habilitar_documento == true && documento.Impresiones > 0)
            {
                habilitar_documento = false;
            }

            //SE AGREGA TEMPORAL MIENTRAS SE AGREGA FUNCIONALIDAD DE MANEJO DE MONEDA EN PAGOS
            documento.StrMoneda = (string.IsNullOrEmpty(documento.StrMoneda)) ? "0" : documento.StrMoneda;

            object resultado = new
            {
                habilitar_documento = habilitar_documento,
                mensaje_contable = msg_excep,
                documento.IntTipoRecibo,
                documento.IntRecibo,
                documento.StrTercero,
                documento.DatFecha,
                documento.DatFechaPago,
                documento.IdSeguridad,
                documento.StrMoneda,
                documento.StrObservaciones,
                IntPago = total_pago,// documento.TblDetallePagos.Where(x => x.IntNaturaleza == 2).Sum(x => x.IntPago),
                IntBanco = total_banco,//documento.TblForPagos.Sum(x => x.IntValor),
                IntDiferencia = total_diferencia,//(documento.TblForPagos.Sum(x => x.IntValor)) - (documento.TblDetallePagos.Where(x => x.IntNaturaleza == 2).Sum(x => x.IntPago)),
                detalles = documento.TblDetallePagos.Select(det => new
                {
                    Tr = det.IntTransaccion,
                    Doc = det.IntDocumento,
                    det.IdSeguridad,
                    Tipo = det.StrTipoCartera,
                    Cuota = det.IntCuota,
                    Grupo = det.StrGrupo,
                    Cpto = det.StrConcepto.ToString(),
                    StrCuentaNIIF = det.StrCuentaNIIF.ToString(),
                    StrCuentaPCGA = det.StrCuentaPCGA.ToString(),
                    N = det.IntNaturaleza.ToString(),
                    Tercero = det.StrTercero.ToString(),
                    DocRef = det.IntDocRef,
                    Valor = det.IntPago,
                    Base = det.IntBase,
                    Base2 = det.IntBase2,
                    Detalle = det.StrDetalle,
                    det.IntRegistro

                }).OrderBy(x => x.IntRegistro),
                banco = documento.TblForPagos.Select(banco => new
                {
                    banco.IdSeguridad,
                    FPago = banco.IntForPago.ToString(),
                    Banco = banco.StrBanco.ToString(),
                    DocRef = banco.StrDocumento.ToString(),
                    Valor = banco.IntValor,
                    N = banco.IntNaturaleza.ToString()
                }),
                cartera = datos,
                Permiso = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                }
            };

            return resultado;
        }

        /// <summary>
        /// Convertir la respuesta de documentos
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="msg_excep"></param>
        /// <param name="auth"></param>
        /// <returns></returns>
        public static bool validar_documento(TblDocPagos documento, ModeloAutenticacion auth)
        {

            var habilitar_doc = true;

            if (documento == null)
            {
                throw new ApplicationException("No se encontro documento");
            }

            if (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo)
            {
                habilitar_doc = false;
            }
            else
            {
                if (documento.DatFecha.Year != auth.App_Parametros.UsuarioAnyo)
                {
                    habilitar_doc = false;
                }
            }

            return habilitar_doc;
        }

        #region Servicios Web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosPagos/Crear")]
        public HttpResponseMessage Crear(List<DocumentoPagos> documentos_pagos)
        {
            try
            {
                if (documentos_pagos == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_pagos.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                // agrega los documentos de pagos
                Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(auth);
                List<DocumentoPagos> documentos_pagos_procesados = ctrl_DocPagos.Agregar(documentos_pagos);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_pagos_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosPagos/CrearDetalle")]
        public HttpResponseMessage CrearDetalle(List<PagoDetalle> documentos_pagos_detalle)
        {
            try
            {
                if (documentos_pagos_detalle == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_pagos_detalle.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_DetallePago ctrl_DetallePago = new Ctrl_DetallePago(auth);
                List<PagoDetalle> documentos_contables_detalle_procesados = ctrl_DetallePago.Agregar(documentos_pagos_detalle);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_contables_detalle_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosPagos/CrearMovimientoBancario")]
        public HttpResponseMessage CrearMovimientoBancario(List<PagoForma> documentos_movimiento_bancario)
        {
            try
            {
                if (documentos_movimiento_bancario == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_movimiento_bancario.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_FormasPago ctrl_FormasPago = new Ctrl_FormasPago(auth);
                List<PagoForma> movimiento_bancario_procesados = ctrl_FormasPago.Agregar(documentos_movimiento_bancario);

                return Request.CreateResponse(HttpStatusCode.OK, movimiento_bancario_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/DocumentosPagos/Actualizar")]
        public HttpResponseMessage Actualizar(List<DocumentoPagos> documentos_pagos)
        {
            try
            {
                if (documentos_pagos == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_pagos.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(auth);
                List<DocumentoPagos> documentos_pagos_procesados = ctrl_DocPagos.Actualizar(documentos_pagos);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_pagos_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/DocumentosPagos/ActualizarDetalle")]
        public HttpResponseMessage ActualizarDetalle(List<PagoDetalle> documentos_pagos_detalle)
        {
            try
            {
                if (documentos_pagos_detalle == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_pagos_detalle.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                // actualiza los documentos de pagos
                Ctrl_DetallePago ctrl_DetallePago = new Ctrl_DetallePago(auth);
                List<PagoDetalle> documentos_contables_detalle_procesados = ctrl_DetallePago.Actualizar(documentos_pagos_detalle);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_contables_detalle_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/DocumentosPagos/ActualizarMovimientoBancario")]
        public HttpResponseMessage ActualizarMovimientoBancario(List<PagoForma> documentos_movimiento_bancario)
        {
            try
            {
                if (documentos_movimiento_bancario == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_movimiento_bancario.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_MovimientoBancario ctrl_MovimientoBancario = new Ctrl_MovimientoBancario(auth);
                List<PagoForma> movimiento_bancario_procesados = ctrl_MovimientoBancario.Actualizar(documentos_movimiento_bancario);

                return Request.CreateResponse(HttpStatusCode.OK, movimiento_bancario_procesados);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("Api/DocumentosPagos/EliminarDetalle")]
        public HttpResponseMessage EliminarDetalle(string codigo_transaccion, int numero_documento, string registro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new ArgumentException("El Código de la Transacción es obligatorio.");
                if (codigo_transaccion.Equals("*"))
                    throw new ArgumentException("El Código de la Transacción no puede ser * (asterisco).");
                if (numero_documento == null || numero_documento <= 0)
                    throw new ArgumentException("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(registro))
                    throw new ArgumentException("El Registro es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Eliminar, User);

                // elimina los detalles documentos de pagos
                Ctrl_DetallePago ctrl_DetallePago = new Ctrl_DetallePago(auth);
                ctrl_DetallePago.EliminarDetalle(Convert.ToInt16(auth.App_Parametros.UsuarioCodigoEmpresa), codigo_transaccion, numero_documento, registro);

                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.eliminacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentosPagos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("La Transacción es obligatoria.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Tercero es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(auth);
                List<TblDocPagos> documentos_pagos = ctrl_DocPagos.ConsultarLista(codigo_transaccion, numero_documento, tercero, fecha_inicial, fecha_final);

                var datos = (from documento_pago in documentos_pagos select ctrl_DocPagos.Convertir(documento_pago, true)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentosPagos/HistorialPagos")]
        public HttpResponseMessage HistorialPagos(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("La Transacción es obligatoria.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Tercero es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(auth);
                List<TblDocPagos> documentos_pagos = ctrl_DocPagos.HistorialPagos(codigo_transaccion, numero_documento, tercero, fecha_inicial, fecha_final, tipo_pago);

                var datos = (from documento_pago in documentos_pagos select ctrl_DocPagos.Convertir(documento_pago, false)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentosPagos/ObtenerDetallado")]
        public HttpResponseMessage ObtenerDetallado(string codigo_transaccion, string numero_documento, string tercero, DateTime fecha_inicial, DateTime fecha_final, int tipo_pago)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("La Transacción es obligatoria.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Tercero es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("La Fecha Inicial es obligatoria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha Final es obligatoria.");
                if (fecha_final < fecha_inicial)
                    throw new Exception("La Fecha Final no puede ser menor que la Fecha Inicial.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DocPagos ctrl_DocPagos = new Ctrl_DocPagos(auth);
                List<PagoDetallado> documentos_pagos = ctrl_DocPagos.ObtenerDetallado(codigo_transaccion, numero_documento, tercero, fecha_inicial, fecha_final, tipo_pago);

                return Request.CreateResponse(HttpStatusCode.OK, documentos_pagos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

        #region Recaudo PV

        //DTO para el objeto de la petición
        public class InsertarPagoCompletoRequest
        {
            public string Transaccion_Pago { get; set; }
            public string Tercero { get; set; }
            public string Forma_Pago { get; set; }
            public string Banco { get; set; }
            public string Concepto { get; set; }
            public string Caja { get; set; }
            public List<TblDetallePagos> Pagos { get; set; }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocPagos/InsertarPagoCompleto")]
        public HttpResponseMessage InsertarPagoCompleto(InsertarPagoCompletoRequest req)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                Cl_FuncionesBDErp obj_Funcionesbd = new Cl_FuncionesBDErp(auth);

                //Se hacen validaciones tempranas
                if (req == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "El cuerpo de la solicitud es nulo.");

                if (string.IsNullOrWhiteSpace(req.Transaccion_Pago))
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Transaccion es obligatoria.");

                if (string.IsNullOrWhiteSpace(req.Tercero))
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Tercero es obligatorio.");

                if (string.IsNullOrWhiteSpace(req.Caja))
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "La caja es obligatoria");

                if (string.IsNullOrWhiteSpace(req.Forma_Pago))
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Forma de pago no puede estar vacía.");                

                string intTurno = obj_Funcionesbd.GetCajaTurno(req.Caja);

                if (intTurno == null)
                    throw new ArgumentException("La caja indicada no existe.");

                Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);

                TblTransacciones transaccion_documento = _transaccion.Consultar(req.Transaccion_Pago);

                if (transaccion_documento == null)
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "La transacción indicada no existe.");

                // Encabezado pago                
                TblDocPagos documento_pago = _documento.InsertarEncabezadoPago(req.Transaccion_Pago, req.Tercero, req.Caja);

                //Se consulta el pago para validar que si se haya creado
                TblDocPagos pago = _documento.ConsultarPorCodigo(documento_pago.IntTipoRecibo, documento_pago.IntRecibo);

                if (pago == null)
                    throw new ApplicationException("Documento no encontrado");

                //Detalle pago
                var valor_pagado = _documento.InsertarDetallePago(pago.IntTipoRecibo, pago.IntRecibo, req.Pagos, req.Concepto, transaccion_documento, req.Tercero);

                //Movimiento Bancario
                if (valor_pagado != 0)
                {
                    _documento.InsertaMvtoBancario(pago.IntTipoRecibo, pago.IntRecibo, Convert.ToInt16(req.Forma_Pago), req.Banco, req.Caja, intTurno, valor_pagado, transaccion_documento);
                }

                return Request.CreateResponse(HttpStatusCode.OK, "OK");

            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion

    }
}
