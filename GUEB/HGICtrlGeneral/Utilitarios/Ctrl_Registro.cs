using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;

namespace HGICtrlGeneral.Utilitarios
{
	public class Ctrl_Registro : BaseObject<TblRegistro>
	{

		#region Constructores 

		public Ctrl_Registro(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblRegistro> Consultar()
		{
			var datos = (from item in context.TblRegistro
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Ejecuta los script de migraciones segun la version
		/// </summary>
		/// <param name="sql">SQL</param>
		/// <returns>true o false</returns>
		public bool EjcutarMigracion(string sql, string version)
		{
			try
			{
				context.Database.ExecuteSqlCommand(sql);
			}
			catch (Exception e)
			{
				string error = e.Message;
				throw new ApplicationException(string.Format("Version {0} - Error {1}", version, e.Message));
			}

			return true;
		}



	}
}
