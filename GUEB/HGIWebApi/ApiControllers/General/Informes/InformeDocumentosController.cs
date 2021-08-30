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
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi
{

	public class InformeDocumentosController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.InformesMovimiento;

		[JwtAuthentication]
		[HttpGet]
		[Route("api/InformeDocumentos/ConsultarCampos")]
		public HttpResponseMessage ConsultarCampos(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);


				var resultado = Ctrl_IDocumentos.ListaCampos(Informe);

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
		[Route("api/InformeCostos/ConsultarCamposCostos")]
		public HttpResponseMessage ConsultarCamposCostos(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.InformesCostos, true, Crud.Consultar, User);
				var resultado = Ctrl_ICostos.ListaCampos(Informe, auth);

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
		[Route("api/InformeInventarios/ConsultarCamposInventarios")]
		public HttpResponseMessage ConsultarCamposInventarios(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.InformesInventario, true, Crud.Consultar, User);
				var resultado = Ctrl_IInventarios.ListaCampos(Informe);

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
		[Route("api/InformeCartera/ConsultarCamposCartera")]
		public HttpResponseMessage ConsultarCamposCartera(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.InformesCartera, true, Crud.Consultar, User);
				var resultado = Ctrl_ICartera.ListaCampos(Informe);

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
		[Route("api/InformeTesoreria/ConsultarCamposTesoreria")]
		public HttpResponseMessage ConsultarCamposTesoreria(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.InformesTesoreria, true, Crud.Consultar, User);
				var resultado = Ctrl_ITesoreria.ListaCampos(Informe);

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
		[Route("api/InformePedidos/ConsultarCamposPedidos")]
		public HttpResponseMessage ConsultarCamposPedidos(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigosPermisos.InformesPedidos, true, Crud.Consultar, User);
				var resultado = Ctrl_IPedidos.ListaCampos(Informe);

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
		[Route("api/InformeDocumentos/ConsultarInformes")]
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