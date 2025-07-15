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

namespace HGIWebApi.ApiControllers
{
    [Route("api/Ofertas/{action}")]
    public class OfertasApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.PosPromocion;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmPromocion;
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.PosPromocion;
                    break;
            }
        }


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblOfertas Objeto)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Ofertas _ctrl_oferta = new Ctrl_Ofertas(auth);
                Ctrl_Promocion _ctrl_promo = new Ctrl_Promocion(auth);

                List<TblPromocion> promociones = Objeto.TblPromocion.ToList();

                Objeto.TblPromocion = null;

                Objeto.DatFechaI = Objeto.DatFechaI.AddHours(-5);
                Objeto.DatFechaF = Objeto.DatFechaF.AddHours(-5);

                //Guardamos registro
                TblOfertas tabla = _ctrl_oferta.Insertar(Objeto);

                _ctrl_promo.Insertar(promociones);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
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
        public HttpResponseMessage Actualizar(TblOfertas Objeto)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Ofertas _ctrl_oferta = new Ctrl_Ofertas(auth);
                Ctrl_Promocion _ctrl_promo = new Ctrl_Promocion(auth);

                List<TblPromocion> promociones = Objeto.TblPromocion.ToList();

                Objeto.TblPromocion = null;

                TblOfertas tabla = _ctrl_oferta.Actualizar(Objeto);

                _ctrl_promo.EliminarAll(Objeto.IntIdOferta);

                _ctrl_promo.Insertar(promociones);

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
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(int codigo_ctrl)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Ofertas _ctrl = new Ctrl_Ofertas(auth);
                Ctrl_Promocion _ctrl_promo = new Ctrl_Promocion(auth);


                TblOfertas tabla = _ctrl.Consultar(codigo_ctrl);

                tabla = _ctrl.Eliminar(tabla);

                _ctrl_promo.EliminarAll(codigo_ctrl);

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
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Ofertas _ctrl = new Ctrl_Ofertas(auth);

                List<TblOfertas> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Ofertas _objeto = new Ctrl_Ofertas(auth);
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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Ofertas _objeto = new Ctrl_Ofertas(auth);
                var resultado = _objeto.Obtener(loadOptions);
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
        /// <param name="result">Lista de TblOfertas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblOfertas> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntIdOferta,
                res.StrNombre,
                res.StrObservaciones,
                res.DatFechaI,
                res.DatFechaF,
                res.IntDescuento,
                res.StrDescuento,
                res.IntCantidad,
                res.IntValor,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblOfertas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblOfertas res)
        {

            object resultado = new
            {
                res.IntIdOferta,
                res.StrNombre,
                res.StrObservaciones,
                res.DatFechaI,
                res.DatFechaF,
                res.IntDescuento,
                res.StrDescuento,
                res.IntCantidad,
                res.IntValor,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion



    }

}
