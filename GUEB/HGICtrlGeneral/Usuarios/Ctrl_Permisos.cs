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

				var datos = (from opciones_por_usuario in context.TblOpcXUsuario
							 join opciones in context.TblOpciones on opciones_por_usuario.Opcion equals opciones.IdOpcion into opciones_usuarios
							 from resultado in opciones_usuarios.DefaultIfEmpty()
							 where opciones_por_usuario.Usuario.Equals(usuario)
							 //&& resultado.Aplicacion == autenticacion.App_Codigo
							 && resultado.OpcionPadre != "0"
							 && resultado.Aplicacion == 1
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
				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


	}
}
