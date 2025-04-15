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
    public class SectoresApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Sectores;
		private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 27:
					CodigoOpcion = CodigosPermisos.CrmSectores;//Permiso Crm
					break;
				default:
					CodigoOpcion = CodigosPermisos.Sectores; //Permiso administrativo
					break;
			}
		}

		#region Consultar
		// GET: api/SectoresApi
		[JwtAuthentication]
        [HttpGet]
        [Route("api/Sectores/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Sectores _Sector = new Ctrl_Sectores(auth);

                List<TblSectores> Sectores = _Sector.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = Sectores.Select(d => new
                        {
                            d.StrIdSector,
                            d.StrDescripcion,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Sectores.Select(d => new
                    {
                        Codigo = d.StrIdSector,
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
        /// Método para obtener la lista de Sectores con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sectores/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Sectores _Sector = new Ctrl_Sectores(auth);
                var resultado = _Sector.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Sectores sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sectores/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Sectores _Sector = new Ctrl_Sectores(auth);
                var resultado = _Sector.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Sectores con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sectores/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Sectores _Sector = new Ctrl_Sectores(auth);
                var resultado = _Sector.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Sectores sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sectores/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Sectores _Sector = new Ctrl_Sectores(auth);
                var resultado = _Sector.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region ConsultarCodigo
        // GET: api/SectoresApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Sectores/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_Sector)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Sectores _Sector = new Ctrl_Sectores(auth);

                TblSectores Sector = _Sector.Consultar(codigo_Sector);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        Sector.StrIdSector,
                        Sector.StrDescripcion,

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
        [Route("api/Sectores/Insertar")]
        public HttpResponseMessage Insertar(TblSectores TblSectores)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Sectores _objeto = new Ctrl_Sectores(auth);

                TblSectores.StrIdSector = TblSectores.StrIdSector.Trim();

                //Guardamos registro
                TblSectores datos = _objeto.Insertar(TblSectores);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.StrIdSector,
                        datos.StrDescripcion,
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
        [Route("api/Sectores/Actualizar")]
        public HttpResponseMessage Actualizar(TblSectores TblSectores)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Sectores _objeto = new Ctrl_Sectores(auth);

                TblSectores datos = _objeto.Actualizar(TblSectores);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.StrIdSector,
                        datos.StrDescripcion,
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
        [Route("api/Sectores/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdSector)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Sectores _objeto = new Ctrl_Sectores(auth);

                TblSectores datos = _objeto.Consultar(StrIdSector);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.StrIdSector,
                        datos.StrDescripcion,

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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el sector porque ya se encuentra asociado");
                    }
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion

    }
}
