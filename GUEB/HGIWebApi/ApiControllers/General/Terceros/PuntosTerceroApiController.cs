using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlUtilidades;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using HGICtrlGeneral.HGIErp_Funciones;

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class PuntosTerceroApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.PosTerceros;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 26:
                    CodigoOpcion = CodigosPermisos.PosParametrizacionPuntos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.AdminParametrizacionPuntos; //Permiso administrativo
                    break;
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/PuntosTercero/ObtenerDatosPuntos")]

        public HttpResponseMessage ObtenerDatosPuntos(string tercero, bool solo_dispo = false, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion autenticacion = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Cl_FuncionesBDErp ctrl_erp = new Cl_FuncionesBDErp(autenticacion);


                if (solo_dispo)
                {
                    //Puntos
                    var result = ctrl_erp.ObtenerPuntos(tercero, 1);

                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    //Puntos
                    decimal puntosDisponibles = ctrl_erp.ObtenerPuntos(tercero, 1);

                    decimal puntosVencidos = ctrl_erp.ObtenerPuntos(tercero, 2, false);

                    decimal puntosRedimidos = ctrl_erp.ObtenerPuntos(tercero, 3, false);

                    decimal puntosTotales = ctrl_erp.ObtenerPuntos(tercero, 4, false);

                    var result = new
                    {
                        puntosDisponibles = puntosDisponibles,
                        PuntosVencidos = puntosVencidos,
                        PuntosRedimidos = puntosRedimidos,
                        PuntosTotales = puntosTotales
                    };

                    //Respuesta exitosa
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

    }
}

