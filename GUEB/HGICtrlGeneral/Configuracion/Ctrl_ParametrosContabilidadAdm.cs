

using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_ParametrosContabilidadAdm : BaseObject<TblParametrosContabilidadAdm>
	{


		#region Constructores 

		public Ctrl_ParametrosContabilidadAdm(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParametrosContabilidadAdm Insertar(TblParametrosContabilidadAdm objeto)
		{
			TblParametrosContabilidadAdm objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//objeto = Convertir(objeto);

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{


				if (e.InnerException.InnerException.Message.Contains("PK_TblRetRegimen"))
				{
					throw new ApplicationException("Impuesto duplicado");
				}
				else
				{
					string mensaje_adicional = string.Empty;

					if (objeto != null)
						mensaje_adicional = string.Format("Código '{0}'", objeto.IntId);

					ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
				}
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblParametrosContabilidadAdm Eliminar(TblParametrosContabilidadAdm objeto)
		{
			TblParametrosContabilidadAdm objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntId);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblParametrosContabilidadAdm> Consultar(string codigo_transaccion, int tipo)
		{
			var datos = (from item in context.TblParametrosContabilidadAdm
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IntTransaccion.Equals(codigo_transaccion)
						 && item.IntCabeza == tipo
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblParametrosContabilidadAdm Consultar(int codigo)
		{

			var datos = (from item in context.TblParametrosContabilidadAdm
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						  && item.IntId == codigo
						 select item).FirstOrDefault();

			return datos;
		}


		#endregion

		#region Convertir


		//public TblParametrosContabilidadAdm Convertir(TblParametrosContabilidadAdm objeto)
		//{
		//	try
		//	{
		//		if (objeto == null)
		//			throw new ApplicationException("No se encontraron datos.");

		//		//General
		//		objeto.IntEmpresa = this.autenticacion.App_Parametros.UsuarioCodigoEmpresa;
		//		objeto.IntConsecutivo = 0;
		//		objeto.IntInicial = 0;
		//		objeto.IntFinal = 0;
		//		objeto.IntDiferencia = 0;
		//		objeto.IntContFecha = 0;
		//		objeto.IdSeguridad = Guid.NewGuid();


		//	}
		//	catch (Exception e)
		//	{
		//		string mensaje_adicional = string.Empty;

		//		if (objeto != null)
		//			mensaje_adicional = string.Format("Comprobante '{0}'", objeto.IntTransaccion);

		//		Cl_RegistroLog.Guardar(objeto.IntTransaccion, "Comprobantes", e.Message, e.InnerException.Message);

		//		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
		//	}

		//	return objeto;
		//}

		#endregion
	}
}
