using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using System.Data.SqlClient;
using HGICtrlUtilidades.Funciones;

namespace HGICtrlGeneral.Configuracion
{
	public class Ctrl_Transacciones : BaseObject<TblTransacciones>
	{


		#region Constructores 

		public Ctrl_Transacciones(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTransacciones> Consultar()
		{
			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							   && !item.IntCausacion.Equals(2) && !item.IntCausacion.Equals(3)
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTransacciones Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTransacciones
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
							&& item.IntIdTransaccion.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTransacciones Insertar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTransacciones Eliminar(TblTransacciones objeto)
		{
			TblTransacciones objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdTransaccion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

	}
}
