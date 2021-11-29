using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_INomina
	{
		private void ImprimirPlanillaPago(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			//AMTR GrupoReporte.ValidaGrupos();
			var VCampos = new Cl_VariablesGlobales.CamposInf[14];
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			Cl_VariablesGlobales.FormatoICantidad = tblempresa.StrFormatoICantidad;

			//VCampos[1].Izquierda = 420;
			//VCampos[1].Ancho = 80;

			Informe.SetAnchoCampo(ref VCampos, 1, 70);
			Informe.SetAnchoCampo(ref VCampos, 2, 180);
			Informe.SetAnchoCampo(ref VCampos, 3, 50);
			Informe.SetAnchoCampo(ref VCampos, 4, 70);
			Informe.SetAnchoCampo(ref VCampos, 5, 70);
			Informe.SetAnchoCampo(ref VCampos, 6, 90);
			Informe.SetAnchoCampo(ref VCampos, 7, 90);
			Informe.SetAnchoCampo(ref VCampos, 8, 90);
			Informe.SetAnchoCampo(ref VCampos, 9, 90);

			Informe.SetAnchoCampo(ref VCampos, 11, 70);
			Informe.SetAnchoCampo(ref VCampos, 12, 250);
			Informe.SetAnchoCampo(ref VCampos, 13, 250);

			nombre_informe = "Prenómina";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlPlanilladePago(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe; //PstrInforme = Forma.Informe.Titulo.Text;

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

			PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

			Ctrl_CalendarioNom ctrl_calendario_nom = new Ctrl_CalendarioNom(autenticacion);
			TblCalendarioNom datos_calendario = ctrl_calendario_nom.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

			if (datos_calendario != null)
			{
				PstrCaracteristicas += " Entre " + datos_calendario.DatFechaInicial.Value.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + datos_calendario.DatFechaFinal.Value.ToString(Cl_Fecha.formato_fecha_hginet);
			}

			Array.Resize(ref Informe.ACampos, 0);

			if (PGrupoReporte.Observaciones)
			{
				Informe.SetAnchoCampo(ref VCampos, 10, 5);
				Informe.SetAnchoCampo(ref VCampos, 11, 245);
				Informe.Horizontal(true);
			}

			PintAlto = 15;
			PintArr = 82;

			Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "DOC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[6], "DEVENGADOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "DEDUCCIONES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "BASE", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "NETO/SALDO", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Observaciones)
			{
				Informe.LlenarArr(VCampos[10], "", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[11], "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoPlanilladePago(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, PGrupoReporte);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			// Dim PbolNegrilla As Boolean = True
			byte PBorde = 0;
			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "StrCodigo1", "TCantidad", PintArr, PintAlto, 1, 1, 1, 15, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "Dev", "Dev", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[7], "Ded", "Ded", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[9], "Neto", "Neto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//Informe.MostrarInformeScript();
		}


		public string SqlPlanilladePago(CondicionReporte PGrupoReporte)
		{
			string StrSql = "";
			string StrCondicion = "";

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGrupoReporte.GruposReporte, PGrupoReporte.ExpresadoEn);

			StrCondicion = " Where QryLiquidacion.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			StrCondicion += "And QryLiquidacion.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
			StrCondicion += "And QryLiquidacion.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

			/* switch (PGrupoReporte.CboCombo1A.Text)
			{
				case "Nomina":
					{
						StrCondicion += " And QryLiquidacion.Intnomina = 1" + Environment.NewLine;
						break;
					}

				case "Vacaciones":
					{
						StrCondicion += " And QryLiquidacion.Intnomina = 0" + Environment.NewLine;
						break;
					}
			}*/

			StrCondicion += "And (TblEmpleados.intEstado = 9" + Environment.NewLine;
			if (PGrupoReporte.Filtro1)
			{
				StrCondicion += "or (TblEmpleados.IntVacaciones = 0" + Environment.NewLine;
				StrCondicion += "And TblEmpleados.intEstado = 1)" + Environment.NewLine;
			}
			if (PGrupoReporte.Filtro2)
			{
				// StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
				StrCondicion += "or (TblEmpleados.IntVacaciones = 1" + Environment.NewLine;
				StrCondicion += "And TblEmpleados.intEstado = 1)" + Environment.NewLine;
			}

			if (PGrupoReporte.Filtro3)
				StrCondicion += "or TblEmpleados.intEstado = 0" + Environment.NewLine;

			StrCondicion += ")";

			StrCondicion = StrCondicion + PGrupoReporte.GruposReporte.GetCondicion();

			RelConcepto1.BolRelacion = true;

			// StrSql = "SELECT TblConceptosNom.IntTipoConcepto"
			StrSql = "SELECT QryLiquidacion.IntEmpresa" + Environment.NewLine;
			StrSql += ",Max(TblConceptosNom.IntValor) as Valor" + Environment.NewLine;
			StrSql += ",Sum(QryLiquidacion.IntBase) as Base" + Environment.NewLine;
			StrSql += ",Sum(QryLiquidacion.intHoras) as Cantidad" + Environment.NewLine;
			StrSql += ",Sum(QryLiquidacion.IntSaldo) as Saldo" + Environment.NewLine;
			StrSql += ",Min(QryLiquidacion.IntDocumento) as Documento" + Environment.NewLine;
			// StrSql += ",(CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN SUM(QryLiquidacion.IntValor) ELSE 0 END) AS 'Dev'"
			// StrSql += ",(CASE TblConceptosNom.IntTipoConcepto WHEN 2 THEN SUM(QryLiquidacion.IntValor) ELSE 0 END) AS 'Ded'"

			StrSql += ",Sum(CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN (QryLiquidacion.IntValor) ELSE 0 END) AS 'Dev'";
			StrSql += ",Sum(CASE TblConceptosNom.IntTipoConcepto WHEN 2 THEN (QryLiquidacion.IntValor) ELSE 0 END) AS 'Ded'";
			StrSql += ",Sum(CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN (QryLiquidacion.IntValor) ELSE (QryLiquidacion.IntValor * -1) END) AS 'Neto'";

			if (PGrupoReporte.Observaciones)
				StrSql += ",QryLiquidacion.StrObservaciones as Observacion";

			// StrSql = StrSql & ",TblEmpleados.IntSalarioActual as Salario"
			// StrSql = StrSql & ",TblCargos.StrNombre as Cargo"

			StrSql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 1) + Environment.NewLine;

			StrSql = StrSql + " FROM QryLiquidacion ";
			// StrSql = StrSql & " INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado "

			// StrSql = StrSql & " INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto "

			// StrSql = StrSql & " INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo "
			StrSql = StrSql + EvaluarRelaciones();
			StrSql = StrSql + StrCondicion;

			// StrSql = StrSql & " GROUP BY TblConceptosNom.IntTipoConcepto"
			StrSql = StrSql + " GROUP BY QryLiquidacion.IntEmpresa" + Environment.NewLine;
			StrSql += " ,   QryLiquidacion.Intnomina" + Environment.NewLine;
			// StrSql = StrSql & ",TblConceptosNom.IntTipoConcepto"
			// StrSql = StrSql & ",TblEmpleados.IntSalarioActual"
			// StrSql = StrSql & ",TblCargos.StrNombre"

			StrSql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 2) + Environment.NewLine;
			if (PGrupoReporte.Observaciones)
				StrSql += ",QryLiquidacion.StrObservaciones";

			return StrSql;
		}

		private void LlenarCamposGrupoPlanilladePago(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos, CondicionReporte PGrupoReporte)
		{
			NivelReporte Pnivel = null/* TODO Change to default(_) if this is not a reference type */;
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";

			var pBolNegrilla = default(bool);
			int PBorde = 0;
			var Campo = new string[10];

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 0;

			//AMTR Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo);
			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
			{
				return;
			}

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;

			Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(3), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			switch (StrCampo)
			{
				case "Empleado":
					{
						Informe.LlenarArr(VCampos[3], "Básico", "Basico" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						// esta linea imprime el valor del salario basico
						Informe.LlenarArr(VCampos[4], Campo[1], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						break;
					}
			}


			switch (StrCampo)
			{
				case "Concepto":
					{
						Informe.LlenarArr(VCampos[3], "Valor", "Valor" + PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[4], "Documento", "Documento" + PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[5], "Cantidad", "Cantidad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[8], "Base", "Base" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[9], "Saldo", "Saldo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						// Informe.LlenarArr(VCampos(8), "Neto", "Neto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

						if (PGrupoReporte.Observaciones)
							Informe.LlenarArr(VCampos[11], "Observacion", "Observacion" + PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);
						break;
					}

				default:
					{
						// Informe.LlenarArr(VCampos(3), "Valor1", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						// Informe.LlenarArr(VCampos(4), "Documento1", "Documento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						// Informe.LlenarArr(VCampos(5), "Cantidad1", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						// Informe.LlenarArr(VCampos(5), StrCodigo, "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						Informe.LlenarArr(VCampos[9], "Neto", "Neto" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						break;
					}
			}
			Informe.LlenarArr(VCampos[6], "Dev", "Dev" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[7], "Ded", "Ded" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			// Select Case StrCampo
			// Case "Empleado"
			// PintArr = PintArr + 15
			// Informe.LlenarArr(VCampos(7), "NETO A PAGAR", "VrNETO" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			// Informe.LlenarArr(VCampos(8), "Neto", "Neto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			// End Select

			// Select Case StrCampo
			// Case "Empleado"
			// PintArr += 15
			// Informe.LlenarArr(VCampos(12), "Salario Basico", "Basico" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			// Informe.LlenarArr(VCampos(13), StrDescripcion1, "SalBasico" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			// End Select

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}


		/// <summary>
		/// Crea la lista de Campos (filtros) para el informe Prenómina.
		/// </summary>
		/// <returns></returns>
		public static List<ObjListaCampos> ListaCamposPrenomina()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Empleado", ruta_servicio = "api/Empleados/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Concepto", ruta_servicio = "api/ConceptosNom/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });							
				//Lista.Add(new ObjListaCampos() { Campo = "Cargo", ruta_servicio = "" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoPrenomina()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Empleado", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Concepto", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "15" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

	}
}
