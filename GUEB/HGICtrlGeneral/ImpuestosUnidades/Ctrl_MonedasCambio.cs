using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.ImpuestosUnidades
{
	public class Ctrl_MonedasCambio : BaseObject<TblCambioMonedas>
	{

		#region Constructores 

		public Ctrl_MonedasCambio(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblCambioMonedas> Consultar()
		{
			var datos = (from item in context.TblCambioMonedas
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public List<TblCambioMonedas> Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblCambioMonedas
						 where item.StrMoneda.Equals(codigo)
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código y fecha
		/// </summary>
		/// <param name="codigo">código</param>
		/// <param name="fecha">fecha</param>
		/// <returns>objeto</returns>
		public TblCambioMonedas Consultar(string codigo, DateTime fecha)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblCambioMonedas
						 where item.StrMoneda.Equals(codigo) && item.DatFecha == fecha.Date
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCambioMonedas Insertar(TblCambioMonedas objeto)
		{
			TblCambioMonedas objeto_retorno = null;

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
					mensaje_adicional = string.Format("Fecha '{0}'", objeto.DatFecha.ToString(Cl_Fecha.formato_fecha_hginet));

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblCambioMonedas Actualizar(TblCambioMonedas objeto,DateTime fecha_cambio)
		{
			TblCambioMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");
					
				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@StrMoneda", objeto.StrMoneda),
					new SqlParameter("@DatFecha", objeto.DatFecha),
					new SqlParameter("@IntCambio", objeto.IntCambio),
					new SqlParameter("@FechaCambio", fecha_cambio),
				};
				
				string sql_script = string.Format("UPDATE TblCambioMonedas set DatFecha = @DatFecha, IntCambio = @IntCambio WHERE StrMoneda = @StrMoneda AND DatFecha = @FechaCambio");

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrMoneda, objeto.DatFecha);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCambioMonedas Eliminar(TblCambioMonedas objeto)
		{
			TblCambioMonedas objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = Consultar(objeto.StrMoneda, objeto.DatFecha);

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrMoneda);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}



	}

}