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
	public class Ctrl_ParCierreAnual : BaseObject<TblParCierreAnual>
	{
		#region Constructores 
		public Ctrl_ParCierreAnual(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParCierreAnual Insertar(TblParCierreAnual objeto)
		{
			TblParCierreAnual objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IdSeguridad = Guid.NewGuid();
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.IntModo = autenticacion.App_Parametros.UsuarioModulo;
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
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblParCierreAnual Actualizar(TblParCierreAnual objeto)
		{
			TblParCierreAnual objeto_retorno = null;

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
		public TblParCierreAnual Eliminar(Guid IdSeguridad)
		{
			TblParCierreAnual objeto_retorno = null;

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
		/// Obtiene la lista de CierreAnual.
		/// </summary>
		/// <returns></returns>
		public List<TblParCierreAnual> Consultar()
		{
			try
			{
				var datos = (from item in context.TblParCierreAnual
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		public List<TblParCierreAnual> Consultar(int grupo)
		{
			try
			{
				var datos = (from item in context.TblParCierreAnual
							 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
							 && item.IntGrupo == grupo
							 select item).ToList();

				return datos;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		/// <summary>
		/// Obtiene el grupo contable de base de datos por id de seguridad.
		/// </summary>
		/// <param name="idSeguridad"></param>
		/// <returns></returns>
		public TblParCierreAnual Consultar(Guid IdSeguridad)
		{
			try
			{
				if (IdSeguridad == null || IdSeguridad == Guid.Empty)
					throw new ApplicationException("No se encontró el id.");

				var datos = (from item in context.TblParCierreAnual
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
