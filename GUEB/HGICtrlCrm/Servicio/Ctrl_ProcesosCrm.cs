using FworkHgi;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Servicio
{
	public class Ctrl_ProcesosCrm : BaseObject<TblEmpresas>
	{
		#region Constructores 

		public Ctrl_ProcesosCrm(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		public bool CreaCaso(string PMemObservacion, string PTercero, string PTipoEvento, string PReferencia, string PSolicito, string PTransaccion, int PDocumento, int PEnvioEmail, string PSolucion, DateTime PFechaProy, long PCaso = 0, bool PvalidaCaso = false)
		{
			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			Cl_FuncionesBD.CreaCaso(PMemObservacion, PTercero, PTipoEvento, PReferencia, PSolicito, PTransaccion, PDocumento, PEnvioEmail, PSolucion, PFechaProy, PCaso, PvalidaCaso, ref obj_variables_globales);

			return true;
		}


		public bool EnviarMailCasos(long PintCaso, string PStrTercero, string PstrTipoEvento, int PintNivel, int PintEstado, string PstrSintoma, string PstrDetalle, string PstrSolucion, string PProceso, string StrUsuario, string Actividad, ref int Cod_envio, string EmailEnvio)
		{
			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");
			
			Cl_FuncionesBD.EnviarMailCasos(PintCaso, PStrTercero, PstrTipoEvento, PintNivel, PintEstado, PstrSintoma, PstrDetalle, PstrSolucion, PProceso, StrUsuario, Actividad, ref obj_variables_globales, ref Cod_envio, EmailEnvio);

			return true;
		}

	}
}
