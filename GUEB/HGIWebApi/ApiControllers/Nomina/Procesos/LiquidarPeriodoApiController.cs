using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.Procesos
{
    public class LiquidarPeriodoApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.LiquidarPeriodoNom;

        #region Liquidar
        //Get Api: LiquidarPeriodo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/LiquidarPeriodo/Liquidar")]
        public HttpResponseMessage LiquidarPeriodo(string banco, string forma_pago, string empleado)
        {
            if (string.IsNullOrEmpty(empleado))
            {
                empleado = "*";
            }

            //Proceso de liquidar periodo
            return Request.CreateResponse(HttpStatusCode.OK, "Liquidar Periodo");

        }

        #endregion
    }

}
