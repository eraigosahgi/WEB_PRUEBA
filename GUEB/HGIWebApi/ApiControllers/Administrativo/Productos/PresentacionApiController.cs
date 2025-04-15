using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using System.Net.Http.Formatting;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Presentacion/{action}")]
    public class PresentacionApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Productos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Productos };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosProductos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Productos; //Permiso administrativo
                    break;
            }
        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProductosPresentacion _ctrl = new Ctrl_ProductosPresentacion(auth);

                var values = form.Get("values");

                var newRegistro = new TblPresentacion();

                newRegistro.StrProducto = param_filtro;

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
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
        public HttpResponseMessage Actualizar(TblPresentacion Objeto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_ProductosPresentacion _ctrl = new Ctrl_ProductosPresentacion(auth);

                TblPresentacion tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_ProductosPresentacion _ctrl = new Ctrl_ProductosPresentacion(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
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
        public HttpResponseMessage Eliminar(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_ProductosPresentacion _ctrl = new Ctrl_ProductosPresentacion(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException.InnerException.Message.Contains("conflict"))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el registro, es posible que ya este asociado a un producto");
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProductosPresentacion _ctrl = new Ctrl_ProductosPresentacion(auth);

                List<TblPresentacion> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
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

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProductosPresentacion _objeto = new Ctrl_ProductosPresentacion(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProductosPresentacion _objeto = new Ctrl_ProductosPresentacion(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarUnidad(string producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                Ctrl_ProductosPresentacion _objeto = new Ctrl_ProductosPresentacion(auth);
                var resultado = _objeto.ObtenerXProducto(producto);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblPresentacion</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblPresentacion> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrProducto,
                res.StrUnidad,
                res.IntCantidad,
                res.IntPrecio1,
                res.IntPrecio2,
                res.IntPrecio3,
                res.IntPrecio4,
                res.IntPrecio5,
                res.IntPrecio6,
                res.IntPrecio7,
                res.IntPrecio8,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblPresentacion</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblPresentacion res)
        {

            object resultado = new
            {
                res.StrProducto,
                res.StrUnidad,
                res.IntCantidad,
                res.IntPrecio1,
                res.IntPrecio2,
                res.IntPrecio3,
                res.IntPrecio4,
                res.IntPrecio5,
                res.IntPrecio6,
                res.IntPrecio7,
                res.IntPrecio8,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Presentaciones/ObtenerPrecioUnidades")]
        public HttpResponseMessage ObtenerPrecioUnidades(string codigo_producto, string movil, string ecommerce, string estado, string kardex)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código de Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(movil))
                    throw new Exception("El filtro Movil es obligatorio.");
                if (string.IsNullOrWhiteSpace(ecommerce))
                    throw new Exception("El filtro Ecommerce es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El Código de Estado es obligatorio.");
                if (string.IsNullOrWhiteSpace(kardex))
                    throw new Exception("El filtro Kardex es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ProductosPresentacion ctrl_ProductosPresentacion = new Ctrl_ProductosPresentacion(auth);
                List<TblPresentacion> presentaciones = ctrl_ProductosPresentacion.ObtenerPresentaciones(codigo_producto, movil, ecommerce, estado, kardex);

                Presentacion presentation = new Presentacion();
                List<Presentacion> resultado = (from presentacion in presentaciones select presentation.Convertir(presentacion)).ToList();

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
