using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_INomina
	{
		private void ImprimirLiquidacion(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			var VCampos = new Cl_VariablesGlobales.CamposInf[6];

			//Forma.GrupoReporte.ValidaGrupos();
			Informe.SetAnchoCampo(ref VCampos, 1, 100);
			Informe.SetAnchoCampo(ref VCampos, 2, 400);
			Informe.SetAnchoCampo(ref VCampos, 3, 100);
			Informe.SetAnchoCampo(ref VCampos, 4, 100);
			Informe.SetAnchoCampo(ref VCampos, 5, 100);

			nombre_informe = "Liquidación";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlLiquidacion(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

			PstrCaracteristicas = PstrCaracteristicas + "Entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet);

			if (IntExpresado > 1)
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;
			// If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
			Informe.LlenarArr(VCampos[1], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[3], "DOCUMENTO", "DOCUMENTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "CANTIDAD", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoLiquidacion(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, PGrupoReporte);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[2], "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "StrCodigo1", "TCodigo", PintArr, PintAlto, 1, 1, 1, 15, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "Cantidad", "TCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Valor", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);

			//Informe.MostrarInformeScript();
		}


		#region Sql

		public string SqlLiquidacion(CondicionReporte PGrupoReporte)
		{
			CargarComboLista(PGrupoReporte.Informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGrupoReporte.GruposReporte, PGrupoReporte.ExpresadoEn);

			StrCondicion = "Where TblLiquidacion.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

			// StrCondicion += "And TblLiquidacion.IntValor <> 0" & vbCrLf
			if (PGrupoReporte.OptIntervalo.Equals("Periodo"))
			{
				StrCondicion += "And TblLiquidacion.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
				StrCondicion += "And TblLiquidacion.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			}
			else
				StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;

			// StrCondicion += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual "

			// StrCondicion += "And (TblEmpleados.intEstado = 9" & vbCrLf
			// If Forma.ChkFiltro1.Checked Then
			// StrCondicion += "or (TblEmpleados.IntVacaciones = 0" & vbCrLf
			// StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
			// End If
			// If Forma.ChkFiltro2.Checked Then
			// StrCondicion += "or (TblEmpleados.IntVacaciones = 1" & vbCrLf
			// StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
			// End If


			// If Forma.ChkFiltro3.Checked Then
			// StrCondicion += "or TblEmpleados.intEstado = 0" & vbCrLf
			// End If
			// StrCondicion += ")"
			StrCondicion = StrCondicion + PGrupoReporte.GruposReporte.GetCondicion();

			switch (PGrupoReporte.Informe)
			{
				case "Ausentismo":
					{
						StrCondicion += "And TblConceptosNom.IntTipoAusentismo <> '0'";
						break;
					}
			}

			RelEmpleado.BolRelacion = true;
			RelTipoAusentismo.BolRelacion = true;
			RelConcepto1.BolRelacion = true;
			Strsql = "SELECT  TblLiquidacion.IntAno" + Environment.NewLine;
			Strsql += ",Min(TblLiquidacion.IntDocumento) as Documento" + Environment.NewLine;
			Strsql += ",Sum(TblLiquidacion.IntHoras) as Cantidad" + Environment.NewLine;
			// Valida si el tipo de concepto es pago(1) o si es deducción(2) y le asigna un guion cuando es deducción
			Strsql += ",case when TblConceptosNom.IntTipoConcepto=1 then Sum(TblLiquidacion.IntValor) else Sum(TblLiquidacion.IntValor)*-1 end as valor" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 1) + Environment.NewLine;

			Strsql += " FROM TblLiquidacion ";
			Strsql += " Inner Join TblCalendarioNom On TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa and TblLiquidacion.IntAno = TblCalendarioNom.IntAno and TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo ";
			Strsql += EvaluarRelaciones();
			Strsql += StrCondicion;
			Strsql += "GROUP BY TblLiquidacion.IntAno,TblConceptosNom.IntTipoConcepto" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 2) + Environment.NewLine;

			return Strsql;
		}

		#endregion

		private void LlenarCamposGrupoLiquidacion(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos, CondicionReporte PGrupoReporte)
		{
			NivelReporte Pnivel = null;
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";

			var pBolNegrilla = default(bool);
			int PBorde = 0;
			var Campo = new string[10];

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 0;

			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
			{
				return;
			}

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;
			switch (StrCampo)
			{
				case "Documento":
					{
						break;
					}

				default:
					{
						break;
					}
			}
			Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Documento", "Documento" + PintNivel, PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "Cantidad", "Cantidad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Valor", "Valor" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}


		public static List<ObjListaCampos> ListaCamposLiquidacion()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Año", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Cargo", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Concepto", ruta_servicio = "api/ConceptosNom/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Contrato", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Empleado", ruta_servicio = "api/Empleados/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "" });			
				Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Periodo", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TipoAusentismo", ruta_servicio = "api/DatosFijos/ConsultarTipoAusentismo" });
				//Lista.Add(new ObjListaCampos() { Campo = "Puesto", ruta_servicio = "" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoLiquidacion()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Concepto", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Empleado", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "15" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

	}
}
