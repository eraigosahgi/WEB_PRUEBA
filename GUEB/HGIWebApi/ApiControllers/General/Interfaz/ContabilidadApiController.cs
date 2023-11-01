using HGICtrlGeneral.Administrativo;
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

namespace HGIWebApi.ApiControllers.General.Interfaz
{
    public class ContabilidadApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.AdminContabilidad;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosContabilidad;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.AdminContabilidad; //Permiso administrativo
                    break;
            }
        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Contabilidad/InterfazContable")]
        public HttpResponseMessage InterfazContable(string Transaccion, int Grupo)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);

                proceso_admin.InterfazContable(Transaccion, Grupo);

                return Request.CreateResponse(HttpStatusCode.OK);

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



    }
}
