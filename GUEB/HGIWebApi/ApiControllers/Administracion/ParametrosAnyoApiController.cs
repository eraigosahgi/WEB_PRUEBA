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

namespace HGIWebApi.ApiControllers.Administracion
{
	public class ParametrosAnyoApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ParametrosAño;

		#region Consultar

		// GET: api/ParametrosAnyoApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ParametrosAnyo/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Ctrl_ParametrosAnyo _parametros = new HGICtrlGeneral.Ctrl_ParametrosAnyo(auth);

				List<TblAnos> datos = _parametros.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{

					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(d => new
						{
							d.Borrar,
							d.IntDiasCalendario,
							d.IntIdAno,
							d.IntIpc1,
							d.IntPeriodosAdm,
							d.IntPeriodosCon,
							d.IntPeriodosNom1,
							d.IntSalarioMinimo,
							d.IntSubTransporte,
							d.IntUvt,
							d.IntValCC,
							d.IntValEsap,
							d.IntValICBF,
							d.IntValMinE,
							d.IntValPension,
							d.IntValPensionE,
							d.IntValSalud,
							d.IntValSaludE,
							d.IntValSena,

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntIdAno.ToString(),
						Descripcion = d.IntIdAno.ToString(),
					});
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
		#endregion

	}
}
