using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DocumentFormat.OpenXml.Wordprocessing;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades.Enumerables;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Perfiles
{
	public class Ctrl_OpcionesExtrasPorPerfil : BaseObject<TblOpcExtrasXPerfil>
	{
		#region Constructores 

		public Ctrl_OpcionesExtrasPorPerfil(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Insertar
		/// <summary>
		/// Agrega un nuevo registro en TblOpcExtrasXPerfil
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblOpcExtrasXPerfil Insertar(TblOpcExtrasXPerfil objeto)
		{
			TblOpcExtrasXPerfil objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}
		#endregion

		#region Actualizar
		/// <summary>
		/// Actualiza un registro existente en TblOpcExtrasXPerfil
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		/// 
		public TblOpcExtrasXPerfil Actualizar(TblOpcExtrasXPerfil objeto)
		{
			TblOpcExtrasXPerfil objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				//if (objeto.StrDetalle == null)
				//    objeto.StrDetalle = "";

				//Se crea lista de parametros	
				List<SqlParameter> sql_parametros = new List<SqlParameter>()
					{
						new SqlParameter("@IdSeguridad", objeto.IdSeguridad),
						new SqlParameter("@IntEmpresa", objeto.IntEmpresa),
						new SqlParameter("@IntTipo", objeto.IntTipo),
						new SqlParameter("@Perfil", objeto.Perfil),
						new SqlParameter("@StrValor", objeto.StrValor),
						new SqlParameter("@IntValor", objeto.IntValor),
						new SqlParameter("@IntEstadoDoc", objeto.IntEstadoDoc),
						new SqlParameter("@Activado", objeto.Activado),
						new SqlParameter("@Editar", objeto.Editar),
						new SqlParameter("@Ingresar", objeto.Ingresar),
						new SqlParameter("@Eliminar", objeto.Eliminar),
						new SqlParameter("@Anular", objeto.Anular),
						new SqlParameter("@Imprimir", objeto.Imprimir),
						new SqlParameter("@Gestion", objeto.Gestion),
						new SqlParameter("@Seguimiento", objeto.Seguimiento),


					};

				string sql_script = string.Format("UPDATE TblOpcExtrasXPerfil set ")
				+ "IntEmpresa = @IntEmpresa, "
				+ "IntTipo = @IntTipo, "
				+ "Perfil = @Perfil, "
				+ "StrValor = @StrValor, "
				+ "IntValor = @IntValor, "
				+ "IntEstadoDoc = @IntEstadoDoc, "
				+ "Activado = @Activado, "
				+ "Editar = @Editar, "
				+ "Ingresar = @Ingresar, "
				+ "Eliminar = @Eliminar, "
				+ "Anular = @Anular, "
				+ "Imprimir = @Imprimir, "
				+ "Gestion = @Gestion, "
				+ "Seguimiento = @Seguimiento "
				+ "WHERE IdSeguridad = @IdSeguridad";

				var datos = context.Database.ExecuteSqlCommand(sql_script, sql_parametros.ToArray());

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}
		#endregion

		#region Eliminar
		/// <summary>
		/// Elimina un registro en TblOpcExtrasXPerfil
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto_retorno</returns>
		public TblOpcExtrasXPerfil Eliminar(Guid StrIdSeguridad)
		{
			TblOpcExtrasXPerfil objeto_retorno = null;

			try
			{

				objeto_retorno = Consultar(StrIdSeguridad);

				if (objeto_retorno == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto_retorno);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}
		#endregion

		#region Consultar
		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>datos</returns>
		public List<TblOpcExtrasXPerfil> Consultar()
		{
			var datos = (from item in context.TblOpcExtrasXPerfil
						 select item).ToList();

			return datos;
		}


		/// <summary>
		/// Consulta Generica por devexpress de filtros y paginacion
		/// </summary>
		/// <param name="loadOptions"></param>
		/// <returns>resultado</returns>
		public LoadResult Obtener(DataSourceLoadOptions loadOptions)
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
					resultado = DataSourceLoader.Load(context.TblOpcExtrasXPerfil, loadOptions);
					return resultado;
				}
				catch (Exception e)
				{
					throw new ApplicationException(e.Message, e.InnerException);
				}
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
		}

		/// <summary>
		/// Obtiene datos por cÃ³digo
		/// </summary>
		/// <param name="codigo">cÃ³digo</param>
		/// <returns>datos</returns>
		public TblOpcExtrasXPerfil Consultar(Guid codigo)
		{
			if (codigo == null)
				throw new ApplicationException("No se encontrÃ³ el cÃ³digo.");

			var datos = (from item in context.TblOpcExtrasXPerfil
						 where item.IdSeguridad == codigo
						 select item).FirstOrDefault();

			return datos;
		}
		/// <summary>
		/// Obtiene datos 
		/// </summary>
		/// <returns>datos</returns>
		public List<ItemDto> Consultarportipo(string perfil, string tipo)
		{
			var data = consultarInfoxTipo(tipo, perfil);

			return ToCodigoDescripcionList(data);
		}
		#endregion

		/// <summary>
		/// ******* MÉTODO SERVICIOS WEB *******
		/// Obtiene los permisos por perfil con el codigo del usuario
		/// </summary>
		/// <param name="codigo_usuario">codigo_usuario</param>
		/// <param name="codigo_empresa">codigo_empresa</param>
		/// <param name="tipo">codigo_empresa</param>
		/// <returns>Permiso</returns>
		public List<TblOpcExtrasXPerfil> ObtenerPermisosPorPerfilUsuario(string codigo_usuarios, int codigo_empresa, TipoOpcionExtra tipo)
		{
			try
			{
				int valorTipo = (int)tipo;

				var _permisopoperfil = (from permiso in context.TblOpcExtrasXPerfil
										join usuarios_perfil in context.TblUsuariosXPerfil on permiso.Perfil equals usuarios_perfil.Perfil
										where permiso.IntEmpresa == codigo_empresa
										&& usuarios_perfil.Usuario.Equals(codigo_usuarios)
										&& permiso.IntTipo == valorTipo
										select permiso).ToList();

				return _permisopoperfil;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		/// <summary>
		/// ******* MÉTODO SERVICIOS WEB *******
		/// Obtiene los permisos por perfil usuario
		/// </summary>
		/// <param name="codigo_usuarios">codigo_usuarios</param>
		/// <param name="codigo_empresa">codigo_empresa</param>
		/// <param name="tipo">tipo</param>
		/// <returns>Permisos por perfil</returns>
		public List<TransaccionOpcionExtra> ObtenerPermisosPorPerfil(string codigo_usuarios, int codigo_empresa, TipoOpcionExtra tipo)
		{
			try
			{
				int tipoInt = (int)tipo;

				var _permisoporperfil = (from permiso in context.TblOpcExtrasXPerfil
										 join usuarioperfil in context.TblUsuariosXPerfil on permiso.Perfil equals usuarioperfil.Perfil
										 join transaccion in context.TblTransacciones on permiso.StrValor equals transaccion.IntIdTransaccion
										 where permiso.IntEmpresa == codigo_empresa
										 && permiso.IntEmpresa == transaccion.IntEmpresa
										 && usuarioperfil.Usuario.Equals(codigo_usuarios) || codigo_usuarios.Equals("*")
										 && permiso.IntTipo == tipoInt
										 select new { permiso, transaccion }).AsEnumerable()
								  .Select(x => new HGIData.HGIServiciosWeb.TransaccionOpcionExtra
								  {
									  Codigo = x.transaccion.IntIdTransaccion,
									  Descripcion = x.transaccion.StrDescripcion,
									  Estado = x.transaccion.IntEstado,
									  Tipo = x.transaccion.IntCausacion,
									  Consultar = x.permiso.Activado,
									  Editar = x.permiso.Editar,
									  Ingresar = x.permiso.Ingresar,
									  Imprimir = x.permiso.Imprimir,
									  Eliminar = x.permiso.Eliminar,
									  Anular = x.permiso.Anular,
									  Gestion = x.permiso.Gestion,
									  SeguimientoGps = x.permiso.Seguimiento,
									  ConsecutivoAutomatico = Convert.ToBoolean(x.transaccion.IntManConsecutivo)
								  }).ToList();

				foreach (TransaccionOpcionExtra item in _permisoporperfil)
				{
					if (item.Tipo == 1)
						item.TipoNombre = "Documentos";
					else if (item.Tipo == 2)
						item.TipoNombre = "Pagos";
					else
						item.TipoNombre = "Causaciones";
				}

				return _permisoporperfil;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}

		}

		public DataTable consultarInfoxTipo(string tipo, string perfil)
		{
			string sql = string.Empty;

			switch (tipo)
			{
				case "2":
					sql = "SELECT TblTiposTercero.IntIdTipoTercero As Codigo," + Environment.NewLine;
					sql += "TblTiposTercero.StrDescripcion As Descripcion" + Environment.NewLine;
					sql += "FROM TblTiposTercero" + Environment.NewLine;
					break;
				case "3":
					sql = "SELECT TblBodegas.IntIdBodega As Codigo," + Environment.NewLine;
					sql += "TblBodegas.StrBodega As Descripcion" + Environment.NewLine;
					sql += "FROM TblBodegas" + Environment.NewLine;
					break;

				case "4":
				case "5":
					sql = "SELECT StridLinea As Codigo," + Environment.NewLine;
					sql += "StrDescripcion As Descripcion" + Environment.NewLine;
					sql += "FROM TblLineas" + Environment.NewLine;
					break;
				case "6":
					sql = "SELECT StrIdConceptoPago As Codigo," + Environment.NewLine;
					sql += "StrDescripcion As Descripcion" + Environment.NewLine;
					sql += "FROM TblConceptosPago" + Environment.NewLine;
					break;
				case "12":
					sql = "SELECT StrIdSucursal As Codigo," + Environment.NewLine;
					sql += "StrDescripcion As Descripcion" + Environment.NewLine;
					sql += "FROM TblSucursales" + Environment.NewLine;
					sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
					break;
				case "13":
					sql = "SELECT StrIdCCosto As Codigo," + Environment.NewLine;
					sql += "StrDescripcion As Descripcion" + Environment.NewLine;
					sql += "FROM TblCCosto" + Environment.NewLine;
					sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
					break;
				case "14":
					sql = "SELECT StrIdSubCCosto As Codigo," + Environment.NewLine;
					sql += "StrDescripcion As Descripcion" + Environment.NewLine;
					sql += "FROM TblSubCCosto" + Environment.NewLine;
					sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
					break;

				default:
					break;
			}

			DataTable dt = new DataTable();
			var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
			dt = CMD.SelectSqlDataSet(sql, "TB1").Tables["TB1"];
			return dt;
		}
		public List<ItemDto> consultarPermisos(string tipo, string usuario)
		{
			Cl_FuncionesBDErp _objErp = new Cl_FuncionesBDErp(autenticacion);
			string sql = string.Empty;
			string perfiles = string.Empty;

			DataTable dtPermisos = _objErp.PerfilesxUsuarios(usuario);

			var sb = new StringBuilder(perfiles);

			foreach (DataRow row in dtPermisos.Rows)
			{
				var valor = Convert.ToString(row["Perfil"])?.Trim(); 
				if (string.IsNullOrEmpty(valor)) continue;

				if (sb.Length > 0) sb.Append(",");
				sb.Append(valor);
			}

			perfiles = sb.ToString();

			sql = "SELECT strvalor As Codigo," + Environment.NewLine;
			sql += "'' As Descripcion" + Environment.NewLine;
			sql += "FROM TblOpcExtrasXPerfil" + Environment.NewLine;
			sql += "WHERE Perfil In (" + perfiles + ")" + Environment.NewLine;
			sql += "AND IntTipo = " + tipo + Environment.NewLine;
			sql += "UNION " + Environment.NewLine;
			sql += "SELECT strvalor As Codigo, " + Environment.NewLine;
			sql += "'' As Descripcion" + Environment.NewLine;
			sql += "FROM TblOpcExtrasXUsuario" + Environment.NewLine;
			sql += "WHERE Usuario = '" + usuario + "'" + Environment.NewLine;
			sql += "AND IntTipo = " + tipo + Environment.NewLine;

			DataTable dt = new DataTable();
			var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
			dt = CMD.SelectSqlDataSet(sql, "TB1").Tables["TB1"];

			var listaPermisos = ToCodigoDescripcionList(dt);

			return listaPermisos;
		}
		public class ItemDto
		{
			public string Opcion { get; set; }
			public string Descripcion { get; set; }
		}

		public static List<ItemDto> ToCodigoDescripcionList(DataTable dt)
		{
			var lista = new List<ItemDto>(dt?.Rows.Count ?? 0);
			if (dt == null) return lista;

			bool okCod = dt.Columns.Contains("Codigo");
			bool okDes = dt.Columns.Contains("Descripcion");

			foreach (DataRow r in dt.Rows)
			{
				lista.Add(new ItemDto
				{
					Opcion = okCod && r["Codigo"] != DBNull.Value ? r["Codigo"].ToString() : null,
					Descripcion = okDes && r["Descripcion"] != DBNull.Value ? r["Descripcion"].ToString() : null
				});
			}
			return lista;
		}


	}
}
