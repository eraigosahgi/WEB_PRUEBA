using HGICtrlAdministrativo.BalanzaCOM;
using HGICtrlAdministrativo.BalanzaRegistros;
using HGICtrlGeneral;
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

namespace HGIWebApi.ApiControllers
{
    public class BalanzasController : ApiController
    {
        // Obtener código permiso
        private string CodigoOpcion = CodigosPermisos.Documentos;
        IEnumerable<string> vals;
        private string contexto = "admin"; // valor por defecto admin        
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion(bool PV = false)
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    if (PV)
                    {
                        CodigoOpcion = CodigosPermisos.PosDocumentoPVDetalle; // POS
                        break;
                    }
                    CodigoOpcion = CodigosPermisos.PosDocumentos; // POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Documentos; // Administrativo
                    break;
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Balanzas/ConsultarPeso")]
        public HttpResponseMessage ConsultarPeso()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_BalanzaCOM ctrl = new Ctrl_BalanzaCOM(auth);

                decimal datos = ctrl.ObtenerPeso(auth.App_Usuario);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Balanzas/InsertarDetallebalanzas")]
        public HttpResponseMessage InsertarDetalleBalanzas(string codigoEanDoc, string bodega, string transaccion, int documento, string tercero, string vinculado, decimal porcDescDoc)
        {
            try
            {
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                Ctrl_BalanzaRegistros ctrl = new Ctrl_BalanzaRegistros(auth);

                string nuevoCodigoEanDoc = codigoEanDoc.Substring(0, codigoEanDoc.Length - 1);

                string resultado = ctrl.InsertarDetalleBalanzaProceso(nuevoCodigoEanDoc, bodega, transaccion, documento, tercero, vinculado, porcDescDoc, auth.App_Usuario);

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
        [Route("api/Balanzas/InsertarTicket")]
        public HttpResponseMessage InsertarTicket(string codigoEanDoc, string bodega, string transaccion, int documento, string tercero, string vinculado, decimal porcDescDoc)
        {
            try
            {
                if(codigoEanDoc.Length!=13)
                {
                    throw new ApplicationException("El Ticket no tiene la longitud de 13 caracteres");
                }
                // Actualizar permiso aplicación
                if (Request.Headers.TryGetValues("X-HGI-Contexto", out vals))
                {
                    contexto = vals.FirstOrDefault();
                    if (contexto == "pos")
                    {
                        ActualizarPermisoAplicacion(true);
                    }
                }
                else
                {
                    ActualizarPermisoAplicacion();
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
                Ctrl_BalanzaRegistros ctrl = new Ctrl_BalanzaRegistros(auth);
                
                string resultado = ctrl.LeerTicket(codigoEanDoc, transaccion, documento, bodega, tercero, vinculado, porcDescDoc);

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
