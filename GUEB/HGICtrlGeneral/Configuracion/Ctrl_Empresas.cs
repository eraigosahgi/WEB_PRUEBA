using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral
{
	public class Ctrl_Empresas : BaseObject<TblEmpresas>
	{
		#region Constructores 
		public Ctrl_Empresas(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Obtener

		/// <summary>
		/// Obtiene la lista de empresas.
		/// </summary>
		/// <returns></returns>
		public List<TblEmpresas> Obtener()
		{
			try
			{
				var datos_empresas = (from item in context.TblEmpresas
									  select item).ToList();

				return datos_empresas;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los datos de la compañía por código
		/// </summary>
		/// <param name="StrNit">identificación de la empresa</param>
		/// <returns></returns>
		public TblEmpresas ObtenerPorCodigo(int IntIdEmpresa)
		{
			try
			{
				var datos_empresas = (from item in context.TblEmpresas
									  where item.IntIdEmpresa == IntIdEmpresa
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
