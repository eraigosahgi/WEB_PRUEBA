using HGICtrlGeneral;
using HGICtrlGeneral.Correos;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Ecommerce
{
	public class Ctrl_EcommerceComprador : BaseObject<TblEcommerceComprador>
	{
		#region Constructores 

		public Ctrl_EcommerceComprador(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// <returns>objetos</returns>
		public List<TblEcommerceComprador> Consultar()
		{
			var datos = (from item in context.TblEcommerceComprador.AsNoTracking()
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene la cuenta contable por código
		/// <returns>objeto</returns>
		public TblEcommerceComprador Consultar(Guid codigo)
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblEcommerceComprador.AsNoTracking()
						 where item.Guid == codigo
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obitne un comprador 
		/// </summary>
		/// <param name="tipo_identificacion">tipo_identificacion</param>
		/// <param name="identificacion">identificacion</param>
		/// <returns>TblEcommerceComprador</returns>
		public TblEcommerceComprador Consultar(string tipo_identificacion, string identificacion)
		{

			var datos = (from comprador in context.TblEcommerceComprador
						 where comprador.StrTipoId.Equals(tipo_identificacion)
						 && comprador.IntIdentificacion.Equals(identificacion)
						 select comprador).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// obtiene un comprador desde la tabla de documentos ecommerce
		/// </summary>
		/// <param name="id_seguridad">id de segurdiad del documento ecommerce</param>
		/// <returns>TblEcommerceComprador</returns>
		public TblEcommerceComprador ConsultarCompradorEnDocumento(Guid id_seguridad)
		{
			TblEcommerceComprador comprador = null;

			try
			{
				if (id_seguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

				TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

				if (tabla_doc == null)
					throw new ApplicationException("No se encontro documento con el id indicado");

				comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(tabla_doc.StrDataComprador);

				return comprador;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (comprador != null)
					mensaje_adicional = string.Format("Identificacion '{0}'", comprador.IntIdentificacion);
			}

			return comprador;
		}


		public TblEcommerceComprador ConsultarPorCorreo(string correo_comprador)
		{

			try
			{
				var datos = (from comprador in context.TblEcommerceComprador
							 where comprador.StrMail.Equals(correo_comprador)
							 select comprador).FirstOrDefault();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceComprador Insertar(TblEcommerceComprador objeto)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				TblEcommerceComprador tbl_comprador = this.Consultar(objeto.StrTipoId, objeto.IntIdentificacion);

				if (tbl_comprador != null)
					throw new ApplicationException(string.Format("La Identificacion {0}-{1} ya se encuentra registrada en nuestra plataforma.", objeto.StrTipoId, objeto.IntIdentificacion));

				TblEcommerceComprador tbl_comprador_correo = this.ConsultarPorCorreo(objeto.StrMail);

				if (tbl_comprador_correo != null)
					throw new ApplicationException(string.Format("El Correo Electrónico {0} ya se encuentra registrado en nuestra plataforma.", objeto.StrMail));


				objeto.StrClave = Cl_Seguridad.Encripta(objeto.StrClave);
				objeto.DatFecha = Cl_Fecha.GetFecha();
				objeto.Guid = Guid.NewGuid();
				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// inserta un comprador desde la tabla de documentos ecommerce
		/// </summary>
		/// <param name="id_seguridad">id de segurdiad del documento ecommerce</param>
		/// <returns></returns>
		public TblEcommerceComprador InsertarDesdeDoc(Guid id_seguridad)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (id_seguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

				TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

				if (tabla_doc == null)
					throw new ApplicationException("No se encontro documento con el id indicado");

				TblEcommerceComprador comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(tabla_doc.StrDataComprador);

				comprador.Guid = Guid.NewGuid();
				comprador.DatFecha = Cl_Fecha.GetFecha();
				objeto_retorno = this.Add(comprador);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto_retorno != null)
					mensaje_adicional = string.Format("Identificacion '{0}'", objeto_retorno.IntIdentificacion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		#endregion

		#region Eliminar

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceComprador Eliminar(TblEcommerceComprador objeto)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Id Seguridad '{0}'", objeto.Guid);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Actualizar

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceComprador Actualizar(TblEcommerceComprador objeto)
		{
			TblEcommerceComprador objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Id Seguridad '{0}'", objeto.Guid);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualiza la información del comprador en base de datos
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblEcommerceComprador ActualizarComprador(TblEcommerceComprador objeto)
		{
			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				TblEcommerceComprador tbl_comprador = this.Consultar(objeto.StrTipoId, objeto.IntIdentificacion);

				if (tbl_comprador == null)
					throw new ApplicationException(string.Format("La Identificacion {0}-{1} no se encuentra registrado en nuestra plataforma.", objeto.StrTipoId, objeto.IntIdentificacion));


				if (!tbl_comprador.StrMail.Equals(objeto.StrMail))
				{
					TblEcommerceComprador tbl_comprador_correo = this.ConsultarPorCorreo(objeto.StrMail);
					throw new ApplicationException(string.Format("El Correo Electrónico {0} ya se encuentra registrado en nuestra plataforma.", objeto.StrMail));
				}

				tbl_comprador.StrNombres = objeto.StrNombres;
				tbl_comprador.StrApellidos = objeto.StrApellidos;
				tbl_comprador.StrMail = objeto.StrMail;
				tbl_comprador.StrTelefono = objeto.StrTelefono;
				tbl_comprador.StrDireccion = objeto.StrDireccion;
				tbl_comprador.StrCiudad = objeto.StrCiudad;
				tbl_comprador.StrCodPostal = objeto.StrCodPostal;

				objeto = this.Actualizar(tbl_comprador);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto;
		}

		#endregion

		#region Validaciones

		/// <summary>
		/// valida la existencia del comprador en base de datos por correo electrónico.
		/// 1: Existe, permite restablecer contraseña.
		/// 2: No se encuentra validado el correo, envía mail con código de seguridad.
		/// 3: no se encuentra registrado.
		/// </summary>
		/// <param name="correo_comprador"></param>
		/// <returns></returns>
		public int ValidarExistencia(string correo_comprador)
		{
			try
			{
				TblEcommerceComprador datos = ConsultarPorCorreo(correo_comprador);

				if (datos == null)
					return 3;

				if (!datos.BitValidadoMail)
				{
					NotificacionCodigoVerificacion(datos);
					return 2;
				}

				return 1;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Valida el correo electrónico del comprador.
		/// </summary>
		/// <param name="correo_comprador"></param>
		/// <param name="codigo_validacion"></param>
		/// <returns></returns>
		public TblEcommerceComprador ValidarCorreo(string correo_comprador, string codigo_verificacion)
		{
			try
			{
				var datos = (from comprador in context.TblEcommerceComprador
							 where comprador.StrMail.Equals(correo_comprador)
							 && comprador.StrCodClave.Equals(codigo_verificacion)
							 select comprador).FirstOrDefault();


				if (datos == null)
					throw new ApplicationException("El código de verificación no existe o ha caducado.");

				datos.BitValidadoMail = true;
				datos.StrCodClave = string.Empty;

				this.Actualizar(datos);

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene el comprador en base de datos por email y clave.
		/// </summary>
		/// <param name="correo_comprador"></param>
		/// <param name="clave_comprador"></param>
		/// <returns></returns>
		public TblEcommerceComprador Autenticar(string correo_comprador, string clave_comprador)
		{
			try
			{
				clave_comprador = Cl_Seguridad.Encripta(clave_comprador);

				TblEcommerceComprador datos = this.ConsultarPorCorreo(correo_comprador);

				if (datos == null)
					throw new ApplicationException("El Comprador no se encuentra registrado en nuestra plataforma.");

				if (!datos.BitValidadoMail)
					throw new ApplicationException("La cuenta no se encuentra validada.");

				if (string.IsNullOrWhiteSpace(datos.StrClave))
					throw new ApplicationException("La cuenta no tiene una clave asignada, solicite su restablecimiento para continuar.");

				if (!datos.StrClave.Equals(clave_comprador))
					throw new ApplicationException("La Clave ingresada es incorrecta.");

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Realiza el cambio de contraseña
		/// </summary>
		/// <param name="correo_comprador"></param>
		/// <param name="clave_comprador"></param>
		/// <param name="codigo_verificacion"></param>
		/// <returns></returns>
		public TblEcommerceComprador CambiarClave(string correo_comprador, string clave_comprador, string codigo_verificacion)
		{
			try
			{
				clave_comprador = Cl_Seguridad.Encripta(clave_comprador);

				TblEcommerceComprador datos = this.ConsultarPorCorreo(correo_comprador);

				if (datos == null)
					throw new ApplicationException("El Comprador no se encuentra registrado en nuestra plataforma.");

				if (!datos.StrCodClave.Equals(codigo_verificacion))
					throw new ApplicationException("El código de verificación no existe o ha caducado.");

				datos.BitValidadoMail = true;
				datos.StrCodClave = string.Empty;
				datos.StrClave = clave_comprador;

				this.Actualizar(datos);

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion


		#region Correos

		/// <summary>
		///Obtiene el comprador y envia el código de seguridad por correo
		/// </summary>
		/// <param name="correo_comprador"></param>
		public bool EnviarCodigoVerificacion(string correo_comprador)
		{
			try
			{
				TblEcommerceComprador datos = ConsultarPorCorreo(correo_comprador);
				NotificacionCodigoVerificacion(datos);

				return true;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Envía una notificación con el código de acceso
		/// </summary>
		/// <param name="tbl_comprador"></param>
		public void NotificacionCodigoVerificacion(TblEcommerceComprador tbl_comprador)
		{
			try
			{
				//Genera Código Aleatorio
				string codigo_verificacion = Cl_Texto.DatosAleatorios(8, 0);

				//Obtiene Datos empresa
				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas tbl_empresas = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_verificar_correo_ecommerce.html");
				ruta_plantilla_html = string.Format("{0}", ruta_plantilla_html);

				if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
				{
					FileInfo file = new FileInfo(ruta_plantilla_html);

					string contenido_html = file.OpenText().ReadToEnd();

					if (file != null)
					{
						if (tbl_empresas.Logo != null)
						{
							string logo_empresa = "<img height='auto' src ='data:image/jpeg;base64," + Convert.ToBase64String(tbl_empresas.Logo) + "' style ='border:none;border-radius:0;display:block;outline:none;text-decoration:none;height:auto;width:15%;font-size:13px;' />";
							contenido_html = contenido_html.Replace("{LogoEmpresa}", logo_empresa);
						}
						else
							contenido_html = contenido_html.Replace("{LogoEmpresa}", string.Empty);

						contenido_html = contenido_html.Replace("{CompradorNombre}", tbl_comprador.StrNombres);
						contenido_html = contenido_html.Replace("{CodigoVerificacion}", codigo_verificacion);
						contenido_html = contenido_html.Replace("{EmpresaRazonSocial}", tbl_empresas.StrEmpresa);

						string asunto_envio = "Verifica tu cuenta";

						List<DestinatarioEmail> lista_destinatario = new List<DestinatarioEmail>();
						DestinatarioEmail destinatario = new DestinatarioEmail();
						destinatario.Email = tbl_comprador.StrMail;
						destinatario.Nombre = string.Format("{0} {1}", tbl_comprador.StrNombres, tbl_comprador.StrApellidos);
						destinatario.Tipo = TipoDestinatario.Para;
						lista_destinatario.Add(destinatario);

						string destinatario_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");

						Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);
						ctrl_mail.Enviar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_empresas.StrNit, asunto_envio, contenido_html, string.Empty, lista_destinatario, null, true, string.Empty, CodigosAplicativo.Happgi);
					}
				}
				else
					throw new ApplicationException("No se encontró una plantilla para el envio del mail.");

				tbl_comprador.StrCodClave = codigo_verificacion;
				this.Actualizar(tbl_comprador);

			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion


	}
}
