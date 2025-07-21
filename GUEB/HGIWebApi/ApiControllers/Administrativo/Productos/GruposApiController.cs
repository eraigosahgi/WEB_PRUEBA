using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Productos;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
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

namespace HGIWebApi.ApiControllers.Administrativo.Grupos
{
    public class GruposApiController : ApiController
    {
        //Se debe ubicar el permiso real
        private string CodigoOpcion = CodigosPermisos.Grupos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Grupos };


        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosGrupos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Grupos; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Grupos/Insertar")]
        public HttpResponseMessage Insertar(TblGrupos TblGrupos)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProductosGrupos _ProductosGrupos = new Ctrl_ProductosGrupos(auth);

                TblGrupos.StrIdGrupo = TblGrupos.StrIdGrupo.Trim();

                //Guardamos registro
                TblGrupos TblGrupo = _ProductosGrupos.Insertar(TblGrupos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblGrupos.IdSeguridad,
                        TblGrupos.StrIdGrupo,
                        TblGrupos.StrDescripcion,
                        TblGrupos.IntDescuento,
                        TblGrupos.IntDescuentoMax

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
        [Route("api/Grupos/Actualizar")]
        public HttpResponseMessage Actualizar(TblGrupos TblGrupos)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ProductosGrupos _TblGrupos = new Ctrl_ProductosGrupos(auth);

                TblGrupos TblGrupo = _TblGrupos.Actualizar(TblGrupos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblGrupos.IdSeguridad,
                        TblGrupos.StrIdGrupo,
                        TblGrupos.StrDescripcion,
                        TblGrupos.IntDescuento,
                        TblGrupos.IntDescuentoMax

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
        [Route("api/Grupos/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ProductosGrupos _TblGrupos = new Ctrl_ProductosGrupos(auth);

                TblGrupos TblGrupos = _TblGrupos.Consultar(codigo_producto);

                TblGrupos = _TblGrupos.Eliminar(TblGrupos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        TblGrupos.IdSeguridad,
                        TblGrupos.StrIdGrupo,
                        TblGrupos.StrDescripcion,
                        TblGrupos.IntDescuento,
                        TblGrupos.IntDescuentoMax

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

        #region Consultar
        // GET: api/Grupos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Grupos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosGrupos _productoGrupos = new Ctrl_ProductosGrupos(auth);

                List<TblGrupos> ProductoGrupos = _productoGrupos.Consultar();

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

                        Datos = ProductoGrupos.Select(productoGrupos => new
                        {
                            productoGrupos.IdSeguridad,
                            productoGrupos.StrIdGrupo,
                            productoGrupos.StrDescripcion,
                            productoGrupos.IntDescuento,
                            productoGrupos.IntDescuentoMax
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = ProductoGrupos.Select(d => new
                    {
                        Codigo = d.StrIdGrupo,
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


        // GET: api/GruposApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Grupos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_linea)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosGrupos _productoGrupos = new Ctrl_ProductosGrupos(auth);

                TblGrupos productoGrupos = _productoGrupos.Consultar(codigo_linea);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        productoGrupos.IdSeguridad,
                        productoGrupos.StrIdGrupo,
                        productoGrupos.StrDescripcion,
                        productoGrupos.IntDescuento,
                        productoGrupos.IntDescuentoMax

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


        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Grupos/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosGrupos _productoGrupos = new Ctrl_ProductosGrupos(auth);

                var resultado = _productoGrupos.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Grupos/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, bool valida_permiso = true, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosGrupos _productoGrupos = new Ctrl_ProductosGrupos(auth);

                var resultado = _productoGrupos.Obtener(loadOptions, todos);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GruposProductos/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ProductosGrupos ctrl_ProductosGrupos = new Ctrl_ProductosGrupos(auth);
                List<TblGrupos> datos = ctrl_ProductosGrupos.ObtenerTodo(codigo);

                Grupo group_product = new Grupo();
                List<HGIData.HGIServiciosWeb.Grupo> resultado = (from item in datos select group_product.Convertir(item)).ToList();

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