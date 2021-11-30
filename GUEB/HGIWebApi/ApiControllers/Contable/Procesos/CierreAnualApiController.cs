using HGICtrlContable.Procesos;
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

namespace HGIWebApi.ApiControllers.Contable.Procesos
{
	public class CierreAnualApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.ConCierreAnual;

		#region Consultar

		// GET: api/TiposTercerosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CierreAnual/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ParCierreAnual _objeto = new Ctrl_ParCierreAnual(auth);

				List<TblParCierreAnual> datos = _objeto.Consultar();

				object resultado;

				resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(d => new
					{
						d.IdSeguridad,
						d.IntId,
						d.IntModo,
						d.IntEmpresa,
						d.StrCFinal,
						d.StrCInicial,
						d.IntTipo,
						d.StrCDestino,
						d.IntVisible,
						d.IntGrupo,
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


		[JwtAuthentication]
		[HttpGet]
		[Route("api/CierreAnual/ConsultarPorIdSeguridad")]
		public HttpResponseMessage ConsultarPorIdSeguridad(Guid IdSeguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ParCierreAnual _objeto = new Ctrl_ParCierreAnual(auth);

				TblParCierreAnual d = _objeto.Consultar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntId,
						d.IntModo,
						d.IntEmpresa,
						d.StrCFinal,
						d.StrCInicial,
						d.IntTipo,
						d.StrCDestino,
						d.IntVisible,
						d.IntGrupo,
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
		[HttpGet]
		[Route("api/CierreAnual/ConsultarPorGrupo")]
		public HttpResponseMessage ConsultarPorGrupo(int grupo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_ParCierreAnual _objeto = new Ctrl_ParCierreAnual(auth);

				List<TblParCierreAnual> datos = _objeto.Consultar(grupo);

				object resultado;

				resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(d => new
					{
						d.IdSeguridad,
						d.IntId,
						d.IntModo,
						d.IntEmpresa,
						d.StrCFinal,
						d.StrCInicial,
						d.IntTipo,
						d.StrCDestino,
						d.IntVisible,
						d.IntGrupo,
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

		#endregion

		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/CierreAnual/Insertar")]
		public HttpResponseMessage Insertar(TblParCierreAnual TblParCierreAnual)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_ParCierreAnual _objeto = new Ctrl_ParCierreAnual(auth);

				//Guardamos registro
				TblParCierreAnual d = _objeto.Insertar(TblParCierreAnual);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntId,
						d.IntModo,
						d.IntEmpresa,
						d.StrCFinal,
						d.StrCInicial,
						d.IntTipo,
						d.StrCDestino,
						d.IntVisible,
						d.IntGrupo,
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

		#endregion

		#region Actualizar

		[JwtAuthentication]
		[HttpPut]
		[Route("api/CierreAnual/Actualizar")]
		public HttpResponseMessage Actualizar(TblParCierreAnual TblParCierreAnual)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_ParCierreAnual _objeto = new Ctrl_ParCierreAnual(auth);

				TblParCierreAnual d = _objeto.Actualizar(TblParCierreAnual);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntId,
						d.IntModo,
						d.IntEmpresa,
						d.StrCFinal,
						d.StrCInicial,
						d.IntTipo,
						d.StrCDestino,
						d.IntVisible,
						d.IntGrupo,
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

		#endregion

		#region Eliminar


		[JwtAuthentication]
		[HttpDelete]
		[Route("api/CierreAnual/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_ParCierreAnual _objeto = new Ctrl_ParCierreAnual(auth);

				TblParCierreAnual d = _objeto.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntId,
						d.IntModo,
						d.IntEmpresa,
						d.StrCFinal,
						d.StrCInicial,
						d.IntTipo,
						d.StrCDestino,
						d.IntVisible,
						d.IntGrupo,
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

		#endregion



		#region Cierre Anual


		[JwtAuthentication]
		[HttpGet]
		[Route("api/CierreAnual/Cierre")]
		public HttpResponseMessage Cierre(string grupo, string comprobante, int documento, DateTime fecha, bool detalle, string tercero, string detalle_descripcion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_ParCierreAnual _controlador = new Ctrl_ParCierreAnual(auth);

				//Proceso de cierre Anual
				string respuesta = _controlador.Procesar(grupo, comprobante, documento, fecha, detalle, tercero, detalle_descripcion);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, respuesta);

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
