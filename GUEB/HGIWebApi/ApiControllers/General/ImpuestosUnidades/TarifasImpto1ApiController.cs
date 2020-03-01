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

namespace HGIWebApi.ApiControllers.General.ImpuestosUnidades
{
	public class TarifasImpto1ApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.TarifasdeImpuesto1;


		// GET
		[JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasImpto1/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1 _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1(auth);

				List<TblImpuesto1> datos = _objeto.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = datos.Select(d => new
					{
						d.IntIdCodigo,
						d.StrDescripcion,
						intValor = d.intValor * 100,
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
						Codigo = d.IntIdCodigo,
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

		// GET: api/TarifasImpto1Api
		[JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasImpto1/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1 _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1(auth);

				TblImpuesto1 datos = _objeto.Consultar(codigo);

				var resultado = new
				{
					datos.IntIdCodigo,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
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
		[Route("api/TarifasImpto1/Insertar")]
		public HttpResponseMessage Insertar(TblImpuesto1 objeto)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1 _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1(auth);

				//Guardamos registro
				TblImpuesto1 datos = _objeto.Insertar(objeto);

				//Generamos respuesta de la petición
				var resultado = new
				{
					datos.IntIdCodigo,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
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
		[Route("api/TarifasImpto1/Actualizar")]
		public HttpResponseMessage Actualizar(TblImpuesto1 objeto, string codigo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1 _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1(auth);

				TblImpuesto1 datos = _objeto.Actualizar(objeto, codigo);

				var resultado = new
				{
					datos.IntIdCodigo,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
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
		[Route("api/TarifasImpto1/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1 _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasImpto1(auth);

				TblImpuesto1 datos = _objeto.Consultar(codigo);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					datos.IntIdCodigo,
					datos.StrDescripcion,
					intValor = datos.intValor * 100,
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