using DevExpress.DataProcessing;
using HGICtrlNomina.Configuracion;
using HGICtrlNomina.Maestros;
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

namespace HGIWebApi.ApiControllers.Nomina.Configuracion
{
    public class NoLiquidablesApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.CalendarioNom;


        #region Consultar
        // GET: api/noLiquidables
        [JwtAuthentication]
        [HttpGet]
        [Route("api/NoLiquidables/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_NoLiquidablesNom _noLiquidables = new Ctrl_NoLiquidablesNom(auth);

                List<TblNoLiquidables> noLiquidables = _noLiquidables.Consultar();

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
                        Datos = noLiquidables.Select(NoLiquidables => new
                        {
                            NoLiquidables.IdSeguridad,
                            NoLiquidables.StrConcepto,
                            NoLiquidables.StrRegimen,
                            NoLiquidables.StrCargo,
                            NoLiquidables.StrEmpleado,
                            NoLiquidables.StrSucursal,
                            NoLiquidables.StrCCosto,
                            NoLiquidables.StrSubCCosto


                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = noLiquidables.Select(d => new
                    {
                        Codigo = d.StrConcepto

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

        #region ConsultarCodigo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/NoLiquidables/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_NoLiquidablesNom _noLiquidables = new Ctrl_NoLiquidablesNom(auth);

                List<TblNoLiquidables> noLiquidables = _noLiquidables.ConsultarCodigo(codigo);

                object resultado;
                //Resultado de validación con permisos
                resultado = noLiquidables.Select(NoLiquidables => new
                {
                    NoLiquidables.IdSeguridad,
                    NoLiquidables.StrConcepto,
                    NoLiquidables.StrRegimen,
                    NoLiquidables.StrCargo,
                    NoLiquidables.StrEmpleado,
                    NoLiquidables.StrSucursal,
                    NoLiquidables.StrCCosto,
                    NoLiquidables.StrSubCCosto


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


        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/NoLiquidables/Insertar")]
        public HttpResponseMessage Insertar(TblNoLiquidables TblnoLiquidables)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_NoLiquidablesNom _NoLiquidables = new Ctrl_NoLiquidablesNom(auth);

                //Guardamos registro
                TblNoLiquidables TblNoLiquidables = _NoLiquidables.Insertar(TblnoLiquidables);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblNoLiquidables.IdSeguridad,
                        TblNoLiquidables.StrConcepto,
                        TblNoLiquidables.StrRegimen,
                        TblNoLiquidables.StrCargo,
                        TblNoLiquidables.StrEmpleado,
                        TblNoLiquidables.StrSucursal,
                        TblNoLiquidables.StrCCosto,
                        TblNoLiquidables.StrSubCCosto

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
        [Route("api/NoLiquidables/Actualizar")]
        public HttpResponseMessage Actualizar(TblNoLiquidables TblNoLiquidables, Guid IdSeguridad)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_NoLiquidablesNom _TblNoLiquidables = new Ctrl_NoLiquidablesNom(auth);

                TblNoLiquidables TblNoLiquidable = _TblNoLiquidables.Actualizar(TblNoLiquidables, IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblNoLiquidables.IdSeguridad,
                        TblNoLiquidables.StrConcepto,
                        TblNoLiquidables.StrRegimen,
                        TblNoLiquidables.StrCargo,
                        TblNoLiquidables.StrEmpleado,
                        TblNoLiquidables.StrSucursal,
                        TblNoLiquidables.StrCCosto,
                        TblNoLiquidables.StrSubCCosto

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
        [Route("api/NoLiquidables/Eliminar")]
        public HttpResponseMessage Eliminar(Guid IdSeguridad)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_NoLiquidablesNom _TblNoLiquidables = new Ctrl_NoLiquidablesNom(auth);

                TblNoLiquidables TblNoLiquidables = _TblNoLiquidables.Consultar(IdSeguridad);

                TblNoLiquidables = _TblNoLiquidables.Eliminar(IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblNoLiquidables.IdSeguridad,
                        TblNoLiquidables.StrConcepto,
                        TblNoLiquidables.StrRegimen,
                        TblNoLiquidables.StrCargo,
                        TblNoLiquidables.StrEmpleado,
                        TblNoLiquidables.StrSucursal,
                        TblNoLiquidables.StrCCosto,
                        TblNoLiquidables.StrSubCCosto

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








