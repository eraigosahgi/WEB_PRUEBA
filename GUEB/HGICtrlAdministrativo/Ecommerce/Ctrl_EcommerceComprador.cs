using HGICtrlGeneral;
using HGICtrlGeneral.Correos;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Ecommerce
{
	public class Ctrl_EcommerceComprador : BaseObject<TblEcommerceComprador>
	{
		public class FormularioPRQ
		{
			public string TipoSolicitud { get; set; }
			public string NumeroPedido { get; set; }
			public string MotivoSolicitud { get; set; }
			public string Nombre { get; set; }
			public string Apellido { get; set; }
			public string TipoIdentificacion { get; set; }
			public string NumeroIdentificacion { get; set; }
			public string NumeroTelefono { get; set; }
			public string Email { get; set; }
			public string Departamento { get; set; }
			public string Ciudad { get; set; }
			public string Direccion { get; set; }
		}

		public class Validarcuenta
		{
			public string IdEmpresa { get; set; }
			public string CorreoComprador { get; set; }
			public string CodValidacion { get; set; }
		}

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
				throw new ApplicationException(e.Message, e.InnerException);
			}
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
				objeto.IntPerfil = 0;
				objeto_retorno = this.Add(objeto);

				//Almacena la dirección del comprador en la tabla de direcciones
				try
				{
					Ctrl_DireccionesComprador ctrl_direcciones = new Ctrl_DireccionesComprador(autenticacion);
					TblDireccionesComprador direccion = new TblDireccionesComprador();
					direccion.IdComprador = objeto_retorno.Guid;
					direccion.StrCiudad = objeto_retorno.StrCiudad;
					direccion.StrDireccion = objeto_retorno.StrDireccion;
					ctrl_direcciones.Insertar(direccion);
				}
				catch (Exception)
				{
					throw;
				}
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
				throw new ApplicationException(e.Message, e.InnerException);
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
				throw new ApplicationException(e.Message, e.InnerException);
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
				throw new ApplicationException(e.Message, e.InnerException);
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
		public int ValidarExistencia(string correo_comprador, bool envia_mail)
		{
			try
			{
				TblEcommerceComprador datos = ConsultarPorCorreo(correo_comprador);

				if (datos == null)
					return 3;

				if (!datos.BitValidadoMail)
				{
					if (envia_mail)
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

				if (datos.BitValidadoMail)
					throw new ApplicationException("Tu cuenta ya ha sido validada.");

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


		public TblTerceros ValidarComoTercero(string tipo_identificacion, string identificacion)
		{
			try
			{
				//Valida la existencia del comprador.
				TblEcommerceComprador datos_comprador = Consultar(tipo_identificacion, identificacion);

				if (datos_comprador == null)
					throw new ApplicationException(string.Format("El comprador con identificación {0}-{1} no se encuentra registrado.", tipo_identificacion, identificacion));

				datos_comprador.BitValidadoTercero = true;

				//Valida si el tercero ya se encuentra registrado.
				Ctrl_Terceros ctrl_terceros = new Ctrl_Terceros(autenticacion);
				TblTerceros datos_tercero = ctrl_terceros.Consultar(tipo_identificacion, identificacion);

				if (datos_tercero != null)
				{
					Actualizar(datos_comprador);
					throw new ApplicationException(string.Format("El Tercero con identificación {0}-{1} ya se encuentra registrado.", tipo_identificacion, identificacion));
				}

				//Construye el objeto del tercero
				datos_tercero = new TblTerceros();
				datos_tercero.IntTipoPersona = 1;
				datos_tercero.StrTipoId = datos_comprador.StrTipoId;
				datos_tercero.StrIdTercero = datos_comprador.IntIdentificacion;
				datos_tercero.IntIdentificacion = datos_comprador.IntIdentificacion;
				datos_tercero.StrNombre = datos_comprador.StrNombres;
				datos_tercero.StrApellido1 = datos_comprador.StrApellidos;
				datos_tercero.StrTelefono = datos_comprador.StrTelefono;
				datos_tercero.StrMail = datos_comprador.StrMail;
				datos_tercero.StrDireccion = datos_comprador.StrDireccion;
				datos_tercero.StrCodPostal = datos_comprador.StrCodPostal;
				datos_tercero.StrCiudad = datos_comprador.StrCiudad;
				datos_tercero.DatFechaAct = Cl_Fecha.GetFecha();
				datos_tercero.DatFechaActEstado = Cl_Fecha.GetFecha();

				//Inserta el tercero en base de datos.
				ctrl_terceros.Insertar(datos_tercero);

				//Actualiza el comprador indicando que ya fue validado como tercero.

				Actualizar(datos_comprador);

				return datos_tercero;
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
		public bool EnviarCodigoVerificacion(string correo_comprador, bool valida_cuenta = true)
		{
			try
			{
				TblEcommerceComprador datos = ConsultarPorCorreo(correo_comprador);

				if (valida_cuenta)
					if (datos.BitValidadoMail)
						throw new ApplicationException("Tu cuenta ya ha sido validada.");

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

						Validarcuenta datos_validar_cuenta = new Validarcuenta();
						datos_validar_cuenta.IdEmpresa = autenticacion.Empresa_Identificacion;
						datos_validar_cuenta.CorreoComprador = tbl_comprador.StrMail;
						datos_validar_cuenta.CodValidacion = codigo_verificacion;

						string json_validar_cuenta = JsonConvert.SerializeObject(datos_validar_cuenta);
						byte[] bytes_validar_cuenta = Encoding.Default.GetBytes(json_validar_cuenta);

						string ruta_validacion = string.Format("{0}/Views/HGIStore/Account.aspx?account={1}", autenticacion.Ip_Servicios, Convert.ToBase64String(bytes_validar_cuenta));

						contenido_html = contenido_html.Replace("{UrlValidarCuentaStore}", ruta_validacion);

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
						ctrl_mail.Enviar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_empresas.StrNit, asunto_envio, contenido_html, string.Empty, lista_destinatario, null, true, destinatario_defecto, CodigosAplicativo.HGIEcommerce);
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

		#region PRQ

		public void EnvioFormularioPRQ(FormularioPRQ datos_pqr, string correo_receptor)
		{
			try
			{
				string contenido_html = "<!DOCTYPE html><html><head><style>#tabla_prq {border-collapse: collapse;width: 70%;}#tabla_prq td, #tabla_prq th {border: 1px solid #ddd;padding: 8px;}.columna_principal {width: 30%;font-weight: bolder;}#tabla_prq tr:nth-child(even){background-color: #f2f2f2;}#tabla_prq tr:hover {background-color: #ddd;}</style></head><body><h2 style=\"text-align:center\">Formulario PQR</h2><h4 style=\"text-align:center\">peticiones, quejas, reclamos y felicitaciones.</h4><table id=\"tabla_prq\" style=\"margin: 0 auto;\"><caption style=\"padding-top: 12px; padding-bottom: 12px; text-align: center; background-color: #003057;color: white;\">Datos Solicitud</caption><tr><td class=\"columna_principal\">Tipo Solicitud</td><td>{TxtPQRTipoSolicitud}</td></tr><tr><td class=\"columna_principal\">Número de Pedido</td> <td>{TxtPQRNumeroPedido}</td></tr><tr><td class=\"columna_principal\">Motivo</td><td>{TxtPQRMotivo}</td></tr></table><table id=\"tabla_prq\" style=\"margin: 0 auto; margin-top:4%\"><caption style=\"padding-top: 12px; padding-bottom: 12px; text-align: center; background-color: #003057;color: white;\">Información Personal</caption><tr><td class=\"columna_principal\">Nombre</td><td>{TxtPQRNombre}</td></tr><tr><td class=\"columna_principal\">Apellido</td> <td>{TxtPQRApellido}</td></tr><tr><td class=\"columna_principal\">Tipo Identificación</td><td>{TxtPQRTipoID}</td></tr><tr><td class=\"columna_principal\">Número Identificación</td><td>{TxtPQRNumeroID}</td></tr><tr><td class=\"columna_principal\">Número Télefono</td><td>{TxtPQRNumTelefono}</td></tr> <tr><td class=\"columna_principal\">E-mail</td><td>{TxtPQREmail}</td></tr><tr><td class=\"columna_principal\">Departamento</td><td>{TxtPQRDepartamento}</td></tr> <tr><td class=\"columna_principal\">Ciudad</td><td>{TxtPQRCiudad}</td></tr><tr><td class=\"columna_principal\">Dirección</td><td>{TxtPQRDireccion}</td></tr></table></body></html>";

				contenido_html = contenido_html.Replace("{TxtPQRTipoSolicitud}", datos_pqr.TipoSolicitud);
				contenido_html = contenido_html.Replace("{TxtPQRNumeroPedido}", datos_pqr.NumeroPedido);
				contenido_html = contenido_html.Replace("{TxtPQRMotivo}", datos_pqr.MotivoSolicitud);


				contenido_html = contenido_html.Replace("{TxtPQRNombre}", datos_pqr.Nombre);
				contenido_html = contenido_html.Replace("{TxtPQRApellido}", datos_pqr.Apellido);
				contenido_html = contenido_html.Replace("{TxtPQRTipoID}", datos_pqr.TipoIdentificacion);
				contenido_html = contenido_html.Replace("{TxtPQRNumeroID}", datos_pqr.NumeroIdentificacion);
				contenido_html = contenido_html.Replace("{TxtPQRNumTelefono}", datos_pqr.NumeroTelefono);
				contenido_html = contenido_html.Replace("{TxtPQREmail}", datos_pqr.Email);
				contenido_html = contenido_html.Replace("{TxtPQRDepartamento}", datos_pqr.Departamento);
				contenido_html = contenido_html.Replace("{TxtPQRCiudad}", datos_pqr.Ciudad);
				contenido_html = contenido_html.Replace("{TxtPQRDireccion}", datos_pqr.Direccion);


				//Obtiene Datos empresa
				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas tbl_empresas = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				string destinatario_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");

				List<DestinatarioEmail> lista_destinatario = new List<DestinatarioEmail>();
				DestinatarioEmail destinatario = new DestinatarioEmail();
				destinatario.Email = correo_receptor;
				destinatario.Nombre = tbl_empresas.StrNombreComercial;
				destinatario.Tipo = TipoDestinatario.Para;
				lista_destinatario.Add(destinatario);

				Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);
				ctrl_mail.Enviar(autenticacion.App_Parametros.UsuarioCodigoEmpresa, tbl_empresas.StrNit, "PQR", contenido_html, string.Empty, lista_destinatario, null, true, destinatario_defecto, CodigosAplicativo.HGIEcommerce);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		#endregion

	}
}
