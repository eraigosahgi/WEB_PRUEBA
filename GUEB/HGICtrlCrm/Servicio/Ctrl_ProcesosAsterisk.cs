using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Servicio
{
	public class Ctrl_ProcesosAsterisk : BaseObject<TblTerceros>
	{
		#region Constructores    
		public Ctrl_ProcesosAsterisk(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultas

		/// <summary>
		/// Valida si un Tercero Existe
		/// </summary>
		/// <param name="tercero">Identificación del tercero</param>
		/// SELECT Count(*) from tblterceros WHERE stridtercero = '${ARG1}' and len(stridtercero) > 3
		/// <returns></returns>
		public bool ValidaTercero(string tercero)
		{
			try
			{
				var datos = (from item in context.TblTerceros
							 where item.StrIdTercero.Equals(tercero)
							 && item.StrIdTercero.Length > 3
							 select item).FirstOrDefault();

				return (datos != null) ? true : false;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Valida si un tercero tiene contrato activo para una aplicación
		/// </summary>
		/// <param name="tercero">Identificación del tercero</param>
		/// <param name="referencia">código de referencia (aplicativo)</param>
		/// <param name="fecha"></param>
		/// select StrReferencia from tblreferenciasTercero where strTercero = '${ARG1}' And strReferencia = '${ARG2}' And DatFechaI <= '${ARG3}' And DatFechaF >= '${ARG3}'
		/// <returns></returns>
		public string ValidaContrato(string tercero, string referencia, DateTime fecha)
		{
			try
			{
				var datos = (from item in context.TblReferenciasTercero
							 where item.StrTercero.Equals(tercero)
							 && item.StrReferencia.Equals(referencia)
							 && (item.DatFechaI <= fecha && item.DatFechaF >= fecha)
							 select item).FirstOrDefault();

				return (datos != null) ? datos.StrReferencia : string.Empty;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Cantidad de contratos vigentes de un tercero
		/// </summary>
		/// <param name="tercero">Identificación del tercero</param>
		/// <param name="fecha"></param>
		/// select Count(*) from tblreferenciasTercero where strTercero = '${ARG1}'  And DatFechaI <= '${ARG2}' And DatFechaF >= '${ARG2}'
		/// <returns></returns>
		public int ContratosVigentesTercero(string tercero, DateTime fecha)
		{
			try
			{
				//DateTime fecha_1 = DateTime.ParseExact(fecha, "yyyyMMdd", null);

				var datos = (from item in context.TblReferenciasTercero
							 where item.StrTercero.Equals(tercero)
							 && (item.DatFechaI <= fecha && item.DatFechaF >= fecha)
							 select item).Count();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Consulta el ultimo Número de Caso
		/// </summary>
		/// <param name="tercero"></param>
		/// <param name="fecha"></param>
		/// select Top 1 intidevento from tbleventos  order by intidevento desc
		/// <returns></returns>
		public int ConsultaCaso()
		{
			try
			{
				var datos = (from item in context.TblEventos
							 orderby item.IntIdEvento descending
							 select item).FirstOrDefault().IntIdEvento;

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los minutos consumidos por una linea
		/// </summary>
		/// <param name="calldate"></param>
		/// <param name="dstchannel"></param>
		/// SELECT sum(minutos) from Cdr WHERE calldate >= ('${ARG1}')  And dcontext = 'salientes' and LEFT(dstchannel,12) = '${ARG2}'
		/// <returns></returns>
		public int ConsumoMinutosLinea(DateTime calldate, string dstchannel)
		{
			try
			{
				var datos = (from item in context.cdr
							 where item.calldate >= calldate
							 && item.dcontext.Equals("salientes")
							 && item.dstchannel.StartsWith(dstchannel)
							 select item).ToList().Sum(x => x.minutos);

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene la fecha de Corte de un Canal
		/// </summary>
		/// <param name="fecha1"></param>
		/// <param name="fecha2"></param>
		/// select CONVERT(varchar, DATEADD(MONTH, ${ARG1}, convert(Nvarchar, '${ARG2}',112)),112) as Fecha
		/// <returns></returns>
		public DateTime FechaCorte(int diferencia, DateTime fecha)
		{
			try
			{
				string script = "SELECT CONVERT(varchar, DATEADD(MONTH, " + diferencia + ", CONVERT(Nvarchar, '" + fecha.ToString(Cl_Fecha.formato_fecha_hginet) + "',112)),112) as Fecha";
				Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, this.autenticacion.App_Codigo, this.autenticacion.App_Usuario);

				DataTable datos_dt = new DataTable();
				datos_dt = Cmd.SelectSqlDataSet(script, "TB1").Tables[0];

				string respuesta = DateTime.ParseExact(datos_dt.Rows[0]["Fecha"].ToString(), "yyyyMMdd", null).ToString("yyyy-MM-dd");

				return Convert.ToDateTime(respuesta);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Valida si un tercero tiene Cartera vencida
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="edad_documento"></param>
		/// SELECT COUNT(intsaldof) from QryCarteraTercero WHERE intano = year('${ARG1}') and intperiodo = month('${ARG1}') and  strtercero = '${ARG2}' and intedaddoc > ${ARG3} and intsaldof > 0
		/// <returns></returns>
		public int ValidaCarteraVencida(DateTime fecha, string tercero, int edad_documento)
		{
			try
			{
				int anyo = fecha.Year;
				int periodo = fecha.Month;

				var datos = (from item in context.QryCarteraTercero
							 where item.IntAno == anyo
							 && item.IntPeriodo == periodo
							 && item.StrTercero.Equals(tercero)
							 && item.IntEdadDoc > edad_documento
							 && item.IntSaldoF > 0
							 select item.IntSaldoF).Count();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los dias de la cartera Vencida
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="edad_documento"></param>
		/// SELECT intedaddoc from QryCarteraTercero WHERE intano = year('${ARG1}') and intperiodo = month('${ARG1}') and  strtercero = '${ARG2}' and intedaddoc >  ${ARG3}
		/// <returns></returns>
		public int DiasCarteraVencida(DateTime fecha, string tercero, int edad_documento)
		{
			try
			{
				int anyo = fecha.Year;
				int periodo = fecha.Month;

				var datos = (from item in context.QryCarteraTercero
							 where item.IntAno == anyo
							 && item.IntPeriodo == periodo
							 && item.StrTercero.Equals(tercero)
							 && item.IntEdadDoc > edad_documento
							 select (item.IntEdadDoc.HasValue) ? item.IntEdadDoc.Value : 0).Sum();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene el Valor de la cartera Vencida
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="edad_documento"></param>
		/// SELECT intsaldof from QryCarteraTercero WHERE intano = year('${ARG1}') and intperiodo = month('${ARG1}') and  strtercero = '${ARG2}' and intedaddoc >  ${ARG3}
		/// <returns></returns>
		public decimal ValorCarteraVencida(DateTime fecha, string tercero, int edad_documento)
		{
			try
			{
				int anyo = fecha.Year;
				int periodo = fecha.Month;

				var datos = (from item in context.QryCarteraTercero
							 where item.IntAno == anyo
							 && item.IntPeriodo == periodo
							 && item.StrTercero.Equals(tercero)
							 && item.IntEdadDoc > edad_documento
							 select (item.IntSaldoF.HasValue) ? item.IntSaldoF.Value : 0).Sum();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los dias de bloqueo de la cartera
		/// </summary>
		/// SELECT IntDiasBloqueoCartera FROM TblEmpresas wHERE INTIDEMPRESA = 1
		/// <returns></returns>
		public int DiasBloqueoCartera()
		{
			try
			{
				var datos = (from item in context.TblEmpresas
							 where item.IntIdEmpresa == 1
							 select item.IntDiasBloqueoCartera).FirstOrDefault();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Obtiene los dias de gracia de la cartera para un tercero
		/// </summary>
		/// <param name="tercero"></param>
		/// SELECT IntDiasGracia FROM Tblterceros where StrIdTercero = '${ARG1}' 
		/// <returns></returns>
		public short DiasGracia(string tercero)
		{
			try
			{
				var datos = (from item in context.TblTerceros
							 where item.StrIdTercero.Equals(tercero)
							 select (item.IntDiasGracia.HasValue) ? item.IntDiasGracia.Value : (short)0).FirstOrDefault();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Valida si un dia es festivo
		/// </summary>
		/// <param name="fecha"></param>
		/// SELECT count(datfecha) from TblFestivos WHERE datfecha = '${ARG1}' 
		/// <returns></returns>
		public int ValidaFestivo(DateTime fecha)
		{
			try
			{
				var datos = (from item in context.TblFestivos
							 where item.DatFecha == fecha.Date
							 select item.DatFecha).Count();

				return datos;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Registro

		/// <summary>
		/// Registra las llamadas que no reciben servicio
		/// </summary>
		/// <param name="fecha"></param>
		/// <param name="tercero">Identificación del tercero</param>
		/// <param name="referencia">código de referencia (aplicativo)</param>
		/// <param name="tipo"></param>
		/// Insert Into TblNoServicio(DatFecha,StrTercero,StrReferencia,IntTipo)  Select '${ARG1}','${ARG2}','${ARG3}',${ARG4}
		/// <returns></returns>
		public string RegistroLlamadasSinServicio(DateTime fecha, string tercero, string referencia, int tipo)
		{
			try
			{
				string script = "INSERT INTO TblNoServicio(DatFecha,StrTercero,StrReferencia,IntTipo) VALUES('" + fecha.ToString(Cl_Fecha.formato_fecha_hora_completa) + "', '" + tercero + "', '" + referencia + "', " + tipo + ")";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, 1, "asterisk");
				string respuesta = Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea un caso para atencion de la llamada
		/// </summary>
		/// <param name="evento"></param>
		/// <param name="fecha"></param>
		/// <param name="tercero"></param>
		/// <param name="referencia"></param>
		/// <param name="tipo_evento"></param>
		/// Insert Into TblEventos(IntIdEvento,IntEmpresa,DatFecha,StrTercero,StrReferencia,StrTipoEventoI,StrTipoEvento,StrRecibio,IntEstado) 
		/// Select '${ARG1}',1,'${ARG2}','${ARG3}','${ARG4}',${ARG5},${ARG5},'asterisk',1
		/// <returns></returns>
		public string RegistroCasoLlamada(int evento, DateTime fecha, string tercero, string referencia, string tipo_evento)
		{
			try
			{
				string script = "INSERT INTO TblEventos(IntIdEvento,IntEmpresa,DatFecha,StrTercero,StrReferencia,StrTipoEventoI,StrTipoEvento,StrRecibio,IntEstado) "
					+ "VALUES(" + evento + ",1 , '" + fecha.ToString(Cl_Fecha.formato_fecha_hora_completa) + "', '" + tercero + "', '" + referencia + "', '" + referencia + "', '" + tipo_evento + "', 'asterisk',1)";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, 1, "asterisk");
				string respuesta = Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Registra el Numero de telefono nuevo de un tercero
		/// </summary>
		/// <param name="tercero"></param>
		/// <param name="telefono"></param>
		/// Insert Into TblTelefonos(StrTercero,StrTelefono)  Select '${ARG1}','${ARG2}'
		/// <returns></returns>
		public string RegistroTelefono(string tercero, string telefono)
		{
			try
			{
				string script = "INSERT INTO TblTelefonos(StrTercero,StrTelefono) VALUES('" + tercero + "', '" + telefono + "')";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, 1, "asterisk");
				string respuesta = Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Crea la llamada del caso
		/// </summary>
		/// <param name="llamada"></param>
		/// <param name="evento"></param>
		/// Insert Into TblEventosLlamada(StrLlamada,IntEvento)  Select '${ARG1}',${ARG2}
		/// <returns></returns>
		public string RegistroLlamada(string llamada, int evento)
		{
			try
			{
				string script = "INSERT INTO TblEventosLlamada(StrLlamada,IntEvento) VALUES('" + llamada + "', " + evento + ")";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, 1, "asterisk");
				string respuesta = Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Actualizaciones

		/// <summary>
		/// Cierra el caso
		/// </summary>
		/// <param name="evento"></param>
		/// <param name="fecha_solucion"></param>
		/// <param name="fecha_cierre"></param>
		/// update TblEventos set intestado = 9, stratendio = 'asterisk', strdiagnostico = '30',datfechasol = '${ARG2}',datfechacerro = '${ARG2}'
		/// where IntIdEvento = '${ARG1}' and intestado = 1  and intnivel = 1  and strtipoEvento = '1'
		/// <returns></returns>
		public string CierreCaso(int evento, DateTime fecha_solucion, DateTime fecha_cierre)
		{
			try
			{
				string script = "UPDATE TblEventos SET IntEstado=9, StrAtendio='asterisk', StrDiagnostico='30', DatFechaSol='" + fecha_solucion.ToString(Cl_Fecha.formato_fecha_hora_completa) + "', DatFechaCerro='" + fecha_cierre.ToString(Cl_Fecha.formato_fecha_hora_completa) + "' "
					+ "WHERE IntIdEvento='" + evento + "' AND IntEstado = 1 AND IntNivel = 1 AND StrTipoEvento = '1'";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, 1, "asterisk");
				string respuesta = Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		/// <summary>
		/// Actualiza los minutos del CDR
		/// </summary>
		/// update cdr set minutos = (billsec / 60) + 1 where dcontext = 'salientes' and billsec > 0 And minutos = 0
		/// <returns></returns>
		public string ActualizaMinutosCdr()
		{
			try
			{
				string script = "UPDATE cdr SET minutos= (billsec / 60) + 1 WHERE dcontext = 'salientes' and billsec > 0 And minutos = 0";

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(this.autenticacion.BD_Servidor, this.autenticacion.BD_Nombre, 1, this.autenticacion.BD_Usuario, this.autenticacion.BD_Clave, 1, "asterisk");
				string respuesta = Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);

				return respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}
		#endregion

	}
}
