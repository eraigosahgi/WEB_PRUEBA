using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos.Generales;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class LotesController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Productos;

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

        #region Consultar

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lotes/Consultar")]
        public HttpResponseMessage Consultar()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);

                List<TblLotes> lotes = ctrl_producto_lote.Consultar();

                var resultado = lotes.Select(item => new
                {
                    item.DatProduccion,
                    item.DatVencimiento,
                    item.IdSeguridad,
                    item.IntCotizacion,
                    item.IntDescuentoMax,
                    item.IntDias,
                    item.IntFactor,
                    item.IntId,
                    item.IntPeso,
                    item.IntPrecio,
                    item.IntProceso,
                    item.StrColor,
                    item.StrDescripcion,
                    item.StrEAN,
                    item.StrLote,
                    item.StrProducto,
                    item.StrSKU,
                    item.StrTalla,
                    item.StrUbicacion,
                    item.StrUltUbicacion,
                    item.StrUsuarioUbico,
                    //item.IntOrden,
                    //item.IntEstado,
                });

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

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                Ctrl_ProductosLote _objeto = new Ctrl_ProductosLote(auth);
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
                Ctrl_ProductosLote _objeto = new Ctrl_ProductosLote(auth);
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
        [Route("api/Lotes/ConsultarPorProducto")]
        public HttpResponseMessage ConsultarPorProducto(string codigo_producto)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                List<TblLotes> lotes = ctrl_producto_lote.Consultar(codigo_producto);

                var resultado = lotes.Select(item => new
                {
                    item.DatProduccion,
                    item.DatVencimiento,
                    item.IdSeguridad,
                    item.IntCotizacion,
                    item.IntDescuentoMax,
                    item.IntDias,
                    item.IntFactor,
                    item.IntId,
                    item.IntPeso,
                    item.IntPrecio,
                    item.IntProceso,
                    item.StrColor,
                    item.StrDescripcion,
                    item.StrEAN,
                    item.StrLote,
                    item.StrProducto,
                    item.StrSKU,
                    item.StrTalla,
                    item.StrUbicacion,
                    item.StrUltUbicacion,
                    item.StrUsuarioUbico,
                    //item.IntOrden,
                    //item.IntEstado,
                });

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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lotes/ConsultarPorProductoDoc")]
        public HttpResponseMessage ConsultarPorProductoDoc(string codigo_producto, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                List<TblLotes> lotes = ctrl_producto_lote.ConsultarP(codigo_producto);

                try
                {
                    if (lotes.Count == 0)
                    {

                        TblLotes lote_Defecto = new TblLotes();
                        lote_Defecto.StrProducto = codigo_producto;
                        lote_Defecto.StrLote = "0";
                        lote_Defecto.StrTalla = "0";
                        lote_Defecto.StrColor = "0";
                        lote_Defecto.IntPrecio = 0;

                        lotes.Add(ctrl_producto_lote.Insertar(lote_Defecto));


                    }
                }
                catch (Exception)
                {
                }

                var resultado = lotes.Select(item => new
                {
                    item.DatProduccion,
                    item.DatVencimiento,
                    item.IdSeguridad,
                    item.IntCotizacion,
                    item.IntDescuentoMax,
                    item.IntDias,
                    item.IntFactor,
                    item.IntId,
                    item.IntPeso,
                    item.IntPrecio,
                    item.IntProceso,
                    item.StrColor,
                    item.StrDescripcion,
                    item.StrEAN,
                    item.StrLote,
                    item.StrProducto,
                    item.StrSKU,
                    item.StrTalla,
                    item.StrUbicacion,
                    item.StrUltUbicacion,
                    item.StrUsuarioUbico,
                    //item.IntOrden,
                    //item.IntEstado,
                });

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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lotes/ConsultarLoteVencimiento")]
        public HttpResponseMessage ConsultarLoteVencimiento(string codigo_producto, string codigo_bodega, int tipo_consulta, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProcesosAdmin ctrl_admin = new Ctrl_ProcesosAdmin(auth);
                var resultado = ctrl_admin.LoteProximoVencer(codigo_producto, codigo_bodega, tipo_consulta);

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
        [Route("api/Lotes/ConsultarSaldosLotes")]
        public HttpResponseMessage ConsultarSaldosLotes(string codigo_producto, string codigo_bodega, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(auth);
                object resultado = _ctrl.GetSaldosLoteF5(codigo_producto, codigo_bodega);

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
        [Route("api/Lotes/ConsultarPorProductoLote")]
        public HttpResponseMessage ConsultarPorProductoLote(string codigo_producto, string codigo_lote)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Tallas _talla = new Ctrl_Tallas(auth);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                var lotes = ctrl_producto_lote.Consultar(codigo_producto, codigo_lote).GroupBy(x => x.StrTalla).ToList();

                List<TblTallas> tallas = new List<TblTallas>();
                foreach (var item in lotes)
                {

                    var d = _talla.Consultar(item.Key);

                    tallas.Add(d);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, tallas);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            //select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
        }



        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lotes/ConsultarPorProductoLoteTalla")]
        public HttpResponseMessage ConsultarPorProductoLoteTalla(string codigo_producto, string codigo_lote, string codigo_talla)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Colores _color = new Ctrl_Colores(auth);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                var lotes = ctrl_producto_lote.ConsultarPxLxT(codigo_producto, codigo_lote, codigo_talla).GroupBy(x => x.StrColor).ToList();

                List<TblColores> colores = new List<TblColores>();

                foreach (var item in lotes)
                {

                    var d = _color.Consultar(item.Key);

                    colores.Add(d);
                }

                object resultado;

                resultado = new
                {
                    Datos = ConvertirColor(colores)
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

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblColores</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object ConvertirColor(List<TblColores> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdColor,
                res.StrDescripcion,
                res.IdSeguridad,
                Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.Color).R, System.Drawing.Color.FromArgb(res.Color).G, System.Drawing.Color.FromArgb(res.Color).B, System.Drawing.Color.FromArgb(res.Color).A) + ")",
                res.IntOrden,
            });

            return resultado;
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Lotes/ConsultarLote")]
        public HttpResponseMessage ConsultarLote(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                TblLotes datos = ctrl_producto_lote.Consultar(codigo_producto, codigo_lote, codigo_talla, codigo_color);

                var resultado = new
                {
                    datos.DatProduccion,
                    datos.DatVencimiento,
                    datos.IdSeguridad,
                    datos.IntCotizacion,
                    datos.IntDescuentoMax,
                    datos.IntDias,
                    datos.IntFactor,
                    datos.IntId,
                    datos.IntPeso,
                    datos.IntPrecio,
                    datos.IntProceso,
                    datos.StrColor,
                    datos.StrDescripcion,
                    datos.StrEAN,
                    datos.StrLote,
                    datos.StrProducto,
                    datos.StrSKU,
                    datos.StrTalla,
                    datos.StrUbicacion,
                    datos.StrUltUbicacion,
                    datos.StrUsuarioUbico,
                    //datos.IntOrden,
                    //datos.IntEstado,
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
        [Route("api/Lotes/PrecioLoteProducto")]
        public HttpResponseMessage PrecioLoteProducto(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                decimal resultado = ctrl_producto_lote.PrecioLoteProducto(codigo_producto, codigo_lote, codigo_talla, codigo_color);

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
        [Route("api/Lotes/ConsultarExistencia")]
        public HttpResponseMessage ConsultarExistencia(string codigo_producto, string codigo_lote)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                string resultado = "asociado";

                if (codigo_lote != "0")
                {
                    Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                    resultado = ctrl_producto_lote.ConsultarExistencia(codigo_producto, codigo_lote);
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
        [Route("api/Lotes/ConsultarExistenciaTalla")]
        public HttpResponseMessage ConsultarExistenciaTalla(string codigo_producto, string codigo_lote, string codigo_talla)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                string resultado = ctrl_producto_lote.ConsultarExistenciaTalla(codigo_producto, codigo_lote, codigo_talla);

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
        [Route("api/Lotes/ConsultarExistenciaColor")]
        public HttpResponseMessage ConsultarExistenciaColor(string codigo_producto, string codigo_lote, string codigo_talla, string codigo_color)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_ProductosLote ctrl_producto_lote = new Ctrl_ProductosLote(auth);
                string resultado = ctrl_producto_lote.ConsultarExistenciaColor(codigo_producto, codigo_lote, codigo_talla, codigo_color);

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
        public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_ProductosLote _ctrl = new Ctrl_ProductosLote(auth);

                var values = form.Get("values");

                var newRegistro = new TblLotes();

                newRegistro.StrProducto = param_filtro;

                var values_object = JsonConvert.DeserializeObject<JObject>(values);

                try
                {
                    bool estado = values_object["IntEstado"].ToObject<bool>();
                    values_object["IntEstado"] = (estado) ? (short)1 : (short)0;
                }
                catch (Exception)
                {

                }

                var final_values = JsonConvert.SerializeObject(values_object);

                JsonConvert.PopulateObject(final_values, newRegistro);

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

        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblLotes Objeto, bool valida_permiso = true)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Insertar, User);

                Ctrl_ProductosLote _ctrl = new Ctrl_ProductosLote(auth);

                //Guardamos registro
                TblLotes tabla = _ctrl.Insertar(Objeto);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    StrProducto = tabla.StrProducto,
                    StrLote = tabla.StrLote,
                    StrTalla = tabla.StrTalla,
                    StrColor = tabla.StrColor,
                    IdSeguridad = tabla.IdSeguridad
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
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_ProductosLote _ctrl = new Ctrl_ProductosLote(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                var values_object = JsonConvert.DeserializeObject<JObject>(values);

                try
                {
                    bool estado = values_object["IntEstado"].ToObject<bool>();
                    values_object["IntEstado"] = (estado) ? (short)1 : (short)0;
                }
                catch (Exception)
                {

                }

                var final_values = JsonConvert.SerializeObject(values_object);

                JsonConvert.PopulateObject(final_values, registro);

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

                Ctrl_ProductosLote _ctrl = new Ctrl_ProductosLote(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar este lote porque ya está implementado en un documento");
                    }

                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion
    }
}
