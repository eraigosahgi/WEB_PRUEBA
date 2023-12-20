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
using HGICtrlPos;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Cajas/{action}")]
    public class CajasApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.PosCajas;

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblCajas Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);


                //Guardamos registro
                TblCajas tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblCajas Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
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
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);
                Ctrl_UsuariosCaja _ctrluc = new Ctrl_UsuariosCaja(auth);
                Ctrl_VendedoresCaja _ctrlvc = new Ctrl_VendedoresCaja(auth);


                var existe_usuario = _ctrluc.Consultar(codigo_ctrl);
                var existe_vendedor = _ctrlvc.Consultar(codigo_ctrl);


                TblCajas tabla = _ctrl.Consultar(codigo_ctrl);


                if (existe_usuario != null || existe_vendedor != null)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Asegurese de que esta caja no tenga usuario o vendedor asociado");
                }
                else
                {
                    tabla = _ctrl.Eliminar(tabla);
                }

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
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

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                List<TblCajas> datos = _ctrl.Consultar();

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

        /// <summary>
        /// Consulta el estado de la caja por medio del ID.
        /// </summary>
        /// <param name="StrIdCaja"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarPorId(string StrIdCaja, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Cajas _ctrl = new Ctrl_Cajas(auth);

                TblCajas datos = _ctrl.Consultar(StrIdCaja);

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
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Cajas _objeto = new Ctrl_Cajas(auth);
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
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Cajas _objeto = new Ctrl_Cajas(auth);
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
        public HttpResponseMessage ConsultarAsignado(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Cajas _objeto = new Ctrl_Cajas(auth);
                var datos = _objeto.ObtenerAsignado(auth.App_Usuario);

                var result = Convertir(datos);

                return Request.CreateResponse(HttpStatusCode.OK, result);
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
        /// <param name="result">Lista de TblCajas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblCajas> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdCaja,
                res.StrDescripcion,
                res.IntActiva,
                res.IntEstado,
                res.IntActivaTope,
                res.IntValorTope,
                res.IntBase,
                res.IntVentas,
                res.IntRecaudos,
                res.IntRetiros,
                res.IntSaldo,
                res.DatFechaA,
                res.StrIdUsuarioA,
                res.DatFechaC,
                res.StrIdUsuarioC,
                res.IntEstado2,
                res.StrIdUsuarioO,
                res.Intturno,
                res.DatFechaO,
                res.IntPermiteCierreSaldo,
                res.IdSeguridad,
                res.IntTopeRetiro,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblCajas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblCajas res)
        {

            object resultado = new
            {
                res.StrIdCaja,
                res.StrDescripcion,
                res.IntActiva,
                res.IntEstado,
                res.IntActivaTope,
                res.IntValorTope,
                res.IntBase,
                res.IntVentas,
                res.IntRecaudos,
                res.IntRetiros,
                res.IntSaldo,
                res.DatFechaA,
                res.StrIdUsuarioA,
                res.DatFechaC,
                res.StrIdUsuarioC,
                res.IntEstado2,
                res.StrIdUsuarioO,
                res.Intturno,
                res.DatFechaO,
                res.IntPermiteCierreSaldo,
                res.IdSeguridad,
                res.IntTopeRetiro,
            };

            return resultado;
        }

        #endregion
    }
}
