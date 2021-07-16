using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.ControllerAcess
{
	public class Conexion_Dat
	{
		public class DatosCompania
		{
			public string StrIdCompania { get; set; }
			public string StrCompania { get; set; }
			public string StrNit { get; set; }
			public int IntCodLicencia { get; set; }
			public string StrServidor { get; set; }
			public string StrBaseDatos { get; set; }
		}

		public class DatosPrograma
		{
			public string StrIdCompania { get; set; }
			public int IntIdPrograma { get; set; }
			public int IdAplicacion { get; set; }
			public int IdEdicion { get; set; }
			public int IntNroEstaciones { get; set; }
			public int IntNroConexiones { get; set; }
			public string StrSerialAplicacion { get; set; }
			public int intNroCompanias { get; set; }
			public int intNroEmpresas { get; set; }
			public string StrValidacionCrm { get; set; }
			public string StrUltVerificacionCrm { get; set; }
			public bool VerificacionValida { get; set; }
			public bool ProgramaExiste { get; set; }
		}

		public static string Llave_Encripcion = Properties.Settings.Default.HGI_LlaveEncripcion;
		private static readonly string NombreBD = Properties.Settings.Default.HGI_DatNombreArchivo;
		private static readonly string ClaveBD = Properties.Settings.Default.HGI_DatClave;

		public string RutaDat { get; set; }
		public string Conexion { get; set; }


		/// <summary>
		/// Constructor
		/// </summary>
		public Conexion_Dat(string param)
		{
		}

		public Conexion_Dat()
		{
			this.RutaDat = Cl_ParametrosXml.GetRutaDat() + NombreBD;

			if (File.Exists(this.RutaDat))
				this.Conexion = Cl_Seguridad.Encriptar(string.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Jet OLEDB:System Database=system.mdw;Jet OLEDB:Database Password={1};", RutaDat, ClaveBD), Llave_Encripcion);
			else
				throw new ApplicationException("Error al obtener el campo : " + RutaDat + " en parametros.xml");
		}

		#region Conexion

		/// <summary>
		/// Obtiene los parámetros de conexión SQL para la base de datos HGInet
		/// </summary>
		/// <param name="codigo_compania">código de la compañía que desea consultar</param>
		/// <param name="id_aplicativo">código del aplicativo que está consultando</param>
		/// <param name="id_edicion">id de la edición que está consultando</param>
		/// <param name="usuario">usuario para la conexión</param>
		/// <returns type="string">conexión SQL</returns>
		public List<DatosCompania> ConsultarCompaniasDat(string codigo_compania)
		{
			List<DatosCompania> lista_cias = new List<DatosCompania>();

			try
			{
				string connection = Cl_Seguridad.Desencriptar(this.Conexion, Llave_Encripcion);

				string sql_select = "SELECT * FROM TblCompanias";

				if (!string.IsNullOrWhiteSpace(codigo_compania))
					sql_select = string.Format("{0} WHERE StrIdCompania=\"{1}\"", sql_select, codigo_compania);

				using (OleDbConnection conn = new OleDbConnection(connection))
				{
					conn.Open();

					OleDbCommand Cmd = new OleDbCommand(sql_select, conn);
					OleDbDataReader reader = Cmd.ExecuteReader();
					if (reader.HasRows)
					{
						while (reader.Read())
						{
							DatosCompania item = new DatosCompania();

							item.StrIdCompania = reader.GetString(reader.GetOrdinal("StrIdCompania")).ToString();
							item.StrCompania = reader.GetString(reader.GetOrdinal("StrCompania")).ToString();
							item.StrNit = reader.GetString(reader.GetOrdinal("StrNit")).ToString();
							item.StrServidor = reader.GetString(reader.GetOrdinal("StrServidor")).ToString();
							item.StrBaseDatos = reader.GetString(reader.GetOrdinal("StrBaseDatos")).ToString();
							try
							{
								item.IntCodLicencia = Convert.ToInt32(reader.GetInt32(reader.GetOrdinal("StrBaseDatos")).ToString());
							}
							catch (Exception)
							{
								item.IntCodLicencia = 1;
							}

							lista_cias.Add(item);
						}
					}

					reader.Close();
					conn.Close();
				}

				if (!lista_cias.Any())
					throw new ApplicationException(string.Format("La compañía {0} no se encuentra registrada.", codigo_compania));

				return lista_cias.OrderBy(x => x.StrIdCompania).ToList();
			}
			catch (Exception exception)
			{
				string mensaje = string.Format("Error al obtener las compañías en el archivo {0} - {1}", NombreBD, exception.Message);
				Cl_RegistroLog.EscribirLog(new Exception(mensaje), MensajeCategoria.Dat, MensajeTipo.Error, MensajeAccion.consulta);
				throw new ApplicationException(mensaje, exception.InnerException);
			}
		}

		public DatosPrograma ValidarRegistroPrograma(string codigo_compania, string codigo_aplicativo, string identificacion_empresa)
		{
			List<DatosCompania> lista_cias = new List<DatosCompania>();

			try
			{
				DatosPrograma respuesta = new DatosPrograma();
				//True: validación vigente - false: validación no vigente.
				respuesta.VerificacionValida = false;
				respuesta.ProgramaExiste = false;

				string connection = Cl_Seguridad.Desencriptar(this.Conexion, Llave_Encripcion);

				string sql_select = "SELECT * FROM TblProgramas WHERE IntIdPrograma=" + string.Format("{0}{1}", codigo_compania, codigo_aplicativo);
				string llave_maestra = string.Format("{0}#{1}", Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(codigo_aplicativo)).Replace(" ", ""), identificacion_empresa);

				using (OleDbConnection conn = new OleDbConnection(connection))
				{
					conn.Open();

					OleDbCommand Cmd = new OleDbCommand(sql_select, conn);
					OleDbDataReader reader = Cmd.ExecuteReader();
					if (reader.HasRows)
					{
						while (reader.Read())
						{
							respuesta.ProgramaExiste = true;
							respuesta.StrIdCompania = reader.GetString(reader.GetOrdinal("StrIdCompania")).ToString();
							respuesta.IntIdPrograma = reader.GetInt32(reader.GetOrdinal("IntIdPrograma"));
							respuesta.IdAplicacion = reader.GetByte(reader.GetOrdinal("IdAplicacion"));
							respuesta.IdEdicion = reader.GetByte(reader.GetOrdinal("IdEdicion"));
							respuesta.IntNroEstaciones = reader.GetInt32(reader.GetOrdinal("IntNroEstaciones"));
							respuesta.IntNroConexiones = reader.GetInt32(reader.GetOrdinal("IntNroConexiones"));
							respuesta.StrSerialAplicacion = reader.GetString(reader.GetOrdinal("StrSerialAplicacion")).ToString();
							respuesta.intNroCompanias = reader.GetInt32(reader.GetOrdinal("intNroCompanias"));
							respuesta.intNroEmpresas = reader.GetInt32(reader.GetOrdinal("intNroEmpresas"));

							try
							{
								respuesta.StrValidacionCrm = reader.GetString(reader.GetOrdinal("StrValidacionCrm")).ToString();
								respuesta.StrUltVerificacionCrm = reader.GetString(reader.GetOrdinal("StrUltVerificacionCrm")).ToString();

								DateTime fecha_vigencia_validacion;
								if (!DateTime.TryParse(Cl_Seguridad.Desencriptar(respuesta.StrValidacionCrm, llave_maestra), out fecha_vigencia_validacion))
								{
									respuesta.VerificacionValida = false;
								}
								else
								{
									if (fecha_vigencia_validacion < Cl_Fecha.GetFecha())
										respuesta.VerificacionValida = false;
									else
										respuesta.VerificacionValida = true;
								}
							}
							catch (Exception)
							{
								respuesta.VerificacionValida = false;
							}

							
							return respuesta;
						}
					}

					reader.Close();
					conn.Close();
				}

				return respuesta;
			}
			catch (Exception exception)
			{
				string mensaje = string.Format("Error al obtener el registro del producto en el archivo {0} - {1}", NombreBD, exception.Message);
				Cl_RegistroLog.EscribirLog(new Exception(mensaje), MensajeCategoria.Dat, MensajeTipo.Error, MensajeAccion.consulta);
				throw new ApplicationException(mensaje, exception.InnerException);
			}
		}


		#endregion

		#region Insert

		public void InsertRowAccess(RespuestaLicenciamiento datos_licencia, string codigo_cia)
		{
			try
			{
				string llave_maestra = string.Format("{0}#{1}", Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(datos_licencia.CodigoAplicativo)).Replace(" ", ""), datos_licencia.IdentificacionEmpresa);

				String connection = Cl_Seguridad.Desencriptar(this.Conexion, Llave_Encripcion);
				OleDbConnection conn = new OleDbConnection(connection);
				conn.Open();

				string sql_insert = "INSERT INTO TblProgramas VALUES ( @StrIdCompania, @IntIdPrograma , @IdAplicacion, @IdEdicion, @IntNroEstaciones, @IntNroConexiones, @StrSerialAplicacion, @intNroCompanias, @intNroEmpresas, @StrValidacionCrm, @StrUltVerificacionCrm)";
				OleDbCommand Cmd = new OleDbCommand(sql_insert, conn);

				string fecha_validacion = Cl_Seguridad.Encriptar(Cl_Fecha.GetFecha().AddDays(-1).Date.ToString(Cl_Fecha.formato_fecha_hginet), llave_maestra);
				string fecha_proxima_validacion = Cl_Seguridad.Encriptar(datos_licencia.DatosAdicionales.FechaProximaValidacion.AddDays(-1).Date.ToString(Cl_Fecha.formato_fecha_hginet), llave_maestra);

				Cmd.Parameters.AddWithValue("@StrIdCompania", codigo_cia);
				Cmd.Parameters.AddWithValue("@IntIdPrograma", string.Format("{0}{1}", codigo_cia, datos_licencia.CodigoAplicativo));
				Cmd.Parameters.AddWithValue("@IdAplicacion", datos_licencia.CodigoAplicativo);
				Cmd.Parameters.AddWithValue("@IdEdicion", datos_licencia.EdicionAplicativo);
				Cmd.Parameters.AddWithValue("@IntNroEstaciones", datos_licencia.DatosAdicionales.NumeroAccesosApp);
				Cmd.Parameters.AddWithValue("@IntNroConexiones", datos_licencia.DatosAdicionales.NumeroAccesosApp);
				Cmd.Parameters.AddWithValue("@StrSerialAplicacion", datos_licencia.DatosAdicionales.SerialAplicativo);
				Cmd.Parameters.AddWithValue("@intNroCompanias", datos_licencia.DatosAdicionales.NumeroCompaniasApp);
				Cmd.Parameters.AddWithValue("@intNroEmpresas", datos_licencia.DatosAdicionales.NumeroEmpresasApp);
				Cmd.Parameters.AddWithValue("@StrValidacionCrm", fecha_proxima_validacion);
				Cmd.Parameters.AddWithValue("@StrUltVerificacionCrm", fecha_validacion);
				Cmd.ExecuteNonQuery();

			}
			catch (Exception exception)
			{
				string mensaje = string.Format("Error al insertar el registro del producto en el archivo {0} - {1}", NombreBD, exception.Message);
				Cl_RegistroLog.EscribirLog(new Exception(mensaje), MensajeCategoria.Dat, MensajeTipo.Error, MensajeAccion.creacion);
				throw new ApplicationException(mensaje, exception.InnerException);
			}
		}

		#endregion

		#region Update

		public void UpdateValidacion(RespuestaLicenciamiento datos_licencia, string codigo_cia) {
			try
			{
				string llave_maestra = string.Format("{0}#{1}", Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(datos_licencia.CodigoAplicativo)).Replace(" ", ""), datos_licencia.IdentificacionEmpresa);

				String connection = Cl_Seguridad.Desencriptar(this.Conexion, Llave_Encripcion);
				OleDbConnection conn = new OleDbConnection(connection);
				conn.Open();

				string sql_update = "UPDATE TblProgramas SET StrValidacionCrm = @StrValidacionCrm, StrUltVerificacionCrm = @StrUltVerificacionCrm WHERE IntIdPrograma = @IntIdPrograma";

				OleDbCommand Cmd = new OleDbCommand(sql_update, conn);

				string fecha_validacion = Cl_Seguridad.Encriptar(Cl_Fecha.GetFecha().AddDays(-1).Date.ToString(Cl_Fecha.formato_fecha_hginet), llave_maestra);
				string fecha_proxima_validacion = Cl_Seguridad.Encriptar(datos_licencia.DatosAdicionales.FechaProximaValidacion.AddDays(-1).Date.ToString(Cl_Fecha.formato_fecha_hginet), llave_maestra);

				Cmd.Parameters.AddWithValue("@IntIdPrograma", string.Format("{0}{1}", codigo_cia, datos_licencia.CodigoAplicativo));
				Cmd.Parameters.AddWithValue("@StrValidacionCrm", fecha_proxima_validacion);
				Cmd.Parameters.AddWithValue("@StrUltVerificacionCrm", fecha_validacion);

				Cmd.ExecuteNonQuery();
			}
			catch (Exception exception)
			{
				string mensaje = string.Format("Error al insertar el registro del producto en el archivo {0} - {1}", NombreBD, exception.Message);
				Cl_RegistroLog.EscribirLog(new Exception(mensaje), MensajeCategoria.Dat, MensajeTipo.Error, MensajeAccion.creacion);
				throw new ApplicationException(mensaje, exception.InnerException);
			}
		}

		#endregion

		#region Delete
		public bool DeleteRowAccess(int id_aplicativo)
		{
			try
			{
				String connection = Cl_Seguridad.Desencriptar(this.Conexion, Llave_Encripcion);

				string sql_delete = "DELETE FROM TblProgramas WHERE IdAplicacion=" + id_aplicativo;

				using (OleDbConnection conn = new OleDbConnection(connection))
				{
					conn.Open();

					OleDbCommand Cmd = new OleDbCommand(sql_delete, conn);
					OleDbDataReader reader = Cmd.ExecuteReader();
				}

				return true;
			}
			catch (Exception exception)
			{
				throw;
			}
		}
		#endregion

	}
}
