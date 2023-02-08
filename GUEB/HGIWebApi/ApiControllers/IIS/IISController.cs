using Microsoft.Web.Administration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIAdminIIS.Controllers
{
	public class ValuesController : ApiController
	{
		/// <summary>
		/// Formato de fecha:  yyyy-MM-dd
		/// </summary>
		public static readonly string formato_fecha_hginet = @"yyyy-MM-dd";

		[HttpGet]
		[Route("api/Recycle")]
		public HttpResponseMessage Recycle(string pool)
		{
			List<string> lista_pool = new List<string>();

			ServerManager serverManager = new ServerManager();
			var appPool = serverManager.ApplicationPools.ToList();

			Almacenar("Se iniciar proceso de reciclado de pool " + pool);

			string mensaje = string.Empty;
			if (appPool != null)
			{
				foreach (var item in appPool)
				{
					try
					{
						if (item.Name.ToLower().Equals(pool.ToLower()))
						{
							item.Recycle();
							mensaje = " Sitio Recycle con Exito ";
							lista_pool.Add(mensaje);

						}
					}
					catch (Exception ex)
					{
						mensaje = "Error: " + ex.Message;
						lista_pool.Add(mensaje);
					}

				}

				Almacenar(mensaje);

				foreach (var item in appPool)
				{
					string nombre_pool = string.Empty;
					string estado_pool = string.Empty;
					try
					{
						nombre_pool = item.Name;
					}
					catch (Exception)
					{
					}

					try
					{
						estado_pool = item.State.ToString();
					}
					catch (Exception)
					{
					}

					lista_pool.Add(nombre_pool + " - " + estado_pool);

				}

			}

			return Request.CreateResponse(HttpStatusCode.OK, lista_pool);
		}


		public static void Almacenar(object mensaje)
		{


			StreamWriter sw = null;

			try
			{
				// obtiene la ruta del archivo de auditoria
				string ruta_log = string.Format(@"{0}\logs\", ObtenerDirectorioRaiz());

				// asegura la existencia del archivo
				CrearDirectorio(ruta_log);

				// ruta completa del archivo de auditoria
				ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, "IIS", GetFecha().ToString(formato_fecha_hginet));

				// asegura la creación del archivo de auditoría
				Crear(ruta_log);

				// valida la existencia del archivo
				if (!ValidarExistencia(ruta_log))
					throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

				sw = new StreamWriter(ruta_log, true);

				sw.WriteLine(string.Format("{0}", mensaje));
				// sw.Flush(); para borrar lo que ya esta escrito
				sw.Close();

			}
			catch (Exception excepcion)
			{
				Almacenar(string.Concat(mensaje, excepcion.Message));
				//throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}

		}

		public static string ObtenerDirectorioRaiz()
		{
			return AppDomain.CurrentDomain.BaseDirectory;
		}

		/// <summary>
		/// Crea el directorio de la ruta física indicada
		/// </summary>
		/// <param name="ruta" type="string">ruta física completa de la carpeta</param>
		/// <returns type="string">ruta física completa</returns>
		public static string CrearDirectorio(string ruta)
		{
			if (!ruta.EndsWith(@"\"))
				ruta = string.Format(@"{0}\", ruta);

			if (!Directory.Exists(ruta))
				Directory.CreateDirectory(ruta);

			return ruta;
		}

		/// <summary>
		/// crea el archivo en la ruta indicada
		/// </summary>
		public static bool Crear(string ruta)
		{
			if (!File.Exists(ruta))
			{
				FileStream fs = File.Create(ruta);
				fs.Close();
			}
			return true;
		}

		/// <summary>
		/// valida si exite o no el archivo
		/// </summary>
		public static bool ValidarExistencia(string ruta)
		{
			if (File.Exists(ruta))
				return true;
			else
				return false;
		}

		/// <summary>
		/// Obtiene la fecha actual en UTC Local
		/// </summary>
		/// <returns type="DateTime">fecha completa actual</returns>
		public static DateTime GetFecha()
		{
			TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
			return TimeZoneInfo.ConvertTime(DateTime.Now, timeZoneInfo);
		}

		[AllowAnonymous]
		[HttpGet]
		[Route("api/CrearAplicacionWeb")]
		public HttpResponseMessage CrearAplicacionWeb(string web_site, string tercero)
		{

			var datos = CrearAplicacion(web_site, tercero);

			return Request.CreateResponse(HttpStatusCode.OK, datos);
		}

		/// <summary>
		/// Crea una aplicacion dentro de un website
		/// </summary>
		/// <param name="web_site"></param>
		/// <param name="tercero"></param>
		/// <returns></returns>
		public static bool CrearAplicacion(string web_site, string tercero)
		{
			try
			{
				ServerManager iisManager = new ServerManager();

				foreach (Site item in iisManager.Sites)
				{
					if (web_site == item.Name)
					{
						item.Applications.Add("/" + tercero, @"D:\HAPPGIWEBAPI\IIS");
					}
				}

				iisManager.CommitChanges();
				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Elimina una aplicacion dentro de un Website
		/// </summary>
		/// <param name="web_site"></param>
		/// <param name="tercero"></param>
		/// <returns></returns>
		public static bool EliminarAplicacion(string web_site, string tercero)
		{
			try
			{
				ServerManager iisManager = new ServerManager();

				foreach (Site item in iisManager.Sites)
				{

					if (web_site == item.Name)
					{
						foreach (Application app in item.Applications)
						{
							item.Applications.Remove(app);
						}
					}
				}
				iisManager.CommitChanges();
				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
