using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIWebApi.ApiControllers
{
    public class UnidadesApiController : ApiController
    {
		// GET: api/UnidadesApi
		[AllowAnonymous]
		[HttpGet]
		[Route("api/UnidadesApi")]
		public IHttpActionResult UnidadesApi()
        {

			ModeloAutenticacion auth = new ModeloAutenticacion(@"DESAQA-PC\SQL2014", "QA", "Hgi", "Hgi", Motores.Sql);

			HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades _unidad = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Unidades(auth);

			List<TblUnidades> unidades = _unidad.Obtener();

			var resultado = unidades.Select(d => new {
				d.StrIdUnidad,
				d.StrDescripcion,
				d.StrCodigoDIAN
			});


			return Ok(resultado);


        }

        // GET: api/UnidadesApi/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/UnidadesApi
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/UnidadesApi/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/UnidadesApi/5
        public void Delete(int id)
        {
        }
    }
}
