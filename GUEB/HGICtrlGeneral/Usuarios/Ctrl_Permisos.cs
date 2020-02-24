using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_Permisos : BaseObject<TblOpcXUsuario>
	{
		public Ctrl_Permisos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		/// <summary>
		/// Obtiene la lista de permisos por usuario.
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
		/// Retorna la lista de opciones y permisos de un usuario especifico
		/// </summary>
		/// <returns></returns>
		public object Consultar(string usuario)
		{
			try
			{


				var datos2 = (from opciones_por_usuario in context.TblOpcXUsuario
							  join opciones in context.TblOpciones on opciones_por_usuario.Opcion equals opciones.IdOpcion into opciones_usuarios
							  from resultado in opciones_usuarios.DefaultIfEmpty()
							  where opciones_por_usuario.Usuario.Equals(usuario)
							  && opciones_por_usuario.TblOpciones.Aplicacion == 1 // autenticacion.App_Codigo
																				  // && resultado.OpcionPadre != "0"
							  && resultado.Aplicacion == 1// autenticacion.App_Codigo
							  && !opciones_por_usuario.TblOpciones.IdOpcion.Contains("-")
							  && opciones_por_usuario.TblOpciones.IdOpcion != "12"
							  select new
							  {
								  Codigo = resultado.IdOpcion,
								  Dependencia = resultado.OpcionPadre,
								  resultado.Descripcion,
								  opciones_por_usuario.Activado,
								  opciones_por_usuario.Editar,
								  opciones_por_usuario.Ingresar,
								  opciones_por_usuario.Anular,
								  opciones_por_usuario.Imprimir,
								  opciones_por_usuario.Gestion,
								  opciones_por_usuario.Servicios,
								  opciones_por_usuario.Eliminar,

							  }).ToList();


				var datos3 = datos2.Select(resultado => new
				{
					Codigo = int.Parse(resultado.Codigo),
					Dependencia = int.Parse(resultado.Dependencia),
					resultado.Descripcion,
					resultado.Activado,
					resultado.Editar,
					resultado.Ingresar,
					resultado.Anular,
					resultado.Imprimir,
					resultado.Gestion,
					resultado.Servicios,
					resultado.Eliminar,
				});

				return datos3;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}




		public List<TblOpcXUsuario> GestionarOpciones(List<TblOpcXUsuario> opciones_usuario, string codigo_usuario)
		{
			try
			{
				//Obtiene los permisos del usuario actualmente en la base de datos.
				List<TblOpcXUsuario> opciones_usuario_bd = new List<TblOpcXUsuario>();
				opciones_usuario_bd = ConsultarPermisosPorUsuario(codigo_usuario);

				List<TblOpcXUsuario> opciones_grabar = new List<TblOpcXUsuario>();


				//Valida que los permisos de la base de datos se encuentren en la nueva lista, de lo contrario los elimina.
				foreach (var item_bd in opciones_usuario_bd)
				{
					TblOpcXUsuario registro_bd = opciones_usuario.Where(x => x.Opcion == item_bd.Opcion).FirstOrDefault();

					if (registro_bd == null)
					{
						Eliminar(item_bd);
					}
				}

				//Valida si los permisos de la nueva lista se encuentran en los permisos de base de datos, si no existen, los genera.
				foreach (TblOpcXUsuario item in opciones_usuario)
				{
					TblOpcXUsuario registro_nuevo = opciones_usuario_bd.Where(x => x.Opcion == item.Opcion).FirstOrDefault();

					if (registro_nuevo == null)
					{
						opciones_grabar.Add(item);
					}
					else
					{
						Actualizar(item);
					}
				}

				if (opciones_grabar.Count() > 0)
					CrearOpciones(opciones_grabar);

				return opciones_usuario;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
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

		public TblOpcXUsuario Insertar(TblOpcXUsuario opcion_usuario)
		{
			try
			{
				opcion_usuario = this.Add(opcion_usuario);

				return opcion_usuario;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}
	}
}
