using DevExtreme.AspNet.Mvc;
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
	public class GruposContablesApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ConGruposContables;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_GruposContables };

        #region Consultar

        // GET: api/TiposTercerosApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/GruposContables/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_GruposContables _objeto = new Ctrl_GruposContables(auth);

				List<TblConGrupos> datos = _objeto.Consultar();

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
							d.IdSeguridad,
							d.IntEmpresa,
							d.IntIdConGrupo,
							d.StrDescripcion
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntIdConGrupo.ToString(),
						Descripcion = d.StrDescripcion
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

        /// <summary>
        /// Método para obtener la lista de Grupos con paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/GruposContables/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_GruposContables _grupos = new Ctrl_GruposContables(auth);
                var resultado = _grupos.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Grupos sin paginación.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/GruposContables/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_GruposContables _grupos = new Ctrl_GruposContables(auth);
                var resultado = _grupos.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
		[HttpGet]
		[Route("api/GruposContables/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(short codigo_objeto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_GruposContables _objeto = new Ctrl_GruposContables(auth);

				TblConGrupos d = _objeto.Consultar(codigo_objeto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntIdConGrupo,
						d.StrDescripcion
					}
				};

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}


		[JwtAuthentication]
		[HttpGet]
		[Route("api/GruposContables/ConsultarPorIdSeguridad")]
		public HttpResponseMessage ConsultarPorIdSeguridad(Guid IdSeguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_GruposContables _objeto = new Ctrl_GruposContables(auth);

				TblConGrupos d = _objeto.Consultar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntIdConGrupo,
						d.StrDescripcion
					}
				};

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
		[Route("api/GruposContables/Insertar")]
		public HttpResponseMessage Insertar(TblConGrupos TblConGrupos)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_GruposContables _objeto = new Ctrl_GruposContables(auth);

				//Guardamos registro
				TblConGrupos d = _objeto.Insertar(TblConGrupos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntIdConGrupo,
						d.StrDescripcion
					}
				};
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
		[Route("api/GruposContables/Actualizar")]
		public HttpResponseMessage Actualizar(TblConGrupos TblConGrupos)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_GruposContables _objeto = new Ctrl_GruposContables(auth);

				TblConGrupos d = _objeto.Actualizar(TblConGrupos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntIdConGrupo,
						d.StrDescripcion
					}
				};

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
		[Route("api/GruposContables/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_GruposContables _objeto = new Ctrl_GruposContables(auth);

				TblConGrupos d = _objeto.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						d.IdSeguridad,
						d.IntEmpresa,
						d.IntIdConGrupo,
						d.StrDescripcion
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GruposContables/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del Grupo Contable es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_GruposContables ctrl_GruposContables = new Ctrl_GruposContables(auth);
                List<TblConGrupos> datos = ctrl_GruposContables.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Objetos.Contable.GrupoContable> resultado = (from item in datos select HGIData.HGIServiciosWeb.Objetos.Contable.GrupoContable.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion


    }
}
