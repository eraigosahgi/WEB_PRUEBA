using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_Permisos : BaseObject<TblOpcXUsuario>
	{
		public Ctrl_Permisos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		/// <summary>
		/// Obtiene la lista de permisos por usuario.(Menu)
		/// </summary>
		/// <param name="StrIdUsuario"></param>
		/// <returns></returns>
		public List<TblOpcXUsuario> ConsultarPorUsuario(string StrIdUsuario)
		{
			try
			{
				var lista_permisos = (from item in context.TblOpcXUsuario
									  .Include("TblOpciones")
									  where item.Usuario.Equals(StrIdUsuario)
									  && item.Activado == true
									  && item.TblOpciones.Menu.Equals("Ppal")
									  && item.TblOpciones.Edicion <= -1 // this.autenticacion.App_Edicion_Codigo, se comenta el codigo hasta que se pueda crear la edición correcta.
									  select item).ToList();

				return lista_permisos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public List<TblOpcXUsuario> ConsultarPermisosPorUsuario(string StrIdUsuario)
		{
			try
			{
				var lista_permisos = (from item in context.TblOpcXUsuario
									  .Include("TblOpciones")
									  where item.Usuario.Equals(StrIdUsuario)
									  //&& item.TblOpciones.Edicion <= -1 // this.autenticacion.App_Edicion_Codigo, se comenta el codigo hasta que se pueda crear la edición correcta.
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
			{
				var lista_permisos = (from item in context.TblOpcXUsuario
									  where item.Usuario.Equals(StrIdUsuario)
									  && item.Opcion.Equals(Opcion)
									  select item).FirstOrDefault();

				return lista_permisos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}



		/// <summary>
		/// Retorna la lista de opciones y permisos de un usuario especifico para crear el Treeview
		/// </summary>
		/// <param name="usuario">usuario</param>
		/// <returns></returns>
		public object Consultar(string usuario)
		{
			try
			{

				var datos = (from opciones_por_usuario in context.TblOpcXUsuario
							 join opciones in context.TblOpciones on opciones_por_usuario.Opcion equals opciones.IdOpcion 							 
							 where opciones_por_usuario.Usuario.Equals(usuario)
							 && opciones.Aplicacion == 1 // autenticacion.App_Codigo 										
							 //Edicion									  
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

				var datos = (from opciones in context.TblOpciones							
							 where opciones.Aplicacion == 1 // autenticacion.App_Codigo 
							 //Validar Edición																			  
							 select  new
							 {
								 Codigo = opciones.IdOpcion,
								 Dependencia = opciones.OpcionPadre,
								 opciones.Descripcion,								 
								 Activado =false,
								 Editar=false,
								 Ingresar=false,
								 Anular=false,
								 Imprimir=false,
								 Gestion=false,
								 Servicios=false,
								 Eliminar=false,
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
