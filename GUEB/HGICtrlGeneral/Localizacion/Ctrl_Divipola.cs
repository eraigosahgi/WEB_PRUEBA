using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Localizacion
{
	public class Ctrl_Divipola : BaseObject<TblDivipola>
	{
		#region Constructores 
		public Ctrl_Divipola(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		/// <summary>
		/// Obtiene la lista de Divisiones politicas.
		/// </summary>
		/// <returns></returns>
		public List<TblDivipola> Consultar()
		{
			try
			{
				var datos = (from item in context.TblDivipola
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="StrIdCodigo"></param>
		/// <returns></returns>
		public TblDivipola Consultar(string StrIdCodigo)
		{
			try
			{
				var datos = (from item in context.TblDivipola
							 where item.StrIdCodigo.Equals(StrIdCodigo)
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

	}
}
