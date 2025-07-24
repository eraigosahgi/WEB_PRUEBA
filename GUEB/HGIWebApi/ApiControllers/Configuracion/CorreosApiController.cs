using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Correos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{
	public class CorreosApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Parametros;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_Empresas };
        private void ActualizarPermisoAplicacion()
		{
			int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

			switch (aplicacion)
			{
				case 24:
					CodigoOpcion = CodigosPermisos.ConParametrosGenerales; //Permiso Contable
					break;
				case 25:
					CodigoOpcion = CodigosPermisos.ParametrosGeneralesNom; // Permiso de Nómina
					break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosParametros;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmParametros;//Permiso CRM
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsParametros;//Permiso WMS
					break;
				default:
					CodigoOpcion = CodigosPermisos.Parametros; //Permiso administrativo
					break;
			}
		}

		#region Consultar
		// GET: api/Correo
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Correos/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				Ctrl_Correos _Correo = new Ctrl_Correos(auth);
				List<TblParametrosCorreo> datos = _Correo.Consultar();

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = datos.Select(item => new
					{
						item.IdSeguridad,
						item.StrtipoCorreo,
						item.StrMailEnvio,
						item.StrMailEnvioNombre,
						item.StrCuentaEnvio,
						item.StrMailEnvioCCO
					})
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

		#endregion
        
		#region Consultar Tipos Correo
		// GET: api/Correo
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Correos/ConsultarTiposCorreo")]
		public HttpResponseMessage ConsultarTiposCorreo()
		{
			try
			{
				ActualizarPermisoAplicacion();
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_TiposCorreo _Correo = new Ctrl_TiposCorreo(auth);
				List<TblTiposCorreo> datos = _Correo.Consultar();

				var resultado = datos.Select(item => new
				{
					item.IdSeguridad,
					item.StrIdTipoCorreo,
					item.StrDescripcion,
				});

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}

		#endregion

		#region Insertar
		[JwtAuthentication]
		[HttpPost]
		[Route("api/Correos/Insertar")]
		public HttpResponseMessage Insertar(TblParametrosCorreo TblCorreo)
		{

			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_Correos _Correos = new Ctrl_Correos(auth);

				//Guardamos registro
				TblParametrosCorreo TblParametrosCorreo = _Correos.Insertar(TblCorreo);

				//Generamos respuesta de la petición
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,

					Datos = new
					{
						TblParametrosCorreo.IdSeguridad,
						TblParametrosCorreo.StrtipoCorreo,
						TblParametrosCorreo.StrMailEnvio,
						TblParametrosCorreo.StrMailEnvioNombre,
						TblParametrosCorreo.StrCuentaEnvio,
						TblParametrosCorreo.StrMailEnvioCCO


					}

				};

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
		#endregion

		#region Actualizar
		[JwtAuthentication]
		[HttpPut]
		[Route("api/Correos/Actualizar")]
		public HttpResponseMessage Actualizar(TblParametrosCorreo TblCorreo, Guid IdSeguridad)
		{
			try
			{
				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_Correos _TblParametrosCorreo = new Ctrl_Correos(auth);

				TblParametrosCorreo TblParametrosCorreo = _TblParametrosCorreo.Actualizar(TblCorreo, IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblParametrosCorreo.IdSeguridad,
						TblParametrosCorreo.StrtipoCorreo,
						TblParametrosCorreo.StrMailEnvio,
						TblParametrosCorreo.StrMailEnvioNombre,
						TblParametrosCorreo.StrCuentaEnvio,
						TblParametrosCorreo.StrMailEnvioCCO

					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
		#endregion

		#region Eliminar
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Correos/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ActualizarPermisoAplicacion();

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

				Ctrl_Correos _TblParametrosCorreo = new Ctrl_Correos(auth);

				TblParametrosCorreo TblParametrosCorreo = _TblParametrosCorreo.Consultar(IdSeguridad);

				TblParametrosCorreo = _TblParametrosCorreo.Eliminar(IdSeguridad);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = new
					{
						TblParametrosCorreo.IdSeguridad,
						TblParametrosCorreo.StrtipoCorreo,
						TblParametrosCorreo.StrMailEnvio,
						TblParametrosCorreo.StrMailEnvioNombre,
						TblParametrosCorreo.StrCuentaEnvio,
						TblParametrosCorreo.StrMailEnvioCCO

					}
				};

				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}
        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/CorreosCRM/EnviarEmail")]
        public HttpResponseMessage EnviarEmail(int uno_a_uno, List<DestinatarioEmail> correos_destino, List<DestinatarioEmail> correos_copia, string mensaje, string asunto, int contenido_html)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(asunto))
                    throw new Exception("Asunto inválido.");

                if (string.IsNullOrWhiteSpace(mensaje))
                    throw new Exception("Mensaje inválido.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);
                
                bool envio_uno_a_uno = false;

                if (uno_a_uno == 1)
                    envio_uno_a_uno = true;

                bool html = false;

                if (contenido_html == 1)
                    html = true;

                // enviar correo electrónico
                Ctrl_Mail ctrl_Mail = new Ctrl_Mail(auth);
                ctrl_Mail.EnviarEmails(envio_uno_a_uno, mensaje, asunto, html, correos_destino, correos_copia);

                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/CorreosCRM/EnviarDocumento")]
        public HttpResponseMessage EnviarDocumento(string codigo_transaccion, string numero_documento, string asunto, List<HGICtrlUtilidades.DestinatarioEmail> correos_destino, List<HGICtrlUtilidades.DestinatarioEmail> correos_copia)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("La Transacción es obligatoria.");
                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(asunto))
                    throw new Exception("El Asunto es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                //Enviar e-mail
                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                ctrl_Documentos.Enviar(codigo_transaccion, numero_documento, asunto, correos_destino, correos_copia);

                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
        #endregion

    }

}