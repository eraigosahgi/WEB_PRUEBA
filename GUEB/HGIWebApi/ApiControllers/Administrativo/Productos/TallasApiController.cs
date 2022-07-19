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
    public class TallasApiController : ApiController
    {
		private string CodigoOpcion = CodigosPermisos.Productos;

		#region Consultar

		// GET: api/TallasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Tallas/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

				Ctrl_Tallas ctr_color = new Ctrl_Tallas(auth);
				List<TblTallas> categorias = ctr_color.Consultar();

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
							item.StrIdTalla,
							item.IdSeguridad,
							item.StrDescripcion,							
							item.IntOrden
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = categorias.Select(item => new
					{
						item.StrIdTalla,
						item.IdSeguridad,
						item.StrDescripcion,						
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
		[Route("api/Tallas/Insertar")]
		public HttpResponseMessage Insertar(TblTallas TblTallas, bool valida_permiso = true)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Tallas _Cateroria = new Ctrl_Tallas(auth);

				//Guardamos registro
				TblTallas item = _Cateroria.Insertar(TblTallas);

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

							item.StrIdTalla,
							item.IdSeguridad,
							item.StrDescripcion,							
							item.IntOrden
						}
					};
				}
				else
				{

					//Resultado de validación sin permisos
					resultado = new
					{
						item.StrIdTalla,
						item.IdSeguridad,
						item.StrDescripcion,						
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
		[Route("api/Tallas/Actualizar")]
		public HttpResponseMessage Actualizar(TblTallas TblTallas, bool valida_permiso = true)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Tallas _Cateroria = new Ctrl_Tallas(auth);

				//Guardamos registro
				TblTallas item = _Cateroria.Actualizar(TblTallas);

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
							item.StrIdTalla,
							item.IdSeguridad,
							item.StrDescripcion,							
							item.IntOrden
						}
					};
				}
				else
				{

					//Resultado de validación sin permisos
					resultado = new
					{
						item.StrIdTalla,
						item.IdSeguridad,
						item.StrDescripcion,						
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
		[Route("api/Tallas/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdCategoria, bool valida_permiso = true)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Tallas _TblTallas = new Ctrl_Tallas(auth);

				TblTallas item = _TblTallas.Consultar(StrIdCategoria);

				item = _TblTallas.Eliminar(item);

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
							item.StrIdTalla,
							item.IdSeguridad,
							item.StrDescripcion,							
							item.IntOrden
						}
					};
				}
				else
				{

					//Resultado de validación sin permisos
					resultado = new
					{
						item.StrIdTalla,
						item.IdSeguridad,
						item.StrDescripcion,						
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
