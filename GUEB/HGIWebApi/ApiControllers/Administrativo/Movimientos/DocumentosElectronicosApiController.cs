using HGICtrlAdministrativo.Movimientos;
using HGICtrlUtilidades;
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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocumentosElectronicosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.FacturaE;

		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosElectronicos/ConsultarPendientes")]
		public HttpResponseMessage ConsultarPendientes(string codigo_transaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<TblFacturaE> documentos = _documento.ConsultarPendientes(codigo_transaccion);

				object resultado;
				//Resultado de validación con permisos
				resultado = documentos.Select(d => new
				{
					d.IntEnviar,
					d.IntTransaccion,
					d.IntDocumento,
					d.TblDocumentos.DatFecha,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.Strmensaje,
					d.TblDocumentos.IntNeto,
					d.IdSeguridad,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}



		[JwtAuthentication]
		[HttpPut]
		[Route("api/DocumentosElectronicos/Enviar_List_FE")]
		public HttpResponseMessage Enviar_List_FE(string id_transaccion, List<Guid> list_doc_idSeguridad)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocumentosElectronicos _documento = new Ctrl_DocumentosElectronicos(auth);

				List<TblFacturaE> documentos = _documento.Enviar_FE(list_doc_idSeguridad, id_transaccion);


				//Generamos respuesta de la petición
				//Resultado de validación con permisos
				var resultado = documentos.Select(d => new
				{
					d.IntEnviar,
					d.IntTransaccion,
					d.IntDocumento,
					d.TblDocumentos.DatFecha,
					d.DatFechaProceso,
					d.DatFechaEnvio,
					d.TblDocumentos.StrTercero,
					d.TblDocumentos.TblTerceros.StrNombre,
					d.Strmensaje,
					d.TblDocumentos.IntNeto,
					d.IdSeguridad,
					d.IntProceso,
					d.IntEstado,
					descripcion_estado = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadoFacturaE>((int)d.IntEstado)),
					d.StrRutaPDF,
					d.StrRutaXML,
					d.StrUrlAuditoria,
					Enviado = (d.IntProceso > 7 || d.IntEstado > EstadoFacturaE.Recibido.GetHashCode()) ? true : false,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				});
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}




	}
}