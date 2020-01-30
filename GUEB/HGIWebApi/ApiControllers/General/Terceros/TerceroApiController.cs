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
	public class TerceroApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Terceros;

		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				List<TblTerceros> terceros = _tercero.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = terceros.Select(d => new
					{
						d.IntIdentificacion,
						d.StrApellido1,
						d.StrApellido2,
						d.StrNombre,
						d.StrNombre1,
						d.StrNombre2,
						d.IntDireccion,
						d.StrTelefono,
						d.IntTipoTercero,
						d.StrVendedor,
						d.StrCiudad,
						d.StrTipoId,
						d.IntTipoPersona,
						d.StrMailFE,
						d.StrMail,
						d.StrCodPostal,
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
					resultado = terceros.Select(d => new
					{
						Codigo = d.IntIdentificacion,
						Descripcion = d.StrNombre,
						IdSeguridad = d.IdSeguridad
					}).Where(x=>x.Codigo!=null).Where(d=>d.Codigo !="" );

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


		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_identificacion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

				var resultado = new
				{
					tercero.IntIdentificacion,
					tercero.StrApellido1,
					tercero.StrApellido2,
					tercero.StrNombre,
					tercero.StrNombre1,
					tercero.StrNombre2,
					tercero.IntDireccion,
					tercero.StrTelefono,
					tercero.IntTipoTercero,
					tercero.StrVendedor,
					tercero.StrCiudad,
					tercero.StrTipoId,
					tercero.IntTipoPersona,
					tercero.StrMailFE,
					tercero.StrMail,
					tercero.StrCodPostal,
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


		}


		[JwtAuthentication]
		[HttpPost]
		[Route("api/Terceros/Insertar")]
		public HttpResponseMessage Insertar(TblTerceros TblTercero)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				//Guardamos registro
				TblTerceros tercero = _tercero.Insertar(TblTercero);

				//Generamos respuesta de la petición
				var resultado = new
				{
					tercero.IntIdentificacion,
					tercero.StrApellido1,
					tercero.StrApellido2,
					tercero.StrNombre,
					tercero.StrNombre1,
					tercero.StrNombre2,
					tercero.IntDireccion,
					tercero.StrTelefono,
					tercero.IntTipoTercero,
					tercero.StrVendedor,
					tercero.StrCiudad,
					tercero.StrTipoId,
					tercero.IntTipoPersona,
					tercero.StrMailFE,
					tercero.StrMail,
					tercero.StrCodPostal,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				};
				//Respuesta correcta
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
		[HttpDelete]
		[Route("api/Terceros/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo_identificacion)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				TblTerceros tercero = _tercero.Consultar(codigo_identificacion);

				tercero = _tercero.Eliminar(tercero);

				var resultado = new
				{
					tercero.IntIdentificacion,
					tercero.StrApellido1,
					tercero.StrApellido2,
					tercero.StrNombre,
					tercero.StrNombre1,
					tercero.StrNombre2,
					tercero.IntDireccion,
					tercero.StrTelefono,
					tercero.IntTipoTercero,
					tercero.StrVendedor,
					tercero.StrCiudad,
					tercero.StrTipoId,
					tercero.IntTipoPersona,
					tercero.StrMailFE,
					tercero.StrMail,
					tercero.StrCodPostal,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
				};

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


		// GET: api/TercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Terceros/ConfiguracionTerceroDocumento")]
		public HttpResponseMessage ConfiguracionTerceroDocumento(string codigo_identificacion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_Terceros _tercero = new HGICtrlGeneral.Terceros.Ctrl_Terceros(auth);

				TblTerceros tercero = _tercero.Consultar(codigo_identificacion);



				var resultado = new
				{
					tercero.IntIdentificacion,
					tercero.StrNombre,
					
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


		}


	}
}