using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Modelo
{

	/// <summary>
	/// Objeto para el modelo de autenticación
	/// </summary>
	public class ModeloAutenticacion
	{

		#region Propiedades de Aplicación 

		/// <summary>
		/// Usuario de aplicación (para registro de auditoría)
		/// </summary>
		private string app_usuario;

		/// <summary>
		/// Usuario de aplicación (para registro de auditoría)
		/// </summary>
		public string App_Usuario
		{
			get { return app_usuario; }
			set { app_usuario = value; }
		}

		/// <summary>
		/// Código de la aplicación
		/// </summary>
		private int app_codigo;

		/// <summary>
		/// Código de la aplicación
		/// </summary>
		public int App_Codigo
		{
			get
			{
				return app_codigo;
			}
		}

		/// <summary>
		/// Nombre de la aplicación
		/// </summary>
		private string app_nombre;

		/// <summary>
		/// Nombre de la aplicación
		/// </summary>
		public string App_Nombre
		{
			get
			{
				return app_nombre;
			}
		}

		/// <summary>
		/// Código de la edición de la aplicación
		/// </summary>
		private int app_edicion_codigo;

		/// <summary>
		/// Código de la edición de la aplicación
		/// </summary>
		public int App_Edicion_Codigo
		{
			get
			{
				return app_edicion_codigo;
			}
		}

		/// <summary>
		/// Nombre de la edición de la aplicación
		/// </summary>
		private string app_edicion_nombre;

		/// <summary>
		/// Nombre de la edición de la aplicación
		/// </summary>
		public string App_Edicion_Nombre
		{
			get
			{
				return app_edicion_nombre;
			}
		}

		/// <summary>
		/// Opción del usuario que está en ejecución
		/// </summary>
		private PermisoUsuario app_opcion_usuario;

		/// <summary>
		/// Opción del usuario que está en ejecución
		/// </summary>
		public PermisoUsuario App_Opcion_Usuario
		{
			get { return app_opcion_usuario; }
			set { app_opcion_usuario = value; }
		}

		/// <summary>
		/// Parametros adicionales de usuario.
		/// </summary>
		private AutenticacionParametros app_parametros;

		/// <summary>
		/// Parametros adicionales de usuario.
		/// </summary>
		public AutenticacionParametros App_Parametros
		{
			get { return app_parametros; }
			set { app_parametros = value; }
		}


		/// <summary>
		/// Parametros adicionales de usuario.
		/// </summary>
		private string empresa_identificacion;

		/// <summary>
		/// Parametros adicionales de usuario.
		/// </summary>
		public string Empresa_Identificacion
		{
			get { return empresa_identificacion; }
			set { empresa_identificacion = value; }
		}


		/// <summary>
		/// Código de la compañía
		/// </summary>
		private string codigo_cia;

		/// <summary>
		/// Código de la compañía
		/// </summary>
		public string Codigo_Cia
		{
			get { return codigo_cia; }
			set { codigo_cia = value; }
		}

		#endregion

		#region Propiedades de Base de Datos 

		/// <summary>
		/// Motor de base de datos (Sql = 0, MongoDB = 1)
		/// </summary>
		private int bd_motor;

		/// <summary>
		/// Motor de base de datos (Sql = 0, MongoDB = 1)
		/// </summary>
		public int BD_Motor
		{
			get
			{
				return bd_motor;
			}
		}

		/// <summary>
		/// Nombre del servidor de base de datos
		/// </summary>
		private string bd_servidor;

		/// <summary>
		/// Nombre del servidor de base de datos
		/// </summary>
		public string BD_Servidor
		{
			get
			{
				return bd_servidor;
			}
		}

		/// <summary>
		/// Nombre de la base de datos
		/// </summary>
		private string bd_nombre;

		/// <summary>
		/// Nombre de la base de datos
		/// </summary>
		public string BD_Nombre
		{
			get
			{
				return bd_nombre;
			}
		}

		/// <summary>
		/// Usuario de la base de datos
		/// </summary>
		private string bd_usuario;

		/// <summary>
		/// Usuario de la base de datos
		/// </summary>
		public string BD_Usuario
		{
			get
			{
				return bd_usuario;
			}

		}

		/// <summary>
		/// Clave de la base de datos
		/// </summary>
		private string bd_clave;

		/// <summary>
		/// Clave de la base de datos
		/// </summary>
		public string BD_Clave
		{
			get
			{
				return bd_clave;
			}
		}

		/// <summary>
		/// Indica si carga datos relacionados (LazyLoadingEnabled)
		/// </summary>
		private bool bd_entidad_relacion;

		/// <summary>
		/// Indica si carga datos relacionados (LazyLoadingEnabled)
		/// </summary>
		public bool BD_Entidad_Relacion
		{
			get
			{
				return bd_entidad_relacion;
			}
			set
			{
				bd_entidad_relacion = value;
			}
		}


		private string ip_servicios;

		/// <summary>
		/// Clave de la base de datos
		/// </summary>
		public string Ip_Servicios
		{
			get
			{
				return ip_servicios;
			}
		}

        private bool periodo_de_gracia;

        /// <summary>
        /// Indica si el cliente esta en periodo de gracia para asi desactivar los permisos
        /// </summary>
        public bool Periodo_de_gracia
        {
            get
            {
                return periodo_de_gracia;
            }
            set
            {
                periodo_de_gracia = value;
            }
        }

        #endregion


        /// <summary>
        /// Constructor de la autenticación para el modelo de datos
        /// </summary>
        /// <param name="bd_servidor">servidor de base de datos</param>
        /// <param name="bd_nombre">nombre de la base de datos</param>
        /// <param name="bd_usuario">usuario de la base de datos</param>
        /// <param name="bd_clave">clave de la base de datos</param>
        /// <param name="app_codigo">código de la aplicación</param>
        /// <param name="app_edicion_codigo">código de la edición de la aplicación</param>
        /// <param name="app_usuario">usuario de la aplicación (auditorías)</param>
        /// <param name="bd_motor">motor de la base de datos</param>
        public ModeloAutenticacion(string empresa_identificacion, string bd_servidor, string bd_nombre, string bd_usuario, string bd_clave, int app_codigo, int app_edicion_codigo, string app_usuario, MotorBd bd_motor = MotorBd.Sql, bool bd_entidad_relacion = true, 
			string ip_servicios = "", string codigo_cia = "-1")
		{
			try
			{
				this.bd_motor = bd_motor.GetHashCode();
				this.bd_servidor = bd_servidor;
				this.bd_nombre = bd_nombre;
				this.bd_usuario = bd_usuario;
				this.bd_clave = bd_clave;
				this.bd_entidad_relacion = bd_entidad_relacion;
				this.empresa_identificacion = empresa_identificacion;
				this.ip_servicios = ip_servicios;

				this.app_codigo = app_codigo;
				this.app_nombre = "";
				this.app_usuario = app_usuario;
				this.app_edicion_codigo = app_edicion_codigo;
				this.app_edicion_nombre = "";
				this.Codigo_Cia = codigo_cia;

				try
				{
					this.app_nombre = Cl_Version.ObtenerNombreAplicacionBaseDatos(1);
				}
				catch (Exception)
				{   //No se continúa con la excepción
				}

				try
				{
					this.app_edicion_nombre = Cl_Version.ObtenerNombreEdicion(app_edicion_codigo);
				}
				catch (Exception)
				{   //No se continúa con la excepción
				}

			}
			catch (Exception exception)
			{
				Utilitario.Almacenar("ModeloAutenticacion/ModeloAutenticacion: " + exception.Message, "8902", "TRAZABILIDAD");
				throw new ApplicationException(string.Format("Error al generar el modelo de autenticación. Detalle: {0}", exception.Message), exception);
			}
		}

	}
}
