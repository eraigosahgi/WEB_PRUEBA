using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades.Recursos;
using HGICtrlUtilidades;

namespace HGIData.ControllerSql
{

	public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
	{
		/// <summary>
		/// Cierre de conexión de ejecución de comandos
		/// </summary>
		private int cmd_time_out = 90;

		/// <summary>
		/// Modelo de datos
		/// </summary>
		protected virtual ModeloConexionBD context { get; set; }

		/// <summary>
		/// Autenticación de base de datos
		/// </summary>
		protected virtual ModeloAutenticacion autenticacion { get; set; }
		

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="autenticacion">datos de autenticación con la base de datos</param>
		public BaseObject(ModeloAutenticacion autenticacion)
		{
			try
			{
				if (autenticacion == null)
					throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "autenticacion", "ModeloAutenticacion"));

				this.autenticacion = autenticacion;

				if (this.context == null)
				{
					string parametros_conexion = "";

					if (!string.IsNullOrEmpty(autenticacion.App_Nombre))
						parametros_conexion = autenticacion.App_Nombre;

					if (!string.IsNullOrEmpty(autenticacion.App_Usuario))
						parametros_conexion = string.Format("{0}-{1}", parametros_conexion, autenticacion.App_Usuario);

					if (!string.IsNullOrEmpty(parametros_conexion))
						parametros_conexion = string.Format("App='{0}'", parametros_conexion);

					this.context = new ModeloConexionBD(autenticacion.BD_Servidor, autenticacion.BD_Nombre, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.BD_Motor);
					this.context.Database.CommandTimeout = this.cmd_time_out;
					this.context.Database.Connection.ConnectionString = string.Format("{0};{1};", this.context.Database.Connection.ConnectionString, parametros_conexion);
					this.context.Configuration.LazyLoadingEnabled = autenticacion.BD_Entidad_Relacion;
				}
			}
			catch (Exception exception)
			{
				Utilitario.Almacenar("BaseObject/BaseObject: " + exception.Message, "8902", "TRAZABILIDAD");
				throw;
			}			
		}
		
		/// <summary>
		/// Cerrar la conexión con el modelo de datos
		/// </summary>
		public void Close()
		{
			try
			{
				this.context.Dispose();
				this.context = null;
				this.context = new ModeloConexionBD();
			}
			catch (Exception exception)
			{
				Utilitario.Almacenar("BaseObject/Close: " + exception.Message, "8902", "TRAZABILIDAD");
				throw;
			}			
		}

		/// <summary>
		/// Desenlazar el objeto de datos del modelo
		/// </summary>
		/// <param name="entity"></param>
		public void Detach(T entity)
		{
			try
			{
				this.context.Detach(entity);
			}
			catch (Exception exception)
			{
				Utilitario.Almacenar("BaseObject/Detach: " + exception.Message, "8902", "TRAZABILIDAD");
				throw;
			}			
		}

	}
}