//using DevExtreme.AspNet.Data;
//using DevExtreme.AspNet.Data.ResponseModel;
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
using HGICtrlGeneral.Terceros;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    public class VendedoresApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Vendedores;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Vendedores };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {                
                case 26:
                    CodigoOpcion = CodigosPermisos.PosVendedores;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmVendedores;//Permiso CRM
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsVendedores;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.Vendedores; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/VendedoresApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _objeto = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                List<TblVendedores> Vendedores = _objeto.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = Vendedores.Select(d => new
                        {
                            d.StrIdVendedor,
                            d.StrNombre,
                            d.StrCargo,
                            d.StrSupervisor,
                            d.IntListaPrecios,
                            d.StrReferencia,
                            d.StrPwd,
                            d.IntEstado,
                            d.StrVendDato1,
                            d.StrSucursal,
                            d.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Vendedores.Select(d => new
                    {
                        Codigo = d.StrIdVendedor,
                        Descripcion = d.StrNombre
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
		/// Método para obtener la lista de los Vendedores con paginación.
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _vendedor = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                var resultado = _vendedor.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de los Vendedores sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _vendedor = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                var resultado = _vendedor.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de los Vendedores con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _vendedor = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                var resultado = _vendedor.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de los Vendedores sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _vendedor = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                var resultado = _vendedor.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Método para obtener la lista de los Vendedores Activos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ObtenerListaActivos")]
        public HttpResponseMessage ObtenerListaActivos(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _vendedor = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                var resultado = _vendedor.ObtenerActivos(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de los Vendedores Activos sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ObtenerListaActivos")]
        public HttpResponseMessage ObtenerListaActivos(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _vendedor = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                var resultado = _vendedor.ObtenerActivos(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region ConsultarPorCodigo
        // GET: api/VendedoresApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Vendedores/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _objeto = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                TblVendedores d = _objeto.Consultar(codigo_objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        d.StrIdVendedor,
                        d.StrNombre,
                        d.StrCargo,
                        d.StrSupervisor,
                        d.IntListaPrecios,
                        d.StrReferencia,
                        d.StrPwd,
                        d.IntEstado,
                        d.StrVendDato1,
                        d.StrSucursal,
                        d.IdSeguridad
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
        [Route("api/Vendedores/Insertar")]
        public HttpResponseMessage Insertar(TblVendedores TblVendedor)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _objeto = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                TblVendedor.StrIdVendedor = TblVendedor.StrIdVendedor.Trim();

                //Guardamos registro
                TblVendedores d = _objeto.Insertar(TblVendedor);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        d.StrIdVendedor,
                        d.StrNombre,
                        d.StrCargo,
                        d.StrSupervisor,
                        d.IntListaPrecios,
                        d.StrReferencia,
                        d.StrPwd,
                        d.IntEstado,
                        d.StrVendDato1,
                        d.StrSucursal,
                        d.IdSeguridad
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
        [Route("api/Vendedores/Actualizar")]
        public HttpResponseMessage Actualizar(TblVendedores TblVendedor, string codigo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _objeto = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                TblVendedores d = _objeto.Actualizar(TblVendedor, codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        d.StrIdVendedor,
                        d.StrNombre,
                        //d.StrCargo,
                        d.StrSupervisor,
                        d.IntListaPrecios,
                        //d.StrReferencia,
                        d.StrPwd,
                        d.IntEstado,
                        d.StrVendDato1,
                        d.StrSucursal,
                        d.IdSeguridad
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
        [Route("api/Vendedores/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdVendedor)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.Terceros.Ctrl_Vendedores _objeto = new HGICtrlGeneral.Terceros.Ctrl_Vendedores(auth);

                TblVendedores d = _objeto.Consultar(StrIdVendedor);

                d = _objeto.Eliminar(d);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        d.StrIdVendedor,
                        d.StrNombre,
                        d.StrCargo,
                        d.StrSupervisor,
                        d.IntListaPrecios,
                        d.StrReferencia,
                        d.StrPwd,
                        d.IntEstado,
                        d.StrVendDato1,
                        d.StrSucursal,
                        d.IdSeguridad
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
        [HttpPost]
        [Route("Api/Vendedores/Crear")]
        public HttpResponseMessage Crear(List<Vendedor> lista_vendedores)
        {
            try
            {
                if (lista_vendedores == null)
                    throw new ArgumentException("La petición se encuentra vacía.");
                if (lista_vendedores.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(auth);
                List<Vendedor> vendedores_nuevos = ctrl_Vendedores.Agregar(lista_vendedores);

                return Request.CreateResponse(HttpStatusCode.OK, lista_vendedores);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Vendedores/Actualizar")]
        public HttpResponseMessage Actualizar(List<Vendedor> lista_vendedores)
        {
            try
            {
                if (lista_vendedores == null)
                    throw new ArgumentException("La petición se encuentra vacía.");
                if (lista_vendedores.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(auth);
                List<Vendedor> vendedores_nuevos = ctrl_Vendedores.Actualizar(lista_vendedores);

                return Request.CreateResponse(HttpStatusCode.OK, lista_vendedores);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
        
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Vendedores/Obtener")]
        public HttpResponseMessage Obtener(string codigo_vendedor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Vendedores ctrl_Vendedores = new Ctrl_Vendedores(auth);
                List<TblVendedores> datos = ctrl_Vendedores.ConsultarCodigo(codigo_vendedor);

                Vendedor _vendedor = new Vendedor();
                List<HGIData.HGIServiciosWeb.Vendedor> resultado = (from item in datos select _vendedor.Convertir(item)).ToList();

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
