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
            proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            proceso_admin.GeneraInventarioPeriodo(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, "0", 0, saldo_anterior, 0, Cl_Fecha.GetFecha(), "0", 0, false, 0, 1);

        }

        #region Cartera

        /// <summary>
        /// Genera proceso de Cartera
        /// </summary>
        public void ProcesarCartera()
        {

            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            proceso_admin.GeneraCartera(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);


        }
        #endregion

        #region Pedidos
        /// <summary>
        /// Genera proceso de Cartera
        /// </summary>
        public void ProcesarPedidos()
        {

            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            proceso_admin.GeneraSaldoPedidos(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo);

        }

		#endregion

		public void ActivarDocumentos(int Tipotransaccion, string Transaccion, int DocumentoI, int DocumentoF)
		{

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			proceso_admin.ActivarDocumento(Tipotransaccion, Transaccion, DocumentoI, DocumentoF);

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

			HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
			proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

			proceso_admin.ImportarMaestrosHappgi(Actualiza, tabla_afectar, ruta_archivo, 0, ref Mensaje);

        }


        /// <summary>
        /// Metodo que permite hacer la importacion de maestros para el maestro de Toma Fisica
        /// </summary>
        /// <param name = "ruta_archivo" > ruta donde esta el archivo a importar</param>
        public void ImportarTomaFisica(string ruta_archivo)
        {

            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
            proceso_admin.ConexionBD(autenticacion.App_Codigo, autenticacion.Empresa_Identificacion, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Usuario, autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, "1");

            //proceso_admin.ImportarTomaFisicaHappgi(ruta_archivo);

        }



    }

}
