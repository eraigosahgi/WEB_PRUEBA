using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlContable.Procesos
{
	public class Ctrl_ProcesosContable : BaseObject<TblConDocumentos>
	{

		#region Constructores 

		public Ctrl_ProcesosContable(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		public void Cierre_Anual(string Grupo, string Comprobante, long Documento, DateTime Fecha_Proceso, bool Detalle, string Tercero, string Descripcion_Detalle)
		{
			//HGIErp.Ctrl_Contable proceso_contable = new HGIErp.Ctrl_Contable();
			//proceso_contable.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//proceso_contable.Cierre_Anual(Grupo, Comprobante, Documento, Fecha_Proceso.Date, Detalle, Tercero, Descripcion_Detalle);

            Cl_Version.EstablecerConfiguracionRegional();
            Cl_FuncionesContableErp _ctrl = new Cl_FuncionesContableErp(autenticacion);
            _ctrl.Cierre_Anual(Grupo, Comprobante, Documento, Fecha_Proceso.Date, Detalle, Tercero, Descripcion_Detalle);
        }


		public void Actualizar_Movimiento()
		{
            //HGIErp.Ctrl_Contable proceso_contable = new HGIErp.Ctrl_Contable();
            //proceso_contable.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            //proceso_contable.Actualiza_Movimiento(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);

            Cl_Version.EstablecerConfiguracionRegional();
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            Cl_FuncionesContableErp _ctrl = new Cl_FuncionesContableErp(autenticacion);
            _ctrl.ActualizaMovimiento(AgnoActual, PeriodoActual, 1);

        }



	}
}
