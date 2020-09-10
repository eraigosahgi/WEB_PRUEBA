using HGICtrlAdministrativo.Ecommerce;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.PagosElectronicos;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class EcommerceDocApiController : ApiController
	{

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/Insertar")]
		public HttpResponseMessage Insertar(TblEcommerceDoc EcommerceDoc)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				var resultado = _ecommerceDoc.Insertar(EcommerceDoc);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/ConfirmarCompra")]
		public HttpResponseMessage ConfirmarCompra(Guid id_seguridad)
		{

			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				TblDocumentos documento = _ecommerceDoc.CrearDocumentoCompra(id_seguridad);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, documento.IntDocumento);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}




		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/IniciarPago")]
		public HttpResponseMessage IniciarPago(Guid id_seguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				string ruta_completa = ctrl_ecommerce_doc.IniciarPago(id_seguridad);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, ruta_completa);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[AllowAnonymous]
		[HttpPost]
		[Route("api/EcommerceDoc/VerificarPago")]
		public HttpResponseMessage VerificarPago()
		{
			try
			{
				//Obtiene datos del header
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				string Pago = string.Empty;
				string CodValidacion = string.Empty;
				string ContrasenaActual = string.Empty;

				if (headers.Contains("Pago"))
				{
					Pago = headers.GetValues("Pago").First();
				}

				if (headers.Contains("CodValidacion"))
				{
					CodValidacion = headers.GetValues("CodValidacion").First();
				}

				var ConfigPago = JsonConvert.DeserializeObject<TblPasarelaPagosPI>(Pago);

				string CifradoSecundario = Cl_Seguridad.Encriptar_SHA256(ConfigPago.StrIdSeguridadRegistro.ToString() + "-" + ConfigPago.StrClienteIdentificacion + "-" + ConfigPago.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + ConfigPago.StrIdSeguridadComercio + "-" + ConfigPago.IntValor.ToString("0.##"));

				if (CodValidacion != CifradoSecundario)
				{
					throw new ApplicationException("");
				}

				string identificacion_empresa = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaEcommerce");
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
				RespuestaLicenciamiento respuesta_licencia = ctl_licencia.ProcesarLicenciaEcommerce(identificacion_empresa, ruta_fisica);

				InformacionServidor data_servidor = respuesta_licencia.DatosAdicionales.InfoServidor;

				ModeloAutenticacion auth = new ModeloAutenticacion(respuesta_licencia.IdentificacionEmpresa, data_servidor.Servidor, data_servidor.BaseDatos, data_servidor.UsuarioBd, data_servidor.ClaveBaseDatos, CodigosAplicativo.Happgi.GetHashCode(), 99, string.Empty);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				TblEcommerceDoc doc_ecommerce = ctrl_ecommerce_doc.VerificarPago(Pago);

				return Request.CreateResponse(HttpStatusCode.OK, doc_ecommerce);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


	}
}
