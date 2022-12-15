using HGICtrlAdministrativo.Ecommerce;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Ecommerce
{
	public class EcommerceCompradorController : ApiController
	{
		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceComprador/Obtener")]
		public HttpResponseMessage Obtener()
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				List<TblEcommerceComprador> datos = ctrl_ecommerce_doc.Consultar();

				var response = datos.Select(item => new
				{
					item.BitValidadoMail,
					item.BitValidadoTercero,
					item.DatFecha,
					item.Guid,
					item.IntIdentificacion,
					item.StrApellidos,
					item.StrCiudad,
					item.StrClave,
					item.StrCodClave,
					item.StrCodPostal,
					item.StrDireccion,
					item.StrMail,
					item.StrNombres,
					item.StrTelefono,
					item.StrTipoId,
					item.IntPerfil,
					NombreCompleto = string.Format("{0} {1}", item.StrNombres, item.StrApellidos)
				});

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceComprador/Obtener")]
		public HttpResponseMessage Obtener(Guid id_comprador)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.Consultar(id_comprador);

				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(auth);

				TblCiudades datos_divipola = ctrl_ciudades.Consultar(respuesta.StrCiudad);

				var response = new
				{
					respuesta.BitValidadoMail,
					respuesta.BitValidadoTercero,
					respuesta.DatFecha,
					respuesta.Guid,
					respuesta.IntIdentificacion,
					respuesta.StrApellidos,
					respuesta.StrCiudad,
					respuesta.StrClave,
					respuesta.StrCodClave,
					respuesta.StrCodPostal,
					respuesta.StrDireccion,
					respuesta.StrMail,
					respuesta.StrNombres,
					respuesta.StrTelefono,
					respuesta.StrTipoId,
					respuesta.IntPerfil,
					StrDepartamento = (datos_divipola != null) ? datos_divipola.StrDepartamento : string.Empty
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceComprador/Obtener")]
		public HttpResponseMessage Obtener(string tipo_identificacion, string identificacion)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.Consultar(tipo_identificacion, identificacion);

				object response = null;

				if (respuesta != null)
				{
					response = new
					{
						respuesta.BitValidadoMail,
						respuesta.BitValidadoTercero,
						respuesta.DatFecha,
						respuesta.Guid,
						respuesta.IntIdentificacion,
						respuesta.StrApellidos,
						respuesta.StrCiudad,
						respuesta.StrClave,
						respuesta.StrCodClave,
						respuesta.StrCodPostal,
						respuesta.StrDireccion,
						respuesta.StrMail,
						respuesta.StrNombres,
						respuesta.StrTelefono,
						respuesta.StrTipoId,
						respuesta.IntPerfil,
					};
				}

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		/// <summary>
		/// Inserta en base de datos un comprador
		/// </summary>
		/// <param name="datos"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceComprador/Insertar")]
		public HttpResponseMessage Insertar(TblEcommerceComprador datos)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.Insertar(datos);

				var response = new
				{
					respuesta.BitValidadoMail,
					respuesta.BitValidadoTercero,
					respuesta.DatFecha,
					respuesta.Guid,
					respuesta.IntIdentificacion,
					respuesta.StrApellidos,
					respuesta.StrCiudad,
					respuesta.StrClave,
					respuesta.StrCodClave,
					respuesta.StrCodPostal,
					respuesta.StrDireccion,
					respuesta.StrMail,
					respuesta.StrNombres,
					respuesta.StrTelefono,
					respuesta.StrTipoId,
					respuesta.IntPerfil,
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}


		/// <summary>
		/// Actualiza en base de datos un comprador
		/// </summary>
		/// <param name="datos"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/Actualizar")]
		public HttpResponseMessage Actualizar(TblEcommerceComprador datos)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.ActualizarComprador(datos);

				var response = new
				{
					respuesta.BitValidadoMail,
					respuesta.BitValidadoTercero,
					respuesta.DatFecha,
					respuesta.Guid,
					respuesta.IntIdentificacion,
					respuesta.StrApellidos,
					respuesta.StrCiudad,
					respuesta.StrClave,
					respuesta.StrCodClave,
					respuesta.StrCodPostal,
					respuesta.StrDireccion,
					respuesta.StrMail,
					respuesta.StrNombres,
					respuesta.StrTelefono,
					respuesta.StrTipoId,
					respuesta.IntPerfil,
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		/// <summary>
		/// valida la existencia del comprador en base de datos por correo electrónico.
		/// </summary>
		/// <param name="correo_comprador"></param>
		/// <returns></returns>
		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/ValidarExistencia")]
		public HttpResponseMessage ValidarExistencia(string correo_comprador, bool envia_mail)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				int respuesta = ctrl_ecommerce_doc.ValidarExistencia(correo_comprador, envia_mail);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/EnviarCodigoVerificacion")]
		public HttpResponseMessage EnviarCodigoVerificacion(string correo_comprador, bool valida_cuenta = true)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				bool respuesta = ctrl_ecommerce_doc.EnviarCodigoVerificacion(correo_comprador, valida_cuenta);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/ValidarCorreo")]
		public HttpResponseMessage ValidarCorreo(ObjetoAuthComprador datos)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.ValidarCorreo(datos.correo_comprador, datos.codigo_verificacion);

				var response = new
				{
					respuesta.BitValidadoMail,
					respuesta.BitValidadoTercero,
					respuesta.DatFecha,
					respuesta.Guid,
					respuesta.IntIdentificacion,
					respuesta.StrApellidos,
					respuesta.StrCiudad,
					respuesta.StrClave,
					respuesta.StrCodClave,
					respuesta.StrCodPostal,
					respuesta.StrDireccion,
					respuesta.StrMail,
					respuesta.StrNombres,
					respuesta.StrTelefono,
					respuesta.StrTipoId,
					respuesta.IntPerfil,
				};


				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/Autenticar")]
		public HttpResponseMessage Autenticar(ObjetoAuthComprador datos)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.Autenticar(datos.correo_comprador, datos.clave_comprador);

				var response = new
				{
					respuesta.BitValidadoMail,
					respuesta.BitValidadoTercero,
					respuesta.DatFecha,
					respuesta.Guid,
					respuesta.IntIdentificacion,
					respuesta.StrApellidos,
					respuesta.StrCiudad,
					respuesta.StrClave,
					respuesta.StrCodClave,
					respuesta.StrCodPostal,
					respuesta.StrDireccion,
					respuesta.StrMail,
					respuesta.StrNombres,
					respuesta.StrTelefono,
					respuesta.StrTipoId,
					respuesta.IntPerfil,
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/CambiarClave")]
		public HttpResponseMessage CambiarClave(ObjetoAuthComprador datos)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador respuesta = ctrl_ecommerce_doc.CambiarClave(datos.correo_comprador, datos.clave_comprador, datos.codigo_verificacion);

				var response = new
				{
					respuesta.BitValidadoMail,
					respuesta.BitValidadoTercero,
					respuesta.DatFecha,
					respuesta.Guid,
					respuesta.IntIdentificacion,
					respuesta.StrApellidos,
					respuesta.StrCiudad,
					respuesta.StrClave,
					respuesta.StrCodClave,
					respuesta.StrCodPostal,
					respuesta.StrDireccion,
					respuesta.StrMail,
					respuesta.StrNombres,
					respuesta.StrTelefono,
					respuesta.StrTipoId,
					respuesta.IntPerfil,
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceComprador/EnvioFormularioPRQ")]
		public HttpResponseMessage EnvioFormularioPRQ(Ctrl_EcommerceComprador.FormularioPRQ datos_pqr, string correo_receptor)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				ctrl_ecommerce_doc.EnvioFormularioPRQ(datos_pqr, correo_receptor);

				return Request.CreateResponse(HttpStatusCode.OK, true);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceComprador/ValidarComoTercero")]
		public HttpResponseMessage ValidarComoTercero(string tipo_identificacion, string identificacion)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_EcommerceComprador ctrl_ecommerce_doc = new Ctrl_EcommerceComprador(auth);
				TblTerceros datos_tercero = ctrl_ecommerce_doc.ValidarComoTercero(tipo_identificacion, identificacion);

				var response = new
				{
					datos_tercero.StrTipoId,
					datos_tercero.IntIdentificacion,
					datos_tercero.IntDv,
					datos_tercero.StrNombre,
					datos_tercero.StrApellido1,
					datos_tercero.StrTelefono,
					datos_tercero.StrMail,
					datos_tercero.StrDireccion,
					datos_tercero.StrCodPostal,
					datos_tercero.StrCiudad,
					datos_tercero.DatFechaAct,
					datos_tercero.DatFechaActEstado,
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
	}

	public class ObjetoAuthComprador
	{
		public string correo_comprador { get; set; }
		public string codigo_verificacion { get; set; }
		public string clave_comprador { get; set; }
	}

}
