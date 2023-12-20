using HGICtrlGeneral.Perfiles;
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

namespace HGIWebApi.ApiControllers.General.UsuariosPerfil
{
    public class UsuariosPerfilApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.UsuariosxPerfil;

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosUsuariosxPerfil;//Permiso POS
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomUsuariosXPerfil;//Permiso Nomina
                    break;
                case 24:
                    CodigoOpcion = CodigosPermisos.ConUsuariosxPerfil; //Permiso Contabilidad
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.UsuariosxPerfil; //Permiso administrativo
                    break;
                
            }
        }
        #endregion

        #region Consultar
        // GET: api/UsuariosPerfil
        [JwtAuthentication]
        [HttpGet]
        [Route("api/UsuariosPerfil/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_UsuariosPerfil _UsuariosPerfil = new Ctrl_UsuariosPerfil(auth);

                List<TblUsuariosXPerfil> UsuariosPerfil = _UsuariosPerfil.Consultar();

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

                        Datos = UsuariosPerfil.Select(usuariosperfil => new
                        {
                            usuariosperfil.IdSeguridad,
                            usuariosperfil.Perfil,
                            usuariosperfil.Usuario,
                            usuariosperfil.Activado,

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = UsuariosPerfil.Select(d => new
                    {
                        Descripcion = d.Usuario,
                        Activado = d.Activado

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
        [Route("api/UsuariosPerfil/ConsultarPerfil")]
        public HttpResponseMessage Consultar_Perfil(string codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_UsuariosPerfil _Usuario= new Ctrl_UsuariosPerfil(auth);

                List<TblUsuariosXPerfil> usuario= _Usuario.Consultar_Perfil(codigo);

                object resultado;
                //Resultado de validación con permisos
                resultado = usuario.Select(d => new
                {
                    d.IdSeguridad,
                    d.Perfil,
                    d.Usuario,
                    d.Activado,

                });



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


        #region Consultar_Usuario
        [JwtAuthentication]
        [HttpGet]
        [Route("api/UsuariosPerfil/ConsultarUsuario")]
        public HttpResponseMessage Consultar_Usuario(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_UsuariosPerfil _Usuario = new Ctrl_UsuariosPerfil(auth);

                List<TblUsuariosXPerfil> usuario = _Usuario.Consultar_Usuario(codigo);

                object resultado;
                //Resultado de validación con permisos
                resultado = usuario.Select(d => new
                {
                    d.IdSeguridad,
                    d.Perfil,
                    d.Usuario,
                    d.Activado,

                });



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

        #region ConsultarPerfilAdmin
        [JwtAuthentication]
        [HttpGet]
        [Route("api/UsuariosPerfil/ConsultarPerfilAdmin")]
        public HttpResponseMessage ConsultarPerfilAdmin(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_UsuariosPerfil _Usuario = new Ctrl_UsuariosPerfil(auth);

                List<TblUsuariosXPerfil> usuario = _Usuario.Consultar_Usuario(codigo);

                var resp = "";

                if (usuario.Count != 0)
                {
                    foreach (var item in usuario)
                    {
                        if (item.Perfil == "01")
                        {
                            resp = "OK";
                        }
                    }
                }
                else
                {
                    resp = "SP";
                }

                return Request.CreateResponse(HttpStatusCode.OK, resp);

                //object resultado;
                ////Resultado de validación con permisos
                //if (usuario.Count != 0)
                //{
                //    resultado = usuario.Select(d => new
                //    {
                //        d.IdSeguridad,
                //        d.Perfil,
                //        d.Usuario,
                //        d.Activado,

                //    });

                //    //Respuesta exitosa
                //    return Request.CreateResponse(HttpStatusCode.OK, resultado);
                //}
                //else
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, "SP");
                //}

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
        [Route("api/UsuariosPerfil/Insertar")]
        public HttpResponseMessage Insertar(TblUsuariosXPerfil TblUsuariosXPerfil)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_UsuariosPerfil _UsuariosPerfil = new Ctrl_UsuariosPerfil(auth);

                //Guardamos registro
                TblUsuariosXPerfil _perfil = _UsuariosPerfil.Insertar(TblUsuariosXPerfil);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblUsuariosXPerfil.IdSeguridad,
                        TblUsuariosXPerfil.Perfil,
                        TblUsuariosXPerfil.Usuario,
                        TblUsuariosXPerfil.Activado,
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

        #region InsertarPerfil
        [JwtAuthentication]
        [HttpPost]
        [Route("api/UsuariosPerfil/InsertarPerfil")]
        public HttpResponseMessage InsertarPerfil(TblUsuariosXPerfil TblUsuariosXPerfil)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_UsuariosPerfil _UsuariosPerfil = new Ctrl_UsuariosPerfil(auth);

                //Guardamos registro
                TblUsuariosXPerfil _perfil = _UsuariosPerfil.InsertarPerfil(TblUsuariosXPerfil);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblUsuariosXPerfil.IdSeguridad,
                        TblUsuariosXPerfil.Perfil,
                        TblUsuariosXPerfil.Usuario,
                        TblUsuariosXPerfil.Activado,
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
        [Route("api/UsuariosPerfil/Actualizar")]
        public HttpResponseMessage Actualizar(Guid IdSeguridad, TblUsuariosXPerfil TblUsuariosXPerfil)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_UsuariosPerfil _TblUsuariosXPerfil = new Ctrl_UsuariosPerfil(auth);

                TblUsuariosXPerfil _UsuariosXPerfil = _TblUsuariosXPerfil.Actualizar(IdSeguridad, TblUsuariosXPerfil);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblUsuariosXPerfil.IdSeguridad,
                        TblUsuariosXPerfil.Perfil,
                        TblUsuariosXPerfil.Usuario,
                        TblUsuariosXPerfil.Activado,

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
        [Route("api/UsuariosPerfil/Eliminar")]
        public HttpResponseMessage Eliminar(string identificacion)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Perfiles.Ctrl_UsuariosPerfil _usuariosPerfil = new HGICtrlGeneral.Perfiles.Ctrl_UsuariosPerfil(auth);

                TblUsuariosXPerfil usuarios = _usuariosPerfil.Consultar(identificacion);

                usuarios = _usuariosPerfil.Eliminar(usuarios);

                if (usuarios == null)
                    throw new ApplicationException(string.Format("No se eliminó el registro {0}", identificacion));

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        usuarios.IdSeguridad,
                        usuarios.Perfil,
                        usuarios.Usuario,
                        usuarios.Activado,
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
