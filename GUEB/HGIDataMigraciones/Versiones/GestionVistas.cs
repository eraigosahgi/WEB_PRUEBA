using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
	public class GestionVistas
	{
		/// <summary>
		/// Script para gestión QryDocumentosDetalle
		/// </summary>
		/// <param name="auth"></param>
		public static void QryDocumentosDetalle(ObjAutenticacion auth)
		{
			try
			{
				//Cl_Versiones.EstablecerConfiguracionRegional()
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
	}
}
