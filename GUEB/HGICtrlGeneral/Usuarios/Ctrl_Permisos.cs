using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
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


	}
}
