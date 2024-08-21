using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class GestionVistas
	{
		/// <summary>
		/// Script para gestión QryCampos
		/// </summary>
		/// <param name="auth"></param>
		public static void QryCampos(ObjAutenticacion auth)
		{
			string Strsql;
			Cl_Version.EstablecerConfiguracionRegional();

			Strsql = "SELECT  o.name AS Tabla" + Environment.NewLine;
			Strsql += ", c.name AS Campo" + Environment.NewLine;
			Strsql += ", c.status AS Autonum" + Environment.NewLine;
			Strsql += "FROM sys.sysobjects AS o " + Environment.NewLine;
			Strsql += "INNER JOIN sys.syscolumns AS c ON o.id = c.id" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryCampos", Strsql, conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryCdr
		/// </summary>
		/// <param name="auth"></param>
		public static void QryCdr(ObjAutenticacion auth)
		{
			string Strsql;
			Cl_Version.EstablecerConfiguracionRegional();

			Strsql = "Select Replace(Substring(left(Cdr.DstChannel,CHARINDEX('-',Cdr.DstChannel,1) ),5,100),'-', '') as canal" + Environment.NewLine;
			// Strsql += ",*" & vbCrLf
			Strsql += ",CallDate" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(Src)) as Src" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(Dst)) as Dst" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(DContext)) as Dcontext" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(DstChannel)) as DstChannel" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(LastApp)) as LastApp" + Environment.NewLine;
			Strsql += ",Duration" + Environment.NewLine;
			Strsql += ",BillSec" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(Disposition)) as Disposition" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(AmaFlags)) as Amaflags" + Environment.NewLine;
			Strsql += ",ltrim(Rtrim(UniqueId)) as UniqueId" + Environment.NewLine;
			Strsql += "From Cdr" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryCdr", Strsql, conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryDetalleDocumentosCosto
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDetalleDocumentosCosto(ObjAutenticacion auth)
		{
			string Strsql;
			Cl_Version.EstablecerConfiguracionRegional();

			Strsql = "select *   from TblDetalleDocumentos" + Environment.NewLine;
			Strsql += "where IntTransaccion <> '0'" + Environment.NewLine;
			Strsql += "or (inttransaccion = '0' and StrSerie in ('0','1'))" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryDetalleDocumentosCosto", Strsql, conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryDetalleDocumentosInv
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDetalleDocumentosInv(ObjAutenticacion auth)
		{
			string Strsql;
			Cl_Version.EstablecerConfiguracionRegional();

			Strsql = "select *  from TblDetalleDocumentos" + Environment.NewLine;
			Strsql += "where IntTransaccion <> '0'" + Environment.NewLine;
			Strsql += "or (inttransaccion = '0' and StrSerie in ('0','2'))" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryDetalleDocumentosInv", Strsql,conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryDocumentos
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDocumentos(ObjAutenticacion auth)
		{
			string Strsql;
			Cl_Version.EstablecerConfiguracionRegional();

			Strsql = "select 1 as Tipo";
			Strsql += ",IntEmpresa" + Environment.NewLine;
			Strsql += ",IntTransaccion" + Environment.NewLine;
			Strsql += ",IntDocumento" + Environment.NewLine;
			Strsql += ",IntAno" + Environment.NewLine;
			Strsql += ",IntPeriodo" + Environment.NewLine;
			Strsql += ",StrTercero" + Environment.NewLine;
			Strsql += ",IntCaja" + Environment.NewLine;
			Strsql += ",DatFecha" + Environment.NewLine;
			Strsql += ",StrUsuarioGra as StrUsuario" + Environment.NewLine;
			Strsql += ",DatFechaGra as DatFechaGra" + Environment.NewLine;
			Strsql += ",IntTotal as IntValor" + Environment.NewLine;
			Strsql += ",IntNeto as IntNeto" + Environment.NewLine;

			Strsql += "from TblDocumentos" + Environment.NewLine;
			Strsql += "union all" + Environment.NewLine;

			Strsql += "Select 2 as Tipo" + Environment.NewLine;
			Strsql += ",TblForPagos.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblForPagos.IntTipoRecibo as IntTransaccion" + Environment.NewLine;
			Strsql += ",TblForPagos.IntRecibo as IntDocumento" + Environment.NewLine;
			Strsql += ",TblDocPagos.IntAno" + Environment.NewLine;
			Strsql += ",TblDocPagos.IntPeriodo" + Environment.NewLine;
			Strsql += ",TblDocPagos.StrTercero" + Environment.NewLine;
			Strsql += ",IntCaja" + Environment.NewLine;
			Strsql += ",TblDocPagos.DatFecha" + Environment.NewLine;
			Strsql += ",StrUsuarioGra as StrUsuario" + Environment.NewLine;
			Strsql += ",DatFechaGra as DatFechaGra" + Environment.NewLine;

			// Strsql += "--,Sum(TblForPagos.IntValor) as IntTotal"
			// Strsql += "--,Sum(CASE TblForPagos.IntNaturaleza When 1 THEN (IntValor)  ELSE 0 END) AS 'Debito'"
			Strsql += ",Sum(CASE TblForPagos.IntNaturaleza When 1 THEN (IntValor)  ELSE (IntValor * -1) END) AS 'IntValor'" + Environment.NewLine;
			Strsql += ",Sum(CASE TblForPagos.IntNaturaleza When 1 THEN (IntValor)  ELSE (IntValor * -1) END) AS 'IntNeto'" + Environment.NewLine;
			Strsql += "from TblForPagos" + Environment.NewLine;
			Strsql += "Inner Join TblDocPagos on  TblForPagos.IntEmpresa = tblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo = tblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = tblDocPagos.IntRecibo" + Environment.NewLine;
			Strsql += "Inner Join TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
			Strsql += "WHERE (TblTransacciones.IntCausacion = 2)" + Environment.NewLine;
			Strsql += "Group by" + Environment.NewLine;
			Strsql += "TblForPagos.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblForPagos.IntTipoRecibo" + Environment.NewLine;
			Strsql += ",TblForPagos.IntRecibo" + Environment.NewLine;
			Strsql += ",TblDocPagos.IntAno" + Environment.NewLine;
			Strsql += ",TblDocPagos.IntPeriodo" + Environment.NewLine;
			Strsql += ",TblDocPagos.StrTercero" + Environment.NewLine;
			Strsql += ",IntCaja" + Environment.NewLine;
			Strsql += ",TblDocPagos.DatFecha" + Environment.NewLine;
			Strsql += ",StrUsuarioGra" + Environment.NewLine;
			Strsql += ",DatFechaGra" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryDocumentos", Strsql, conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryDocumentosTurno
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDocumentosTurno(ObjAutenticacion auth)
		{
			string Strsql;

			int EmpresaActual = 1;
			try
			{
				DataTable dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
				EmpresaActual = System.Convert.ToByte(dt_empresa.Rows[0]["IntIdEmpresa"]);
			}
			catch (Exception) { EmpresaActual = 1; }

			Strsql = "Select IdDetReg";
			Strsql += ",IntIdRegCaja";
			Strsql += ",StrIdUsuario";
			Strsql += ",DatFecha";
			Strsql += ",IntDocumento";
			Strsql += ",IntTipo";
			Strsql += ",IntValor";
			Strsql += ",StrObs" + Environment.NewLine;
			Strsql += "From TblDetalleMovCaja" + Environment.NewLine;

			Strsql += "union all " + Environment.NewLine;
			Strsql += "Select 1";
			Strsql += ",IntTurno ";
			Strsql += ",StrUsuarioGra";
			Strsql += ",DatFecha";
			Strsql += ",'0'";
			Strsql += ",3";
			Strsql += ",Sum(IntTotal)";
			Strsql += ",'0'" + Environment.NewLine;
			Strsql += "From TblDocumentos" + Environment.NewLine;
			Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
			Strsql += "And IntCartera = 0" + Environment.NewLine;
			Strsql += "Group by intturno,StrUsuarioGra" + Environment.NewLine;
			Strsql += ",DatFecha" + Environment.NewLine;

			Strsql += "union all " + Environment.NewLine;
			Strsql += "Select 1";
			Strsql += ",IntTurno ";
			Strsql += ",StrUsuarioGra";
			Strsql += ",DatFecha";
			Strsql += ",'0'";
			Strsql += ",4";
			Strsql += ",Sum(IntValor * TblTransacciones.IntCuadre) ";
			Strsql += ",'0'" + Environment.NewLine;
			Strsql += "From TblForPagos" + Environment.NewLine;
			Strsql += "Inner Join TblDocPagos On TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
			Strsql += "Inner Join TblTransacciones On TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa And  TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
			Strsql += "Where TblForPagos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
			Strsql += "Group by intturno,StrUsuarioGra";
			Strsql += ",DatFecha";

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryDocumentosTurno", Strsql, conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryDocumentosSinDet
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDocumentosSinDet(ObjAutenticacion auth)
		{
			string Strsql;
			string StrCast;
			StrCast = "Cast(IntEmpresa as VarChar)+ '-' + Cast(IntTransaccion as VarChar) + '-' + Cast(IntDocumento as VarChar)" + Environment.NewLine;
			Strsql = "select  * " + Environment.NewLine;
			Strsql += "from tbldocumentos" + Environment.NewLine;
			Strsql += "where " + StrCast + Environment.NewLine;
			Strsql += "not in (Select " + StrCast + Environment.NewLine;
			Strsql += "From TblDetalleDocumentos)" + Environment.NewLine;

			// Strsql = "select  * " & vbCrLf
			// Strsql += "from tbldocumentos" & vbCrLf
			// Strsql += "where IntEmpresa + '-' + IntTransaccion + '-' + IntDocumento" & vbCrLf
			// Strsql += "not in (Select IntEmpresa + '-' + IntTransaccion + '-' + IntDocumento" & vbCrLf
			// Strsql += "From TblDetalleDocumentos)" & vbCrLf

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryDocumentosSinDet", Strsql, conexion_sql);
		}

		/// <summary>
		/// Script para gestión QryDocumentosPago
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDocumentosPago(ObjAutenticacion auth)
		{
			string Strsql;
			Cl_Version.EstablecerConfiguracionRegional();

			Strsql = "Select IntEmpresa" + Environment.NewLine;
			Strsql += ",IntTransaccion" + Environment.NewLine;
			Strsql += ",IntDocumento" + Environment.NewLine;
			Strsql += ",StrDocRef" + Environment.NewLine;
			Strsql += ",IntAno" + Environment.NewLine;
			Strsql += ",IntPeriodo" + Environment.NewLine;
			Strsql += ",IntForPago" + Environment.NewLine;
			Strsql += ",DatFecha" + Environment.NewLine;

			Strsql += ",Sum(IntValor) As IntValor" + Environment.NewLine;
			Strsql += ",Sum(IntPago) As IntPago" + Environment.NewLine;
			Strsql += "From (";

			Strsql += "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
			Strsql += ",'0' as StrDocRef" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;

			Strsql += ",0 as IntForPago" + Environment.NewLine;
			Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntTotal as IntValor" + Environment.NewLine;
			// Strsql += ",0 as IntPago" & vbCrLf
			Strsql += ",(TblDocumentos.IntCambio * -1) as IntPago" + Environment.NewLine;

			Strsql += "From TblDocumentos" + Environment.NewLine;

			Strsql += "Union all" + Environment.NewLine;
			Strsql += "Select TblDocumentosPago.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblDocumentosPago.IntTransaccion" + Environment.NewLine;
			Strsql += ",TblDocumentosPago.IntDocumento" + Environment.NewLine;
			Strsql += ",TblDocumentosPago.StrDocRef" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
			Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
			Strsql += ",TblDocumentosPago.IntForPago" + Environment.NewLine;
			Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
			Strsql += ",0 as IntValor" + Environment.NewLine;
			// Strsql += ",(TblDocumentosPago.IntValor - TblDocumentos.IntCambio) as IntPago" & vbCrLf
			Strsql += ",(TblDocumentosPago.IntValor ) as IntPago" + Environment.NewLine;
			Strsql += "from TblDocumentosPago" + Environment.NewLine;
			Strsql += "left join TblDocumentos on TblDocumentosPago.IntEmpresa = TblDocumentos.intEmpresa and TblDocumentosPago.IntTransaccion = TblDocumentos.intTransaccion And TblDocumentosPago.IntDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
			Strsql += ") Tabla" + Environment.NewLine;
			Strsql += "Group by  IntEmpresa" + Environment.NewLine;
			Strsql += ",IntTransaccion" + Environment.NewLine;
			Strsql += ",IntDocumento" + Environment.NewLine;
			Strsql += ",IntAno" + Environment.NewLine;
			Strsql += ",IntPeriodo" + Environment.NewLine;
			Strsql += ",IntForPago" + Environment.NewLine;
			Strsql += ",DatFecha" + Environment.NewLine;
			Strsql += ",StrDocRef" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
			Cl_FuncionesBD.ActualizaConsulta("QryDocumentosPago", Strsql, conexion_sql);
		}







		/// <summary>
		/// Script para gestión QryDocumentosDetalle
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDocumentosDetalle(ObjAutenticacion auth)
		{
			try
			{
				//Cl_Version.EstablecerConfiguracionRegional();
				string Strsql = "SELECT TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntTransaccion" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
				Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
				Strsql += ",Sum(TblDetalleDocumentos.IntValorCosto) AS IntCosto " + Environment.NewLine;
				Strsql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) AS IntSubTotal " + Environment.NewLine;
				Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto2) AS IntVrImpuesto2 " + Environment.NewLine;
				Strsql += "FROM TblDetalleDocumentos" + Environment.NewLine;
				Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  AND TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " + Environment.NewLine;
				Strsql += "GROUP BY TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntTransaccion" + Environment.NewLine;
				Strsql += ",TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
				Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
				Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
				Cl_FuncionesBD.ActualizaConsulta("QryDocumentosDetalle", Strsql, conexion_sql);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Script para gestión QryAcumulados
		/// </summary>
		/// <param name="auth"></param>
		public static void QryAcumulados(ObjAutenticacion auth)
		{
			try
			{
				string Strsql;
				int j;
				// Dim PstrTabla As String
				// PstrTabla = "QryAcumulados"

				Strsql = "SELECT QryAcu.IntAno" + Environment.NewLine;
				Strsql += ",QryAcu.IntMes" + Environment.NewLine;
				Strsql += ",QryAcu.StrEmpleado" + Environment.NewLine;
				Strsql += ",QryAcu.intContrato" + Environment.NewLine;
				Strsql += ",sum(QryAcu.intHoras) AS IntHoras" + Environment.NewLine;
				// Strsql += ",sum(QryAcu.intHoras) / Max(TblEmpleados.IntHorasDia) AS IntDias" & vbCrLf

				Strsql += @", ROUND (Round(sum(QryAcu.intHoras),0) / (Select top 1 (Case when TblCalendarioNom.IntHoras > 0 then Round(max(TblCalendarioNom.IntHoras),0) else 1 End * max(TblCalendarioNom.IntEvento))/(Case when TblCalendarioNom.IntDias > 0 then TblCalendarioNom.IntDias else 1 End * max(TblCalendarioNom.IntEvento)) - Case when TblCalendarioNom.IntDias = 0 then 1 else 0 End AS IntDias
					from TblCalendarioNom
					inner join QryAcu acu on TblCalendarioNom.IntAno = acu.intano And TblCalendarioNom.IntMes = acu.intmes
					where ( acu.StrEmpleado = QryAcu.StrEmpleado) and acu.intano = QryAcu.IntAno and acu.intmes = QryAcu.IntMes
					GROUP BY TblCalendarioNom.IntDias,TblCalendarioNom.IntHoras,TblCalendarioNom.IntMes, TblCalendarioNom.IntAno having IntDias > 0 order by IntDias desc), 0) AS IntDias" + Environment.NewLine;

				// Strsql += ",sum(QryAcu.intHoras10) / Max(TblEmpleados.IntHorasDia) AS IntDiasPrima" & vbCrLf
				Strsql += @", ROUND (Round(sum(QryAcu.intHoras10),0) / (Select top 1 (Case when TblCalendarioNom.IntHoras > 0 then Round(max(TblCalendarioNom.IntHoras),0) else 1 End * max(TblCalendarioNom.IntEvento))/(Case when TblCalendarioNom.IntDias > 0 then TblCalendarioNom.IntDias else 1 End * max(TblCalendarioNom.IntEvento)) - Case when TblCalendarioNom.IntDias = 0 then 1 else 0 End AS IntDias
					from TblCalendarioNom
					inner join QryAcu acu on TblCalendarioNom.IntAno = acu.intano And TblCalendarioNom.IntMes = acu.intmes
					where ( acu.StrEmpleado = QryAcu.StrEmpleado) and acu.intano = QryAcu.IntAno and acu.intmes = QryAcu.IntMes
					GROUP BY TblCalendarioNom.IntDias,TblCalendarioNom.IntHoras,TblCalendarioNom.IntMes, TblCalendarioNom.IntAno having IntDias > 0 order by IntDias desc), 0) AS IntDiasPrima" + Environment.NewLine;

				for (j = 1; j <= 11; j++)
				{
					switch (j)
					{
						case 4:
							{
								Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor4))* .40  ) > 0 THEN Sum(QryAcu.Intvalor4) +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor4))* .40))  ELSE  Sum(QryAcu.intValor4) end  as Intvalor4  " + Environment.NewLine;
								break;
							}

						case 7:
							{
								Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor7))* .40  ) > 0 THEN Sum(QryAcu.Intvalor7) +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor7))* .40))  ELSE  Sum(QryAcu.intValor7) end  as Intvalor7  " + Environment.NewLine;
								break;
							}

						case 8:
							{
								Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor8))* .40  ) > 0 THEN Sum(QryAcu.Intvalor8) +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor8))* .40))  ELSE  Sum(QryAcu.intValor8) end  as Intvalor8  " + Environment.NewLine;
								break;
							}

						default:
							{
								Strsql += ",Sum(QryAcu.intValor" + j + ") AS IntValor" + j + Environment.NewLine;
								break;
							}
					}
				}

				for (j = 1; j <= 11; j++)
					Strsql += ",Sum(QryAcu.intHoras" + j + ") AS IntHoras" + j + Environment.NewLine;

				Strsql += "FROM TblEmpleados INNER JOIN QryAcu ON TblEmpleados.StrIdEmpleado = QryAcu.StrEmpleado" + Environment.NewLine;
				Strsql += "Where TblEmpleados.IntSalarioIntegral = 0" + Environment.NewLine;
				Strsql += "GROUP BY QryAcu.IntAno, QryAcu.IntMes,QryAcu.StrEmpleado, QryAcu.intContrato" + Environment.NewLine;

				Strsql += "Union All" + Environment.NewLine;
				Strsql += "SELECT QryAcu.IntAno" + Environment.NewLine;
				Strsql += ",QryAcu.IntMes" + Environment.NewLine;
				Strsql += ",QryAcu.StrEmpleado" + Environment.NewLine;
				Strsql += ",QryAcu.intContrato" + Environment.NewLine;
				Strsql += ",Max(QryAcu.intHoras) AS IntHoras" + Environment.NewLine;
				Strsql += ",Max(QryAcu.intHoras) / Max(TblEmpleados.IntHorasDia) AS IntDias" + Environment.NewLine;
				Strsql += ",Max(QryAcu.intHoras10) / Max(TblEmpleados.IntHorasDia) AS IntDiasPrima" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intValor1) AS IntValor1" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor2) AS Intvalor2" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor3) AS Intvalor3" + Environment.NewLine;
				// 'Aplicacion de la ley 1393 de 2010
				Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor4) * .7 )* .40 ) > 0 THEN Sum(QryAcu.Intvalor4) * .7 +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor4) * .7)* .40))  ELSE  Sum(QryAcu.intValor4)* .7 end  as Intvalor4  " + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor5) AS Intvalor5" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor6) AS Intvalor6" + Environment.NewLine;
				// 'Aplicacion de la ley 1393 de 2010
				Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor7) * .7)* .40  ) > 0 THEN Sum(QryAcu.Intvalor7) * .7 +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor7)* .7)* .40))  ELSE  Sum(QryAcu.intValor7)* .7 end  as Intvalor7  " + Environment.NewLine;
				Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor8) * .7)* .40  ) > 0 THEN Sum(QryAcu.Intvalor8) * .7 +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor8)* .7)* .40))  ELSE  Sum(QryAcu.intValor8)* .7 end  as Intvalor8 " + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor9) * .7 AS Intvalor9" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor10) * .7 AS Intvalor10" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intvalor11)  AS Intvalor11" + Environment.NewLine;

				Strsql += ",Sum(QryAcu.intHoras1) AS IntHoras1" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras2) AS IntHoras2" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras3) AS IntHoras3" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras4) AS IntHoras4" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras5) AS IntHoras5" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras6) AS IntHoras6" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras7) AS IntHoras7" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras8) AS IntHoras8" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras9) AS IntHoras9" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras10) AS IntHoras10" + Environment.NewLine;
				Strsql += ",Sum(QryAcu.intHoras11) AS IntHoras11" + Environment.NewLine;

				Strsql += "FROM TblEmpleados INNER JOIN QryAcu ON TblEmpleados.StrIdEmpleado = QryAcu.StrEmpleado" + Environment.NewLine;
				Strsql += "Where TblEmpleados.IntSalarioIntegral = 1" + Environment.NewLine;
				Strsql += "GROUP BY QryAcu.IntAno, QryAcu.IntMes,QryAcu.StrEmpleado, QryAcu.intContrato" + Environment.NewLine;

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
				Cl_FuncionesBD.ActualizaConsulta("QryAcumulados", Strsql, conexion_sql);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

	}
}
