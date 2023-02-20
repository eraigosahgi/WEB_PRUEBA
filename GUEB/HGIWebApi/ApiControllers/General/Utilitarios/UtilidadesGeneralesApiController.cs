using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Utilitarios
{
	public class UtilidadesGeneralesApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.AdmUtilidadesGenerales;


		#region Generales
		[JwtAuthentication]
		[HttpPut]
		[Route("api/UtilidadesGenerales/UtilidadesGenerales")]
		public HttpResponseMessage Activar(string opcion_utilidad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_Generales ctrl_enerales = new Ctrl_Generales(auth);

				string response = ctrl_enerales.UtilidadesGenerales(opcion_utilidad);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
		#endregion

		private string UtilidadesGenerales(string opcion_utilidad, ModeloAutenticacion auth)
		{
			try
			{
				string respuesta = string.Empty;

				switch (opcion_utilidad)
				{
					case "231063110":
						//Ctrl_DocumentosDetalle ctrl_DetDoc = new Ctrl_DocumentosDetalle(auth);
						//respuesta = ctrl_DetDoc.QuitaEspacios();
						break;
				}

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

	}
}
