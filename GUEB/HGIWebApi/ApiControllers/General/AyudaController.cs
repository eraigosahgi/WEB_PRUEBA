using HGICtrlUtilidades;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General
{


	public class AyudaController : ApiController
	{
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ObtenerDiccionarioAyuda")]
		public HttpResponseMessage ObtenerDiccionarioAyuda()
		{
			try
			{
				var raiz = Cl_Directorio.ObtenerDirectorioRaiz();
				var archivo_ayuda = string.Format(@"{0}\Diccionarios\DiccionarioAyuda.txt", raiz);
				StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);

				var result = JsonConvert.DeserializeObject(reader.ReadToEnd());

				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		/// <summary>
		/// Objteto para el manejo de el diccionario de ayuda
		/// </summary>
		public class DiccionarioAyuda
		{
			public string Etiqueta { get; set; }
			public string Descripcion { get; set; }
			public string Ubicacion { get; set; }
		}

	}
}
