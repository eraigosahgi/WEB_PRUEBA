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
				throw new ApplicationException(e.Message, e.InnerException);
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
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}


		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblSubCCosto> Consultar()
		{
			// Consultar permisos extras
			Ctrl_OpcionesExtrasPorPerfil _objeto = new Ctrl_OpcionesExtrasPorPerfil(autenticacion);
			var SubCcostosPermisos = _objeto.consultarPermisos("14", autenticacion.App_Usuario);

			var subCcostoPermitidos = SubCcostosPermisos.Select(e => e.Opcion).ToList();


			var datos = (from item in context.TblSubCCosto
						 where (subCcostoPermitidos.Any() ? subCcostoPermitidos.Contains(item.StrIdSubCCosto) : true)
						 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa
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

		/// <summary>
		/// Obtener lista Subcentros de costo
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
						var SubCcostosPermisos = _objeto.consultarPermisos("14", autenticacion.App_Usuario);

						var subCcostoPermitidos = SubCcostosPermisos.Select(e => e.Opcion).ToList();

						resultado = DataSourceLoader.Load(context.TblSubCCosto.Where(x => subCcostoPermitidos.Any() ? subCcostoPermitidos.Contains(x.StrIdSubCCosto) : true), loadOptions);

					}
					else
					{
						resultado = DataSourceLoader.Load(context.TblSubCCosto, loadOptions);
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

		#region Servicios Web
		/// <summary>
		/// ******* MÉTODO SERVICIOS WEB *******
		/// Obtiene la lista de los sub centros de costos o uno especifico por código
		/// </summary>
		/// <param name="codigo">codigo</param>
		/// <returns>Lista de TblSubCCosto</returns>
		public List<TblSubCCosto> ConsultarCodigo(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblSubCCosto
						 where (item.StrIdSubCCosto.Equals(codigo) || codigo.Equals("*")
						 && item.IntEmpresa == this.autenticacion.App_Parametros.UsuarioCodigoEmpresa)
						 select item).ToList();

			return datos;
		}

		#region Validaciones
		/// <summary>
		/// ******* MÉTODO SERVICIOS WEB *******
		/// valida la existencia del subcentro de costo
		/// </summary>
		/// <param name="subcentro_costo"></param>
		/// <returns></returns>
		public bool ValidarExistenciaSubcentrosCostos(string subcentro_costo)
		{
			if (string.IsNullOrEmpty(subcentro_costo))
				throw new ApplicationException("No se encontró el Subcentros de Costos.");

			var subcentrocosto_validado = Consultar(subcentro_costo);

			if (subcentrocosto_validado != null)
				return true;
			else
				throw new ApplicationException("El Subcentros de Costos no existe o no está activo.");
		}

		#endregion

		#endregion

	}
}
