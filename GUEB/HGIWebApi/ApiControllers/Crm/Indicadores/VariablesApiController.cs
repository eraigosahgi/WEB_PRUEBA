using DevExtreme.AspNet.Mvc;
using HGICtrlCrm.Maestros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Crm.Indicadores
{
    public class VariablesApiController : ApiController
    {

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Variables/ConsultarNew")]
		public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);
				Ctrl_Variables ctrl_variables = new Ctrl_Variables(auth);
				var resultado = ctrl_variables.Obtener(loadOptions);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

		/// <summary>
		/// Método para obtener la lista de Zonas con paginación.
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Variables/ConsultarNew")]
		public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);
				Ctrl_Variables ctrl_variables = new Ctrl_Variables(auth);
				var resultado = ctrl_variables.Obtener(loadOptions);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
			}
		}

	}
}
