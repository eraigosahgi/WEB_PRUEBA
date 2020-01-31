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
	public class TarifasIvaApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.TarifasdeIva;

		// GET
		[JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasIva/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				List<TblIvas> datos = _objeto.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = datos.Select(d => new
					{
						d.IntIdIva,
						d.StrDescripcion,
						intValor = d.intValor * 100,
						intValor2 = d.intValor2 * 100,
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
					resultado = datos.Select(d => new
					{
						Codigo = d.IntIdIva.ToUpper(),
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
		[Route("api/TarifasIva/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				TblIvas datos = _objeto.Consultar(codigo);

				var resultado = new
				{
					datos.IntIdIva,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
					intValor2 = datos.intValor2 * 100,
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
		[Route("api/TarifasIva/Insertar")]
		public HttpResponseMessage Insertar(TblIvas objeto)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				//Guardamos registro
				TblIvas datos = _objeto.Insertar(objeto);

				//Generamos respuesta de la petición
				var resultado = new
				{
					datos.IntIdIva,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
					intValor2 = datos.intValor2 * 100,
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
		[Route("api/TarifasIva/Actualizar")]
		public HttpResponseMessage Actualizar(TblIvas objeto, string codigo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				TblIvas datos = _objeto.Actualizar(objeto, codigo);

				var resultado = new
				{
					datos.IntIdIva,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
					intValor2 = datos.intValor2 * 100,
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
		[Route("api/TarifasIva/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasIva(auth);

				TblIvas datos = _objeto.Consultar(codigo);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					datos.IntIdIva,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
					intValor2 = datos.intValor2 * 100,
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
