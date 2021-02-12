using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Informes
{
	public class Ctrl_Inventarios : BaseObject<TblProductos>
	{

		#region Constructores 

		public Ctrl_Inventarios(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Obtener

		public List<Sp_Inventario_Result> Consultar(string codigo_producto, string codigo_bodega, string codigo_lote, string codigo_talla, string codigo_color)
		{
			try
			{

				DateTime fecha_actual = Cl_Fecha.GetFecha();

				var saldos = (from saldo in context.Sp_Inventario(autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString(), fecha_actual.Year, fecha_actual.Month, codigo_producto, codigo_bodega, codigo_lote, codigo_talla, codigo_color, "*", "*")
							  select saldo).ToList();


				return saldos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		#endregion




	}
}
