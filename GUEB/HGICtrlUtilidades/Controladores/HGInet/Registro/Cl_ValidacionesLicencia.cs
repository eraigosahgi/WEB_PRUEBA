using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public class Cl_ValidacionesLicencia
	{
		public RespuestaLicenciamiento ValidarLicencia(Peticion objeto_principal, ValidarLicencia datos_licencia, string url_plataforma)
		{
			string url_licencia = string.Empty;
			try
			{

				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				url_licencia = clase_configuraciones.ObtenerUrl(url_plataforma, AmbientesUrl.HGInetLicencia, 1);

				string ruta_rest = string.Format("{0}Api/ValidarLicenciamiento", url_licencia);
				RespuestaLicenciamiento respuesta = new RespuestaLicenciamiento();

				if (objeto_principal == null)
					throw new ApplicationException("Datos de la petición inválidos.");

				if (datos_licencia == null)
					throw new ApplicationException("Datos de la licencia inválidos.");

				if (string.IsNullOrWhiteSpace(objeto_principal.IdentificacionEmpresa) || objeto_principal.IdentificacionEmpresa.Equals("0"))
					throw new ApplicationException("Identificación de la empresa inválido.");


				List<string> apps_sin_serial = new List<string>()
					{
						CodigosAplicativo.HGInetSmart.GetHashCode().ToString(),
						CodigosAplicativo.Happgi.GetHashCode().ToString(),
					};


				if (string.IsNullOrWhiteSpace(datos_licencia.SerialAplicativo) && !apps_sin_serial.Contains(datos_licencia.CodigoAplicativo))
					throw new ApplicationException("Serial del aplicativo inválido.");

				try
				{
					string objeto_hijo = JsonConvert.SerializeObject(datos_licencia);

					//Construye la llave para la encripción de los datos.

					string llave_encripta = string.Empty;

					if (!apps_sin_serial.Contains(datos_licencia.CodigoAplicativo))
						llave_encripta = string.Format("{0}#{1}", datos_licencia.IdentificacionEmpresa, datos_licencia.SerialAplicativo);
					else
						llave_encripta = string.Format("{0}#{1}", datos_licencia.IdentificacionEmpresa, datos_licencia.CodigoAplicativo);

					//Encripta el objeto de tipo datos_adicionales en formato json empleando la llave de seguridad.
					string encripta = Cl_Seguridad.Encryption(objeto_hijo, llave_encripta);

					//Asigna la encripción de los datos al objeto principal.
					objeto_principal.DatosAdicionales = encripta;

				}
				catch (Exception excepcion)
				{
					throw new ApplicationException(string.Format("Error en la serialización de los datos de la licencia. {0}", excepcion.Message), excepcion.InnerException);
				}

				//Realiza la petición a la Api/ValidarLicenciamiento enviando los datos de la petición en b64.
				Cl_ClienteRest<RespuestaLicenciamiento> cliente = new Cl_ClienteRest<RespuestaLicenciamiento>(string.Format("{0}", ruta_rest), TipoContenido.Applicationjson.GetHashCode(), "");
				try
				{
					respuesta = cliente.POST(objeto_principal);
				}
				catch (Exception ex)
				{
					var cod = cliente.CodHttp;
					throw new ApplicationException(ex.Message, ex.InnerException);
				}

				return respuesta;
			}
			catch (Exception excepcion)
			{
				//RegistroLog.RegistroLog.EscribirLog(new Exception(string.Format("ValidarLicencia: Ruta Conexión: {0}; {1}", url_principal, JsonConvert.SerializeObject(excepcion))), MensajeCategoria.Licencia, MensajeTipo.Ninguno, MensajeAccion.consulta);
				string mensaje = excepcion.InnerException != null ? string.Format("{0} {1} {2}", excepcion.Message, excepcion.InnerException.Message, url_licencia) : string.Format("{0} {1}", excepcion.Message, url_licencia);
				throw new ApplicationException(mensaje);
			}
		}
	}
}
