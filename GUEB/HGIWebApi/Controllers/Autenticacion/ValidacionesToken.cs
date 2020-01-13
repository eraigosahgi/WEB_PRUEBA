using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.ApiControllers;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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

				if (valida_permiso)
				{
					List<TblOpcXUsuario> lista_permisos = new List<TblOpcXUsuario>();
					lista_permisos = JsonConvert.DeserializeObject<List<TblOpcXUsuario>>(datos_token.PermisosUsuario);

					if (lista_permisos.Count > 0)
					{
						TblOpcXUsuario opcion_usuario = lista_permisos.Where(item => item.Opcion == codigo_opcion).FirstOrDefault();

						if (opcion_usuario != null)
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
						else
							throw new ApplicationException("Permiso de usuario no encontrado.");

					}
					else
						throw new ApplicationException("El usuario no tiene permisos para esta ejecución.");
				}

				ModeloAutenticacion auth = new ModeloAutenticacion(datos_token.ServidorBd, datos_token.BaseDatos, datos_token.UsuarioBd, datos_token.ClaveBd, 14, datos_token.EdicionAplicativo, datos_token.CodigoUsuario, MotorBd.Sql);

				return auth;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

	}
}