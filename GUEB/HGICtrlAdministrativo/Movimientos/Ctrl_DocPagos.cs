using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DocPagos : BaseObject<TblDocPagos>
	{

		#region Constructores 

		public Ctrl_DocPagos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public void ElimniarPago(string codigo_transaccion, int documento)
		{
			TblDocPagos datos = (from item in context.TblDocPagos
								 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
									   && item.IntTipoRecibo.Equals(codigo_transaccion)
									   && item.IntRecibo == documento
								 select item).FirstOrDefault();

			if (datos != null)
			{
				this.Delete(datos);
			}



		}


	}
}
