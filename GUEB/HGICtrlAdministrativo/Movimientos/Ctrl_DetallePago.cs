using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Movimientos
{
	public class Ctrl_DetallePago : BaseObject<TblDetallePagos>
	{
		#region Controlador
		public Ctrl_DetallePago(ModeloAutenticacion autenticacion) : base(autenticacion)
		{
		}
		#endregion

		#region Consultar
		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblDetallePagos> Consultar()
		{
			var datos = (from item in context.TblDetallePagos
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblDetallePagos Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblDetallePagos
						 where item.IntTipoRecibo == codigo
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).FirstOrDefault();

			return datos;
		}


		/// <summary>
		/// 
		/// </summary>
		/// <param name="tipo"></param>
		/// <param name="recibo"></param>
		/// <returns></returns>
		public int ConsultarConsecutivo(string tipo, int recibo)
		{
			if (string.IsNullOrEmpty(tipo))
				throw new ApplicationException("No se encontró el tipo.");

			var datos = (from item in context.TblDetallePagos
						 where item.IntTipoRecibo == tipo
						 && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 && item.IntRecibo == recibo
						 select item).Max(x => x.IntRegistro);

			return datos;
		}

		/// <summary>
		/// Consulta detalle pago por id de seguridad
		/// </summary>
		/// <param name="id_seguridad">id de seguridad</param>
		/// <returns></returns>
		public TblDetallePagos ConsultarIdSeguridad(Guid id_seguridad)
		{

			var datos = (from item in context.TblDetallePagos
						 where item.IdSeguridad == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}


		#endregion

		#region Insertar
		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblDetallePagos Insertar(TblDetallePagos objeto, bool descarga = false)
		{
			TblDetallePagos objeto_retorno = null;

			try
			{

				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");


				//Ubico el registro mas alto y le sumamos uno para que tenga orden
				objeto.IntRegistro = ConsultarConsecutivo(objeto.IntTipoRecibo, objeto.IntRecibo) + 1;
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto.StrTercero2 = (string.IsNullOrEmpty(objeto.StrTercero2)) ? "0" : objeto.StrTercero2;
				objeto.StrCCosto = (string.IsNullOrEmpty(objeto.StrCCosto)) ? "0" : objeto.StrCCosto;
				objeto.StrSubCCosto = (string.IsNullOrEmpty(objeto.StrSubCCosto)) ? "0" : objeto.StrSubCCosto;
				objeto.StrGrupo = (string.IsNullOrEmpty(objeto.StrGrupo)) ? "0" : objeto.StrGrupo;
				objeto.StrTipoCartera = (string.IsNullOrEmpty(objeto.StrTipoCartera)) ? "0" : objeto.StrTipoCartera;
				objeto.StrSucursal = (string.IsNullOrEmpty(objeto.StrSucursal)) ? "0" : objeto.StrSucursal;

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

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
		public TblDetallePagos Eliminar(TblDetallePagos objeto)
		{
			TblDetallePagos objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntTipoRecibo);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}
		#endregion

	}
}
