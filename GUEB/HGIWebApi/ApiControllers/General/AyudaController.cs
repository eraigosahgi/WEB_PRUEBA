using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General
{


	public class AyudaController : ApiController
	{
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ObtenerDiccionarioAyuda")]
		public IHttpActionResult ObtenerDiccionarioAyuda()
		{
			
			var archivo_ayuda = "[{ Etiqueta: 'codigo_unidad', Descripcion: 'Codigo de Unidad Abreviada 33' }, { Etiqueta: 'descripcion_unidad', Descripcion: 'Descripción de la Unidad' }, { Etiqueta: 'codigo_unidad_dian', Descripcion: 'Descripción de la Unidad ante la dian' }]";
			
			var result = JsonConvert.DeserializeObject(archivo_ayuda);
	
			return Ok(result);
		}


		public class DiccionarioAyuda
		{
			public string Etiqueta { get; set; }
			public string Descripcion { get; set; }
			public string Ubicacion { get; set; }
		}

	}
}
