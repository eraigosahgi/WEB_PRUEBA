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
	public class Ctrl_RetRegimen : BaseObject<TblRetRegimen>
	{
		#region Constructores 
		public Ctrl_RetRegimen(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}
		#endregion



		public TblRetRegimen Insertar(TblRetRegimen objeto)
		{
			TblRetRegimen objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTransaccion);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}




		public List<TblRetRegimen> Actualizar(string codigo_transaccion, List<TblRetRegimen> lista_ret_regimen)
		{
			List<TblRetRegimen> objeto_retorno = null;

			try
			{
				if (lista_ret_regimen == null)
					throw new ApplicationException("No se encontraron datos.");



				List<TblRetRegimen> lista_actual = Consultar(codigo_transaccion);


				context.Database.BeginTransaction();

				foreach (var item in lista_actual)
				{
					try
					{
						Eliminar(item);
					}
					catch (Exception)
					{
					}
				}

				foreach (var item in lista_ret_regimen)
				{
					try
					{
						Insertar(item);
					}
					catch (Exception e)
					{
						context.Database.CurrentTransaction.Rollback();
						throw new ApplicationException("Impuesto Duplicado");
					}
				}

				context.Database.CurrentTransaction.Commit();


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				var error = e.Message;

				if (error == "Impuesto Duplicado")
				{
					throw new ApplicationException("Impuesto Duplicado");
				}
				else
				{
					if (lista_ret_regimen != null)
						mensaje_adicional = string.Format("Código '{0}'", codigo_transaccion);

					throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
				}
			}

			return objeto_retorno;
		}





		//public TblRetRegimen Actualizar(TblRetRegimen objeto)
		//{
		//	TblRetRegimen objeto_retorno = null;

		//	try
		//	{
		//		if (objeto == null)
		//			throw new ApplicationException("No se encontraron datos.");

		//		objeto_retorno = Consultar(objeto.IntTransaccion);
		//		if (objeto_retorno == null)
		//			throw new ApplicationException("Registro No encontrado.");


		//	}


		//	catch (Exception e)
		//	{
		//		string mensaje_adicional = string.Empty;

		//		if (objeto != null)
		//			mensaje_adicional = string.Format("Código '{0}'", objeto.IntTransaccion);

		//		ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
		//	}

		//	return objeto_retorno;
		//}


		public TblRetRegimen Eliminar(TblRetRegimen objeto)
		{
			TblRetRegimen objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTransaccion);

				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}

			return objeto_retorno;
		}




		public List<TblRetRegimen> Consultar()
		{
			var datos = (from item in context.TblRetRegimen
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}



		public List<TblRetRegimen> Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblRetRegimen
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntTransaccion.Equals(codigo)
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene un perfil tributario del tercero parametrizado en la transaccion
		/// </summary>
		/// <param name="transaccion"></param>
		/// <param name="tercero"></param>
		/// <returns></returns>
		public TblRetRegimen ObtenerImptosTransacion(TblTransacciones transaccion, TblTerceros tercero)
		{
			//TblRetRegimen objeto_retorno = new TblRetRegimen();

			bool tercero_resp07 = (tercero.IntResp07 == 1) ? true : false;
			bool tercero_resp09 = (tercero.IntResp09 == 1) ? true : false;
			bool tercero_granc = (tercero.IntGranContribuyente == 1) ? true : false;
			bool tercero_aut = (tercero.IntAutoRetenedor == 1) ? true : false;

			TblRetRegimen objeto_retorno = (from item in context.TblRetRegimen
				where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
				      && item.IntTransaccion == transaccion.IntIdTransaccion
				      && item.IntTerceroReg == tercero.IntRegimen
				      && item.IntTerceroResp07 == tercero_resp07
				      && item.IntTerceroResp09 == tercero_resp09
				      && item.IntTerceroGranC == tercero_granc
				      && item.IntTerceroAutoR == tercero_aut
				select item).FirstOrDefault();
			return objeto_retorno;
		}

	}
}
