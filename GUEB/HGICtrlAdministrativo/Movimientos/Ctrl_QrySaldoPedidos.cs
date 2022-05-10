using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGICtrlGeneral;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Terceros;
using HGICtrlContable.Movimientos;

namespace HGICtrlAdministrativo.Movimientos
{
	public partial class Ctrl_QrySaldoPedidos : BaseObject<QrySaldoPedidos>
	{

		#region Constructores 

		public Ctrl_QrySaldoPedidos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		public  List<int> Consultar(bool pedidoxbodega, string bodega, string tercero, string transaccion)
		{



			//string sql = string.Format(@"SELECT TblSaldoPedidos.IntDocumento,Sum(TblSaldoPedidos.IntSaldoFinal)
			//				From QrySaldoPedidos as TblSaldoPedidos
			//				Where IntEmpresa = '{0}'
			//				And IntAno = '{1}'
			//				And IntPeriodo = '{2}'
			//				And StrTercero = '{3}'        
			//				And IntBodega ='{4}'        
			//				And IntTransaccion = '{5}'
			//				GROUP BY TblSaldoPedidos.IntDocumento
			//				HAVING Sum(TblSaldoPedidos.IntSaldoFinal)>0", autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, tercero, bodega);

			var resultado = (from qry in context.QrySaldoPedidos
							 where qry.IntAno == autenticacion.App_Parametros.UsuarioAnyo
							 && qry.IntPeriodo == autenticacion.App_Parametros.UsuarioPeriodo
							 && qry.intEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 //&& qry.IntBodega.Equals(bodega)
							 && qry.StrTercero.Equals(tercero)
							 && qry.IntTransaccion.Equals(transaccion)
							 group qry by qry.IntDocumento into grp
							 where grp.Sum(x => x.IntSaldoFinal) > 0
							 select grp.Key).ToList();

			
			return resultado;
		}

	}
}

