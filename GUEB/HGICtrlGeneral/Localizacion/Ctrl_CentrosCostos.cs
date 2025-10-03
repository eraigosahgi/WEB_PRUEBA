using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Perfiles;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Localizacion
{
	public class Ctrl_CentrosCostos : BaseObject<TblCCosto>
	{

		#region Constructores 

		public Ctrl_CentrosCostos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCCosto Insertar(TblCCosto objeto)
		{
			TblCCosto objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblCCosto Actualizar(TblCCosto objeto, string codigo)
		{
			TblCCosto objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				if (string.IsNullOrEmpty(codigo))
					codigo = objeto.StrIdCCosto;

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
				{
					new SqlParameter("@codigo", codigo),
					new SqlParameter("@StrIdCCosto", objeto.StrIdCCosto),
					new SqlParameter("@StrDescripcion", Cl_FuncionesBD.ValidarDato(objeto.StrDescripcion)),
					new SqlParameter("@IntEstado", objeto.IntEstado),
					new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
				};

				string cambio_codigo = (codigo != objeto.StrIdCCosto) ? "StrIdCCosto = @StrIdCCosto," : string.Empty;

				string sql_script = string.Format("UPDATE TblCCosto set {0} ", cambio_codigo)
				+ "StrDescripcion = @StrDescripcion, "
				+ "IntEstado = @IntEstado, "
				+ "IdSeguridad = @IdSeguridad "
				+ "WHERE StrIdCCosto = @codigo";

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

				objeto_retorno = Consultar(objeto.StrIdCCosto);

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblCCosto Eliminar(TblCCosto objeto)
		{
			TblCCosto objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblCCosto> Consultar()
		{


			Ctrl_OpcionesExtrasPorPerfil _objeto = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);
			var CCostosPermisos = _objeto.consultarPermisos("13", autenticacion.App_Usuario);

			var ccostosPermitidos = CCostosPermisos.Select(e => e.Opcion).ToList();

			var datos = (from item in context.TblCCosto
						 where (ccostosPermitidos.Any() ? ccostosPermitidos.Contains(item.StrIdCCosto) : true)
						 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblCCosto Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");


			var datos = (from item in context.TblCCosto
						 where item.StrIdCCosto.Equals(codigo)
						 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// ******* MÉTODO SERVICIOS WEB *******
		/// Obtiene la lista de centros de costo o uno especifico por código
		/// </summary>
		/// <param name="codigo">codigo</param>
		/// <returns>Lista de TblCCosto</returns>
		public List<TblCCosto> ConsultarCodigo(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			// Consultar permisos extras
			Ctrl_OpcionesExtrasPorPerfil _objeto = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);
			var CCostosPermisos = _objeto.consultarPermisos("13", autenticacion.App_Usuario);

			var ccostosPermitidos = CCostosPermisos.Select(e => e.Opcion).ToList();

			var datos = (from item in context.TblCCosto
						 where (ccostosPermitidos.Contains(item.StrIdCCosto))
						 && (item.StrIdCCosto.Equals(codigo) || codigo.Equals("*"))
						 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtener lista Centros de costo
		/// </summary>
		/// <returns></returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool extras = true)
		{
			try
			{
				// Agregar filtro empresa al loadOptions para que solo carguen las sucursales asociadas a dicha empresa
				var internalFilter = new JArray(loadOptions.Filter);
				JArray customFilter = new JArray(new object[] { "IntEmpresa", "=", this.autenticacion.App_Parametros.UsuarioCodigoEmpresa });
				JArray combinedFilter = new JArray();
				if (loadOptions.Filter != null)
				{
					combinedFilter.Add(internalFilter);
					combinedFilter.Add("and");
				}
				combinedFilter.Add(customFilter);
				loadOptions.Filter = combinedFilter;

				LoadResult resultado = new LoadResult();
				context.Configuration.LazyLoadingEnabled = false;
				try
				{
					if (extras)
					{
						// Consultar permisos extras
						Ctrl_OpcionesExtrasPorPerfil _objeto = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);
						var CCostosPermisos = _objeto.consultarPermisos("13", autenticacion.App_Usuario);

						var ccostosPermitidos = CCostosPermisos.Select(e => e.Opcion).ToList();

						resultado = DataSourceLoader.Load(context.TblCCosto.Where(x => (ccostosPermitidos.Any() ? ccostosPermitidos.Contains(x.StrIdCCosto) : true)), loadOptions);
					}
					else
					{
						resultado = DataSourceLoader.Load(context.TblCCosto, loadOptions);
					}

					return resultado;
				}
				catch (Exception ex)
				{
					throw new ApplicationException(ex.Message);
				}
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// *******MÉTODO SERVICIOS WEB *******
		/// valida la existencia del centro de costo
		/// </summary>
		/// <param name="centro_costo"></param>
		/// <returns></returns>
		public bool ValidarExistenciaCentroCosto(string centro_costo)
		{
			if (string.IsNullOrEmpty(centro_costo))
				throw new ApplicationException("No se encontró el código del Centro Costo.");

			var centrocosto_validado = Consultar(centro_costo);

			if (centrocosto_validado != null)
				return true;
			else
				throw new ApplicationException("El Centro Costo no existe o no está activo.");
		}

	}
}
