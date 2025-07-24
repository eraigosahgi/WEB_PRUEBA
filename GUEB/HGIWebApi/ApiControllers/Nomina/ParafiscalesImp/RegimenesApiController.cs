using HGICtrlNomina.ParafiscalesImp;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.ParafiscalesImp
{
    public class RegimenesApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Nomina_Regimenes };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Regimenes/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código es obligatorio.");

                if (!codigo.Equals("*"))
                {
                    short _codigo;
                    if (!short.TryParse(codigo, out _codigo))
                        throw new Exception("El Código debe ser un número válido entre -32.768 y 32.767.");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                List<TblRegimenLab> regimenes;
                Ctrl_Regimenes ctrl_Regimenes = new Ctrl_Regimenes(auth);

                if (codigo.Equals("*"))
                {
                    regimenes = ctrl_Regimenes.ObtenerTodo("*");
                }
                else
                {
                   regimenes = ctrl_Regimenes.ObtenerTodo(codigo);
                }

                Regimen call_regimen = new Regimen();
                List<Regimen> lista_regimenes = (from regimen in regimenes select call_regimen.Convertir(regimen)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_regimenes);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

    }
}
