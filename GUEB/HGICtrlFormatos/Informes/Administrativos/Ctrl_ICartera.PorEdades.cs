using DevExpress.XtraReports.UI;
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
	public partial class Ctrl_ICartera
	{
		public void ImprimirCarteraXEdades(string PTercero, int PTipo, ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			try
			{
				Cl_Informes Informe = new Cl_Informes(Inf, auth);
				string PstrInforme;
				string PstrCaracteristicas = "";
				string StrSql = "";

				var VCampos = new Cl_VariablesGlobales.CamposInf[53];

				//AMTR Forma.GrupoReporte.ValidaGrupos();

				Informe.SetAnchoCampo(ref VCampos, 1, 22);
				Informe.SetAnchoCampo(ref VCampos, 2, 70);
				Informe.SetAnchoCampo(ref VCampos, 3, 48);

				if (PGrupoReporte.GruposReporte.MuestraDetalle("DocumentoP"))
				{
					Informe.SetAnchoCampo(ref VCampos, 4, 100);
					Informe.SetAnchoCampo(ref VCampos, 5, 100);
					Informe.SetAnchoCampo(ref VCampos, 6, 20);
					Informe.SetAnchoCampo(ref VCampos, 7, 450);
				}
				else
				{
					Informe.SetAnchoCampo(ref VCampos, 4, 50);
					Informe.SetAnchoCampo(ref VCampos, 5, 30);
					Informe.SetAnchoCampo(ref VCampos, 6, 10);
					Informe.SetAnchoCampo(ref VCampos, 7, 70);
				}

				Informe.SetAnchoCampo(ref VCampos, 12, 70);
				Informe.SetAnchoCampo(ref VCampos, 13, 230);

				VCampos[20].Izquierda = 0;
				VCampos[20].Ancho = 300;

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);

				if (Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col", auth.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
				{
					Informe.SetAnchoCampo(ref VCampos, 21, 60);
					Informe.SetAnchoCampo(ref VCampos, 22, 60);
					Informe.SetAnchoCampo(ref VCampos, 23, 60);
					Informe.SetAnchoCampo(ref VCampos, 24, 60);
					Informe.SetAnchoCampo(ref VCampos, 25, 60);
					Informe.SetAnchoCampo(ref VCampos, 26, 60);
					Informe.SetAnchoCampo(ref VCampos, 27, 60);
				}
				else
				{
					Informe.SetAnchoCampo(ref VCampos, 21, 70);
					Informe.SetAnchoCampo(ref VCampos, 22, 70);
					Informe.SetAnchoCampo(ref VCampos, 23, 70);
					Informe.SetAnchoCampo(ref VCampos, 24, 70);
					Informe.SetAnchoCampo(ref VCampos, 25, 70);
					Informe.SetAnchoCampo(ref VCampos, 26, 70);
					Informe.SetAnchoCampo(ref VCampos, 27, 0);
				}
				Informe.SetAnchoCampo(ref VCampos, 28, 80);

				VCampos[30].Izquierda = 0;
				VCampos[30].Ancho = 0;
				Informe.SetAnchoCampo(ref VCampos, 31, 70);

				// Informe.SetAnchoCampo(VCampos, 32, 140)
				Informe.SetAnchoCampo(ref VCampos, 32, 250);
				Informe.SetAnchoCampo(ref VCampos, 33, 70);
				Informe.SetAnchoCampo(ref VCampos, 34, 100);
				Informe.SetAnchoCampo(ref VCampos, 35, 30);
				Informe.SetAnchoCampo(ref VCampos, 36, 140);
				Informe.SetAnchoCampo(ref VCampos, 37, 30);
				Informe.SetAnchoCampo(ref VCampos, 38, 80);

				VCampos[40].Izquierda = 0;
				VCampos[40].Ancho = 0;
				Informe.SetAnchoCampo(ref VCampos, 41, 800);

				VCampos[50].Izquierda = 0;
				VCampos[50].Ancho = 80;
				Informe.SetAnchoCampo(ref VCampos, 51, 80);
				Informe.SetAnchoCampo(ref VCampos, 52, 640);

				nombre_informe = "Cartera x Edades";

				//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

				StrSql = SqlCarteraXEdades(PTercero, PGrupoReporte);

				// PstrInforme = "Informe de " & Forma.Informe.CboInforme.Text & "   " & Forma.HgiReadioGrupo1.EditValue
				PstrInforme = PGrupoReporte.Titulo_Informe;

				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

				switch (PGrupoReporte.OptIntervalo)
				{
					case "Fecha":
						{
							PstrCaracteristicas += "  Fecha de Corte " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet);
							break;
						}
					case "Rango":
						{
							PstrCaracteristicas += "  Vencimientos entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet);
							break;
						}
				}

				if (IntExpresado > 1)
					PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

				PstrInforme = PstrInforme.ToUpper();
				PstrCaracteristicas = PstrCaracteristicas.ToUpper();

				Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

				Array.Resize(ref Informe.ACampos, 0);
				PintAlto = 15;
				PintArr = 82;

				switch (PTipo)
				{
					case 1:
						{
							LlenarEncabezadoCarteraXEdades1(PGrupoReporte, 0, Informe, VCampos, PFuente, PTamano, PintArr);
							break;
						}
				}

				Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

				Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

				byte i;
				int j;
				var loopTo = PGrupoReporte.GruposReporte.VUltimo;
				for (j = 1; j <= loopTo; j++)
				{
					i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
					switch (PTipo)
					{
						case 1:
							{
								LlenarCamposGrupoCarteraXEdades(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
								break;
							}
						case 2:
							{
								LlenarCamposGrupoExtracto(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
								break;
							}
					}
				}

				Array.Resize(ref Informe.ACampos, 0);
				PintArr = 10;
				PintAlto = 15;
				Informe.LlenarArr(VCampos[12], "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[21], "V1", "V1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "V2", "V2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[23], "V3", "V3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[24], "V4", "V4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[25], "V5", "V5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[26], "V6", "V6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[27], "V7", "V7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[28], "Saldo", "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				switch (PTipo)
				{
					case 1:
						{
							Informe.CrearTotal("Total", 5, Informe.ACampos);
							Inf.ScriptsSource = Informe.StrScript;
							break;
						}
				}

				//AMTR Informe.MostrarInformeScriptOpciones(ref Inf, Pdestino, PMostrardialogo, PTercero, PImpLote, TituloMensajeEmail, CuerpoMensaje, PEnvio, 1, "1");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string SqlCarteraXEdades(string PCodTercero, CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql = string.Empty, StrCondicion = string.Empty;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			// Cl_FuncionesBD.QryCarteraEdad(Forma.FechaCorte.EditValue)
			int Netea = Cl_FuncionesBD.GetEmpresaCampoInteger("IntNetearInforme", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

			switch (PGruponivel.OptIntervalo)
			{
				case "Fecha":
					{
						Cl_FuncionesBD.QryCarteraEdad(PGruponivel.Fecha_Desde, conexion_sql);
						break;
					}
				default:
					{
						Cl_FuncionesBD.QryCarteraEdad(DateTime.Now, conexion_sql);
						break;
					}
			}

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel);

			RelTercero.BolRelacion = true;
			// Se valida si la opcion de ambos esta seleccionada para activar la relacion de transaccion

			if (PGruponivel.RgTipoCartera.Equals("Ambos"))
				RelTransaccion.BolRelacion = true;

			StrCondicion = "Where TblCartera.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			StrCondicion += "And TblCartera.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
			StrCondicion += "And TblCartera.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			//StrCondicion += "And TblCartera.DatFecha <= '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;

			if (PGruponivel.DiasI != 0)
				StrCondicion += "And TblCartera.IntEdadDoc >= " + System.Convert.ToString(PGruponivel.DiasI) + Environment.NewLine;
			if (PGruponivel.DiasF != 0)
				StrCondicion += "And TblCartera.IntEdadDoc <= " + System.Convert.ToString(PGruponivel.DiasF) + Environment.NewLine;

			switch (PGruponivel.OptIntervalo)
			{
				case "Rango":
					{
						StrCondicion += "And TblCartera.DatVencimiento >= '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						StrCondicion += "And TblCartera.DatVencimiento <= '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
				case "Fecha":
					{
						if (PGruponivel.Filtro1)
							StrCondicion += "And TblCartera.DatVencimiento = '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}

			if (PGruponivel.Filtro2 == false)
				StrCondicion += "And TblCartera.IntSaldoF <> 0" + Environment.NewLine;

			if (PGruponivel.Filtro3)
			{
				StrCondicion += "And TblDocumentos.StrTercero in (Select StrTercero from qrycarteratercero" + Environment.NewLine;
				StrCondicion += "Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				StrCondicion += "And IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
				StrCondicion += "And IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
				StrCondicion += "And intSaldoF > intCupo" + Environment.NewLine;
				StrCondicion += ")" + Environment.NewLine;
			}

			if (PCodTercero.Length > 0)
				StrCondicion += "And TblDocumentos.StrTercero = '" + PCodTercero + "'" + Environment.NewLine;

			switch (PGruponivel.PostFechado)
			{
				case "Solo PostF":
					{
						StrCondicion += "And TblCartera.strPrefijo='P'" + Environment.NewLine;
						break;
					}

				case "No Incluye":
					{
						StrCondicion += "And TblCartera.strPrefijo<>'P'" + Environment.NewLine;
						break;
					}
			}
			if (RelDocPago.BolRelacion)
				// StrCondicion += " And TblDocPagos.DatFecha <= '" & Forma.FechaCorte.EditValue & "'"
				StrCondicion += " And isnull(TblDocPagos.DatFecha,'" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "') <= '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'";

			/*if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			StrCondicion += Cl_FuncionesBD.GetCondRadioG(PGruponivel.RgTipoCartera, "TblCartera.IntTransaccion", autenticacion.App_Parametros.UsuarioCodigoEmpresa) + Environment.NewLine;

			StrCondicion += PGruponivel.GruposReporte.GetCondicion() + Environment.NewLine;

			string StrGrupoX;

			Strsql = "SELECT  TblCartera.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblDocumentos.StrTercero as Tercero" + Environment.NewLine;
			Strsql += ",TblTerceros.StrNombre as Nombre" + Environment.NewLine;
			Strsql += ",TblTerceros.StrMail as Mail" + Environment.NewLine;
			Strsql += ",Min(TblCartera.IntEdadDoc) as Edad" + Environment.NewLine;
			Strsql += ",Min(TblCartera.StrPrefijo) as Prefijo" + Environment.NewLine;

			if (RelDetPago.BolRelacion == true)
			{
				// StrGrupoX = "TblCartera.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 1)
				StrGrupoX = "TblCartera.IntEmpresa,cast(TblCartera.IntCuota as Int)" + Cl_Informes.SelectGNiv(PGruponivel.GruposReporte, 1);
				Strsql += ",Sum(TblDetallePagos.IntPago) as ValorPagos" + Environment.NewLine;
				Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupoX + " ORDER BY  TblCartera.IntEmpresa) When 1 THEN Sum(TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS Saldo" + Environment.NewLine;
				Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupoX + " ORDER BY  TblCartera.IntEmpresa) When 1 THEN Sum(TblCartera.IntVrDocumento) / " + IntExpresado + "  ELSE 0 END) AS ValorDocumento" + Environment.NewLine;
			}
			else
			{
				if (RelGestion.BolRelacion)
					Strsql += ",0 as Saldo" + Environment.NewLine;
				else
				// se valida si tiene activo el parametro para que netee el informe
				if (Netea == 1)
				{
					if (PGruponivel.RgTipoCartera.Equals("Ambos"))
						Strsql += ",  Case   when TblTransacciones.IntCxP =1 THEN Sum(TblCartera.IntSaldoF * -1 ) / " + IntExpresado + " Else Sum(TblCartera.IntSaldoF) / " + IntExpresado + " End As Saldo " + Environment.NewLine;
					else
						Strsql += ",Sum(TblCartera.IntSaldoF) / " + IntExpresado + " as Saldo" + Environment.NewLine;
				}
				else
					Strsql += ",Sum(TblCartera.IntSaldoF) / " + IntExpresado + " as Saldo" + Environment.NewLine;

				Strsql += ",Sum(TblCartera.IntVrDocumento) as ValorDocumento" + Environment.NewLine;
				int J;
				if (RelGestion.BolRelacion)
				{
					Strsql += ",0 as V1" + Environment.NewLine;
					Strsql += ",0 as V2" + Environment.NewLine;
					Strsql += ",0 as V3" + Environment.NewLine;
					Strsql += ",0 as V4" + Environment.NewLine;
					Strsql += ",0 as V5" + Environment.NewLine;
					Strsql += ",0 as V6" + Environment.NewLine;
				}
				else
				{
					for (J = 1; J <= 1; J++)
					{
						// se valida si tiene activo el parametro para que netee el informe
						if (Netea == 1)
						{
							if (PGruponivel.RgTipoCartera.Equals("Ambos"))
								Strsql += ",Sum(CASE TblCartera.intGrupo When " + J + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "  ELSE 0 END) AS 'V" + J + "'" + Environment.NewLine;
							else
								Strsql += ",Sum(CASE TblCartera.intGrupo When " + J + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS 'V" + J + "'" + Environment.NewLine;
						}
						else
							Strsql += ",Sum(CASE TblCartera.intGrupo When " + J + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS 'V" + J + "'" + Environment.NewLine;
					}
					// se valida si tiene activo el parametro para que netee el informe
					if (Netea == 1)
					{
						if (PGruponivel.RgTipoCartera.Equals("Ambos"))
						{
							if (Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
							{
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V2'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V3'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "  ELSE 0 END) AS 'V4'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V5'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V6'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / 1  ELSE 0 END) AS 'V7'" + Environment.NewLine;
							}
							else
							{
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V2'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V3'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "  ELSE 0 END) AS 'V4'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " + IntExpresado + "   ELSE 0 END) AS 'V5'" + Environment.NewLine;
								Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / 1  ELSE 0 END) AS 'V6'" + Environment.NewLine;
							}
						}
						else if (Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
						{
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V2'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V3'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS 'V4'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V5'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V6'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V7'" + Environment.NewLine;
						}
						else
						{
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V2'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V3'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS 'V4'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V5'" + Environment.NewLine;
							Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V6'" + Environment.NewLine;
						}
					}
					else if (Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
					{
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V2'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V3'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS 'V4'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V5'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V6'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V7'" + Environment.NewLine;
					}
					else
					{
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V2'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V3'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "  ELSE 0 END) AS 'V4'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " and TblCartera.IntEdadDoc<" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / " + IntExpresado + "   ELSE 0 END) AS 'V5'" + Environment.NewLine;
						Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V6'" + Environment.NewLine;
					}
				}
			}

			// Strsql = Strsql & Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1, Forma.Informe)
			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;

			Strsql += "FROM QryCartera as TblCartera" + Environment.NewLine;
			Strsql += "INNER JOIN TblDocumentos ON TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and  TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion;
			Strsql += "GROUP BY TblCartera.IntEmpresa";
			Strsql += ",TblDocumentos.StrTercero " + Environment.NewLine;
			Strsql += ",TblTerceros.StrNombre" + Environment.NewLine;
			Strsql += ",TblTerceros.StrMail " + Environment.NewLine;

			if (RelDetPago.BolRelacion == true)
				Strsql += ",cast(TblCartera.IntCuota as Int)";

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine;
			// se valida si tiene activo el parametro para que netee el informe
			if (Netea == 1)
			{
				if (PGruponivel.RgTipoCartera.Equals("Ambos"))
					Strsql += ", TblTransacciones.IntCxP " + Environment.NewLine;
			}

			return Strsql;
		}

		private void LlenarEncabezadoCarteraXEdades1(CondicionReporte PGrupoReporte, int PintNivel, Cl_Informes Informe, Cl_VariablesGlobales.CamposInf[] vcampos, string PFuente, double PTamano, int PintArr)
		{
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			Informe.LlenarArr(vcampos[1], "TR", "ETR" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(vcampos[2], "DOC", "EDOCUMENTO" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(vcampos[3], "FECHA", "EFECHA" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(vcampos[4], "VENCE", "EVENCE" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(vcampos[5], "EDAD", "EEDAD" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(vcampos[6], "", "EEspacio1" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(vcampos[7], PGrupoReporte.Combo1, "Col1" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "", true);

			// Informe.LlenarArr(vcampos(7), "DOC REF", "Col1" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, True)
			// Informe.LlenarArr(vcampos(7), "", "ColX" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			if (RelDetPago.BolRelacion)
			{
				Informe.LlenarArr(vcampos[21], "VR DOC", "EALDIA" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(vcampos[22], "PAGOS", "ET0A30" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(vcampos[23], "", "ET30A60" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(vcampos[24], "CONCEPTO", "ET60A90" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(vcampos[25], "", "ET90A120" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(vcampos[26], "", "EMAY120" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				Informe.LlenarArr(vcampos[28], "SALDO", "ESALDO" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(vcampos[21], "AL DIA", "EALDIA" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
				{
					Informe.LlenarArr(vcampos[22], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET0A30" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[23], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET30A60" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[24], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET60A90" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[25], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET90A120" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[26], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET121A360" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[27], "> " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "EMAY360" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}
				else
				{
					Informe.LlenarArr(vcampos[22], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET0A30" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[23], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET30A60" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[24], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET60A90" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[25], Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + " A " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "ET90A120" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(vcampos[26], "> " + Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "EMAY360" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}

				Informe.LlenarArr(vcampos[28], "SALDO", "ESALDO" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
		}

		private void LlenarCamposGrupoCarteraXEdades(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			NivelReporte Pnivel = new NivelReporte();
			bool Detalle;
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";
			var pBolNegrilla = default(bool);
			int PBorde = 0;
			var Campo1 = new string[10];

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 0;

			PGrupoReporte.GruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo1);

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			if (PintNivel == PGrupoReporte.GruposReporte.VUltimo)
				Detalle = true;
			else
				Detalle = false;

			StrCampo = Pnivel.CboNivel.Text;

			PBorde = (Pnivel.CboBorde.EditValue);
			PintAlto = (Pnivel.TxtAlto.EditValue);
			if (StrCampo == "Gestion")
			{
				Informe.LlenarArr(VCampos[50], StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[51], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);
				Informe.LlenarArr(VCampos[52], Campo1[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);
			}
			else
			{
				switch (StrCampo)
				{
					case "Documento":
					case "Cuota":
					case "Tipo":
						{
							Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

							Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[3], Campo1[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[4], Campo1[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[5], "Edad", "Edad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[6], "Prefijo", "Prefijo" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

							switch (PGrupoReporte.Combo1)
							{
								case "Valor":
									{
										Informe.LlenarArr(VCampos[7], Campo1[3], PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
										break;
									}

								case "Doc Ref":
									{
										Informe.LlenarArr(VCampos[7], Campo1[3], PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
										break;
									}
							}
							break;
						}
					case "DocumentoP":
						{
							Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[3], Campo1[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[4], "ValorDocumento", "ValorDocumento" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[5], "ValorPagos", "ValorPagos" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[6], "", "Espacio1" + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[7], Campo1[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}
					case "Pago":
						{
							Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[3], Campo1[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[4], "", "Espacio1" + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							// Informe.LlenarArr(VCampos(5), Campo(2), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
							Informe.LlenarArr(VCampos[6], "", "Espacio2" + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}
					default:
						{
							Informe.LlenarArr(VCampos[12], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[13], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}
				}
				switch (StrCampo)
				{
					case "Pago":
						{
							Informe.LlenarArr(VCampos[22], Campo1[2], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[24], Campo1[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							break;
						}
					default:
						{
							if (RelDetPago.BolRelacion)
							{
								Informe.LlenarArr(VCampos[21], "ValorDocumento", "V1" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
								Informe.LlenarArr(VCampos[22], "ValorPagos", "V2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							}
							else
							{
								// Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
								// Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
								Informe.LlenarArr(VCampos[21], "V1", "V1" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
								Informe.LlenarArr(VCampos[22], "V2", "V2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							}

							Informe.LlenarArr(VCampos[23], "V3", "V3" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[24], "V4", "V4" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[25], "V5", "V5" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[26], "V6", "V6" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[27], "V7", "V7" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							Informe.LlenarArr(VCampos[28], "Saldo", "Saldo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
							break;
						}
				}

				if (StrCampo == "TerceroD" | StrCampo == "DependenciaD")
				{
					PintArr = PintArr + 15;
					Informe.LlenarArr(VCampos[33], "Contacto", "Contacto" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[34], Campo1[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[25], "Cupo", "Cupo" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[26], Campo1[6], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

					Informe.LlenarArr(VCampos[31], "Nombre C.", "NombreC" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[32], Campo1[4], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

					PintArr = PintArr + 15;

					Informe.LlenarArr(VCampos[31], "Dir.", "Dir" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[32], Campo1[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[33], "Tel.", "Tel" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[34], Campo1[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[35], "Cel.", "Cel" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[36], Campo1[5], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[25], "Plazo", "Plazo" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[26], Campo1[7], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

					PintArr = PintArr + 15;
				}
			}

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}

		private void LlenarCamposGrupoExtracto(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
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

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			StrCampo = Pnivel.CboNivel.Text;

			PBorde = (Pnivel.CboBorde.EditValue);
			PintAlto = (Pnivel.TxtAlto.EditValue);

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			switch (StrCampo)
			{
				case "TerceroD":
					{
						PintArr = PintArr + 15;

						Informe.LlenarArr(VCampos[41], "Señores:", "Senores" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						PintArr = PintArr + 15;
						Informe.LlenarArr(VCampos[41], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						PintArr = PintArr + 15;
						// Informe.LlenarArr(VCampos(41), StrDescripcion1, "Atencion", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						// PintArr = PintArr + 15
						Informe.LlenarArr(VCampos[41], Campo[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						PintArr = PintArr + 15;
						Informe.LlenarArr(VCampos[41], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

						// Informe.LlenarArr(VCampos(33), "Tel.", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						// Informe.LlenarArr(VCampos(34), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

						PintArr = PintArr + 30;

						Informe.LlenarArr(VCampos[41], Cl_FuncionesBD.GetEmpresaCampoString("StrTextoEstadoCuenta1", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "Texto1" + PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true);

						PintArr = PintArr + 45;
						LlenarEncabezadoCarteraXEdades1(PGrupoReporte, PintNivel, Informe, VCampos, Pfuente, Ptamano, PintArr);
						break;
					}
				case "Pago":
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[3], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[7], Campo[2], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[8], "", "Espacio1" + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[9], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}

				default:
					{
						switch (StrCampo)
						{
							case "Documento":
							case "Cuota":
								{
									Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[3], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[4], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									// Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
									// Informe.LlenarArr(VCampos(6), "EdadDoc", "EdadDoc" & PintNivel, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
									Informe.LlenarArr(VCampos[5], "Edad", "Edad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

									switch (PGrupoReporte.Combo1)
									{
										case "Valor":
											{
												Informe.LlenarArr(VCampos[7], Campo[3], PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
										case "Doc Ref":
											{
												Informe.LlenarArr(VCampos[7], Campo[3], PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
									}
									break;
								}
							case "DocumentoP":
								{
									Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[3], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[4], "ValorDocumento", "ValorDocumento" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[7], "ValorPagos", "ValorPagos" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[8], Campo[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									break;
								}
							default:
								{
									Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									break;
								}
						}

						Informe.LlenarArr(VCampos[21], "V1", "V1" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], "V2", "V2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[23], "V3", "V3" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[24], "V4", "V4" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[25], "V5", "V5" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[26], "V6", "V6" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[27], "V7", "V7" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[28], "Saldo", "Saldo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);

			if (StrCampo == "TerceroD")
			{
				Array.Resize(ref Informe.ACampos, 0);
				PintAlto = 15;
				PintArr = 15;
				Informe.LlenarArr(VCampos[21], "V1", "V1T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "V2", "V2T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[23], "V3", "V3T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[24], "V4", "V4T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[25], "V5", "V5T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[26], "V6", "V6T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[27], "V7", "V7T" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[28], "Saldo", "SaldoT" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				PintArr = 45;

				Informe.LlenarArr(VCampos[41], Cl_FuncionesBD.GetEmpresaCampoString("StrTextoEstadoCuenta2", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql), "Texto2" + PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true);
				// Informe.CrearTotalGrupo1("TGrupo" & PintNivel, PintNivel, 15, True, Informe.ACampos)

				Informe.CrearTotalGrupo1("TGrupo" + PintNivel, Convert.ToByte(PintNivel - 1), 15, true, Informe.ACampos);
			}
		}

		public static List<ObjListaCampos> ListaCamposCarteraXEdades()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Ciudad", ruta_servicio = "api/Ciudades/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "CiudadDep", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Cuota", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Dependencia", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "DependenciaD", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "DocRef", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Estado", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Gestion", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Inmueble", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Moneda", ruta_servicio = "api/Monedas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Pago", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia1", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia2", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia3", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Sector", ruta_servicio = "api/Sectores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Supervisor", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Tipo", ruta_servicio = "api/Tipos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "TipoCartera", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "TipoTercero", ruta_servicio = "api/TiposTerceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroAux", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroD", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Vendedor", ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Zona", ruta_servicio = "api/Zonas/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "ZonaDep", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro1, ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro2, ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro3, ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro4, ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro5, ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DocParametro1, ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });

				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoCarteraXEdades()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "", Muestra = true, Alto = "15" });
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

	}
}
