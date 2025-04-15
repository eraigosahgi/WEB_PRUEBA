using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Terceros;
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

namespace HGIWebApi.ApiControllers
{
	public class ActividadesEconomicasApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.ActividadesEco;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {                
                case 26:
                    CodigoOpcion = CodigosPermisos.PosActividadesEco;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmActividadesEco;//Permiso CRM
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsActividadesEco;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.ActividadesEco; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/ActividadesEconomicasApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/ActividadesEconomicas/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_ActividadesEconomicas _actividad = new Ctrl_ActividadesEconomicas(auth);

				List<TblActividadEco> _actividades = _actividad.Consultar();

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = _actividades.Select(d => new
						{
							d.Borrar,
							d.DIntTarCree,
							d.IntTarifaCree,
							d.StrIdActividadEco,
							d.StrDescripcion,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = _actividades.Select(d => new
					{
						Codigo = d.StrIdActividadEco,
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
        /// Método para obtener la lista de las Actividades Económicas con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ActividadesEconomicas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ActividadesEconomicas _actividadEco = new Ctrl_ActividadesEconomicas(auth);

                var resultado = _actividadEco.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de las Actividades Económicas sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ActividadesEconomicas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ActividadesEconomicas _actividadEco = new Ctrl_ActividadesEconomicas(auth);

                var resultado = _actividadEco.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Método para obtener la lista de las Actividades Económicas con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ActividadesEconomicas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ActividadesEconomicas _actividadEco = new Ctrl_ActividadesEconomicas(auth);

                var resultado = _actividadEco.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de las Actividades Económicas sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ActividadesEconomicas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ActividadesEconomicas _actividadEco = new Ctrl_ActividadesEconomicas(auth);

                var resultado = _actividadEco.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/ActividadesEconomicasApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/ActividadesEconomicas/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_ActividadEco)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_ActividadesEconomicas _actividad = new HGICtrlGeneral.Terceros.Ctrl_ActividadesEconomicas(auth);

				TblActividadEco actividad = _actividad.Consultar(codigo_ActividadEco);
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						actividad.Borrar,
						actividad.DIntTarCree,
						actividad.IntTarifaCree,
						actividad.StrIdActividadEco,
						actividad.StrDescripcion,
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

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}

		#endregion


		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/ActividadesEconomicas/Insertar")]
		public HttpResponseMessage Insertar(TblActividadEco TblActividadEco)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_ActividadesEconomicas _objeto = new Ctrl_ActividadesEconomicas(auth);

                TblActividadEco.StrIdActividadEco = TblActividadEco.StrIdActividadEco.Trim();

                //Guardamos registro
                TblActividadEco datos = _objeto.Insertar(TblActividadEco);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.Borrar,
						datos.DIntTarCree,
						datos.IntTarifaCree,
						datos.StrDescripcion,
						datos.StrIdActividadEco,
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
		[Route("api/ActividadesEconomicas/Actualizar")]
		public HttpResponseMessage Actualizar(TblActividadEco TblActividadEco)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_ActividadesEconomicas _objeto = new Ctrl_ActividadesEconomicas(auth);

				TblActividadEco datos = _objeto.Actualizar(TblActividadEco);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.Borrar,
						datos.DIntTarCree,
						datos.IntTarifaCree,
						datos.StrDescripcion,
						datos.StrIdActividadEco,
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
		[Route("api/ActividadesEconomicas/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdActividadEco)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_ActividadesEconomicas _objeto = new Ctrl_ActividadesEconomicas(auth);

				TblActividadEco datos = _objeto.Consultar(StrIdActividadEco);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.Borrar,
						datos.DIntTarCree,
						datos.IntTarifaCree,
						datos.StrDescripcion,
						datos.StrIdActividadEco,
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la Act. Económica porque ya se encuentra asociada");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
		#endregion

	}
}