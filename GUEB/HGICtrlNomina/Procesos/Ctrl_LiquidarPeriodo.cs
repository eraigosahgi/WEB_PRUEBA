using FworkHgi;
using HGICtrlGeneral;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Usuarios;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Procesos
{
    public class Ctrl_LiquidarPeriodo : BaseObject<TblLiquidacion>
	{

		#region Constructores 

		public Ctrl_LiquidarPeriodo(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion
	
		public void LiquidarPeriodo(string banco, string forma_pago, string empleado)
		{

			try
			{
				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();			

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nomina_erp.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				//valida si el periodo esta guardado
				Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(autenticacion);
				TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Codigo);
				if (calendarioestado != null)
				{
					if (calendarioestado.IntCerrado == 1)
						throw new ApplicationException(string.Format("El periodo {0} de {1} se encuentra guardado", autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioAnyo));
				}

				
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				nomina_erp.LiquidarNomina(empleado,autenticacion.App_Parametros.UsuarioAnyo,autenticacion.App_Parametros.UsuarioPeriodo,banco,Convert.ToByte(forma_pago), obj_variables_globales);

			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No fue posible liquidar el periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "Nomina", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

		}


		public void EliminarLiquidacion(string banco, string forma_pago, string empleado)
		{

			try
			{
				HGIErp.Ctrl_Nomina nomina_erp = new HGIErp.Ctrl_Nomina();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nomina_erp.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				//valida si el periodo esta guardado
				Ctrl_CalendarioEstado _calendarioestado = new Ctrl_CalendarioEstado(autenticacion);
				TblCalendarioEstado calendarioestado = _calendarioestado.Consultar(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Codigo);
				if (calendarioestado != null)
				{
					if (calendarioestado.IntCerrado == 1)
						throw new ApplicationException(string.Format("El periodo {0} de {1} se encuentra guardado", autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioAnyo));
				}
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nomina_erp.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				nomina_erp.EliminarLiquidacion(empleado, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, banco, Convert.ToByte(forma_pago),obj_variables_globales);

			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No fue posible liquidar el periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "Nomina", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

		}

	}
}
