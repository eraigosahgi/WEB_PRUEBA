using HGICtrlUtilidades;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http;

namespace HGIERPWeb.Controllers.Documentacion
{
	public class DocumentacionController : ApiController
	{
		List<ObjetoAyuda> lista_objeto_ayuda = new List<ObjetoAyuda>();

		[HttpPost]
		[Route("Api/Documentacion/Insertar")]
		public HttpResponseMessage Insertar(FormDataCollection form)
		{
			var values = form.Get("values");

			var Opcion = new ObjetoAyuda();
			JsonConvert.PopulateObject(values, Opcion);

			lista_objeto_ayuda = ObtenerDocumentacion();

			lista_objeto_ayuda.Add(Opcion);

			ActualizarDocumentacion(JsonConvert.SerializeObject(lista_objeto_ayuda));

			return Request.CreateResponse(HttpStatusCode.Created);
		}

		[HttpPost]
		[Route("Api/Documentacion/Actualizar")]
		public HttpResponseMessage Actualizar(FormDataCollection form)
		{
			var key = Convert.ToInt32(form.Get("key"));
			var values = form.Get("values");

			lista_objeto_ayuda = ObtenerDocumentacion();
			var datos = lista_objeto_ayuda.First(e => e.IdMenu == key.ToString());

			JsonConvert.PopulateObject(values, datos);

			ActualizarDocumentacion(JsonConvert.SerializeObject(lista_objeto_ayuda));

			return Request.CreateResponse(HttpStatusCode.OK);
		}

		[HttpDelete]
		public void Delete(FormDataCollection form)
		{
			var key = Convert.ToInt32(form.Get("key"));
			
		}



		public List<ObjetoAyuda> ObtenerDocumentacion()
		{
			//objeto_ayuda
			#region Ayuda
			try
			{
				string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
				string archivo_ayuda = string.Format(@"{0}\Diccionario\DiccionarioAyuda.json", raiz);

				StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);
				string sql_script = reader.ReadToEnd();
				reader.Close();
				//File.Delete(archivo_ayuda);
				lista_objeto_ayuda = JsonConvert.DeserializeObject<List<ObjetoAyuda>>(sql_script);

				return lista_objeto_ayuda;
			}
			catch (Exception ex)
			{
				throw;
			}
			#endregion
			//***************
		}

		/// <summary>
		/// Actualiza o inserta un nuevo registro de documentación para el menu
		/// </summary>
		/// <param name="documentacion"></param>
		/// <returns></returns>
		public bool ActualizarDocumentacion(string documentacion)
		{
			StreamWriter sw = null;
			try
			{
				string raiz = Cl_Directorio.ObtenerDirectorioRaiz();

				

				string ruta_origen = string.Format(@"{0}\Diccionario\DiccionarioAyuda.json", raiz);

				string ruta_destino = string.Format(@"{0}\Diccionario\Respaldo\DiccionarioAyuda_respaldo_{1}.json", raiz,Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hora_archivo));

				System.IO.File.Copy(ruta_origen, ruta_destino, true);

				sw = new StreamWriter(ruta_origen, false, Encoding.ASCII);
				sw.Write(documentacion);

				sw.Close();
				return true;
			}
			catch (Exception)
			{
				sw.Close();
				return false;
			}
		}

		/// <summary>
		/// Objeto de Ayuda de sobre el Menu de Happgi
		/// </summary>
		public class ObjetoAyuda
		{
			public string IdMenu { get; set; }
			public string Descripcion { get; set; }
			public string Ayuda { get; set; }
			public string Link { get; set; }
			public string TextoLink { get; set; }
			public bool Nuevo { get; set; }

		}

	}
}
