using FworkHgi;
using HGICtrlGeneral.HGIErp_Funciones;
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
	public class Ctrl_Procesos : BaseObject<TblEmpresas>
	{

		#region Constructores 

		public Ctrl_Procesos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Genera proceso de Invetario
		/// </summary>
		/// <param name="saldo_anterior"> 1 - Con Saldo Inicial</param>s
		public void ProcesarInvetario(byte saldo_anterior = 0)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			proceso_admin.GeneraInventarioPeriodo(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, "0", 0, saldo_anterior, 0, Cl_Fecha.GetFecha(), "0", 0, false, 0, 1, ref obj_variables_globales);

		}

		#region Cartera

		/// <summary>
		/// Genera proceso de Cartera
		/// </summary>
		public void ProcesarCartera()
		{
			try
			{
				HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
				ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
				obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

				proceso_admin.GeneraCartera(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, ref obj_variables_globales);
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}
		#endregion

		#region Pedidos
		/// <summary>
		/// Genera proceso de Cartera
		/// </summary>
		public void ProcesarPedidos()
		{

			//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			//obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			//proceso_admin.GeneraSaldoPedidos(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, ref obj_variables_globales);

            Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
            _ctrl.GeneraSaldosPedido("0", autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, 0, 0, true);

        }

		#endregion

		public void ActivarDocumentos(int Tipotransaccion, string Transaccion, int DocumentoI, int DocumentoF)
		{

            //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            //proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            //proceso_admin.ActivarDocumento(Tipotransaccion, Transaccion, DocumentoI, DocumentoF);
            Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
            _ctrl.ActivarDocumento(Tipotransaccion, Transaccion, DocumentoI, DocumentoF);


        }


        /// <summary>
        /// Metodo que permite hacer la importacion de maestros a la tabla como en el ERP
        /// </summary>
        /// <param name="Actualiza">indica si actualiza la informacion que existe en el maestro lo actualiza con lo que llega</param>
        /// <param name="tabla_afectar">Tabla del Maestro a importar</param>
        /// <param name="ruta_archivo">ruta donde esta el archivo a importar</param>
        /// <param name="tipo_archivo">solo se permite Excel y es la opcion 0, por ahora no hay mas estructuras</param>
        /// <param name="Mensaje">donde se muestra el reporte si feu efectivo o no la importacion</param>
        public void ImportarMaestros(bool Actualiza, string tabla_afectar, string ruta_archivo, ref string Mensaje)
		{

            //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
            //obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            //proceso_admin.ImportarMaestrosHappgi(Actualiza, tabla_afectar, ruta_archivo, 0, ref Mensaje, ref obj_variables_globales);

            Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
            _ctrl.ImportarArchivosHappgi(Actualiza, tabla_afectar, ruta_archivo, ref Mensaje);

        }


        /// <summary>
        /// Metodo que permite hacer la importacion de archivos de excel para procesos como toma fisica, detalle de documentos, tiempo laborado, detalle de pago entre otros que se deben validar en proceso del erp
        /// </summary>
        /// <param name="tabla">tabla a afectar</param>
        /// <param name="transaccion">si es un proceso de documento la transaccion correspondiente, para toma fisica se envia la bodega a importar</param>
        /// <param name="documento">Si es un proceso de documento el consecutivo que se requiere de resto 0</param>
        /// <param name="bodega">Si es un proceso de documento la bodega que se requiera de resto 0 incluyendo Toma Fisica</param>
        /// <param name="ruta_archivo">Ruta donde se encuentra el archivo a importar y debe ser una ruta en el servidor</param>
        /// <param name="Mensaje">Se retorna la respuesta del proceso y los mensajes de error si se presentan</param>
        public void ImportarProcesoExcel(string tabla, string transaccion, long documento, string bodega, string ruta_archivo, ref string Mensaje)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			proceso_admin.LeerDeExcel(tabla, transaccion, documento, bodega, true, ruta_archivo, ref Mensaje);

		}


		/// <summary>
		/// Proceso para intefazar a contabilidad desde al admin
		/// </summary>
		/// <param name="transaccion">* todo o se indica la transaccion que se requiere</param>
		/// <param name="grupo"></param>
		public void InterfazContable(string transaccion, int grupo)
		{


			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
			obj_variables_globales = proceso_admin.EstablecerConexion(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			if (string.IsNullOrWhiteSpace(transaccion))
				transaccion = "*";

			proceso_admin.ContabilizarHappgi(transaccion, grupo, ref obj_variables_globales);

		}

		/// <summary>
		/// Proceso para importar movimiento de documentos y causaciones
		/// </summary>
		/// <param name="ruta_archivo">ruta del archivo en extension csv y la estructura indicada</param>
		/// <param name="tipo_archivo">tipo de doumento a procesar</param>
		/// <param name="Mensaje">Respuesta del proceso</param>
		public void ImportarMovimiento(string ruta_archivo, int tipo_archivo, ref string Mensaje)
		{

            //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            //proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            //proceso_admin.ImportarMovimientoHappgi(ruta_archivo, tipo_archivo, ref Mensaje);

            Cl_FuncionesBDErp _ctrl = new Cl_FuncionesBDErp(autenticacion);
            _ctrl.ImportarMovimientoHappgi(ruta_archivo, tipo_archivo, ref Mensaje);

        }



    }

}
