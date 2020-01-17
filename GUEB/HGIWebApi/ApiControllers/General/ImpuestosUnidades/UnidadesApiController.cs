using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class UnidadesApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Unidades;

		// GET: api/UnidadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Unidades/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				List<TblUnidades> unidades = _unidad.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = unidades.Select(d => new
					{
						d.StrIdUnidad,
						d.StrDescripcion,
						d.StrCodigoDIAN,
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
					resultado = unidades.Select(d => new
					{
						Codigo = d.StrIdUnidad.ToUpper(),
						Descripcion = d.StrDescripcion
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

		// GET: api/UnidadesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Unidades/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_unidad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidad = _unidad.Consultar(codigo_unidad);

				var resultado = new
				{
					unidad.StrIdUnidad,
					unidad.StrDescripcion,
					unidad.StrCodigoDIAN,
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
		[Route("api/Unidades/Insertar")]
		public HttpResponseMessage Insertar(TblUnidades TblUnidad)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				//Guardamos registro
				TblUnidades unidades = _unidad.Insertar(TblUnidad);

				//Generamos respuesta de la petición
				var resultado = new
				{
					unidades.StrIdUnidad,
					unidades.StrDescripcion,
					unidades.StrCodigoDIAN,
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
		[HttpPut]
		[Route("api/Unidades/Actualizar")]
		public HttpResponseMessage Actualizar(TblUnidades TblUnidad, string Unidad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Actualizar(TblUnidad, Unidad);

				var resultado = new
				{
					unidades.StrIdUnidad,
					unidades.StrDescripcion,
					unidades.StrCodigoDIAN,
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


		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Unidades/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdUnidad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

				TblUnidades unidades = _unidad.Consultar(StrIdUnidad);

				unidades = _unidad.Eliminar(unidades);

				var resultado = new
				{
					unidades.StrIdUnidad,
					unidades.StrDescripcion,
					unidades.StrCodigoDIAN,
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
	}
}
