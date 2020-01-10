using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_Usuarios : BaseObject<TblUsuarios>
	{
		#region Constructores 
		public Ctrl_Usuarios(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		#region Obtener

		/// <summary>
		/// Obtiene la lista de usuarios registrados
		/// </summary>
		/// <returns></returns>
		public List<TblUsuarios> Obtener()
		{
			try
			{
				var lista_usuarios = (from item in context.TblUsuarios
									  select item).ToList();

				return lista_usuarios;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene la información del usuario por código.
		/// </summary>
		/// <param name="StrIdUsuario"></param>
		/// <returns></returns>
		public TblUsuarios Obtener(string StrIdUsuario, string StrClave)
		{
			try
			{
				StrClave = Cl_Seguridad.Encripta(StrClave);

				var lista_usuarios = (from item in context.TblUsuarios
									  where item.StrIdUsuario.Equals(StrIdUsuario)
									  && item.StrClave.Equals(StrClave)
									  select item).FirstOrDefault();

				return lista_usuarios;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		#endregion

	}
}
