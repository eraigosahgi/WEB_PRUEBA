using System.Web.Http;
using WebApi.Jwt.Filters;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;

using HGICtrlGeneral.Configuracion;

namespace HGIWebApi.ApiControllers
{
    [Route("api/CorreosEnviados/{action}")]
    public class CorreosEnviadosApiController : ApiController
    {
        
        private string CodigoOpcion = CodigosPermisos.CrmGestionTerceros;

        [JwtAuthentication]
        [HttpGet]
       
        public HttpResponseMessage ConsultarTrazaEmail(string codigo_Tercero, bool valida_permiso = true)
        {
            ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

            Ctrl_CorreosEnviados _ctrl = new Ctrl_CorreosEnviados(auth);

            List<TblCorreosEnviados> Emails = _ctrl.ConsultarTrazaEmail(codigo_Tercero);

            object resultado;

            //Generamos respuesta de la petición
            resultado = new
            {
                auth.App_Opcion_Usuario.Ingresar,
                auth.App_Opcion_Usuario.Editar,
                auth.App_Opcion_Usuario.Eliminar,
                Datos = ConvertirDoc(Emails)
            };
            return Request.CreateResponse(HttpStatusCode.OK, resultado);
        }

        private static object ConvertirDoc(List<TblCorreosEnviados> result)
        {
            object resultado = result.Select(res => new
            {
                res.DatFecha,
                res.StrUsuario,
                res.StrMail,
                res.StrAsunto,               
                res.StrAdjunto,
                res.StrEstacion,
                res.IntAplicativo,
                res.StrResultado,
                res.StrIdServidor
            });

            return resultado;
        }
    }
}