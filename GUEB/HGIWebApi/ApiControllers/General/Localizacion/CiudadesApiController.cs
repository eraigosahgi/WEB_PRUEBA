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
	public class CiudadesApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Ciudades;


		#region Consultar
		// GET: api/CiudadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Ciudades/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);

				List<TblCiudades> ciudades = _ciudad.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = ciudades.Select(d => new
					{
						d.StrIdCiudad,
						d.StrDescripcion,
						d.StrCodigoPaisIso,
						d.StrDepartamento,
						d.StrDivipola,
						d.StrMunicipio,
						d.StrPais,
						d.StrZona,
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
					resultado = ciudades.Select(d => new
					{
						Codigo = d.StrIdCiudad.ToUpper(),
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


		// GET: api/CiudadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Ciudades/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_ciudad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Localizacion.Ctrl_Ciudades _ciudad = new HGICtrlGeneral.Localizacion.Ctrl_Ciudades(auth);

				TblCiudades ciudad = _ciudad.Consultar(codigo_ciudad);
				var resultado = new
				{
					ciudad.StrIdCiudad,
					ciudad.StrDescripcion,
					ciudad.StrCodigoPaisIso,
					ciudad.StrDepartamento,
					ciudad.StrDivipola,
					ciudad.StrMunicipio,
					ciudad.StrPais,
					ciudad.StrZona,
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