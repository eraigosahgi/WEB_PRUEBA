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

namespace HGIWebApi.ApiControllers.Configuracion
{
	public class CalendarioAdminApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Calendario;

		#region Consultar

		// GET: api/CalendarioAdminApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CalendarioAdmin/Consultar")]
		public HttpResponseMessage Consultar(short anyo, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlAdministrativo.Ctrl_Calendario _clase = new HGICtrlAdministrativo.Ctrl_Calendario(auth);

				List<TblCalendarioAdm> datos = _clase.Consultar(anyo);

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
							d.DatFechaFinal,
							d.DatFechaInicial,
							d.IntAno,
							d.IntCambio,
							d.IntDias,
							d.IntFestivos,
							d.IntMes,
							d.IntPaaG,
							d.IntPer,
							d.IntPeriodo,
							d.IntTasa,
							d.StrTexto1,
							d.StrTexto2,

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntPeriodo.ToString(),
						Descripcion = d.IntPeriodo.ToString(),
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
