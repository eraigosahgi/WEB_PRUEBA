using HGICtrlGeneral.HGIErp_Funciones;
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
using static HGICtrlGeneral.HGIErp_Funciones.Cl_FuncionesBDErp;

namespace HGIWebApi.ApiControllers.General
{
	public class ProcesosGeneralesERPApiController : ApiController
	{

		[JwtAuthentication]
		[HttpGet]
		[Route("Api/FuncionesBD/GetCartera")]
		public HttpResponseMessage GetCartera(string PTercero, string PDependencia, string PTransaccion, byte PAplicaA, byte Porigen)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Cl_FuncionesBDErp cl_funciones_bd = new Cl_FuncionesBDErp(auth);
				List<ResumenCartera> response = cl_funciones_bd.GetCartera(PTercero, PDependencia, PTransaccion, PAplicaA, Porigen);

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

	}
}
