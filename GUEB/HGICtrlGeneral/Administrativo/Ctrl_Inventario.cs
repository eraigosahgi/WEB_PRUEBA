using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Administrativo
{
	public class Ctrl_Inventario : BaseObject<TblEmpresas>
	{

		#region Constructores 

		public Ctrl_Inventario(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Genera proceso de Invetario
		/// </summary>
		/// <param name="saldo_anterior"> 1 - Con Saldo Inicial</param>
		public void ProcesarInvetario(byte saldo_anterior = 0)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			proceso_admin.GeneraInventarioPeriodo(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, "0", 0, saldo_anterior, 0, Cl_Fecha.GetFecha(), "0", 0, false, 0, 1);

		}
	}

}
