using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Localizacion;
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

namespace HGIWebApi.ApiControllers.General.Localizacion
{
	public class SucursalesApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Sucursales;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Sucursales, CodigosPermisosWS.Nomina_Sucursales, CodigosPermisosWS.Contable_Sucursales };


        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 25:
					CodigoOpcion = CodigosPermisos.NomSucursales;//Permiso Nomina
					break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmSucursales;//Permiso Crm
					break;
				default:
					CodigoOpcion = CodigosPermisos.Sucursales; //Permiso administrativo
					break;
			}
		}
		#endregion


		#region Consultar
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Sucursales/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(auth);

				List<TblSucursales> datos = _sucursal.Consultar();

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
							d.StrIdSucursal,
							d.StrDescripcion,
							d.IntEstado,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.StrIdSucursal,
						Descripcion = d.StrDescripcion,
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
        /// Método para obtener la lista de Sucursales con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sucursales/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                // Validar permisos
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto sucursal
                Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(auth);

                // Obtener sucursales
                var resultado = _sucursal.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Sucursales sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sucursales/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(auth);

                var resultado = _sucursal.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Sucursales con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sucursales/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                // Validar permisos
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto sucursal
                Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(auth);

                // Obtener sucursales
                var resultado = _sucursal.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Sucursales sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sucursales/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(auth);

                var resultado = _sucursal.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        // GET: api/SucursalesApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/Sucursales/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(bool valida_permiso, string codigo_objeto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Sucursales _sucursal = new Ctrl_Sucursales(auth);

				TblSucursales sucursal = _sucursal.Consultar(codigo_objeto);

				object resultado;

				if (valida_permiso)
				{

					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = new
						{
							sucursal.IdSeguridad,
							sucursal.StrIdSucursal,
							sucursal.StrDescripcion,
							sucursal.IntEstado,
						}
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = new
					{
						Codigo = sucursal.StrIdSucursal,
						Descripcion = sucursal.StrDescripcion,
					};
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
		[Route("api/Sucursales/Insertar")]
		public HttpResponseMessage Insertar(TblSucursales TblSucursales)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_Sucursales _objeto = new Ctrl_Sucursales(auth);

                TblSucursales.StrIdSucursal = TblSucursales.StrIdSucursal.Trim();

                //Guardamos registro
                TblSucursales datos = _objeto.Insertar(TblSucursales);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.StrIdSucursal,
						datos.StrDescripcion,
						datos.IntEstado,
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
		[Route("api/Sucursales/Actualizar")]
		public HttpResponseMessage Actualizar(TblSucursales TblSucursales, string codigo)
		{
			try
			{
				ActualizarPermisoAplicacion();


				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_Sucursales _objeto = new Ctrl_Sucursales(auth);

				TblSucursales datos = _objeto.Actualizar(TblSucursales, codigo);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.StrIdSucursal,
						datos.StrDescripcion,
						datos.IntEstado,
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
		[Route("api/Sucursales/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_Sucursales _objeto = new Ctrl_Sucursales(auth);

				TblSucursales datos = _objeto.Consultar(codigo);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.StrIdSucursal,
						datos.StrDescripcion,
						datos.IntEstado,
					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{

                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la sucursal porque ya se encuentra asociada");
                    }
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Sucursales/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Sucursal es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Sucursales ctrl_Sucursales = new Ctrl_Sucursales(auth);
                List<TblSucursales> datos = ctrl_Sucursales.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.Sucursal> resultado = (from item in datos select HGIData.HGIServiciosWeb.Sucursal.Convertir(item)).ToList();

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
