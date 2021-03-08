using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIWebApi.ApiControllers.Utilidades
{
    public class RegistroController : ApiController
    {

		[AllowAnonymous]
		[HttpPost]
		[Route("api/Registro/RegistroClienteEcommerce")]
		public HttpResponseMessage RegistroClienteEcommerce(RespuestaLicenciamiento respuesta_licenciamiento)
		{
			try
			{
				ModeloAutenticacion authentication = ConstruirModelo(respuesta_licenciamiento);

				Ctrl_Registro ctrl_registro = new Ctrl_Registro(authentication);
				TblRegistro datos = ctrl_registro.Consultar().FirstOrDefault();

				var resultado = new
				{
					datos.IdSeguridad,
					datos.IntEstado,
					datos.IntValAud,
					datos.IntVersionBd,
					datos.StrNit,
					datos.StrNombre,
					datos.StrRutaC,
				};

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		private ModeloAutenticacion ConstruirModelo(RespuestaLicenciamiento respuesta_licenciamiento, string usuario_codigo = "")
		{
			try
			{
				if (respuesta_licenciamiento == null)
					throw new ApplicationException("No se encontró la licencia de uso del producto.");

				if (respuesta_licenciamiento.DatosAdicionales == null)
					throw new ApplicationException("No se encontró información adicional en la licencia de uso del producto.");

				InformacionServidor info_servidor = new InformacionServidor();

				if (respuesta_licenciamiento.DatosAdicionales.InfoServidor != null)
				{
					info_servidor = respuesta_licenciamiento.DatosAdicionales.InfoServidor;

					if (string.IsNullOrWhiteSpace(info_servidor.Servidor))
						throw new ApplicationException("Servidor Requerido.");

					if (string.IsNullOrWhiteSpace(info_servidor.BaseDatos))
						throw new ApplicationException("Base de Datos Requerida.");

					if (string.IsNullOrWhiteSpace(info_servidor.UsuarioBd))
						throw new ApplicationException("Usuario de Base de Datos Requerido.");

					if (string.IsNullOrWhiteSpace(info_servidor.ClaveBaseDatos))
						throw new ApplicationException("Clave de Base de Datos Requerida.");
				}

				ModeloAutenticacion authentication = new ModeloAutenticacion(string.Empty, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos,
					Convert.ToInt32(respuesta_licenciamiento.CodigoAplicativo), respuesta_licenciamiento.EdicionAplicativo, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.DatosAdicionales.RutaServiciosWeb);

				authentication.App_Parametros = new AutenticacionParametros();
				// obtiene el parámetro de configuración para consultar la URL de Plataforma 
				authentication.App_Parametros.RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				return authentication;
			}
			catch (ExcepcionHgi e)
			{
				throw e;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}



	}
}
