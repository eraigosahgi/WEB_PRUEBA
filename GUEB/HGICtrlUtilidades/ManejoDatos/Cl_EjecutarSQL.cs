using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades.ManejoDatos
{
	public class Cl_EjecutarSQL
	{
		/// <summary>
		/// String de conexión gneral
		/// </summary>
		public string StringConnSQL;

		/// <summary>
		/// Objeto de conexion general de la aplicación
		/// </summary>
		public SqlConnection objconexionSQL;
		public SqlCommand commandoSQL;

		public Cl_EjecutarSQL() { }

		/// <summary>
		/// Constructor general de la clase
		/// </summary>
		public Cl_EjecutarSQL(string conexion_sql)
		{
			objconexionSQL = new SqlConnection();
			StringConnSQL = conexion_sql;
			objconexionSQL.ConnectionString = StringConnSQL;
		}


		public bool AbrirConexionSQL(bool PMensaje)
		{
			try
			{
				CerrarConexionSQL();

				objconexionSQL.Open();
				commandoSQL = new SqlCommand();
				commandoSQL.Connection = objconexionSQL;
				commandoSQL.CommandTimeout = 0;
				commandoSQL.CommandText = "SET dateformat ymd SET LANGUAGE spanish";
				commandoSQL.ExecuteNonQuery();

				return true;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex);
			}
		}


		public bool CerrarConexionSQL()
		{
			try
			{
				if (this.objconexionSQL.State.Equals(ConnectionState.Open))
				{
					objconexionSQL.Close();
					//Cl_VariablesGlobales.NroConexionesCerradas += 1;
				}

				return true;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex);
			}
		}


		public string EjecutarSql(string Psql, bool PMensaje = false, int PCodError = 0)
		{
			try
			{
				AbrirConexionSQL(true);
				commandoSQL.Connection = objconexionSQL;
				commandoSQL.CommandTimeout = 0;
				commandoSQL.CommandText = Psql;
				commandoSQL.ExecuteNonQuery();
				CerrarConexionSQL();
			}
			catch (Exception ex)
			{
				objconexionSQL.Close();
				throw new ApplicationException(ex.Message, ex);
			}
			return "OK";
		}


		public static string StringConeccionSQL(string ServidorSQL, string BaseDatosSql, int ModoAut, string UsrSql, string PwdSql, int IdAplicativo, string Usuario)
		{
			string strcon = "";
			try
			{
				strcon += "Data Source=";
				strcon += ServidorSQL;
				strcon += ";Initial Catalog=";
				strcon += BaseDatosSql;

				// Modo de autenticacion windows
				if (ModoAut == 0)
					strcon += ";Integrated Security=SSPI";
				else
				{
					strcon += ";User Id=" + UsrSql;
					strcon += ";Password=" + PwdSql;
				}
				// Nombre de la aplicacion que invoca el 
				strcon += ";App=" + Cl_Version.ObtenerNombreAplicacionBaseDatos(IdAplicativo) + "-" + Usuario;

				return strcon;
			}
			catch (Exception ex)
			{
				return strcon;
			}
		}


	}
}
