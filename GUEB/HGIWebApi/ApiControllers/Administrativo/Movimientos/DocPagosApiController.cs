using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocPagosApiController : ApiController
    {
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocPagos/Consultar")];
    }
}
