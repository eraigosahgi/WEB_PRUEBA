using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	[Route("api/Monedas/{accion}")]
	public class MonedasApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Monedas;

		// GET: api/MonedasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Monedas/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas(auth);

				List<TblMonedas> datos = _objeto.Consultar();
				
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
							d.StrIdMoneda,
							d.StrDescripcion,
							d.StrCodigoMonedaIso,
							DatCambioMoneda = (d.TblCambioMonedas.LastOrDefault() != null) ? (d.TblCambioMonedas.LastOrDefault().DatFecha.ToString(Cl_Fecha.formato_fecha_hginet)) : "",
							IntCambioMoneda = (d.TblCambioMonedas.LastOrDefault() != null) ? (d.TblCambioMonedas.LastOrDefault().IntCambio) : 0,
							CambiosMoneda = d.TblCambioMonedas.Select(c => new
							{	c.StrMoneda,
								c.DatFecha,
								c.IntCambio
							})
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.StrIdMoneda,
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

		// GET: api/MonedasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Monedas/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas(auth);

				TblMonedas datos = _objeto.Consultar(codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdMoneda,
						datos.StrDescripcion,
						datos.StrCodigoMonedaIso,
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

		// GET: api/MonedasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Monedas/ConsultarCambioPorCodigo")]
		public HttpResponseMessage ConsultarCambioPorCodigo(string codigo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_MonedasCambio _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_MonedasCambio(auth);

				List<TblCambioMonedas> datos = _objeto.Consultar(codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(d => new
					{
						d.StrMoneda,
						d.DatFecha,
						d.IntCambio
					})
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

		// GET: api/MonedasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Monedas/ConsultarISO")]
		public HttpResponseMessage ConsultarISO(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas(auth);

				string url_plataforma = ConfigurationManager.AppSettings["RutaPlataformaServicios"].ToString();
				List<HGInetFeAPI.ServicioListaFe.ListaFE> datos = _objeto.ObtenerISOFE(url_plataforma);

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
							d.CodigoItem,
							d.DescripcionItem,

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.CodigoItem,
						Descripcion = d.DescripcionItem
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

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Monedas/Insertar")]
		public HttpResponseMessage Insertar(TblMonedas objeto)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas(auth);

				//Guardamos registro
				TblMonedas datos = _objeto.Insertar(objeto);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdMoneda,
						datos.StrDescripcion,
						datos.StrCodigoMonedaIso,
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
		[Route("api/Monedas/Actualizar")]
		public HttpResponseMessage Actualizar(TblMonedas objeto, string codigo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas(auth);

				TblMonedas datos = _objeto.Actualizar(objeto, codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdMoneda,
						datos.StrDescripcion,
						datos.StrCodigoMonedaIso,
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
		[Route("api/Monedas/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Monedas(auth);

				TblMonedas datos = _objeto.Consultar(codigo);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrIdMoneda,
						datos.StrDescripcion,
						datos.StrCodigoMonedaIso,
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
