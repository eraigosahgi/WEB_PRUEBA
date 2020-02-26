using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;

namespace HGICtrlGeneral.Utilitarios
{
	public class Ctrl_Registro : BaseObject<TblRegistro>
	{

		#region Constructores 

		public Ctrl_Registro(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblRegistro> Consultar()
		{
			var datos = (from item in context.TblRegistro
				select item).ToList();

			return datos;
		}




	}
}
