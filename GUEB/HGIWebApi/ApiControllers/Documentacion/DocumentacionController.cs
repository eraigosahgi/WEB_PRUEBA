using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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

        #region Consultas
        [JwtAuthentication]
		[HttpGet]
		[Route("Api/DocumentacionApi/Consultar")]
		public HttpResponseMessage Consultar()
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				var resultado = ObtenerDocumentacion(auth);

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception excepcion)
			{

				return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
			}
		}

		//Metodo Clientes
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/DocumentacionApi/ConsultarXId")]
		public HttpResponseMessage ConsultarXId(string IdMenu, int edicionApp)
		{
			StreamReader reader2;
			List<TblOpcionesAyuda> lista_ayuda = new List<TblOpcionesAyuda>();
			TblOpcionesAyuda tabla_ayuda = new TblOpcionesAyuda();

			try
			{
                // Instanciar variables
                string archivo_ayuda = string.Empty;
				string ayuda = string.Empty;
                string url_ayuda = "";

                // Obtener ruta física donde está el archivo JSON de la documentación para Happgi
                string ruta_archivo_documentacion = string.Format(@"{0}\DocumentacionMenuHappgi", Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion_happgi"));

                // Si la edición del aplicativo no es Happgi,
                // Obtener ruta donde está el archivo JSON de la documentación para el ERP Web
                if (edicionApp > 1)
                {
                    // Ruta servicio ERP Web
                    ruta_archivo_documentacion = string.Format(@"{0}\DocumentacionMenuERPWeb", Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion_erp_web"));
                }

                // Obtener ruta completa archivo
                archivo_ayuda = string.Format(@"{0}/Documentacion.json", ruta_archivo_documentacion);

                WebClient client = new WebClient();
				Stream stream = client.OpenRead(archivo_ayuda);
				reader2 = new StreamReader(stream);
				ayuda = reader2.ReadToEnd();

				try
				{
					if (!string.IsNullOrEmpty(ayuda))
					{
						lista_ayuda = JsonConvert.DeserializeObject<List<TblOpcionesAyuda>>(ayuda);

						tabla_ayuda = lista_ayuda.Where(x => x.IdOpcion == IdMenu).FirstOrDefault();

                        // Validar edición aplicativo
                        if (edicionApp <= 1)
                        {
                            // Obtener URL ayuda Happgi
                            url_ayuda = tabla_ayuda.StrAyuda;
                        } else {
                            // Obtener URL ayuda ERP Web
                            url_ayuda = tabla_ayuda.StrAyudaHGI;
                        }

                        //tabla_ayuda.StrAyuda = "https://hgiteamsupport.notion.site/Maestro-de-L-neas-c780c346542e4546b827eb667bd60713";
                        //HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(string.Format(tabla_ayuda.StrAyuda));

                        //request.Method = "GET";
                        ////request.ContentType = "application/json; charset=utf-8";
                        ////request.Accept = "application/json; charset=utf-8";

                        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                        //HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                        //StreamReader reader = new StreamReader(response.GetResponseStream());

                        //string html = reader.ReadToEnd();
                    }

					try
					{
						reader2.Close();
					}
					catch (Exception) { }
				}
				catch (Exception)
				{
					reader2.Close();
				}

				return Request.CreateResponse(HttpStatusCode.OK, url_ayuda);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
			}
		}
        #endregion Consultas

        #region Inserciones
        /// <summary>
        /// Agrega enlaces de ayuda a las opciones del menú
        /// </summary>
        /// <param name="form">Objeto con los datos del formulario</param>
        /// <returns>Objeto con los datos del registro agregado</returns>
        [JwtAuthentication]
		[HttpPost]
		[Route("Api/DocumentacionApi/Insertar")]
		public HttpResponseMessage Insertar(FormDataCollection form)
		{
			try
			{
                // Obtener datos de autenticación
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);

                // Instanciar objeto de Ctrl_OpcionesAyuda
                Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

                // Instanciar objeto de TblOpcionesAyuda
                TblOpcionesAyuda ayuda = new TblOpcionesAyuda();

                //// Obtener ID del menú
				//var key = Convert.ToInt32(form.Get("key"));

                // Obtener datos del formulario
				var datosAyuda = form.Get("values");

                // Actualizar registro con los nuevos datos del formulario
                JsonConvert.PopulateObject(datosAyuda, ayuda);

                // Actualizar fecha ayuda Happgi por la actual
                ayuda.DatFechaAyuda = DateTime.Now;

                // Actualizar fecha ayuda ERP Web por la actual
                ayuda.DatFechaAyudaHGI = DateTime.Now;

                // Insertar registro
                ctrl_ayuda.Insertar(ayuda);

                // Actualizar archivo json fisico
                ActualizarDocumentacionMenu();

                // Devolver respuesta
				return Request.CreateResponse(HttpStatusCode.Created, ayuda);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
        #endregion Inserciones

        /// <summary>
        /// Actualiza los enlaces de ayuda de las opciones del menú
        /// </summary>
        /// <param name="form">Objeto con los datos del formulario</param>
        /// <returns>Objeto con los datos del registro actualizado</returns>
		[JwtAuthentication]
		[HttpPut]
		[Route("Api/DocumentacionApi/Actualizar")]
		public HttpResponseMessage Actualizar(FormDataCollection form)
		{
			try
			{
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                // Instanciar objeto de Ctrl_OpcionesAyuda
                Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

                // Consultar ayuda
                TblOpcionesAyuda ayuda = ctrl_ayuda.ConsultarPorId(form.Get("key"));

                // Validar si el enlace de ayuda existe
				if (ayuda == null)
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "Opcion de menu no encontrada");
				}

                //// Obtener ID de la ayuda
				//var key = Convert.ToInt32(form.Get("key"));

                // Obtener datos del formulario
				var datosAyuda = form.Get("values");

                // Convertir string JSON a objeto TblOpcionesAyuda
                var _jsonDatosAyuda = JsonConvert.DeserializeObject<TblOpcionesAyuda>(datosAyuda);

                // Validar si debe actualizar la fecha del enlace de ayuda para la opción del menú del ERP Web
                if (_jsonDatosAyuda.IntEstadoAyuda != 0 && _jsonDatosAyuda.IntEstadoAyuda != ayuda.IntEstadoAyuda)
                {
                    // Actualizar fecha ayuda
                    ayuda.DatFechaAyuda = DateTime.Now;
                }

                // Validar si debe actualizar la fecha del enlace de ayuda para la opción del menú del ERP Web
                if (_jsonDatosAyuda.IntEstadoAyudaHGI != 0 && _jsonDatosAyuda.IntEstadoAyudaHGI != ayuda.IntEstadoAyudaHGI)
                {
                    // Actualizar fecha ayuda
                    ayuda.DatFechaAyudaHGI = DateTime.Now;
                }

                // Actualizar registro con los nuevos datos del formulario
                JsonConvert.PopulateObject(datosAyuda, ayuda);

                // Actualizar registro
                ctrl_ayuda.Actualizar(ayuda);

				// Actualizar archivo json fisico
				ActualizarDocumentacionMenu();

                // Devolver respuesta
                return Request.CreateResponse(HttpStatusCode.OK, ayuda);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpDelete]
		[Route("Api/DocumentacionApi/Eliminar")]
		public HttpResponseMessage Eliminar(FormDataCollection form)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

				Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

				TblOpcionesAyuda ayuda = ctrl_ayuda.ConsultarPorId(form.Get("key"));

				if (ayuda == null)
				{
					return Request.CreateResponse(HttpStatusCode.InternalServerError, "Opcion de menu no encontrada");
				}

				ctrl_ayuda.Eliminar(ayuda);

				///Actualizamos el json fisico
				ActualizarDocumentacionMenu();

				return Request.CreateResponse(HttpStatusCode.OK, ayuda);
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

		public List<TblOpcionesAyuda> ObtenerDocumentacion(ModeloAutenticacion auth)
		{
			//objeto_ayuda
			#region Ayuda
			try
			{
				Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);
				return ctrl_ayuda.Consultar(false);

			}
			catch (Exception ex)
			{
				throw;
			}
			#endregion
			//***************
		}

		/// <summary>
		/// Retorna el modelo de autenticacion para el manejo de la Ayuda
		/// </summary>
		/// <returns>ModeloAutenticacion</returns>
		public ModeloAutenticacion ObtenerModeloAyuda()
		{

			string reporte_empresa_identificacion = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_empresa_identificacion");
			string reporte_bd_servidor = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_servidor");
			string reporte_bd_nombre = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_nombre");
			string reporte_bd_usuario = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_usuario");
			string reporte_bd_clave = Cl_InfoConfiguracionServer.ObtenerAppSettings("reporte_bd_clave");

			ModeloAutenticacion auth;
			MotorBd motor = new MotorBd();
			auth = new ModeloAutenticacion(reporte_empresa_identificacion, reporte_bd_servidor, reporte_bd_nombre, reporte_bd_usuario, reporte_bd_clave, 1, 1, "1", motor);

			return auth;

		}

		public void ActualizarDocumentacionMenu()
		{
            // Obtener datos de autenticación
            ModeloAutenticacion auth = ObtenerModeloAyuda();

            // Instanciar objeto de Ctrl_OpcionesAyuda
            Ctrl_OpcionesAyuda ctrl_ayuda = new Ctrl_OpcionesAyuda(auth);

            // Consultar todos los enlaces de ayuda
            var datos = ctrl_ayuda.Consultar(false);

            // Convertir datos a objeto JSON
            var enlacesAyuda = JsonConvert.SerializeObject(datos);

            // Actualizar archivo JSON con los enlaces de ayuda para Happgi
            ActualizarDocumentacionMenu(true, enlacesAyuda);

            // Actualizar archivo JSON con los enlaces de ayuda para ERP Web
            ActualizarDocumentacionMenu(false, enlacesAyuda);
        }

		/// <summary>
		/// Actualiza la informacion de la documentacion para el menu de happgi
		/// </summary>
		/// <param name="contenido"></param>
		public static void ActualizarDocumentacionMenu(bool esHappgi, string contenido)
		{
			StreamWriter sw = null;
			try
			{
                // Obtener ruta física donde está el archivo JSON de la documentación para Happgi
                string ruta_archivo_documentacion = string.Format(@"{0}\DocumentacionMenuHappgi", Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion_happgi"));

                // Si la edición del aplicativo no es Happgi,
                // Obtener ruta donde está el archivo JSON de la documentación para el ERP Web
                if (!esHappgi)
                {
                    // Ruta servicio ERP Web
                    ruta_archivo_documentacion = string.Format(@"{0}\DocumentacionMenuERPWeb", Cl_InfoConfiguracionServer.ObtenerAppSettings("ruta_archivo_documentacion_erp_web"));
                }

                // asegura la existencia del archivo
                Cl_Directorio.CrearDirectorio(ruta_archivo_documentacion);

                // Obtener ruta completa del archivo de documentación
                ruta_archivo_documentacion = string.Format(@"{0}\Documentacion.json", ruta_archivo_documentacion);

				Cl_Archivo.Borrar(ruta_archivo_documentacion);
				// asegura la creación del archivo de documentacion
				Cl_Archivo.Crear(ruta_archivo_documentacion);

				// valida la existencia del archivo
				if (!Cl_Archivo.ValidarExistencia(ruta_archivo_documentacion))
					throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

				sw = new StreamWriter(ruta_archivo_documentacion, true);

				sw.WriteLine(string.Format("{0}", contenido));
				sw.Close();
			}
			catch (Exception excepcion)
			{
				sw.Close();
			}
		}
	}
}
