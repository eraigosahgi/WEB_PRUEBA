using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.Configuracion
{
	public class Ctrl_Comprobantes : BaseObject<TblComprobantes>
	{
		public Ctrl_Comprobantes(ModeloAutenticacion autenticacion) : base(autenticacion) { }


		/// <summary>
		/// Obtiene la lista de comprobantes.
		/// </summary>
		/// <returns></returns>
		public List<TblComprobantes> Consultar()
		{
			try
			{
				var datos = (from item in context.TblComprobantes
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

	}
}
