using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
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
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Documentacion
{
	public class DocumentacionApiController : ApiController
	{

		string CodigoOpcion = "239999911";
		List<ObjetoAyuda> lista_objeto_ayuda = new List<ObjetoAyuda>();

		[JwtAuthentication]
		[HttpGet]
		[Route("Api/DocumentacionApi/Consultar")]
		public HttpResponseMessage Consultar()
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				var resultado = ObtenerDocumentacion();

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception excepcion)
			{

				return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
			}
		}

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentacionApi/ConsultarXId")]
        public HttpResponseMessage ConsultarXId(string IdMenu)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                //objeto_ayuda
                List<ObjetoAyuda> lista_objeto_ayuda = new List<ObjetoAyuda>();
                #region Ayuda
                try
                {
                    string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
                    string archivo_ayuda = string.Format(@"{0}\Diccionarios\DiccionarioAyuda.json", raiz);

                    WebClient webClient = new WebClient();
                    string sitio_web = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaSitioWeb");
                    webClient.DownloadFile(string.Format("{0}/Diccionario/DiccionarioAyuda.json", sitio_web), archivo_ayuda);

                    StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);
                    string sql_script = reader.ReadToEnd();
                    reader.Close();
                    //File.Delete(archivo_ayuda);
                    lista_objeto_ayuda = JsonConvert.DeserializeObject<List<ObjetoAyuda>>(sql_script);

                }
                catch (Exception ex)
                {
                    string s = ex.Message;
                }
                #endregion
                //***************

                var datos = lista_objeto_ayuda.Where(x => x.IdMenu == IdMenu.ToString()).FirstOrDefault();

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception excepcion)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }


        [JwtAuthentication]
		[HttpPost]
		[Route("Api/DocumentacionApi/Insertar")]
		public HttpResponseMessage Insertar(FormDataCollection form)
		{			

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);

				string ruta_web = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaSitioWeb");
				Cl_ClienteRest<HttpResponseMessage> cliente = new Cl_ClienteRest<HttpResponseMessage>(string.Format("{0}/api/Documentacion/Insertar", ruta_web), TipoContenido.Applicationjson.GetHashCode(), "");

				var crear = cliente.POST(form);

				//Actualiza la documentacion en la Api
				ObtenerDocumentacion();

				return Request.CreateResponse(HttpStatusCode.Created, crear);

			}
			catch (Exception e)
			{

				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}

		[JwtAuthentication]
		[HttpPut]
		[Route("Api/DocumentacionApi/Actualizar")]
		public HttpResponseMessage Actualizar(FormDataCollection form)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);				

				string ruta_web = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaSitioWeb");
				Cl_ClienteRest<HttpResponseMessage> cliente = new Cl_ClienteRest<HttpResponseMessage>(string.Format("{0}/api/Documentacion/Actualizar", ruta_web), TipoContenido.Applicationjson.GetHashCode(), "");
			
				var actualiza = cliente.POST(form);

				//Actualiza la documentacion en la Api
				ObtenerDocumentacion();

				return Request.CreateResponse(HttpStatusCode.Created, actualiza);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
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
				string archivo_ayuda = string.Format(@"{0}\Diccionarios\DiccionarioAyuda.json", raiz);

				WebClient webClient = new WebClient();
				string sitio_web = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaSitioWeb");
				webClient.DownloadFile(string.Format("{0}/Diccionario/DiccionarioAyuda.json", sitio_web), archivo_ayuda);

				StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);
				string sql_script = reader.ReadToEnd();
				reader.Close();
				//File.Delete(archivo_ayuda);
				lista_objeto_ayuda = JsonConvert.DeserializeObject<List<ObjetoAyuda>>(sql_script);

				return lista_objeto_ayuda;

			}
			catch (Exception ex)
			{
				string s = ex.Message;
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

				string ruta_destino = string.Format(@"{0}\Diccionario\Respaldo\DiccionarioAyuda_respaldo_{1}.json", raiz, Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hora_archivo));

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
