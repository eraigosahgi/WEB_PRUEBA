using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
	public class Ctrl_RegimenTrib : BaseObject<TblRegimenTrib>
	{
		#region Contructores
		public Ctrl_RegimenTrib(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion


		#region Insertar
		#endregion

		#region Actualizar
		#endregion

		#region Eliminar
		#endregion

		#region consultar

		/// <summary>
		/// Obtiene la lista de regimen
		/// </summary>
		/// <returns></returns>
		public List<TblRegimenTrib> Consultar()
		{
			try
			{
				var datos = (from item in context.TblRegimenTrib
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los datos de regimen por código.
		/// </summary>
		/// <param name="codigo_regimen"></param>
		/// <returns></returns>
		public TblRegimenTrib Consultar(int codigo_regimen)
		{
			try
			{
				var datos = (from item in context.TblRegimenTrib
							 where item.IntIdRegimen == codigo_regimen
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		#endregion



	}
}
