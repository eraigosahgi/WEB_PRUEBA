using HGICtrlGeneral.Administrativo;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Utilitarios
{
	public class ActivarDocumentosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.ActivarDocumentos;

		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 26:
					CodigoOpcion = CodigosPermisos.PosActivarDocumentos;//Permiso POS
					break;
				default:
					CodigoOpcion = CodigosPermisos.ActivarDocumentos; //Permiso administrativo
					break;
			}
		}

		#region Activar
		[JwtAuthentication]
		[HttpPut]
		[Route("api/ActivarDocumentos/Activar")]
		public HttpResponseMessage Activar(int Tipotransaccion, string Transaccion, int DocumentoI, int DocumentoF)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);

				proceso_admin.ActivarDocumentos(Tipotransaccion, Transaccion, DocumentoI, DocumentoF);


				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, "Documento Activado");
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
		#endregion


	}
}