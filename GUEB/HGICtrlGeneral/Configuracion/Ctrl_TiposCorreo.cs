using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_TiposCorreo : BaseObject<TblTiposCorreo>
	{
		#region Constructores
		public Ctrl_TiposCorreo(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTiposCorreo> Consultar()
		{
			var datos = (from item in context.TblTiposCorreo
						 select item).ToList();

			return datos;
		}

		#endregion

	}
}
