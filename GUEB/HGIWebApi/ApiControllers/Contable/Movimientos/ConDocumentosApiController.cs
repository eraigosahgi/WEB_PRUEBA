using HGICtrlContable.Movimientos;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Contable.Movimientos
{
	public class ConDocumentosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.ConDocumentosContables;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_DocumentosContables };


        [JwtAuthentication]
		[HttpGet]
		[Route("api/ConDocumentos/ConsultaGeneral")]
		public HttpResponseMessage ConsultaGeneral(string codigo_comprobante, DateTime fecha_inicial, DateTime fecha_final, string numero_documento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ConDocumentos _condocumento = new Ctrl_ConDocumentos(auth);

				List<TblConDocumentos> documentos = _condocumento.ConsultarGeneral(codigo_comprobante, fecha_inicial, fecha_final, numero_documento);

				object resultado;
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
						//IntDocumento = string.Format("{0}{1}", (string.IsNullOrEmpty(d.TblTransacciones.StrPrefijo) ? "" : string.Format("{0} - ", d.TblTransacciones.StrPrefijo)), d.IntDocumento),
						d.DatFecha,
						d.IntDocumento,
						d.IntEstado,
						d.StrComprobante,
						Comprobante = d.TblComprobantes.StrDescripcion,
						d.Impresiones,
						d.IntValor,
						debito = d.TblConDetalleDocumentos.Sum(x => x.IntDebito),
						credito = d.TblConDetalleDocumentos.Sum(x => x.IntCredito),
						diferencia = d.TblConDetalleDocumentos.Sum(x => x.IntCredito) - d.TblConDetalleDocumentos.Sum(x => x.IntDebito)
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


		// GET: api/ConDocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConDocumentos/Consultar")]
		public HttpResponseMessage Consultar(string codigo_comprobante)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _condocumento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				List<TblConDocumentos> documentos = _condocumento.Consultar(codigo_comprobante);

				object resultado;
				//Resultado de validación con permisos
				resultado = documentos.Select(d => new
				{
					d.IdSeguridad,
					d.StrComprobante,
					d.IntDocumento,
					d.DatFecha,
					Comprobante = d.TblComprobantes.StrDescripcion,
					debito = d.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = d.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = d.TblConDetalleDocumentos.Sum(x => x.IntCredito) - d.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
				});

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		// GET: api/ConDocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConDocumentos/ConsultarPorDocumento")]
		public HttpResponseMessage ConsultarPorDocumento(Guid id_seguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _condocumento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				TblConDocumentos documento = _condocumento.ConsultarPorCodigo(id_seguridad);

				if (documento == null)
					throw new ApplicationException("Documento no encontrado");

				//Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
				//**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
				//Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				//Resultado de validación con permisos
				var resultado = new
				{
					habilitar_documento,
					documento.IdSeguridad,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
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


		// GET: api/ConDocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConDocumentos/ConsultarPorDocumento")]
		public HttpResponseMessage ConsultarPorDocumento(string codigo_comprobante, int codigo_documento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ConDocumentos _condocumento = new Ctrl_ConDocumentos(auth);

				TblConDocumentos documento = _condocumento.ConsultarPorCodigo(codigo_comprobante, codigo_documento);

				if (documento == null)
					throw new ApplicationException("Documento no encontrado");

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				//Resultado de validación con permisos
				var resultado = new
				{
					habilitar_documento,
					documento.IdSeguridad,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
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

		[JwtAuthentication]
		[HttpPost]
		[Route("api/ConDocumentos/Insertar")]
		public HttpResponseMessage Insertar(TblConDocumentos TblconDocumentos)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _condocumento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				//Guardamos registro
				TblConDocumentos documento = _condocumento.Insertar(TblconDocumentos);

				documento = _condocumento.ConsultarPorCodigo(TblconDocumentos.StrComprobante, TblconDocumentos.IntDocumento);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.IdSeguridad,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
				};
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
		[HttpGet]
		[Route("api/ConDocumentos/DuplicarComprobante")]
		public HttpResponseMessage DuplicarComprobante(string comprobante, int documento_actual, string comprobante_referencia, int documento_referencia)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle _condocumento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle(auth);

				//Guardamos registro
				TblConDocumentos documento = new TblConDocumentos();

				documento = _condocumento.DuplicarComprobante(comprobante, documento_actual, comprobante_referencia, documento_referencia);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.IdSeguridad,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
				};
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
		[Route("api/ConDocumentos/Actualizar")]
		public HttpResponseMessage Actualizar(TblConDocumentos TblConDocumentos)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _condocumento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				//Guardamos registro
				TblConDocumentos documento = _condocumento.Actualizar(TblConDocumentos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.IdSeguridad,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
				};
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
		[HttpDelete]
		[Route("api/ConDocumentos/Eliminar")]
		public HttpResponseMessage Eliminar(Guid doc_idSeguridad)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _condocumento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				TblConDocumentos documento = _condocumento.ConsultarPorCodigo(doc_idSeguridad);

				_condocumento.Eliminar(documento);

				return Request.CreateResponse(HttpStatusCode.OK, _condocumento);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosContables/Crear")]
        public HttpResponseMessage Crear(List<DocumentoContable> documentos_contables)
        {
            try
            {
                if (documentos_contables == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_contables.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_ConDocumentos ctrl_ConDocumentos = new Ctrl_ConDocumentos(auth);
                List<DocumentoContable> lista_documentos = ctrl_ConDocumentos.Agregar(documentos_contables);

                return Request.CreateResponse(HttpStatusCode.OK, lista_documentos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosContables/CrearDetalle")]
        public HttpResponseMessage CrearDetalle(List<DocumentoContableDetalle> documentos_contables_detalle)
        {
            try
            {
                if (documentos_contables_detalle == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_contables_detalle.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_ConDocumentosDetalle ctrl_ConDocumentosDetalle = new Ctrl_ConDocumentosDetalle(auth);
                List<DocumentoContableDetalle> lista_documentos = ctrl_ConDocumentosDetalle.Agregar(documentos_contables_detalle);

                return Request.CreateResponse(HttpStatusCode.OK, lista_documentos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosContables/Actualizar")]
        public HttpResponseMessage Actualizar(List<DocumentoContable> documentos_contables)
        {
            try
            {
                if (documentos_contables == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_contables.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_ConDocumentos ctrl_ConDocumentos = new Ctrl_ConDocumentos(auth);
                List<DocumentoContable> lista_documentos = ctrl_ConDocumentos.Actualizar(documentos_contables);

                return Request.CreateResponse(HttpStatusCode.OK, lista_documentos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/DocumentosContables/ActualizarDetalle")]
        public HttpResponseMessage ActualizarDetalle(List<DocumentoContableDetalle> documentos_contables_detalle)
        {
            try
            {
                if (documentos_contables_detalle == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (documentos_contables_detalle.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_ConDocumentosDetalle ctrl_ConDocumentosDetalle = new Ctrl_ConDocumentosDetalle(auth);
                List<DocumentoContableDetalle> lista_documentos = ctrl_ConDocumentosDetalle.Actualizar(documentos_contables_detalle);

                return Request.CreateResponse(HttpStatusCode.OK, lista_documentos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentosContables/Obtener")]
        public HttpResponseMessage Obtener(string empresa, string comprobante, string documento, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(empresa))
                    throw new Exception("El Código de la Empresa es obligatorio.");
                if (string.IsNullOrWhiteSpace(comprobante))
                    throw new Exception("El Código del Comprobante es obligatorio.");
                if (string.IsNullOrWhiteSpace(documento))
                    throw new Exception("El Código de la Documento es obligatorio.");
                if (fecha_inicial == null)
                    throw new Exception("Fecha Inicial de consulta inválida.");
                if (fecha_final == null)
                    throw new Exception("Fecha Final de consulta inválida.");
                if (fecha_inicial > fecha_final)
                    throw new Exception("La Fecha Inicial debe ser menor que la fecha final.");
                
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ConDocumentos ctrl_ConDocumentos = new Ctrl_ConDocumentos(auth);
                List<TblConDocumentos> datos = ctrl_ConDocumentos.ConsultarDocumentoContable(empresa, comprobante, documento, fecha_inicial, fecha_final);
                
                DocumentoContable doc_contable = new DocumentoContable();
                List<HGIData.HGIServiciosWeb.DocumentoContable> resultado = (from item in datos select doc_contable.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion
    }
}