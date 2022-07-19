using HGICtrlAdministrativo;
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

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
	public class ColoresApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Productos;

		#region Consultar

		// GET: api/ColoresApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Colores/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

				Ctrl_Colores ctr_color = new Ctrl_Colores(auth);
				List<TblColores> categorias = ctr_color.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = categorias.Select(item => new
						{
							item.StrIdColor,
							item.IdSeguridad,
							item.StrDescripcion,
							item.Color,
							item.IntOrden
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = categorias.Select(item => new
					{
						item.StrIdColor,
						item.IdSeguridad,
						item.StrDescripcion,
						item.Color,
						item.IntOrden
					});
				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);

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
		[Route("api/Colores/Insertar")]
		public HttpResponseMessage Insertar(TblColores TblColores, bool valida_permiso = true)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Colores _Cateroria = new Ctrl_Colores(auth);

				//Guardamos registro
				TblColores item = _Cateroria.Insertar(TblColores);

				//Generamos respuesta de la petición

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
						Datos = new
						{

							item.StrIdColor,
							item.IdSeguridad,
							item.StrDescripcion,
							item.Color,
							item.IntOrden
						}
					};
				}
				else
				{

					//Resultado de validación sin permisos
					resultado = new
					{
						item.StrIdColor,
						item.IdSeguridad,
						item.StrDescripcion,
						item.Color,
						item.IntOrden
					};
				}
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
		[Route("api/Colores/Actualizar")]
		public HttpResponseMessage Actualizar(TblColores TblColores, bool valida_permiso = true)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Colores _Cateroria = new Ctrl_Colores(auth);

				//Guardamos registro
				TblColores item = _Cateroria.Actualizar(TblColores);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
						Datos = new
						{
							item.StrIdColor,
							item.IdSeguridad,
							item.StrDescripcion,
							item.Color,
							item.IntOrden
						}
					};
				}
				else
				{

					//Resultado de validación sin permisos
					resultado = new
					{
						item.StrIdColor,
						item.IdSeguridad,
						item.StrDescripcion,
						item.Color,
						item.IntOrden
					};
				}
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
		[Route("api/Colores/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdCategoria, bool valida_permiso = true)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Colores _TblColores = new Ctrl_Colores(auth);

				TblColores item = _TblColores.Consultar(StrIdCategoria);

				item = _TblColores.Eliminar(item);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
						Datos = new
						{
							item.StrIdColor,
							item.IdSeguridad,
							item.StrDescripcion,
							item.Color,
							item.IntOrden
						}
					};
				}
				else
				{

					//Resultado de validación sin permisos
					resultado = new
					{
						item.StrIdColor,
						item.IdSeguridad,
						item.StrDescripcion,
						item.Color,
						item.IntOrden
					};
				}

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
