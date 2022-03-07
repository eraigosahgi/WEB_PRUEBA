using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Colores : BaseObject<TblColores>
	{
		#region Contructor
		public Ctrl_Colores(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblColores> Consultar()
		{
			var datos = (from item in context.TblColores
						 select item).ToList();

			return datos;
		}

		public TblColores Consultar(string StrIdColor)
		{
			var datos = (from item in context.TblColores
						 where item.StrIdColor.Equals(StrIdColor)
						 select item).FirstOrDefault();

			return datos;
		}

		public TblColores Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblColores
						 where item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion

	}
}
