using DevExtreme.AspNet.Mvc;
using HGICtrlCrm.Maestros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    [Route("api/CorreosCampania/{action}")]
    public class CorreosCampaniasApiController : ApiController
    {

        #region Consultar

        /// <summary>
        /// Metodos para obtener lista Correos companias
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, valida_permiso, Crud.Consultar, User);

                Ctrl_CorreosCampanias _campania = new Ctrl_CorreosCampanias(auth);

                var resultado = _campania.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

    }
}