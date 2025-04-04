using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
using HGIData.Modelo;
using HGIWebApi.ApiControllers;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace HGIWebApi.Controllers.Autenticacion
{
	public class ValidacionesToken
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="codigo_opcion">código de la opción de permiso.</param>
		/// <param name="tipo_operacion">tipo de operación (consultar, crear, editar, eliminar)</param>
		/// <param name="valida_permiso">indica si debe validar el permiso del usuario.</param>
		/// <param name="User"></param>
		/// <returns></returns>
		public static ModeloAutenticacion ValidarPermisos(string codigo_opcion, bool valida_permiso, Crud tipo_operacion = Crud.Consultar, System.Security.Principal.IPrincipal User = null)
		{
			try
			{
				TokenApiController clase = new TokenApiController();
				var identity = User?.Identity as ClaimsIdentity;

				ObjAuth datos_token = new ObjAuth();
				datos_token = clase.ObtenerClaims(identity);

				//Se valida, si es la tienda, entonces no validamos permisos
				if (datos_token.CodigoAplicativo == 30)
				{
					valida_permiso = false;
				}

				ModeloAutenticacion modelo_autenticacion = new ModeloAutenticacion(datos_token.IdentificacionEmpresa, datos_token.ServidorBd, datos_token.BaseDatos, datos_token.UsuarioBd, datos_token.ClaveBd, datos_token.CodigoAplicativo, datos_token.EdicionAplicativo, datos_token.CodigoUsuario, MotorBd.Sql, true, datos_token.IpServicios, datos_token.CodigoCia);

				modelo_autenticacion.App_Parametros = LlenarParametros(datos_token);
				modelo_autenticacion.Periodo_de_gracia = datos_token.PeriodoDeGracia;
				Ctrl_Permisos clase_permisos = new Ctrl_Permisos(modelo_autenticacion);

				//TblOpcXUsuario opcion_usuario = clase_permisos.Consultar(datos_token.CodigoUsuario, codigo_opcion);

				//Se hace con validación de permisos para no enviar todas las peticiones a este metodo que es muy pesado
				PermisoUsuario opcion_usuario = new PermisoUsuario();
				if (valida_permiso && datos_token.CodigoAplicativo != 30)
				{
					opcion_usuario = clase_permisos.ConsultarPorUsuario(datos_token.CodigoUsuario, codigo_opcion, datos_token.PeriodoDeGracia).FirstOrDefault();
				}


				Ctrl_Usuarios controlador_usuario = new Ctrl_Usuarios(modelo_autenticacion);

				TblUsuarios usuario = controlador_usuario.Consultar(datos_token.CodigoUsuario);
				modelo_autenticacion.App_Parametros.UsuarioNombre = usuario.StrNombre;
				modelo_autenticacion.App_Parametros.UsuarioMoneda = usuario.StrMoneda;

				//valida el modo en que esta trabajando
				modelo_autenticacion.App_Parametros.UsuarioModoContable = controlador_usuario.modo_contable(usuario);


				//Validamos que el token del usuario(token id usuario), si es diferente es porque entraron a otra sesión con el mismo usuario
				if (!string.IsNullOrEmpty(codigo_opcion) && datos_token.CodigoAplicativo != 30)
				{

					if (opcion_usuario == null)
						throw new ApplicationException(string.Format("El usuario no tiene permisos para la ejecución"));


					string id_token =string.Empty;

					switch (datos_token.CodigoAplicativo)
					{
						case 23:
							id_token = usuario.IdToken.ToString();
							break;
						case 24:
							id_token = usuario.IdTokenCo.ToString();
							break;
						case 25:
							id_token = usuario.IdTokenNo.ToString();
							break;
						case 26:
							id_token = usuario.IdTokenPos.ToString();
							break;
						case 27:
							id_token = usuario.IdTokenCrm.ToString();
							break;
						case 28:
							id_token = usuario.IdTokenWms.ToString();
							break;
						default:
							id_token = usuario.IdToken.ToString();
							break;
					}

					if ((id_token != datos_token.UsuarioToken))
					{
						throw new Exception("Se ha iniciado sesión desde otra ubicación.");
					}

					if (usuario.IntEstadoAdmWeb == 0 
						&& usuario.IntEstadoCoWeb == 0 
						&& usuario.IntEstadoNoWeb == 0 
						&& usuario.IntEstadoPosWeb == 0
						&& usuario.IntEstadoCrm == 0
						&& usuario.IntEstadoWms == 0)
					{
						throw new Exception("Otro usuario lo ha desconectado");
					}

					if (opcion_usuario != null)
					{
						if (valida_permiso)
						{

							switch (tipo_operacion)
							{
								case Crud.Consultar:
									if (!opcion_usuario.Activado)
										throw new Exception("El usuario no tiene permisos para esta ejecución.");
									break;

								case Crud.Insertar:
									if (!opcion_usuario.Ingresar)
										throw new Exception("El usuario no tiene permisos para esta ejecución.");
									break;

								case Crud.Actualizar:
									if (!opcion_usuario.Editar)
										throw new Exception("El usuario no tiene permisos para esta ejecución.");
									break;

								case Crud.Eliminar:
									if (!opcion_usuario.Eliminar)
										throw new Exception("El usuario no tiene permisos para esta ejecución.");
									break;
							}
						}
					}
					else
					{
						if (valida_permiso)
						{
							Ctrl_Opciones _opcion = new Ctrl_Opciones(modelo_autenticacion);
							TblOpciones opcion = _opcion.Consultar(codigo_opcion);

							if (opcion == null)
								throw new Exception(string.Format("No se encontró el permiso de código '{0}' para esta ejecución.", codigo_opcion));

							if (valida_permiso)
								throw new ApplicationException(string.Format("El usuario no tiene permisos para la ejecución '{0}' (cod. '{1}').", opcion.Descripcion, opcion.IdOpcion));
						}
					}
				}

				modelo_autenticacion.App_Opcion_Usuario = opcion_usuario;

				return modelo_autenticacion;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		/// <summary>
		/// Valida los permisos de usuario para HGI Servicios Web
		/// </summary>
		/// <param name="codigo_opcion">códigos de las opciones de permisos.</param>
		/// <param name="valida_permiso">tipo de operación (consultar, crear, editar, eliminar).</param>
		/// <param name="tipo_operacion">tipo de proceso (consulta, creación, edición, etc)</param>
		/// <param name="edicion_app">edición del aplicativo</param>
		/// <param name="User"></param>
		/// <returns></returns>
		public static ModeloAutenticacion ValidarPermisosWS(List<string> codigo_opcion, bool valida_permiso, Crud tipo_operacion = Crud.Consultar, System.Security.Principal.IPrincipal User = null)
		{
			try
			{
				TokenApiController clase = new TokenApiController();
				var identity = User?.Identity as ClaimsIdentity;

				ObjAuth datos_token = new ObjAuth();
				datos_token = clase.ObtenerClaims(identity);

				ModeloAutenticacion modelo_autenticacion = new ModeloAutenticacion(datos_token.IdentificacionEmpresa, datos_token.ServidorBd, datos_token.BaseDatos, datos_token.UsuarioBd, datos_token.ClaveBd, datos_token.CodigoAplicativo, datos_token.EdicionAplicativo, datos_token.CodigoUsuario, MotorBd.Sql, true, datos_token.IpServicios, datos_token.CodigoCia);

				modelo_autenticacion.App_Parametros = LlenarParametros(datos_token);

				Ctrl_Permisos clase_permisos = new Ctrl_Permisos(modelo_autenticacion);

				//Se hace con validación de permisos para no enviar todas las peticiones a este metodo que es muy pesado
				PermisoUsuario opcion_usuario = new PermisoUsuario();
				if (valida_permiso && datos_token.CodigoAplicativo != CodigosAplicativo.HGInetMovil.GetHashCode() || valida_permiso && datos_token.CodigoAplicativo != CodigosAplicativo.HGInetSmart.GetHashCode())
				{
					opcion_usuario = clase_permisos.ConsultarPorUsuario(datos_token.CodigoUsuario, codigo_opcion, datos_token.PeriodoDeGracia).FirstOrDefault();
				}

				Ctrl_Usuarios controlador_usuario = new Ctrl_Usuarios(modelo_autenticacion);

				TblUsuarios usuario = controlador_usuario.Consultar(datos_token.CodigoUsuario);
				modelo_autenticacion.App_Parametros.UsuarioNombre = usuario.StrNombre;
				modelo_autenticacion.App_Parametros.UsuarioMoneda = usuario.StrMoneda;

				//valida el modo en que esta trabajando
				modelo_autenticacion.App_Parametros.UsuarioModoContable = controlador_usuario.modo_contable(usuario);

				if (opcion_usuario == null)
					throw new ApplicationException(string.Format("El usuario no tiene permisos para la ejecución"));

				/*if ((usuario.IdToken.ToString() != datos_token.UsuarioToken))
				{
					throw new Exception("Se ha iniciado sesión desde otra ubicación.");
				}

				if (usuario.IntEstadoAd == 0 && usuario.IntEstadoCo == 0 && usuario.IntEstadoNo == 0 && usuario.IntEstadoPo == 0)
				{
					throw new Exception("Otro usuario lo ha desconectado");
				}*/

				if (opcion_usuario != null)
				{
					if (valida_permiso)
					{
						if (opcion_usuario.Edicion > modelo_autenticacion.App_Edicion_Codigo)
							throw new ApplicationException(string.Format("Este método no se encuentra disponible para {0}", modelo_autenticacion.App_Edicion_Nombre));

						switch (tipo_operacion)
						{
							case Crud.Consultar:
								if (!opcion_usuario.Activado)
									throw new Exception("El usuario no tiene permisos para esta ejecución.");
								break;

							case Crud.Insertar:
								if (!opcion_usuario.Ingresar)
									throw new Exception("El usuario no tiene permisos para esta ejecución.");
								break;

							case Crud.Actualizar:
								if (!opcion_usuario.Editar)
									throw new Exception("El usuario no tiene permisos para esta ejecución.");
								break;

							case Crud.Eliminar:
								if (!opcion_usuario.Eliminar)
									throw new Exception("El usuario no tiene permisos para esta ejecución.");
								break;
						}
					}
				}
				else
				{
					if (valida_permiso)
						throw new Exception("No se encontró el permiso para esta ejecución.");
				}

				modelo_autenticacion.App_Opcion_Usuario = opcion_usuario;

				return modelo_autenticacion;
			}
			catch (Exception exception)
			{
				Cl_RegistroLog.EscribirLog(exception, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.validacion);
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		private static AutenticacionParametros LlenarParametros(ObjAuth datos_token)
		{
			try
			{
				AutenticacionParametros auth_parametros = new AutenticacionParametros();
				auth_parametros.UsuarioCodigoEmpresa = datos_token.UsuarioCodigoEmpresa;
				auth_parametros.UsuarioAnyo = datos_token.UsuarioAnyo;
				auth_parametros.UsuarioPeriodo = datos_token.UsuarioPeriodo;
				auth_parametros.UsuarioEstado = datos_token.UsuarioEstado;
				auth_parametros.UsuarioEstacion = datos_token.UsuarioEstacion;
				auth_parametros.UsuarioFechaUa = datos_token.UsuarioFechaUa;
				auth_parametros.CodigoCia = datos_token.CodigoCia;
				// obtiene el parámetro de configuración para consultar la URL de Plataforma 
				auth_parametros.RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
				auth_parametros.UsuarioToken = datos_token.UsuarioToken;
				auth_parametros.UsuarioModulo = datos_token.UsuarioModulo;
				auth_parametros.NumeroAccesosApp = datos_token.NumeroAccesosApp;
				auth_parametros.NumeroEmpresasApp = datos_token.NumeroEmpresasApp;
				auth_parametros.NumeroCompaniasApp = datos_token.NumeroCompaniasApp;
				auth_parametros.PeriodoDeGracia = datos_token.PeriodoDeGracia;

				return auth_parametros;
			}
			catch (Exception excepcion)
			{
				throw new Exception(excepcion.Message, excepcion.InnerException);
			}
		}



		/// <summary>
		/// Retonra el codigo de aplicacion del Token
		/// </summary>
		/// <param name="User"></param>
		/// <returns></returns>
		public static int ObtenerAplicacion(System.Security.Principal.IPrincipal User = null)
		{

			TokenApiController clase = new TokenApiController();
			var identity = User?.Identity as ClaimsIdentity;

			ObjAuth datos_token = new ObjAuth();

			return clase.ObtenerClaims(identity).CodigoAplicativo;
		}



	}
}