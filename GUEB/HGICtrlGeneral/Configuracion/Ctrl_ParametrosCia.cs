using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_ParametrosCia : BaseObject<TblParametrosCia>
	{
		public Ctrl_ParametrosCia(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParametrosCia Insertar(TblParametrosCia objeto)
		{
			TblParametrosCia objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		#endregion

		#region Actualizar

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParametrosCia Actualizar(TblParametrosCia objeto)
		{
			TblParametrosCia objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IdSeguridad);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParametrosCia Eliminar(Guid IdSeguridad)
		{
			TblParametrosCia objeto_retorno = null;

			try
			{
				if (IdSeguridad == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(IdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (IdSeguridad != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_ELIMINAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Consultar

		/// <summary>
		/// Obtener parametros cia
		/// </summary>
		/// <param name="IntCompania">id de la compañía</param>
		/// <returns></returns>
		public TblParametrosCia Consultar()
		{
			try
			{
				var datos = (from item in context.TblParametrosCia
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		/// <summary>
		/// Obtener parametros cia
		/// </summary>
		/// <param name="IntCompania">id de la compañía</param>
		/// <returns></returns>
		public TblParametrosCia Consultar(int IntCompania)
		{
			try
			{
				var datos = (from item in context.TblParametrosCia
							 where item.IntCompania == IntCompania
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los parametros de la cia de base de datos por id de seguridad.
		/// </summary>
		/// <param name="idSeguridad"></param>
		/// <returns></returns>
		public TblParametrosCia Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblParametrosCia
							 where item.IdSeguridad == IdSeguridad
							 select item).FirstOrDefault();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		#endregion

	}
}
