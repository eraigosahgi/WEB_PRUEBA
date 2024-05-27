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
using HGICtrlCrm;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Citas/{action}")]
    public class CitasApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.CrmCitas;

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblCitas Objeto, bool valida_permiso = true)
        {

            try
            {

                Objeto.DatFinal = Objeto.DatFinal.Value.AddHours(-5);
                Objeto.DatInicio = Objeto.DatInicio.Value.AddHours(-5);

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);              

                //Guardamos registro
                TblCitas tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblCitas Objeto, bool valida_permiso = true)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                TblCitas tabla = _ctrl.Actualizar(Objeto);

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
        public HttpResponseMessage ActualizarNew(FormDataCollection form, bool valida_permiso = true)

        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.ActualizarNew(registro);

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
        public HttpResponseMessage Eliminar(int codigo_ctrl, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                TblCitas cita = _ctrl.Consultar(codigo_ctrl);

                _ctrl.Eliminar(cita);

                return Request.CreateResponse(HttpStatusCode.OK);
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

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                List<TblCitas> datos = _ctrl.Consultar();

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
        public HttpResponseMessage ConsultarOportunidad(string oportunidad, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Citas _ctrl = new Ctrl_Citas(auth);

                List<TblCitas> datos = _ctrl.Consultar(oportunidad);

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,

                    Datos = datos.Select(d => new
                    {
                        id = d.IdCita,
                        startDate = d.DatInicio,
                        endDate = d.DatFinal,
                        text = d.StrUsuario,
                        observaciones = d.StrObservaciones,
                        hora_inicio = (d.DatInicio.HasValue) ? d.DatInicio.Value.ToString("HH:mm") : "",
                        hora_fin = (d.DatFinal.HasValue) ? d.DatFinal.Value.ToString("HH:mm") : "",
                        agendar = d.BitAgendar,
                        recordar = d.BitRecordar,
                        estado = d.IntEstado,
                        actividad = d.StrActividad,
                    })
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
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Citas _objeto = new Ctrl_Citas(auth);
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
                Ctrl_Citas _objeto = new Ctrl_Citas(auth);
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
        /// <param name="result">Lista de TblCitas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblCitas> result)
        {

            object resultado = result.Select(res => new
            {
                res.IdCita,
                res.StrUsuario,
                res.StrTercero,
                res.StrVinculado,
                res.Oportunidad,
                res.StrActividad,
                res.StrParametro1,
                res.IntEvento,
                res.DatInicio,
                res.DatFinal,
                res.IntEstado,
                res.IntClasificacion,
                res.BitAgendar,
                res.BitTodoDia,
                res.BitRecordar,
                res.BitVolverRecordar,
                res.StrObservaciones,
                res.StrUsuarioCreo,
                res.DatFechaCreo,
                res.StrProducto,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblCitas</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblCitas res)
        {

            object resultado = new
            {
                res.IdCita,
                res.StrUsuario,
                res.StrTercero,
                res.StrVinculado,
                res.Oportunidad,
                res.StrActividad,
                res.StrParametro1,
                res.IntEvento,
                res.DatInicio,
                res.DatFinal,
                res.IntEstado,
                res.IntClasificacion,
                res.BitAgendar,
                res.BitTodoDia,
                res.BitRecordar,
                res.BitVolverRecordar,
                res.StrObservaciones,
                res.StrUsuarioCreo,
                res.DatFechaCreo,
                res.StrProducto,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion



    }

}
