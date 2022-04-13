using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Contable
{
	public class Ctrl_PlanContable_NIIF : BaseObject<TblPlanContableNIIF>
	{
		#region Constructores 

		public Ctrl_PlanContable_NIIF(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// <returns>objetos</returns>
		public List<TblPlanContableNIIF> Consultar()
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblPlanContableNIIF.AsNoTracking()
						 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene la cuenta contable por código
		/// <returns>objeto</returns>
		public TblPlanContableNIIF Consultar(string codigo)
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblPlanContableNIIF.AsNoTracking()
						 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.StrIdCuenta.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene la cuenta contable por id de seguridad
		/// <returns>objeto</returns>
		public TblPlanContableNIIF Consultar(Guid id_seguridad)
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblPlanContableNIIF.AsNoTracking()
						 where item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IdSeguridad.Equals(id_seguridad)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblPlanContableNIIF Insertar(TblPlanContableNIIF objeto)
		{
			TblPlanContableNIIF objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdCuenta);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblPlanContableNIIF Eliminar(TblPlanContableNIIF objeto)
		{
			TblPlanContableNIIF objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdCuenta);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblPlanContableNIIF Actualizar(TblPlanContableNIIF objeto)
		{
			TblPlanContableNIIF objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto_retorno);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdCuenta);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


	}
}
