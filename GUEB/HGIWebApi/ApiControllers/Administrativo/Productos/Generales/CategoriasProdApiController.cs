using HGICtrlAdministrativo.Productos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Productos.Generales
{
	public class CategoriasProdApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Productos;

		#region Consultar

		// GET: api/CategoriasProdApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/CategoriasProd/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

				Ctrl_Categorias ctr_categorias = new Ctrl_Categorias(auth);
				List<TblCategoriasProd> categorias = ctr_categorias.Consultar();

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
							item.IdSeguridad,
							item.IntEstado,
							item.IntMenu,
							item.StrDescripcion,
							item.StrIdCategoria,
							item.StrIdCategoriaPadre
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = categorias.Select(item => new
					{
						item.IdSeguridad,
						item.IntEstado,
						item.IntMenu,
						item.StrDescripcion,
						item.StrIdCategoria,
						item.StrIdCategoriaPadre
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
		[HttpGet]
		[Route("api/CategoriasProd/ConsultarEstado")]
		public HttpResponseMessage ConsultarEstado(bool estado, bool menu, bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

				Ctrl_Categorias ctr_categorias = new Ctrl_Categorias(auth);
				List<TblCategoriasProd> categorias = ctr_categorias.Consultar(estado, menu);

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
							item.IdSeguridad,
							item.IntEstado,
							item.IntMenu,
							item.StrDescripcion,
							item.StrIdCategoria,
							item.StrIdCategoriaPadre
						}).OrderBy(x => x.StrDescripcion)
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = categorias.Select(item => new
					{
						item.IdSeguridad,
						item.IntEstado,
						item.IntMenu,
						item.StrDescripcion,
						item.StrIdCategoria,
						item.StrIdCategoriaPadre
					}).OrderBy(x => x.StrDescripcion);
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

		#endregion


	}
}
