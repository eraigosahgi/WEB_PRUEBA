using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Tallas : BaseObject<TblTallas>
	{
		#region Contructor
		public Ctrl_Tallas(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblTallas> Consultar()
		{
			var datos = (from item in context.TblTallas
						 select item).ToList();

			return datos;
		}

		public TblTallas Consultar(string StrIdTalla)
		{
			var datos = (from item in context.TblTallas
						 where item.StrIdTalla.Equals(StrIdTalla)
						 select item).FirstOrDefault();

			return datos;
		}

		public TblTallas Consultar(Guid IdSeguridad)
		{
			var datos = (from item in context.TblTallas
						 where item.IdSeguridad == IdSeguridad
						 select item).FirstOrDefault();

			return datos;
		}

		#endregion
	}
}
