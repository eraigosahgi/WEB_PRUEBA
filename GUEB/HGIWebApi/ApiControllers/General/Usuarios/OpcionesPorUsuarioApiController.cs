using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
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

namespace HGIWebApi.ApiControllers.General.Usuarios
{
	[Route("api/OpcionesPorUsuario/{accion}")]
	public class OpcionesPorUsuarioApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.PermisosxUsuario;

		/// <summary>
		/// actualiza el permiso según la aplicación actual del Token
		/// </summary>
		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 24:
					CodigoOpcion = CodigosPermisos.ConPermisosXUsuario;//Permiso Contable
					break;
				case 25:
					CodigoOpcion = CodigosPermisos.NomPermisosXUsuario;//Permiso Nomina
					break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosPermisosxUsuario;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmPermisosxUsuario;//Permiso CRM
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsPermisosxUsuario;//Permiso WMS
					break;
				default:
					CodigoOpcion = CodigosPermisos.PermisosxUsuario; //Permiso administrativo
					break;
			}
		}

		[JwtAuthentication]
		[HttpGet]

		public HttpResponseMessage Obtener(string usuario, bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);


				Ctrl_Permisos _opciones = new Ctrl_Permisos(auth);

                var Lista_Opciones = _opciones.ConsultarOpcionesPorDefecto(usuario);

                //var Lista_Opciones = _opciones.Consultar(usuario);


                return Request.CreateResponse(HttpStatusCode.OK, Lista_Opciones);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		[JwtAuthentication]
		[HttpPost]
		public HttpResponseMessage GestionarOpciones(string usuario, List<TblOpcXUsuario> opciones_usuario)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);


				Ctrl_Permisos _opciones = new Ctrl_Permisos(auth);

				var Lista_Opciones = _opciones.GestionarOpciones(opciones_usuario, usuario);

				return Request.CreateResponse(HttpStatusCode.OK, Lista_Opciones);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpGet]
		[Route("api/Permisos/ConsultarPorDependencia")]
		public HttpResponseMessage ConsultarPorDependencia(string codigo_dependencia)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(auth);

				List<PermisoUsuario> response = ctrl_permisos.ConsultarPorDependencia(auth.App_Usuario, codigo_dependencia).ToList();

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Permisos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

                Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(auth);

                List<PermisoUsuario> response = ctrl_permisos.ConsultarPorCodigo(auth.App_Usuario, codigo).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

    }


}
