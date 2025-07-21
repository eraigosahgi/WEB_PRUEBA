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

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class LineasApiController : ApiController
    {
        //Se debe ubicar el permiso real
        private string CodigoOpcion = CodigosPermisos.Lineas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Lineas };

        /// <summary>
		/// actualiza el permiso según la aplicación actual del Token
		/// </summary>
		private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosLineas;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Lineas; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Lineas/Insertar")]
        public HttpResponseMessage Insertar(TblLineas TblLineas)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProductosLinea _ProductosLinea = new Ctrl_ProductosLinea(auth);

                TblLineas.StrIdLinea = TblLineas.StrIdLinea.Trim();

                //Guardamos registro
                TblLineas TblLinea = _ProductosLinea.Insertar(TblLineas);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblLineas.IdSeguridad,
                        TblLineas.StrIdLinea,
                        TblLineas.StrDescripcion,
                        TblLineas.IntUVT,
                        TblLineas.IntDescuento,
                        TblLineas.IntDescuentoMax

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
        [Route("api/Lineas/Actualizar")]
        public HttpResponseMessage Actualizar(TblLineas TblLineas)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ProductosLinea _TblLineas = new Ctrl_ProductosLinea(auth);

                TblLineas TblLinea = _TblLineas.Actualizar(TblLineas);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblLineas.IdSeguridad,
                        TblLineas.StrIdLinea,
                        TblLineas.StrDescripcion,
                        TblLineas.IntUVT,
                        TblLineas.IntDescuento,
                        TblLineas.IntDescuentoMax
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
        [Route("api/Lineas/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ProductosLinea _TblLineas = new Ctrl_ProductosLinea(auth);

                TblLineas TblLineas = _TblLineas.Consultar(codigo_producto);

                TblLineas = _TblLineas.Eliminar(TblLineas);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblLineas.IdSeguridad,
                        TblLineas.StrIdLinea,
                        TblLineas.StrDescripcion,
                        TblLineas.IntUVT,
                        TblLineas.IntDescuento,
                        TblLineas.IntDescuentoMax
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
        // GET: api/Lineas
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lineas/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosLinea _productoLinea = new Ctrl_ProductosLinea(auth);

                List<TblLineas> ProductoLinea = _productoLinea.Consultar();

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
                        Datos = ProductoLinea.Select(productoLinea => new
                        {
                            productoLinea.IdSeguridad,
                            productoLinea.StrIdLinea,
                            productoLinea.StrDescripcion,
                            productoLinea.IntUVT,
                            productoLinea.IntDescuento,
                            productoLinea.IntDescuentoMax
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = ProductoLinea.Select(d => new
                    {
                        Codigo = d.StrIdLinea,
                        Descripcion = d.StrDescripcion,
                        UVT = d.IntUVT,
                        Descuento = d.IntDescuento,
                        DescuentoMax = d.IntDescuentoMax,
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lineas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProductosLinea _productoLinea = new Ctrl_ProductosLinea(auth);
                var resultado = _productoLinea.Obtener(loadOptions, todos);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lineas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true, bool todos = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProductosLinea _productoLinea = new Ctrl_ProductosLinea(auth);
                var resultado = _productoLinea.Obtener(loadOptions, todos);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/LineaApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lineas/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_linea)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosLinea _productoLinea = new Ctrl_ProductosLinea(auth);

                TblLineas productoLinea = _productoLinea.Consultar(codigo_linea);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        productoLinea.IdSeguridad,
                        productoLinea.StrIdLinea,
                        productoLinea.StrDescripcion,
                        productoLinea.IntUVT,
                        productoLinea.IntDescuento,
                        productoLinea.IntDescuentoMax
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

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/LineasProductos/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ProductosLinea ctrl_ProductosLinea = new Ctrl_ProductosLinea(auth);
                List<TblLineas> datos = ctrl_ProductosLinea.ObtenerTodo(codigo);

                Linea lines = new Linea();
                List<HGIData.HGIServiciosWeb.Linea> resultado = (from item in datos select lines.Convertir(item)).ToList();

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