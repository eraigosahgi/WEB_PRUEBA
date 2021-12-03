using HGICtrlGeneral.Configuracion;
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
    public class CorreosApiController : ApiController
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
				default:
					CodigoOpcion = CodigosPermisos.Parametros; //Permiso administrativo
					break;
			}
		}

		#region Consultar
		// GET: api/Correo
		[JwtAuthentication]
        [HttpGet]
        [Route("api/Correos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Correos _Correo = new Ctrl_Correos(auth);
                List<TblParametrosCorreo> datos = _Correo.Consultar();

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(item => new
					{
						item.IdSeguridad,
						item.StrtipoCorreo,
						item.StrMailEnvio,
						item.StrMailEnvioNombre,
						item.StrCuentaEnvio,
						item.StrMailEnvioCCO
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
        [Route("api/Correos/Insertar")]
        public HttpResponseMessage Insertar(TblParametrosCorreo TblCorreo)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Correos _Correos = new Ctrl_Correos(auth);

                //Guardamos registro
                TblParametrosCorreo TblParametrosCorreo = _Correos.Insertar(TblCorreo);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblParametrosCorreo.IdSeguridad,
                        TblParametrosCorreo.StrtipoCorreo,
                        TblParametrosCorreo.StrMailEnvio,
                        TblParametrosCorreo.StrMailEnvioNombre,
                        TblParametrosCorreo.StrCuentaEnvio,
                        TblParametrosCorreo.StrMailEnvioCCO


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
        [Route("api/Correos/Actualizar")]
        public HttpResponseMessage Actualizar(TblParametrosCorreo TblCorreo, Guid IdSeguridad)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Correos _TblParametrosCorreo = new Ctrl_Correos(auth);

                TblParametrosCorreo TblParametrosCorreo = _TblParametrosCorreo.Actualizar(TblCorreo, IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblParametrosCorreo.IdSeguridad,
                        TblParametrosCorreo.StrtipoCorreo,
                        TblParametrosCorreo.StrMailEnvio,
                        TblParametrosCorreo.StrMailEnvioNombre,
                        TblParametrosCorreo.StrCuentaEnvio,
                        TblParametrosCorreo.StrMailEnvioCCO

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

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Correos/Eliminar")]
        public HttpResponseMessage Eliminar(Guid IdSeguridad)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Correos _TblParametrosCorreo = new Ctrl_Correos(auth);

                TblParametrosCorreo TblParametrosCorreo = _TblParametrosCorreo.Consultar(IdSeguridad);

                TblParametrosCorreo = _TblParametrosCorreo.Eliminar(IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblParametrosCorreo.IdSeguridad,
                        TblParametrosCorreo.StrtipoCorreo,
                        TblParametrosCorreo.StrMailEnvio,
                        TblParametrosCorreo.StrMailEnvioNombre,
                        TblParametrosCorreo.StrCuentaEnvio,
                        TblParametrosCorreo.StrMailEnvioCCO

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