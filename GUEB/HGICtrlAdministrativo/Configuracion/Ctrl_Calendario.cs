using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Calendario : BaseObject<TblCalendarioAdm>
	{
		public Ctrl_Calendario(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#region Consultar


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblCalendarioAdm> Consultar()
		{
			var datos = (from item in context.TblCalendarioAdm
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public List<TblCalendarioAdm> Consultar(short anyo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el anyo.");

			var datos = (from item in context.TblCalendarioAdm
						 where item.IntAno == anyo
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblCalendarioAdm Consultar(short anyo, short periodo)
		{
			if (anyo == null || anyo == 0)
				throw new ApplicationException("No se encontró el anyo.");
			if (periodo == null || periodo == 0)
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblCalendarioAdm
						 where item.IntAno == anyo
						 && item.IntPeriodo == periodo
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
		public TblCalendarioAdm Insertar(TblCalendarioAdm objeto)
		{
			TblCalendarioAdm objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}{1}'", objeto.IntAno, objeto.IntPeriodo);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

	}
}
