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

namespace HGICtrlGeneral.Terceros
{
	public class Ctrl_Parametro1Terceros : BaseObject<TblTerParametro1>
	{

		#region Constructores 

		public Ctrl_Parametro1Terceros(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTerParametro1 Insertar(TblTerParametro1 objeto)
		{
			TblTerParametro1 objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdParametro);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblTerParametro1 Actualizar(TblTerParametro1 objeto, string codigo)
		{
			TblTerParametro1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.StrIdParametro;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@StrIdParametro", objeto.StrIdParametro),
					new SqlParameter("@StrDescripcion", Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
					new SqlParameter("@IdSeguridad", objeto.IdSeguridad)
				};

				string cambio_codigo = (codigo != objeto.StrIdParametro) ? "StrIdParametro = @StrIdParametro," : string.Empty;

				string sql_script = string.Format("UPDATE TblTerParametro1 set {0} ", cambio_codigo)
				+ "StrDescripcion = @StrDescripcion, "				
				+ "IdSeguridad = @IdSeguridad "
				+ "WHERE StrIdParametro = @codigo";

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrIdParametro);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdParametro);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblTerParametro1 Eliminar(TblTerParametro1 objeto)
		{
			TblTerParametro1 objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdParametro);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblTerParametro1> Consultar()
		{
			var datos = (from item in context.TblTerParametro1
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblTerParametro1 Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblTerParametro1
						 where item.StrIdParametro.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}



	}
}
