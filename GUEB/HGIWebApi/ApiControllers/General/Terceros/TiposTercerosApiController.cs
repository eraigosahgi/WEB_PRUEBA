using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class TiposTercerosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.TiposTerceros;


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
				case 26:
					CodigoOpcion = CodigosPermisos.PosTiposTerceros;//Permiso POS
					break;
				case 27:
                    CodigoOpcion = CodigosPermisos.CrmTiposTerceros;//Permiso CRM
                    break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsTiposTerceros;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.TiposTerceros; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/TiposTercerosApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/TiposTerceros/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

				List<TblTiposTercero> datos = _objeto.Consultar();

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
							d.IntIdTipoTercero,
							d.StrDescripcion,
							d.IntPrecio,
							d.IntDiasBloqueoCartera,
							d.IdSeguridad

						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(d => new
					{
						Codigo = d.IntIdTipoTercero,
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

        /// <summary>
        /// Método para obtener la lista de tipos de terceros de forma paginada.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TiposTerceros/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de todos los tipos de terceros.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TiposTerceros/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/TiposTercerosApi
        [JwtAuthentication]
		[HttpGet]
		[Route("api/TiposTerceros/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_objeto)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

				TblTiposTercero d = _objeto.Consultar(codigo_objeto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
                        d.IntIdTipoTercero,
                        d.StrDescripcion,
                        d.IntPrecio,
                        d.IntDiasBloqueoCartera,
                        d.IdSeguridad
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
        #endregion

        [JwtAuthentication]
		[HttpPost]
		[Route("api/TiposTerceros/Insertar")]
		public HttpResponseMessage Insertar(TblTiposTercero TblUnidad)
		{

			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

				//Guardamos registro
				TblTiposTercero d = _objeto.Insertar(TblUnidad);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
                        d.IntIdTipoTercero,
                        d.StrDescripcion,
                        d.IntPrecio,
                        d.IntDiasBloqueoCartera,
                        d.IdSeguridad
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
		[Route("api/TiposTerceros/Actualizar")]
		public HttpResponseMessage Actualizar(TblTiposTercero TblUnidad, string Unidad)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

				TblTiposTercero d = _objeto.Actualizar(TblUnidad, Unidad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
                        d.IntIdTipoTercero,
                        d.StrDescripcion,
                        d.IntPrecio,
                        d.IntDiasBloqueoCartera,
                        d.IdSeguridad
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
		[Route("api/TiposTerceros/Eliminar")]
		public HttpResponseMessage Eliminar(string StrIdUnidad)
		{
			try
			{
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				HGICtrlGeneral.Terceros.Ctrl_TiposTercero _objeto = new HGICtrlGeneral.Terceros.Ctrl_TiposTercero(auth);

				TblTiposTercero d = _objeto.Consultar(StrIdUnidad);

				d = _objeto.Eliminar(d);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
                        d.IntIdTipoTercero,
                        d.StrDescripcion,
                        d.IntPrecio,
                        d.IntDiasBloqueoCartera,
                        d.IdSeguridad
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
