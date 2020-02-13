using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGIData.ControllerSql;
using HGICtrlUtilidades;
using System.Data.SqlClient;

namespace HGICtrlGeneral.Terceros
{
	public class Ctrl_Terceros : BaseObject<TblTerceros>
	{

		#region Constructores 

		public Ctrl_Terceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTerceros> Consultar()
		{
						
			var datos = (from item in context.TblTerceros
						 where item.IntIdentificacion != null
						 select item).Take(10000).ToList();
												
			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTerceros Consultar(string identificacion)
		{
			if (string.IsNullOrEmpty(identificacion))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTerceros
						 where item.IntIdentificacion.Equals(identificacion)
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTerceros Insertar(TblTerceros objeto)
		{
			TblTerceros objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdentificacion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTerceros Eliminar(TblTerceros objeto)
		{
			TblTerceros objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.IntIdentificacion);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}







	}
}
