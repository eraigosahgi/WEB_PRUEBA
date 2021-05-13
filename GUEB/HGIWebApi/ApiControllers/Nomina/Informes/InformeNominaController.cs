using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
using HGICtrlGeneral;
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

namespace HGIWebApi.ApiControllers.Nomina.Informes
{
	public class InformeNominaController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.NomInformesNomina;

		[JwtAuthentication]
		[HttpGet]
		[Route("api/InformeNomina/ConsultarCamposLiquidacion")]
		public HttpResponseMessage ConsultarCamposLiquidacion(string Informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
				var resultado = Ctrl_INomina.ListaCampos(Informe);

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
		[Route("api/InformeNomina/ConsultarInformes")]
		public HttpResponseMessage ConsultarInformes(string informe, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
				Ctrl_Permisos controlador_permisos = new Ctrl_Permisos(auth);

				//Este informe no tiene lista de informes, es independiente.
				if (informe.Equals(CodigosPermisos.NomInformePlanillaPago))
					return Request.CreateResponse(HttpStatusCode.OK, true);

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

		[JwtAuthentication]
		[HttpPost]
		[Route("api/InformeNomina/EmailPlanillaPago")]
		public HttpResponseMessage EmailPlanillaPago(CondicionReporte condicion_grupo_reporte)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos("2530422", true, Crud.Consultar, User);

				Ctrl_Empresas empresa = new Ctrl_Empresas(auth);
				TblEmpresas tblempresa = empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_IPlanillaPago IContable = new Ctrl_IPlanillaPago(auth, tblempresa);
				XtraReport Inf = new XtraReport();
				Inf = IContable.GenerarInforme(Inf, auth, condicion_grupo_reporte);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, Inf.DataSource);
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
