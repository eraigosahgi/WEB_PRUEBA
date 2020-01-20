using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DocumentosDetalle : BaseObject<TblDetalleDocumentos>
	{
		#region Constructores 

		public Ctrl_DocumentosDetalle(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion




	}
}
