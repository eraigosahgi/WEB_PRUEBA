using HGICtrlGeneral;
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

namespace HGIWebApi.ApiControllers.Configuracion
{
	public class PlantillasCorreoApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Parametros;
		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 24:
					CodigoOpcion = CodigosPermisos.ConParametrosGenerales; //Permiso Contable
					break;
				case 25:
					CodigoOpcion = CodigosPermisos.ParametrosGeneralesNom; // Permiso de Nómina
					break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosParametros;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmParametros;//Permiso CRM
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsParametros;//Permiso WMS
					break;
				default:
					CodigoOpcion = CodigosPermisos.Parametros; //Permiso administrativo
					break;
			}
		}

		#region Consultar
		// GET: api/Correo
		[JwtAuthentication]
		[HttpGet]
		[Route("api/PlantillasCorreo/ConsultarTodo")]
		public HttpResponseMessage ConsultarTodo(bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_PlantillasCorreo ctrl_plantillas = new Ctrl_PlantillasCorreo(auth);
				List<TblPlantillaCorreo> datos = ctrl_plantillas.Consultar();

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(item => new
					{
						item.IdSeguridad,
						item.IntEmpresa,
						IntTipoPlantilla = item.IntTipoPlantilla.ToString(),
						item.StrTitulo,
						item.StrMensaje,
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
		[Route("api/PlantillasCorreo/Insertar")]
		public HttpResponseMessage Insertar(TblPlantillaCorreo TblPlantillaCorreo)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_PlantillasCorreo ctrl_plantillas = new Ctrl_PlantillasCorreo(auth);
				TblPlantillaCorreo datos = ctrl_plantillas.Insertar(TblPlantillaCorreo);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntEmpresa,
						datos.IntTipoPlantilla,
						datos.StrTitulo,
						datos.StrMensaje,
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
		[Route("api/PlantillasCorreo/Actualizar")]
		public HttpResponseMessage Actualizar(TblPlantillaCorreo TblPlantillaCorreo)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_PlantillasCorreo ctrl_plantillas = new Ctrl_PlantillasCorreo(auth);
				TblPlantillaCorreo datos = ctrl_plantillas.Actualizar(TblPlantillaCorreo);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntEmpresa,
						datos.IntTipoPlantilla,
						datos.StrTitulo,
						datos.StrMensaje,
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

		#region Eliminar
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/PlantillasCorreo/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{
				//Metodo para actualizar el permiso según la aplicación
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_PlantillasCorreo ctrl_plantillas = new Ctrl_PlantillasCorreo(auth);
				TblPlantillaCorreo datos = ctrl_plantillas.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntEmpresa,
						datos.IntTipoPlantilla,
						datos.StrTitulo,
						datos.StrMensaje,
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
	}
}
