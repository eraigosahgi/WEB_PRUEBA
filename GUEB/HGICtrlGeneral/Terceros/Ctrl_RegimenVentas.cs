using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;

namespace HGICtrlGeneral.Terceros
{
	public class Ctrl_RegimenVentas : BaseObject<TblRegimenTrib>
	{

		#region Constructores 

		public Ctrl_RegimenVentas(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}

		#endregion


		#region Consultar

		/// <summary>
		/// Obtiene la lista de empresas.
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

		#endregion

	}

}
