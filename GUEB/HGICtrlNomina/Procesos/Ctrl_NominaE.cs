using FworkHgi;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlNomina.Procesos
{
	public class Ctrl_NominaE : BaseObject<TblNominaDian>
	{

		#region Constructores 

		public Ctrl_NominaE(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		public void ValidarConceptosNull()
		{


			try
			{
				HGIErp.CtrlNominaE nominaE = new HGIErp.CtrlNominaE();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nominaE.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nominaE.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");


				nominaE.ValidaConceptosNull(obj_variables_globales);
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No es posible la generación de la nómina electrónica del periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "NominaE", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

		}

		public DataTable ConsultarPendientes()
		{
			DataTable Query_Sql = new DataTable();

			try
			{
				HGIErp.CtrlNominaE nominaE = new HGIErp.CtrlNominaE();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nominaE.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nominaE.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				Query_Sql = nominaE.ConsultaDataTablePendientes(ref obj_variables_globales);
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No es posible la consulta de los documentos pendientes para nómina electrónica del periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "NominaE", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return Query_Sql;

		}

		public DataTable QueryPendientes()
		{
			DataTable Query_Sql = new DataTable();

			try
			{
				HGIErp.CtrlNominaE nominaE = new HGIErp.CtrlNominaE();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nominaE.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nominaE.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");


				Query_Sql = nominaE.QueryDataTablePendientes(ref obj_variables_globales);
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No es posible la consulta de los documentos pendientes para nómina electrónica del periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "NominaE", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return Query_Sql;

		}

		//Para llenar el grid de consulta de enviados y es el que se debe consultar al enviar desde esa misma grid de consulta
		public DataTable ConsultarEnviados()
		{
			DataTable Query_Sql = new DataTable();

			try
			{
				HGIErp.CtrlNominaE nominaE = new HGIErp.CtrlNominaE();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nominaE.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nominaE.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");


				Query_Sql = nominaE.ConsultaDataTableEnviados(ref obj_variables_globales);
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No es posible la consulta de los documentos enviados de la nómina electrónica del periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "NominaE", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return Query_Sql;

		}

		/// <summary>
		/// Proceso que se encarga del enviar la nomina Electronica a la plataforma
		/// </summary>
		/// <param name="datos_deleccionados">Datos de los empleados seleccionados</param>
		/// <param name="tipo_doc">0 - Nomina, 1 - Reemplazar, 2 - Eliminar</param>
		/// <param name="IdsetDian">(Opcional)ID del Set de pruebas cuando se esta haciendo habilitacion</param>
		/// <param name="ambiente">Ambiente que va ser enviado el/los documentos ( 1 - produccion, 2 - Habilitacion)</param>
		public void EnviarNominaE (DataTable datos_deleccionados, int tipo_doc = 0, int ambiente = 1, string IdsetDian = "")
		{
			try
			{
				
				HGIErp.CtrlNominaE nominaE = new HGIErp.CtrlNominaE();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nominaE.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}

				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nominaE.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");


				nominaE.Enviar(datos_deleccionados, tipo_doc, IdsetDian, ambiente, ref obj_variables_globales);
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No es posible el envio de la nómina electrónica del periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "NominaE", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}
		}

		public DataTable ActualizarAjuste(DataTable datos_deleccionados)
		{
			DataTable Query_Sql = new DataTable();

			try
			{
				HGIErp.CtrlNominaE nominaE = new HGIErp.CtrlNominaE();

				//try
				//{
				//	//Se llena variables globales necesarias para los procesos del ERP
				//	nominaE.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				//}
				//catch (ExcepcionHgi e)
				//{
				//	string mensaje_adicional = string.Format("No fue posible generar las variables globales. Detalle: {0}", e.Excepcion.Message);

				//	Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioNombre), "Config-Nomina", e.MensajeAdicional, e.Excepcion.Message);

				//	ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				//}
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();

				obj_variables_globales = nominaE.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");


				Query_Sql = nominaE.ActualizarAjuste(datos_deleccionados, ref obj_variables_globales);
			}
			catch (ExcepcionHgi e)
			{
				string mensaje_adicional = string.Format("No es posible la consulta de los documentos enviados de la nómina electrónica del periodo. Detalle: {0}", e.Excepcion.Message);

				Cl_RegistroLog.Guardar(string.Format("{0}-{1}", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo), "NominaE", e.MensajeAdicional, e.Excepcion.Message);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return Query_Sql;

		}

	}
}
