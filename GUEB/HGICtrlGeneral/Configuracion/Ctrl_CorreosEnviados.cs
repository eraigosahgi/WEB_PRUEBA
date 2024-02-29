using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_CorreosEnviados : BaseObject<TblCorreosEnviados>
	{
		#region Constructores 
		public Ctrl_CorreosEnviados(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblCorreosEnviados> Consultar(int codigo)
		{
			try
			{
				var datos = (from item in context.TblCorreosEnviados
									  where item.IntEnvio == codigo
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
