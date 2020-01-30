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

namespace HGIWebApi.ApiControllers
{
	public class ActividadesEconomicasApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ActividadesEco;


		#region Consultar
		// GET: api/ActividadesEconomicasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ActividadesEconomicas/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_ActividadesEconomicas _actividad = new HGICtrlGeneral.Terceros.Ctrl_ActividadesEconomicas(auth);

				List<TblActividadEco> _actividades = _actividad.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = _actividades.Select(d => new
					{
						d.Borrar,
						d.DIntTarCree,
						d.IntTarifaCree,
						d.StrIdActividadEco,
						d.StrDescripcion,
						Permiso = new
						{
							auth.App_Opcion_Usuario.Ingresar,
							auth.App_Opcion_Usuario.Editar,
							auth.App_Opcion_Usuario.Eliminar,
						}
					});
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = _actividades.Select(d => new
					{
						Codigo = d.StrIdActividadEco,
						Descripcion = d.StrDescripcion,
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


		// GET: api/ActividadesEconomicasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ActividadesEconomicas/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_ActividadEco)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_ActividadesEconomicas _actividad = new HGICtrlGeneral.Terceros.Ctrl_ActividadesEconomicas(auth);

				TblActividadEco actividad = _actividad.Consultar(codigo_ActividadEco);
				var resultado = new
				{
					actividad.Borrar,
					actividad.DIntTarCree,
					actividad.IntTarifaCree,
					actividad.StrIdActividadEco,
					actividad.StrDescripcion,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				};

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

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}

		#endregion
	}
}