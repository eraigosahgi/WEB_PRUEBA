using HGICtrlCrm.Servicio;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Crm.Servicio
{
    public class ProcesosAsteriskApiController : ApiController
    {

		#region Autenticación

		[AllowAnonymous]
		[HttpPost]
		[Route("Api/AuthenticationAsterisk")]
		public HttpResponseMessage AuthenticationAsterisk(string empresa_identificacion, string usuario_codigo, string usuario_clave)
		{
			try
			{
				RespuestaLicenciaHappgi respuesta_licenciamiento = new RespuestaLicenciaHappgi();

				string bd_servidor = "192.168.0.251\\HGINET";
				string bd_usuario = "Hgi";
				string bd_clave = "Hgi";
				string bd_nombre = "HGI";

				/*string bd_servidor = "DESAQA-PC\\SQL2014";
				string bd_usuario = "Hgi";
				string bd_clave = "Hgi";
				string bd_nombre = "qa_hgi";*/

				InformacionServidor InfoServidor = new InformacionServidor();
				InfoServidor.Servidor = bd_servidor;
				InfoServidor.UsuarioBd = bd_usuario;
				InfoServidor.ClaveBaseDatos = bd_clave;
				InfoServidor.BaseDatos = bd_nombre;
				respuesta_licenciamiento.InfoServidor = InfoServidor;

				List<Licencia> LicenciasRegistradas = new List<Licencia>();
				Licencia Licencia = new Licencia();
				Licencia.AplicacionCodigo = "23";
				Licencia.AplicacionDescripcion = "HGISAS";
				Licencia.NumeroAccesos = 100;

				InformacionLicencia info = new InformacionLicencia();
				info.NumeroAccesos = 100;

				Notificacion not = new Notificacion();
				not.Codigo = 0;
				not.Mensaje = "";

				Licencia.Notificacion = not;
				respuesta_licenciamiento.Notificacion = not;

				LicenciasRegistradas.Add(Licencia);

				respuesta_licenciamiento.LicenciasRegistradas = LicenciasRegistradas;

				respuesta_licenciamiento.IP = "101";

				ModeloAutenticacion authentication = new ModeloAutenticacion(empresa_identificacion, respuesta_licenciamiento.InfoServidor.Servidor, respuesta_licenciamiento.InfoServidor.BaseDatos, respuesta_licenciamiento.InfoServidor.UsuarioBd, respuesta_licenciamiento.InfoServidor.ClaveBaseDatos, Convert.ToInt32(respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault().AplicacionCodigo), 23, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.IP);

				//Se valida si tiene algun proceso de actualizacion pendiente
				//HGIDataMigraciones.Migracion.ValidarCambios(authentication.Empresa_Identificacion, authentication.BD_Servidor, authentication.BD_Nombre, authentication.BD_Usuario, authentication.BD_Clave, authentication.App_Codigo, authentication.App_Edicion_Codigo, authentication.App_Usuario);
				//Se valida autenticacion y se crea el token
				AutenticacionRespuesta respuesta_token = JwtManager.GenerateToken(respuesta_licenciamiento, empresa_identificacion, usuario_codigo, usuario_clave, Licencia.AplicacionCodigo, true);
				return Request.CreateResponse(HttpStatusCode.OK, respuesta_token.JwtToken);

			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}
		
		#endregion

		#region Consultas

		/// <summary>
		/// Valida si un Tercero Existe
		/// </summary>
		/// <param name="tercero"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ValidaTercero")]
		public HttpResponseMessage ValidaTercero(string tercero)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				bool respuesta = ctrl_asterisk.ValidaTercero(tercero);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Valida si un tercero tiene contrato activo para una aplicación
		/// </summary>
		/// <param name="tercero"></param>
		/// <param name="referencia"></param>
		/// <param name="fecha"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ValidaContrato")]
		public HttpResponseMessage ValidaContrato(string tercero, string referencia, DateTime fecha)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.ValidaContrato(tercero, referencia, fecha);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("Api/Asterisk/ValidaContratoTercero")]
		public HttpResponseMessage ValidaContratoTercero(string tercero, string referencia, DateTime fecha)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.ValidaContrato(tercero, referencia, fecha);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Cantidad de Contratos vigentes de un tercero
		/// </summary>
		/// <param name="tercero"></param>
		/// <param name="fecha"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ContratosVigentesTercero")]
		public HttpResponseMessage ContratosVigentesTercero(string tercero, DateTime fecha)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.ContratosVigentesTercero(tercero, fecha);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Consulta el ultimo Número de Caso
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ConsultaCaso")]
		public HttpResponseMessage ConsultaCaso()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.ConsultaCaso();

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene los minutos consumidos por una linea
		/// </summary>
		/// <param name="calldate"></param>
		/// <param name="dstchannel"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ConsumoMinutosLinea")]
		public HttpResponseMessage ConsumoMinutosLinea(DateTime calldate, string dstchannel)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.ConsumoMinutosLinea(calldate, dstchannel);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene la fecha de Corte de un Canal
		/// </summary>
		/// <param name="fecha1"></param>
		/// <param name="fecha2"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/FechaCorte")]
		public HttpResponseMessage FechaCorte(int diferencia, DateTime fecha)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				DateTime respuesta = ctrl_asterisk.FechaCorte(diferencia, fecha);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}
		
		/// <summary>
		/// Valida si un tercero tiene Cartera vencida
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="edad_documento"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ValidaCarteraVencida")]
		public HttpResponseMessage ValidaCarteraVencida(DateTime fecha, string tercero, int edad_documento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.ValidaCarteraVencida(fecha, tercero,edad_documento);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene los dias de la cartera Vencida
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="edad_documento"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/DiasCarteraVencida")]
		public HttpResponseMessage DiasCarteraVencida(DateTime fecha, string tercero, int edad_documento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.DiasCarteraVencida(fecha, tercero, edad_documento);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene el Valor de la cartera Vencida
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="edad_documento"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ValorCarteraVencida")]
		public HttpResponseMessage ValorCarteraVencida(DateTime fecha, string tercero, int edad_documento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				decimal respuesta = ctrl_asterisk.ValorCarteraVencida(fecha, tercero, edad_documento);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene los dias de bloqueo de la cartera
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/DiasBloqueoCartera")]
		public HttpResponseMessage DiasBloqueoCartera()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.DiasBloqueoCartera();

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene los dias de gracia de la cartera para un tercero
		/// </summary>
		/// <param name="tercero"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/DiasGracia")]
		public HttpResponseMessage DiasGracia(string tercero)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				short respuesta = ctrl_asterisk.DiasGracia(tercero);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Valida si un dia es festivo
		/// </summary>
		/// <param name="fecha"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpGet]
		[Route("Api/Asterisk/ValidaFestivo")]
		public HttpResponseMessage ValidaFestivo(DateTime fecha)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				int respuesta = ctrl_asterisk.ValidaFestivo(fecha);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		#endregion

		#region Registros

		/// <summary>
		/// Registra las llamadas que no reciben servicio
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="referencia"></param>
		/// <param name="tipo"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("Api/Asterisk/RegistroLlamadasSinServicio")]
		public HttpResponseMessage RegistroLlamadasSinServicio(DateTime fecha, string tercero, string referencia, int tipo)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.RegistroLlamadasSinServicio(fecha, tercero, referencia, tipo);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Crea un caso para atencion de la llamada
		/// </summary>
		/// <param name="evento"></param>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="referencia"></param>
		/// <param name="tipo_evento"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("Api/Asterisk/RegistroCasoLlamada")]
		public HttpResponseMessage RegistroCasoLlamada(int evento, DateTime fecha, string tercero, string referencia, string tipo_evento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.RegistroCasoLlamada(evento, fecha, tercero, referencia, tipo_evento);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Registra el Numero de telefono nuevo de un tercero
		/// </summary>
		/// <param name="tercero"></param>
		/// <param name="telefono"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("Api/Asterisk/RegistroTelefono")]
		public HttpResponseMessage RegistroTelefono(string tercero, string telefono)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.RegistroTelefono(tercero, telefono);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Crea la llamada del caso
		/// </summary>
		/// <param name="llamada"></param>
		/// <param name="evento"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("Api/Asterisk/RegistroLlamada")]
		public HttpResponseMessage RegistroLlamada(string llamada, int evento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.RegistroLlamada(llamada, evento);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		#endregion

		#region Actualizaciones

		/// <summary>
		/// Cierra el caso
		/// </summary>
		/// <param name="evento"></param>
		/// <param name="fecha_solucion"></param>
		/// <param name="fecha_cierre"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPut]
		[Route("Api/Asterisk/CierreCaso")]
		public HttpResponseMessage CierreCaso(int evento, DateTime fecha_solucion, DateTime fecha_cierre)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.CierreCaso(evento, fecha_solucion, fecha_cierre);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Actualiza los minutos del CDR
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPut]
		[Route("Api/Asterisk/ActualizaMinutosCdr")]
		public HttpResponseMessage ActualizaMinutosCdr()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_ProcesosAsterisk ctrl_asterisk = new Ctrl_ProcesosAsterisk(auth);
				string respuesta = ctrl_asterisk.ActualizaMinutosCdr();

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		#endregion

	}
}
