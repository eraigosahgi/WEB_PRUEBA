using HGICtrlAdministrativo.Ecommerce;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApi.Jwt;
using static HGICtrlAdministrativo.Ecommerce.Ctrl_EcommerceComprador;

namespace HGIWebApi.Views.HGIStore
{
	public partial class Account : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				string datos_validacion = string.Empty;

				datos_validacion = Request.QueryString["account"];

				if (string.IsNullOrWhiteSpace(datos_validacion))
					throw new ApplicationException("No se encontró la información para validar la cuenta.");

				byte[] bytes = Convert.FromBase64String(datos_validacion);
				string json = Encoding.Default.GetString(bytes);
				Validarcuenta datos_validar_cuenta = JsonConvert.DeserializeObject<Validarcuenta>(json);

				ModeloAutenticacion auth = ValidarLicencia(datos_validar_cuenta.IdEmpresa);
				Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(auth);
				TblEcommerceComprador datos_comprador = ctrl_comprador.ValidarCorreo(datos_validar_cuenta.CorreoComprador, datos_validar_cuenta.CodValidacion);

				LblTitulo.Text = string.Format("¡Hola {0}!", datos_comprador.StrNombres);
				LblContenido.Text = "Tu cuenta ha sido validada exitosamente.";
			}
			catch (Exception exception)
			{
				LblTitulo.Text = "¡Error!";
				LblContenido.Text = exception.Message;
			}
		}

		public ModeloAutenticacion ValidarLicencia(string identificacion_empresa)
		{
			try
			{
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
				string url_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
				string cod_app = CodigosAplicativo.HGIEcommerce.GetHashCode().ToString();

				Peticion objeto_peticion = new Peticion();
				objeto_peticion.CodigoAplicativo = cod_app;
				objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
				objeto_peticion.EdicionAplicativo = 1;

				ValidarLicencia datos_licencia = new ValidarLicencia();
				datos_licencia.CodigoAplicativo = cod_app;
				datos_licencia.CodigoCompania = "1";
				datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
				datos_licencia.IdentificacionEmpresa = identificacion_empresa;

				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
				RespuestaLicenciamiento respuesta_licencia = ctl_licencia.ProcesarLicenciaEcommerce(objeto_peticion, datos_licencia, url_plataforma_servicios, identificacion_empresa, ruta_fisica);

				InformacionServidor data_servidor = respuesta_licencia.DatosAdicionales.InfoServidor;
				AutenticacionRespuesta respuesta_token = JwtManager.GenerateTokenEcommerce(respuesta_licencia);

				ModeloAutenticacion auth = new ModeloAutenticacion(respuesta_licencia.IdentificacionEmpresa, data_servidor.Servidor, data_servidor.BaseDatos, data_servidor.UsuarioBd, data_servidor.ClaveBaseDatos, CodigosAplicativo.Happgi.GetHashCode(), 99, string.Empty, MotorBd.Sql, true, respuesta_licencia.DatosAdicionales.RutaServiciosWeb, respuesta_licencia.CompaniaCodigo);

				return auth;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

		}

	}
}