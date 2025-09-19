using HGICtrlGeneral.Configuracion;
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

namespace HGIWebApi.ApiControllers.General.Transacciones
{
    [Route("api/RetRegimen/{action}")]
    public class RetRegimenApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Transacciones;


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_RetRegimen _retregimen = new Ctrl_RetRegimen(auth);

                List<TblRetRegimen> retregimen = _retregimen.Consultar();


                object resultado = null;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        RetRegimen = retregimen.Select(regimen => new
                        {
                            regimen.IntEmpresa,
                            regimen.IntTransaccion,
                            regimen.IntTerceroReg,
                            regimen.IntTerceroResp05,
                            regimen.IntTerceroResp07,
                            regimen.IntTerceroResp09,
                            regimen.IntTerceroGranC,
                            regimen.IntTerceroAutoR,
                            regimen.IntIva,
                            IntRetIva = (regimen.IntRetIva * 100),
                            regimen.BolRetFuente,
                            regimen.BolRetCree,
                            IntRetIvaSubTotal = (regimen.IntRetIvaSubTotal * 100),
                            regimen.IntRetIca,
                            regimen.IntRestaRetFte,
                            regimen.IntRestaRetIva,
                            regimen.IntRestaRetIca,
                            regimen.IntPersonaReg,
                        }),


                    };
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
        public HttpResponseMessage ConsultarPorTransaccion(string codigo, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_RetRegimen _retregimen = new Ctrl_RetRegimen(auth);

                List<TblRetRegimen> retregimen = _retregimen.Consultar(codigo);

                if (retregimen == null)
                {
                    throw new ApplicationException("No se encontraron registros.");
                }

                object resultado = retregimen.Select(regimen => new
                {
                    regimen.IntEmpresa,
                    regimen.IntTransaccion,
                    regimen.IntTerceroReg,
                    regimen.IntTerceroResp05,
                    regimen.IntTerceroResp07,
                    regimen.IntTerceroResp09,
                    regimen.IntTerceroGranC,
                    regimen.IntTerceroAutoR,
                    regimen.IntIva,
                    regimen.IntRetIva,
                    regimen.BolRetFuente,
                    regimen.BolRetCree,
                    regimen.IntRetIvaSubTotal,
                    regimen.IntRetIca,
                    regimen.IntRestaRetFte,
                    regimen.IntRestaRetIva,
                    regimen.IntRestaRetIca,
                    regimen.IntPersonaReg,
                    regimen.IdSeguridad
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
        [HttpPost]
        public HttpResponseMessage Insetar(TblRetRegimen ret_regimen)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_RetRegimen _retregimen = new Ctrl_RetRegimen(auth);

                TblRetRegimen regimen = _retregimen.Insertar(ret_regimen);

                object resultado = null;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    RetRegimen = new
                    {
                        regimen.IntEmpresa,
                        regimen.IntTransaccion,
                        regimen.IntTerceroReg,
                        regimen.IntTerceroResp05,
                        regimen.IntTerceroResp07,
                        regimen.IntTerceroResp09,
                        regimen.IntTerceroGranC,
                        regimen.IntTerceroAutoR,
                        regimen.IntIva,
                        IntRetIva = (regimen.IntRetIva * 100),
                        regimen.BolRetFuente,
                        regimen.BolRetCree,
                        IntRetIvaSubTotal = (regimen.IntRetIvaSubTotal * 100),
                        regimen.IntRetIca,
                        regimen.IntRestaRetFte,
                        regimen.IntRestaRetIva,
                        regimen.IntRestaRetIca,
                        regimen.IntPersonaReg,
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


    }
}
