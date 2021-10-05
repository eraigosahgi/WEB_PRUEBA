using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
using HGICtrlGeneral;
using HGICtrlUtilidades;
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
		private void ImprimirBalanceDePrueba(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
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
			var VCampos = new Cl_VariablesGlobales.CamposInf[11];

			//VCampos[1].Izquierda = 420;
			//VCampos[1].Ancho = 80;

			Informe.SetAnchoCampo(ref VCampos, 1, 100);
			//Informe.SetAnchoCampo(VCampos, 2, 800)
			Informe.SetAnchoCampo(ref VCampos, 2, 300);
			Informe.SetAnchoCampo(ref VCampos, 3, 100);
			Informe.SetAnchoCampo(ref VCampos, 4, 100);
			Informe.SetAnchoCampo(ref VCampos, 5, 100);
			Informe.SetAnchoCampo(ref VCampos, 6, 100);
			Informe.SetAnchoCampo(ref VCampos, 7, 100);
			Informe.SetAnchoCampo(ref VCampos, 8, 200);
			Informe.SetAnchoCampo(ref VCampos, 9, 50);
			Informe.SetAnchoCampo(ref VCampos, 10, 100);

			// AMTR
			nombre_informe = "Balance de Prueba";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlBalanceDePrueba(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe; //PstrInforme = Forma.Informe.Titulo.Text;

			PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

			if (IntExpresado > 1)
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			//AMTR Informe.CrearInforme(StrSql, PstrInforme);
			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa); //AMTR


			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;
			string Col1 = "S.INICIAL";
			string Col2 = "DEBITOS";
			string Col3 = "CREDITOS";
			string Col4 = "S.FINAL";

			switch (PGrupoReporte.Informe)
			{
				case "204124":
					{
						Col1 = "";
						Col2 = "";
						Col3 = "";
						break;
					}
			}

			Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[3], Col1, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[4], Col2, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[5], Col3, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[6], Col4, "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoBalanceDePrueba(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Col1 = "SaldoAnt";
			Col2 = "Debitos";
			Col3 = "Creditos";
			Col4 = "Saldo";
			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			switch (PGrupoReporte.Informe)
			{
				case "204124":
					{
						Col1 = "";
						Col2 = "";
						Col3 = "";
						break;
					}
			}

			Informe.LlenarArr(VCampos[3], Col1, "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[4], Col2, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[5], Col3, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[6], Col4, "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			switch (PGrupoReporte.Informe)
			{
				case "204124":
					{
						Col1 = "";
						Col2 = "";
						Col3 = "";
						break;
					}
			}

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//Informe.MostrarInformeScript();

		}

		public string SqlBalanceDePrueba(CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);


			StrCondicion = " Where TblConSaldos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + System.Environment.NewLine;

			switch (PGruponivel.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion = StrCondicion + " And TblConSaldos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo;
						StrCondicion = StrCondicion + " And TblConSaldos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo;
						break;
					}

				default:
					StrCondicion = StrCondicion + " And cast(left(TblConSaldos.datfecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + System.Environment.NewLine;
					break;
			}

			switch (PGruponivel.Informe)
			{
				case "204124":
					{
						StrCondicion = StrCondicion + " AND TblPlanContable.strIdCuenta  < '4' ";
						break;
					}
			}

			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion();

			RelPlanContable.BolRelacion = true;
			Strsql = "SELECT TblConSaldos.intEmpresa" + Environment.NewLine;
			Strsql += ",Sum(TblConSaldos.IntSaldoAnt) / " + IntExpresado + " AS SaldoAnt" + Environment.NewLine;
			Strsql += ",Sum(TblConSaldos.IntDebito) / " + IntExpresado + " AS Debitos" + Environment.NewLine;
			Strsql += ",Sum(TblConSaldos.IntCredito) / " + IntExpresado + " AS Creditos" + Environment.NewLine;
			Strsql += ",Sum(TblConSaldos.IntSaldo) / " + IntExpresado + " AS Saldo" + Environment.NewLine;
			Strsql += ",Sum(TblConSaldos.IntValor) / " + IntExpresado + " AS Valor" + Environment.NewLine;
			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;

			if (autenticacion.App_Parametros.UsuarioModoContable == 1)
				Strsql += "From QryConsaldosNIIF as TblConsaldos" + Environment.NewLine;
			else
				Strsql += "From QryConsaldosPCGA as TblConsaldos" + Environment.NewLine;

			Strsql += EvaluarRelaciones();
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += "GROUP BY TblConsaldos.IntEmpresa" + Environment.NewLine;
			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoBalanceDePrueba(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			//***********AMTR***********//
			string CboColumna2 = "Valor";
			string CboColumna3 = "Dscto";
			string CboColumna4 = "Subtotal";
			string CboColumna5 = "Iva";
			string CboColumna6 = "Total";
			string CboColumna7 = "";
			string CboColumna8 = "";
			string CboColumna9 = "";
			//***********AMTR***********//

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

			//AMTR PGruposReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo);
			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
			{
				return;
			}

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;
			string Col1, Col2, Col3, Col4;
			Col1 = "SaldoAnt";
			Col2 = "Debitos";
			Col3 = "Creditos";
			Col4 = "Saldo";

			switch (nombre_informe)
			{
				case "Inventario y Balance":
					{
						Col1 = "";
						Col2 = "";
						Col3 = "";
						break;
					}
			}

			Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], Col1, Col1 + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[4], Col2, Col2 + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[5], Col3, Col3 + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[6], Col4, Col4 + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			switch (StrCampo)
			{
				case "Detalle":
					{
						Informe.LlenarArr(VCampos[7], Campo[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[8], Campo[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[9], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[10], Campo[4], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}


		/// <summary>
		/// Crea la lista de Campos (filtros) para el informe Balance de Prueba.
		/// </summary>
		/// <returns></returns>
		public static List<ObjListaCampos> ListaCamposBalanceDePrueba()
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
				Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "" });

				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoBalanceDePrueba()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Nivel1", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel2", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel3", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Nivel4", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Cuenta", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "15" });
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

	}
}
