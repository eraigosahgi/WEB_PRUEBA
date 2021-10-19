using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    public class CausasApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Causas;

        #region Consultar
        // GET: api/CausasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Causas/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Causas _objeto = new HGICtrlGeneral.Terceros.Ctrl_Causas(auth);

                List<int> tipos = new List<int>() { 0, 3 };
                List<TblCausas> datos = _objeto.Consultar(tipos);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,

                        Datos = datos.Select(d => new
                        {
                            d.StrIdCausa,
                            d.StrDescripcion,
                            d.IntTipo,
                            d.IntEstado,
                            d.IntVisibilidad,
                            d.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.StrIdCausa,
                        Descripcion = d.StrDescripcion,
                        Tipo = d.IntTipo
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
        #endregion

    }
}
