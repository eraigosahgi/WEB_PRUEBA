using HGICtrlFormatos.Informes;
using HGICtrlGeneral.Usuarios;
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

namespace HGIWebApi.ApiControllers.Contable.Informes
{
	public class InformeContableApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ConInformesGenerales;

		[JwtAuthentication]
		[HttpGet]
		[Route("api/InformeContable/ConsultarCampos")]
		public HttpResponseMessage ConsultarCampos(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				var resultado = new object();

				switch (Informe)
				{
					case "24204121":
					case "24204122":
						resultado = Ctrl_IContable.ListaCampos(Informe);
						break;

					case "24204141":
						resultado = Ctrl_ITributarios.ListaCampos(Informe);
						break;

					default:
						break;
				}
				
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
		[HttpGet]
		[Route("api/InformeContable/ConsultarInformes")]
		public HttpResponseMessage ConsultarInformes(string informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				Ctrl_Permisos controlador_permisos = new Ctrl_Permisos(auth);

				var resultado = controlador_permisos.ConsultarListaInformes(auth.App_Usuario, informe);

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



	}
}
