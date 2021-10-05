using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_IContable
	{
		private void ImprimirAuxiliar(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			try
			{
				Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
				PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
				PFuente = tblempresa.StrFuenteNombre;

				Cl_Informes Informe = new Cl_Informes(Inf, auth);
				string PstrInforme;
				string PstrCaracteristicas = "";
				//AMTR var Informe = new Cl_Informes(Forma);
				string StrSql = "";
				//AMTR GrupoReporte.ValidaGrupos();
				var VCampos = new Cl_VariablesGlobales.CamposInf[30];

				//VCampos[1].Izquierda = 420;
				//VCampos[1].Ancho = 80;

				Informe.SetAnchoCampo(ref VCampos, 1, 100);

				if (PGrupoReporte.Filtro1)
					Informe.SetAnchoCampo(ref VCampos, 2, 200);
				else
					Informe.SetAnchoCampo(ref VCampos, 2, 300);

				Informe.SetAnchoCampo(ref VCampos, 3, 100);
				Informe.SetAnchoCampo(ref VCampos, 4, 100);
				Informe.SetAnchoCampo(ref VCampos, 5, 100);
				Informe.SetAnchoCampo(ref VCampos, 6, 100);
				Informe.SetAnchoCampo(ref VCampos, 7, 100);

				Informe.SetAnchoCampo(ref VCampos, 11, 30);
				Informe.SetAnchoCampo(ref VCampos, 12, 70);
				Informe.SetAnchoCampo(ref VCampos, 13, 50);
				Informe.SetAnchoCampo(ref VCampos, 14, 50);

				if (PGrupoReporte.Filtro1)
				{
					Informe.SetAnchoCampo(ref VCampos, 15, 100);
					Informe.SetAnchoCampo(ref VCampos, 16, 500);
				}
				else
				{
					Informe.SetAnchoCampo(ref VCampos, 15, 200);
					Informe.SetAnchoCampo(ref VCampos, 16, 400);
				}


				Informe.SetAnchoCampo(ref VCampos, 17, 70);
				Informe.SetAnchoCampo(ref VCampos, 18, 140);
				Informe.SetAnchoCampo(ref VCampos, 19, 70);
				Informe.SetAnchoCampo(ref VCampos, 20, 140);
				Informe.SetAnchoCampo(ref VCampos, 21, 50);
				//Informe.SetAnchoCampo(ref VCampos, 22, 140);
				Informe.SetAnchoCampo(ref VCampos, 22, 50);
				Informe.SetAnchoCampo(ref VCampos, 23, 90);
				Informe.SetAnchoCampo(ref VCampos, 14, 50);


				// AMTR
				nombre_informe = "Auxiliar";

				//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

				StrSql = SqlAuxiliar(PGrupoReporte);
				PstrInforme = PGrupoReporte.Titulo_Informe; //PstrInforme = Forma.Informe.Titulo.Text;

				if (PGrupoReporte.OptIntervalo.Equals("Periodo"))
					PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;
				else if (PGrupoReporte.OptIntervalo.Equals("Rango"))
					PstrCaracteristicas = "Entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet);
				else
					PstrCaracteristicas = "Entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet);

				if (IntExpresado > 1)
					PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

				PstrInforme = PstrInforme.ToUpper();
				PstrCaracteristicas = PstrCaracteristicas.ToUpper();

				//AMTR Informe.CrearInforme(StrSql, PstrInforme);
				Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa); //AMTR

				Array.Resize(ref Informe.ACampos, 0);
				PintAlto = 15;
				PintArr = 82;


				if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento") || PGrupoReporte.GruposReporte.MuestraDetalle("Detalle"))
				{
					Informe.LlenarArr(VCampos[11], "CP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[12], "DOCTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[13], "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[14], "D.REF", "DocRef", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[15], "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}
				else
				{
					Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}

				if (PGrupoReporte.GruposReporte.MuestraDetalle("Detalle"))
				{
					// Informe.Orientacion(True)
					Informe.LlenarArr(VCampos[17], "CUENTA", "Col5", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[18], "DESCRIPCION", "Col6", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[19], "TERCERO", "Col7", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[20], "NOMBRE", "Col8", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[21], "C.COSTO", "Col9", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[22], "SUBC.COSTO", "Col10", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}

				Informe.LlenarArr(VCampos[3], "S.INICIAL", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[4], "DEBITOS", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[5], "CREDITOS", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[6], "S.FINAL", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				if (PGrupoReporte.Filtro1)
					Informe.LlenarArr(VCampos[7], "BASE", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

				Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;
				Informe.StrScript += "Private VSaldoAnt As Double = 0" + Environment.NewLine;
				Informe.StrScript += "Private VSaldoAntW As Double = 0" + Environment.NewLine;
				Informe.StrScript += "Private VDebitos As Double = 0" + Environment.NewLine;
				Informe.StrScript += "Private VCreditos As Double = 0" + Environment.NewLine;
				Informe.StrScript += "Private VSaldo As Double = 0" + Environment.NewLine;


				byte i;
				int j;
				var loopTo = PGrupoReporte.GruposReporte.VUltimo;
				for (j = 1; j <= loopTo; j++)
				{
					i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
					LlenarCamposGrupoAuxiliar(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
				}

				Array.Resize(ref Informe.ACampos, 0);
				PintArr = 10;
				PintAlto = 15;


				Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[3], "SaldoAnt", "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
				Informe.LlenarArr(VCampos[4], "Debitos", "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
				Informe.LlenarArr(VCampos[5], "Creditos", "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
				Informe.LlenarArr(VCampos[6], "Saldo", "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

				Informe.CrearTotal("Total", 5, Informe.ACampos);
				//Informe.MostrarInformeScript();
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public string SqlAuxiliar(CondicionReporte PGruponivel)
		{
			try
			{
				CargarComboLista(PGruponivel.Informe);

				string Strsql;
				string StrSelectMov;
				string StrCondicion;
				string StrCondicionMov;
				string StrCondicionSI;

				QuitaRelaciones();
				SetRelaciones();
				EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

				StrCondicionMov = " Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				StrCondicionSI = "";

				// StrCondicionSF1 = ""
				// StrCondicionSF2 = ""
				if (PGruponivel.OptIntervalo == "Periodo")
				{
					PGruponivel.Fecha_Desde = new DateTime(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, 1);
					PGruponivel.Fecha_Hasta = new DateTime(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, 1).AddMonths(1);
				}

				if (PGruponivel.OptIntervalo == "Periodo1")
				{
					StrCondicionMov += " And IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
					StrCondicionMov += " And IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
				}
				else
				{
					StrCondicionMov += " And cast(left(DatFechaDoc,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + System.Environment.NewLine;
					if (autenticacion.App_Parametros.UsuarioPeriodo <= 12)
						StrCondicionMov += " AND IntPeriodo <= 12" + Environment.NewLine;
					else
					{
						StrCondicionMov += " And IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
						StrCondicionMov += " And IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
					}

					StrCondicionSI = StrCondicionMov;
					StrCondicionMov += "AND StrComprobante <> '0'" + Environment.NewLine;
					if (autenticacion.App_Parametros.UsuarioPeriodo <= 12)
					{
						StrCondicionSI += "AND IntAno = " + PGruponivel.Fecha_Desde.Year + Environment.NewLine;
						StrCondicionSI += "AND IntPeriodo = " + PGruponivel.Fecha_Desde.Month + Environment.NewLine;
					}
					StrCondicionSI += "AND StrComprobante = '0'" + Environment.NewLine;
					StrCondicionSI += "AND IntSaldoAnt <> 0" + Environment.NewLine;
				}
				StrSelectMov = "SELECT  IntEmpresa" + Environment.NewLine;
				StrSelectMov += ",StrComprobante" + Environment.NewLine;
				StrSelectMov += ",IntDocumento" + Environment.NewLine;
				StrSelectMov += ",StrCuenta" + Environment.NewLine;
				StrSelectMov += ",StrTercero" + Environment.NewLine;
				StrSelectMov += ",StrTercero2" + Environment.NewLine;
				StrSelectMov += ",StrSucursal" + Environment.NewLine;
				StrSelectMov += ",StrCCosto" + Environment.NewLine;
				StrSelectMov += ",StrSubCCosto" + Environment.NewLine;
				StrSelectMov += ",StrActivo" + Environment.NewLine;
				StrSelectMov += ",StrDetalle" + Environment.NewLine;
				StrSelectMov += ",IntBase" + Environment.NewLine;
				StrSelectMov += ",IntBase2" + Environment.NewLine;
				StrSelectMov += ",IntValor" + Environment.NewLine;


				Strsql = StrSelectMov + Environment.NewLine;

				if (RelReferencia.BolRelacion == true)
				{
					Strsql += ",DatFecha" + Environment.NewLine;
					Strsql += ",StrReferencia" + Environment.NewLine;
				}
				else
				{
					Strsql += ",DatFechaDoc as DatFecha" + Environment.NewLine;
					Strsql += ",'' as StrReferencia" + Environment.NewLine;
				}
				Strsql += ",0 as IntId" + Environment.NewLine;
				Strsql += ",IntSaldoAnt,0 as IntDebito, 0 as IntCredito, 0 as IntSaldo " + Environment.NewLine;
				// Strsql += "From QryConDetalleDocumentos" & vbCrLf
				if (autenticacion.App_Parametros.UsuarioModoContable == 1)
					Strsql += "From QryConDetalleDocumentosNIIF as QryConDetalleDocumentos" + Environment.NewLine;
				else
					Strsql += "From QryConDetalleDocumentosPCGA as QryConDetalleDocumentos" + Environment.NewLine;
				Strsql += StrCondicionSI + Environment.NewLine;

				Strsql += "Union All" + Environment.NewLine;
				Strsql += StrSelectMov + Environment.NewLine;
				Strsql += ",DatFechaDoc as DatFecha" + Environment.NewLine;
				Strsql += ",StrReferencia" + Environment.NewLine;
				Strsql += ",IntId" + Environment.NewLine;
				Strsql += ",0 as IntSaldoAnt,IntDebito, IntCredito, 0 as IntSaldo " + Environment.NewLine;
				// Strsql += "From QryConDetalleDocumentos" & vbCrLf
				if (autenticacion.App_Parametros.UsuarioModoContable == 1)
					Strsql += "From QryConDetalleDocumentosNIIF as QryConDetalleDocumentos" + Environment.NewLine;
				else
					Strsql += "From QryConDetalleDocumentosPCGA as QryConDetalleDocumentos" + Environment.NewLine;
				Strsql += StrCondicionMov + Environment.NewLine;


				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

				Cl_FuncionesBD.ActualizaConsulta("QryConDetalleDocumentosAux" + autenticacion.App_Usuario, Strsql, conexion_sql);

				StrCondicion = " Where QryConDetalleDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				StrCondicion += GrupoReporte.GetCondicion();
				RelPlanContable.BolRelacion = true;
				PTercero1.BolRelacion = true;

				Strsql = "SELECT QryConDetalleDocumentos.IntEmpresa " + Environment.NewLine;
				Strsql += ",Sum(QryConDetalleDocumentos.IntSaldoAnt) / " + IntExpresado + " AS SaldoAnt " + Environment.NewLine;
				Strsql += ",Sum(QryConDetalleDocumentos.IntDebito) / " + IntExpresado + " AS Debitos " + Environment.NewLine;
				Strsql += ",Sum(QryConDetalleDocumentos.IntCredito) / " + IntExpresado + " AS Creditos " + Environment.NewLine;
				Strsql += ",Min(QryConDetalleDocumentos.DatFecha) AS Fecha " + Environment.NewLine;
				Strsql += ",Sum(QryConDetalleDocumentos.IntSaldoAnt + QryConDetalleDocumentos.IntDebito - QryConDetalleDocumentos.IntCredito) / " + IntExpresado + " AS Saldo " + Environment.NewLine;
				Strsql += ",abs(Sum(QryConDetalleDocumentos.IntBase) / " + IntExpresado + " ) AS Base " + Environment.NewLine;

				Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 1) + Environment.NewLine;

				Strsql += "From QryConDetalleDocumentosAux" + autenticacion.App_Usuario + " As QryConDetalleDocumentos" + Environment.NewLine;

				Strsql += EvaluarRelaciones() + Environment.NewLine;
				Strsql += StrCondicion + Environment.NewLine;
				Strsql += "GROUP BY QryConDetalleDocumentos.IntEmpresa" + Environment.NewLine;
				Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 2) + Environment.NewLine + Environment.NewLine;      // Strsql += ",TblTerceros.StrIdTercero"


				return Strsql;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		private void LlenarCamposGrupoAuxiliar(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			try
			{

				NivelReporte Pnivel = new NivelReporte();
				string StrCampo = "";
				string StrCodigo = "";
				string StrDescripcion = "";
				var pBolNegrilla = default(bool);
				int PBorde = 0;
				var Campo = new string[10];

				Array.Resize(ref Informe.ACampos, 0);
				PintAlto = 15;
				PintArr = 0;


				PGrupoReporte.GruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

				StrCampo = Pnivel.CboNivel.Text;


				if ((Pnivel.CboNivel.Text).Length == 0)
					return;


				PBorde = Pnivel.CboBorde.EditValue;
				PintAlto = Pnivel.TxtAlto.EditValue;
				switch (StrCampo)
				{
					case "Documento":
					case "Detalle":
						{
							Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[13], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", false);
							Informe.LlenarArr(VCampos[14], Campo[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[15], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}

					case "Referencia":
						{
							Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", false);
							break;
						}

					default:
						{
							Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}
				}

				switch (StrCampo)
				{
					case "Documento":
					case "Detalle":
						{
							Informe.LlenarArr(VCampos[6], "Saldo", "Col4" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "SaldoImp" + PintNivel);
							Informe.StrScript += "Private Sub SaldoImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
							Informe.StrScript += "  Try" + Environment.NewLine;
							Informe.StrScript += "    VSaldo = VsaldoAnt + VDebitos - VCreditos" + Environment.NewLine;
							Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "    VSaldo = 0" + Environment.NewLine;
							Informe.StrScript += "  End Try" + Environment.NewLine;
							// Informe.StrScript += "  Sender.text = VSaldo.ToString(""n0"")" & vbCrLf
							Informe.StrScript += "  Sender.Text = VSaldo.ToString(\"" + Cl_VariablesGlobales.FormatoIValor + "\")" + Environment.NewLine;


							Informe.StrScript += "End Sub" + Environment.NewLine;

							Informe.LlenarArr(VCampos[4], "Debitos", "Col2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "DebitosImp" + PintNivel);
							Informe.StrScript += "Private Sub DebitosImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
							Informe.StrScript += "  Try" + Environment.NewLine;
							Informe.StrScript += "    VDebitos = Convert.ToDouble(Sender.text)" + Environment.NewLine;
							Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "    VDebitos = 0" + Environment.NewLine;
							Informe.StrScript += "  End Try" + Environment.NewLine;
							Informe.StrScript += "End Sub" + Environment.NewLine;

							Informe.LlenarArr(VCampos[5], "Creditos", "Col3" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "CreditosImp" + PintNivel);
							Informe.StrScript += "Private Sub CreditosImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
							Informe.StrScript += "  Try" + Environment.NewLine;
							Informe.StrScript += "    VCreditos = Convert.ToDouble(Sender.text)" + Environment.NewLine;
							Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "    VCreditos = 0" + Environment.NewLine;
							Informe.StrScript += "  End Try" + Environment.NewLine;
							Informe.StrScript += "End Sub" + Environment.NewLine;


							Informe.LlenarArr(VCampos[3], "SaldoAnt", "Col1" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "SaldoAntImp" + PintNivel);
							Informe.StrScript += "Private Sub SaldoAntImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
							Informe.StrScript += "  Try" + Environment.NewLine;
							Informe.StrScript += "    Try" + Environment.NewLine;
							Informe.StrScript += "      VSaldoAntW = Convert.ToDouble(Sender.text)" + Environment.NewLine;
							Informe.StrScript += "    Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "      VSaldoAntW = 0" + Environment.NewLine;
							Informe.StrScript += "    End Try" + Environment.NewLine;
							Informe.StrScript += "    If VSaldoAntW = 0 then" + Environment.NewLine;
							Informe.StrScript += "       VSaldoAnt = Vsaldo " + Environment.NewLine;
							Informe.StrScript += "    Else " + Environment.NewLine;
							Informe.StrScript += "       VSaldoAnt = VsaldoAntW " + Environment.NewLine;
							Informe.StrScript += "    End if" + Environment.NewLine;
							// Informe.StrScript += "    Sender.text = VSaldoAnt.ToString(""n0"")" & vbCrLf
							Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "  End Try" + Environment.NewLine;
							Informe.StrScript += "End Sub" + Environment.NewLine;
							break;
						}

					default:
						{

							// Informe.LlenarArr(VCampos(3), "SaldoAnt", "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoValorC, False)
							Informe.LlenarArr(VCampos[3], "SaldoAnt", "Col1" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "SaldoAntGImp" + PintNivel);
							Informe.StrScript += "Private Sub SaldoAntGImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
							Informe.StrScript += "  Try" + Environment.NewLine;
							Informe.StrScript += "    VSaldoAntW = 0" + Environment.NewLine;
							Informe.StrScript += "    VSaldoAnt = 0" + Environment.NewLine;
							Informe.StrScript += "    VDebitos = 0" + Environment.NewLine;
							Informe.StrScript += "    VCreditos = 0" + Environment.NewLine;
							Informe.StrScript += "    VSaldo = 0" + Environment.NewLine;
							Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "  End Try" + Environment.NewLine;
							Informe.StrScript += "End Sub" + Environment.NewLine;


							Informe.LlenarArr(VCampos[4], "Debitos", "Col2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[5], "Creditos", "Col3" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[6], "Saldo", "Col4" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							break;
						}
				}

				if (PGrupoReporte.Filtro1)
					Informe.LlenarArr(VCampos[7], "Base", "Col5" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

				switch (StrCampo)
				{
					case "Detalle":
						{
							Informe.LlenarArr(VCampos[17], Campo[4], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[18], Campo[5], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

							Informe.LlenarArr(VCampos[19], Campo[6], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[20], Campo[7], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[21], Campo[8], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[22], Campo[9], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}
				}

				Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}


		/// <summary>
		/// Crea la lista de Campos (filtros) para el informe Auxiliar.
		/// </summary>
		/// <returns></returns>
		public static List<ObjListaCampos> ListaCamposAuxiliar()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Nivel1", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel2", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel3", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel4", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel5", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel6", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Cuenta", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero2", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Activo", ruta_servicio = "api/ActivosContables/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Detalle", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Comprobante", ruta_servicio = "api/Comprobantes/Consultar" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoAuxiliar()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Nivel1", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel2", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel3", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30", });
				Lista.Add(new ObjListaCampos() { Campo = "Cuenta", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "", Muestra = true, Alto = "15" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

	}
}
