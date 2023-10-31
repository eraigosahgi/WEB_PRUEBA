using HGICtrlGeneral.Administrativo;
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
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Procesos
{

    public class CarteraApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Cartera;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosCartera;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Cartera; //Permiso administrativo
                    break;
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Cartera/ProcesarCartera")]
        public HttpResponseMessage ProcesarCartera()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                //Proceso Cartera
                try
                {
                    Ctrl_Procesos proceso_admin = new Ctrl_Procesos(auth);
                    proceso_admin.ProcesarCartera();
                }
                catch (Exception ex)
                {
                    List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

                    MensajeResultado mensaje_resultado = new MensajeResultado();
                    string datos = string.Empty;

                    string[] resultado = ex.Message.Split('|');

                    foreach (var item in resultado)
                    {
                        if (!item.Equals("Inconsistencia: "))
                        {
                            mensaje_resultado = new MensajeResultado();
                            mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
                            lista_inconsistencias.Add(mensaje_resultado);
                        }
                    }
                    var mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
                    return Request.CreateResponse(HttpStatusCode.OK, mensaje);
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "Proceso Realizado con Existo");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        public class MensajeResultado
        {
            public string Mensaje { get; set; }

        }

    }
}
