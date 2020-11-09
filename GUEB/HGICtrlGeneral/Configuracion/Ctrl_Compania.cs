using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
	public class Ctrl_Compania : BaseObject<TblParametrosCia>
	{
		#region Constructores 
		public Ctrl_Compania(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene los datos de la compañía por código
		/// </summary>
		/// <param name="IntCompania"></param>
		/// <returns></returns>
		public TblParametrosCia Consultar(int IntCompania)
		{
			try
			{
				var datos_empresas = (from item in context.TblParametrosCia
									  where item.IntCompania == IntCompania
									  select item).FirstOrDefault();

				return datos_empresas;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		public TblParametrosCia Consultar()
		{
			try
			{
				var datos_empresas = (from item in context.TblParametrosCia
									  select item).FirstOrDefault();

				return datos_empresas;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		#endregion

	}
}
