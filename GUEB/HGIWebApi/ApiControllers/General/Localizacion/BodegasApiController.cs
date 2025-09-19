using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HgiNetContable;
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
    public class BodegasApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Bodegas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Bodegas };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosBodegas;//Permiso POS
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmBodegas;//Permiso CRM
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Bodegas; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/BodegasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                List<TblBodegas> Bodegas = _bodega.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = Bodegas.Select(d => new
                        {
                            d.IntIdBodega,
                            d.StrBodega,
                            d.StrDireccion,
                            d.StrTelefono,
                            d.StrResponsable,
                            d.StrTercero,
                            d.IntEstado,
                            d.IntListaPrecio,
                            d.IntVisibleEnConsulta,
                            d.IntEcommerce
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Bodegas.Select(d => new
                    {
                        Codigo = d.IntIdBodega,
                        Descripcion = d.StrBodega,
                        d.IntEcommerce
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
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions, true);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions, false);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ObtenerListaNew")]
        public HttpResponseMessage ObtenerListaNew(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions, true);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions, true, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions, true, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region ConsultarCodigo
        // GET: api/BodegasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_bodega)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                TblBodegas bodega = _bodega.Consultar(codigo_bodega);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        bodega.IntIdBodega,
                        bodega.StrBodega,
                        bodega.StrDireccion,
                        bodega.StrTelefono,
                        bodega.StrResponsable,
                        bodega.StrTercero,
                        bodega.IntEstado,
                        bodega.IntListaPrecio,
                        bodega.IntVisibleEnConsulta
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
        [Route("api/Bodegas/Insertar")]
        public HttpResponseMessage Insertar(TblBodegas TblBodegas)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Bodegas _objeto = new Ctrl_Bodegas(auth);

                TblBodegas.IntIdBodega = TblBodegas.IntIdBodega.Trim();

                //Guardamos registro
                TblBodegas datos = _objeto.Insertar(TblBodegas);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntIdBodega,
                        datos.StrBodega,
                        datos.StrDireccion,
                        datos.StrTelefono,
                        datos.StrResponsable,
                        datos.StrTercero,
                        datos.IntEstado,
                        datos.IntListaPrecio,
                        datos.IntVisibleEnConsulta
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
        [Route("api/Bodegas/Actualizar")]
        public HttpResponseMessage Actualizar(TblBodegas TblBodegas)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Bodegas _objeto = new Ctrl_Bodegas(auth);

                if (TblBodegas.IntEstado == 2)//Bodega inactiva
                {
                    //Se debe validar si se esta inactivando una bodega
                    Ctrl_Transacciones _ctrl = new Ctrl_Transacciones(auth);
                    string respuesta = _ctrl.ConsultarBodegasDefecto(TblBodegas.IntIdBodega);
                    if (!string.IsNullOrEmpty(respuesta))
                    {
                        throw new ApplicationException(respuesta);
                    }

                }


                TblBodegas datos = _objeto.Actualizar(TblBodegas);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntIdBodega,
                        datos.StrBodega,
                        datos.StrDireccion,
                        datos.StrTelefono,
                        datos.StrResponsable,
                        datos.StrTercero,
                        datos.IntEstado,
                        datos.IntListaPrecio,
                        datos.IntVisibleEnConsulta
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
        [Route("api/Bodegas/Eliminar")]
        public HttpResponseMessage Eliminar(string IntIdBodega)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Bodegas _objeto = new Ctrl_Bodegas(auth);

                TblBodegas datos = _objeto.Consultar(IntIdBodega);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntIdBodega,
                        datos.StrBodega,
                        datos.StrDireccion,
                        datos.StrTelefono,
                        datos.StrResponsable,
                        datos.StrTercero,
                        datos.IntEstado,
                        datos.IntListaPrecio,
                        datos.IntVisibleEnConsulta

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
        [Route("Api/Bodegas/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Bodega es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Bodegas ctrl_Bodegas = new Ctrl_Bodegas(auth);
                List<TblBodegas> datos = ctrl_Bodegas.ConsultarCodigo(codigo);

                Bodega new_bodega = new Bodega();
                List<Bodega> resultado = (from item in datos select new_bodega.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Bodegas/ObtenerPorUsuario")]
        public HttpResponseMessage ObtenerPorUsuario(string codigo_usuario)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Bodegas ctrl_Bodegas = new Ctrl_Bodegas(auth);
                List<Bodega> lista_bodegas = ctrl_Bodegas.ObtenerPorUsuario(codigo_usuario, auth.App_Parametros.UsuarioCodigoEmpresa.ToString());

                return Request.CreateResponse(HttpStatusCode.OK, lista_bodegas);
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
