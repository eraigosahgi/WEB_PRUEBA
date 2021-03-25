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
    public class FestivosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Netos;

        #region Consultar
        // GET: api/Festivo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Festivos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Festivos _Festivo = new Ctrl_Festivos(auth);

                List<TblFestivos> Festivo = _Festivo.Consultar();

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
                        Datos = Festivo.Select(Festivos => new
                        {
                            Festivos.IdSeguridad,
                            Festivos.DatFecha,

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Festivo.Select(d => new
                    {
                        Codigo = d.DatFecha.ToString()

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

        #region ConsultarPorCodigo
        // GET: api/FestivoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Festivos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(DateTime codigo_Festivo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Festivos _Festivos = new Ctrl_Festivos(auth);

                TblFestivos Festivos = _Festivos.Consultar(codigo_Festivo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Festivos.IdSeguridad,
                        Festivos.DatFecha,
                    }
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
            #endregion

        }
        #endregion

    }

}
