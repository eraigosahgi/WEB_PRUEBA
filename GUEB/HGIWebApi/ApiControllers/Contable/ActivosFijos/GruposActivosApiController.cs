using HGICtrlContable.ActivosFijos;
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

namespace HGIWebApi.ApiControllers.Contable.ActivosFijos
{
    public class GruposActivosApiController : ApiController
    {

        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_GruposActivos };

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GruposActivos/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del Grupo de Activos es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_GruposActivos ctrl_GruposActivos = new Ctrl_GruposActivos(auth);
                List<TblGrupoActivos> datos = ctrl_GruposActivos.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.GrupoActivo> resultado = (from item in datos select HGIData.HGIServiciosWeb.GrupoActivo.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
