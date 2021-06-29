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

namespace HGICtrlGeneral.Localizacion
{
	public class Ctrl_SubcentrosCostos : BaseObject<TblSubCCosto>
	{

		#region Constructores 

		public Ctrl_SubcentrosCostos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblSubCCosto Insertar(TblSubCCosto objeto)
		{
			TblSubCCosto objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdSubCCosto);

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
		public TblSubCCosto Actualizar(TblSubCCosto objeto, string codigo)
		{
			TblSubCCosto objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.StrIdSubCCosto;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@StrIdSubCCosto", objeto.StrIdSubCCosto),
					new SqlParameter("@StrDescripcion", Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
					new SqlParameter("@IntEstado", objeto.IntEstado),
					new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
				};

				string cambio_codigo = (codigo != objeto.StrIdSubCCosto) ? "StrIdSubCCosto = @StrIdSubCCosto," : string.Empty;

				string sql_script = string.Format("UPDATE TblSubCCosto set {0} ", cambio_codigo)
				+ "StrDescripcion = @StrDescripcion, "
				+ "IntEstado = @IntEstado, "
				+ "IdSeguridad = @IdSeguridad "
				+ "WHERE StrIdSubCCosto = @codigo";

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrIdSubCCosto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdSubCCosto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblSubCCosto Eliminar(TblSubCCosto objeto)
		{
			TblSubCCosto objeto_retorno = null;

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
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdSubCCosto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblSubCCosto> Consultar()
		{
			var datos = (from item in context.TblSubCCosto
						 where item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblSubCCosto Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblSubCCosto
						 where item.StrIdSubCCosto.Equals(codigo)
						 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).FirstOrDefault();

			return datos;
		}



	}
}
