using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_Permisos : BaseObject<TblOpcXUsuario>
	{
		public Ctrl_Permisos(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		
		/// <summary>
		/// Obtiene la lista de permisos por usuario.(Menu)
		/// CONSULTA PARA OBTENER LOS PERMISOS DEL USUARIO
		/// </summary>
		/// <param name="StrIdUsuario"></param>
		/// <returns></returns>
		public List<TblOpcXUsuario> ConsultarPorUsuario(string StrIdUsuario)
		{
			try
			{	// obtiene aplicaciones relacionadas
				List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

				var lista_permisos = (from item in context.TblOpcXUsuario
									  join opciones in context.TblOpciones on item.Opcion equals opciones.IdOpcion
									  where item.Usuario.Equals(StrIdUsuario)
									  && item.Activado == true
									  && item.TblOpciones.Menu.Equals("Ppal")
									  && ids_apps.Contains(opciones.Aplicacion) // opción de aplicación relacionada
									  && opciones.Edicion == this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
									  && !string.IsNullOrEmpty(opciones.StrClaseCss)
									  select item).ToList();

				return lista_permisos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene una opción de permiso por usuario
		/// </summary>
		/// <param name="StrIdUsuario"></param>
		/// <param name="Opcion"></param>
		/// <returns></returns>
		public TblOpcXUsuario Consultar(string StrIdUsuario, string Opcion)
		{
			try
			{// obtiene aplicaciones relacionadas
				List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

				var datos = (from opciones_por_usuario in context.TblOpcXUsuario.AsNoTracking()
							 join opciones in context.TblOpciones.AsNoTracking() on opciones_por_usuario.Opcion equals opciones.IdOpcion
							 where opciones_por_usuario.Usuario.Equals(StrIdUsuario)
							 && opciones_por_usuario.Opcion.Equals(Opcion)
							 && ids_apps.Contains(opciones.Aplicacion) // opción de aplicación relacionada
							 && opciones.Edicion == this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
							 select opciones_por_usuario).FirstOrDefault();
							 
				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}



		/// <summary>
		/// Retorna la lista de opciones y permisos de un usuario especifico para crear el Treeview
		/// CONSULTA PARA ASIGNAR PERMISOS AL USUARIO
		/// </summary>
		/// <param name="usuario">usuario</param>
		/// <returns></returns>
		public object Consultar(string usuario)
		{
			try
			{
				// obtiene aplicaciones relacionadas
				List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

				var datos = (from opciones_por_usuario in context.TblOpcXUsuario
							 join opciones in context.TblOpciones on opciones_por_usuario.Opcion equals opciones.IdOpcion
							 where opciones_por_usuario.Usuario.Equals(usuario)
							 && ids_apps.Contains(opciones.Aplicacion) // opción de aplicación relacionada
							 && opciones.Edicion == this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
							 && !string.IsNullOrEmpty(opciones.StrClaseCss)
							 select new
							 {
								 Codigo = opciones.IdOpcion,
								 Dependencia = opciones.OpcionPadre,
								 opciones.Descripcion,
								 opciones_por_usuario.Activado,
								 opciones_por_usuario.Editar,
								 opciones_por_usuario.Ingresar,
								 opciones_por_usuario.Anular,
								 opciones_por_usuario.Imprimir,
								 opciones_por_usuario.Gestion,
								 opciones_por_usuario.Servicios,
								 opciones_por_usuario.Eliminar,

							 }).ToList();

				return (datos.Count() == 0) ? null : datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		/// <summary>
		/// Retorna la lista de opciones y permisos de un usuario especifico
		/// </summary>
		/// <returns></returns>
		public object ConsultarOpcionesPorDefecto(string usuario)
		{
			try
			{
				// obtiene aplicaciones relacionadas
				List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

				var datos = (from opciones in context.TblOpciones
							 where ids_apps.Contains(opciones.Aplicacion) // opción de aplicación relacionada
							 && opciones.Edicion == this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
							 select new
							 {
								 Codigo = opciones.IdOpcion,
								 Dependencia = opciones.OpcionPadre,
								 opciones.Descripcion,
								 Activado = false,
								 Editar = false,
								 Ingresar = false,
								 Anular = false,
								 Imprimir = false,
								 Gestion = false,
								 Servicios = false,
								 Eliminar = false,
							 }).ToList();


				foreach (var item in datos)
				{
					TblOpcXUsuario objeto = new TblOpcXUsuario();
					objeto.Opcion = item.Codigo;
					objeto.Usuario = usuario;
					objeto.Activado = item.Activado;
					objeto.Editar = item.Editar;
					objeto.Ingresar = item.Ingresar;
					objeto.Eliminar = item.Eliminar;
					objeto.Anular = item.Anular;
					objeto.Imprimir = item.Imprimir;
					objeto.Gestion = item.Gestion;
					objeto.Servicios = item.Servicios;

					Insertar(objeto);
				}

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene las aplicaciones relacionadas para la consulta de permisos
		/// </summary>
		/// <param name="id_aplicacion">id de la aplicación de licencia</param>
		/// <returns>ids de aplicaciones</returns>
		private List<int> ObtenerAplicacionesRelacionadas(int id_aplicacion)
		{
			List<int> ids_apps = new List<int>();

			switch (id_aplicacion)
			{
				case 23:
					ids_apps.Add(1);
					ids_apps.Add(2);
					ids_apps.Add(3);
					ids_apps.Add(23);
					break;

				default:
					ids_apps.Add(id_aplicacion);
					break;
			}

			return ids_apps;
		}

		/// <summary>
		/// Actualiza los cambios que el usuario gestiono en el Treeview de permisos
		/// </summary>
		/// <param name="opciones_usuario">TblOpcXUsuario</param>
		/// <param name="codigo_usuario">usuario</param>
		/// <returns>TblOpcXUsuario</returns>
		public List<TblOpcXUsuario> GestionarOpciones(List<TblOpcXUsuario> opciones_usuario, string codigo_usuario)
		{
			try
			{

				List<TblOpcXUsuario> opciones_grabar = new List<TblOpcXUsuario>();

				foreach (TblOpcXUsuario item in opciones_usuario)
				{
					try
					{
						Actualizar(item);
					}
					catch (Exception)
					{

					}
				}

				return opciones_usuario;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}



		/// <summary>
		/// Agrega las opciones de permiso del usuario.
		/// </summary>
		/// <param name="opciones_usuario"></param>
		/// <returns></returns>
		public List<TblOpcXUsuario> CrearOpciones(List<TblOpcXUsuario> opciones_usuario)
		{
			try
			{
				foreach (TblOpcXUsuario item in opciones_usuario)
				{
					Insertar(item);
				}

				return opciones_usuario;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Actualiza el registro en la base de datos
		/// </summary>
		/// <param name="opcion_usuario"></param>
		/// <returns></returns>
		public TblOpcXUsuario Actualizar(TblOpcXUsuario opcion_usuario)
		{
			try
			{
				opcion_usuario = this.Edit(opcion_usuario);

				return opcion_usuario;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (opcion_usuario != null)
					mensaje_adicional = string.Format("Código '{0}'", opcion_usuario.Usuario);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}
			return opcion_usuario;
		}



		/// <summary>
		/// Inserta un nuevo registro en TblOpcXUsuario
		/// </summary>
		/// <param name="opcion_usuario">TblOpcXUsuario</param>
		/// <returns>TblOpcXUsuario</returns>
		public TblOpcXUsuario Insertar(TblOpcXUsuario opcion_usuario)
		{
			try
			{
				opcion_usuario = this.Add(opcion_usuario);

				return opcion_usuario;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (opcion_usuario != null)
					mensaje_adicional = string.Format("Código '{0}'", opcion_usuario.Usuario);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}
			return opcion_usuario;
		}

		/// <summary>
		/// Elimina el registro de la base de datos.
		/// </summary>
		/// <param name="opcion_usuario"></param>
		/// <returns></returns>
		public bool Eliminar(TblOpcXUsuario opcion_usuario)
		{
			try
			{
				this.Delete(opcion_usuario);

				return true;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (opcion_usuario != null)
					mensaje_adicional = string.Format("Código '{0}'", opcion_usuario.Usuario);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
			}
			return true;
		}


	}
}
