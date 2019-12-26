using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_Unidades : BaseObject<TblUnidades>
	{

		#region Constructores 
	
		public Ctrl_Unidades(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		public Ctrl_Unidades(string servidor, string basedatos, string usuario, string clave, Motores motor = Motores.Sql) : base(servidor, basedatos, usuario, clave, motor) { }

		#endregion

		/// <summary>
		/// Obtiene las unidades de medida
		/// </summary>
		/// <returns></returns>
		public List<TblUnidades> Obtener()
		{	var datos = (from item in context.TblUnidades
						 select item).ToList();

			return datos;
		}



	}
}
