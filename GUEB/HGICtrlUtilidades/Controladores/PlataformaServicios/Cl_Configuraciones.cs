using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public class Cl_Configuraciones
	{
		/// <summary>
		/// Obtiene las rutas para ejecucion de peticiones en plataforma de servicios
		/// </summary>
		/// <param name="url_plataforma"></param>
		/// <param name="ambiente"></param>
		/// <param name="version"></param>
		/// <returns></returns>
		public string ObtenerUrl(string url_plataforma, AmbientesUrl ambiente, int version)
		{
			try
			{
				string url_retorno = string.Empty;

				Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/ObtenerUrl?ambiente={1}&version={2}", url_plataforma, ambiente.GetHashCode(), version), 1, "");
				try
				{
					url_retorno = cliente_rest.GET();
				}
				catch (Exception ex)
				{
					var cod = cliente_rest.CodHttp;
					throw new ApplicationException(ex.Message, ex.InnerException);
				}

				if (string.IsNullOrWhiteSpace(url_retorno))
					throw new ApplicationException("Ruta principal de licencia vacía.");

				return url_retorno;
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
		}

	}
}
