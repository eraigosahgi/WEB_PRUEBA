using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ITributarios
	{
		private void ImprimirBases(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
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
			var VCampos = new Cl_VariablesGlobales.CamposInf[15];

			//VCampos[1].Izquierda = 420;
			//VCampos[1].Ancho = 80;

			Informe.SetAnchoCampo(ref VCampos, 1, 100);
			Informe.SetAnchoCampo(ref VCampos, 2, 300);
			Informe.SetAnchoCampo(ref VCampos, 3, 100);
			Informe.SetAnchoCampo(ref VCampos, 4, 100);
			Informe.SetAnchoCampo(ref VCampos, 5, 100);
			Informe.SetAnchoCampo(ref VCampos, 6, 100);
			Informe.SetAnchoCampo(ref VCampos, 11, 20);
			Informe.SetAnchoCampo(ref VCampos, 12, 80);
			Informe.SetAnchoCampo(ref VCampos, 13, 60);
			Informe.SetAnchoCampo(ref VCampos, 14, 300);

			// Informe.SetAnchoCampo(VCampos, 11, 100)
			// Informe.SetAnchoCampo(VCampos, 12, 100)
			// Informe.SetAnchoCampo(VCampos, 13, 100)
			// Informe.SetAnchoCampo(VCampos, 14, 100)

			// AMTR
			nombre_informe = "Bases";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlBases(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;
			if (IntExpresado > 1)
			{
			}

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			//AMTR Informe.CrearInforme(Strsql, PstrInforme);
			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa); //AMTR

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;

			Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[3], "DEBITOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "CREDITOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "PORCENTAJE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			/*Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGDebito As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGCredito As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGBase As Double = 0" + Environment.NewLine;*/

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoBases(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, PGrupoReporte);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Debitos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[4], "Creditos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			// Informe.LlenarArr(VCampos(5), "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			// Informe.LlenarArr(VCampos(6), "Porcentaje", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlBases(CondicionReporte PGrupoReporte)
		{
			CargarComboLista(PGrupoReporte.Informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGrupoReporte.GruposReporte, PGrupoReporte.ExpresadoEn);

			StrCondicion = " Where TblConDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa;

			switch (PGrupoReporte.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion += " AND TblConDocumentos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo;
						StrCondicion += " AND TblConDocumentos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo;
						break;
					}
				default:
					StrCondicion += " AND cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
					StrCondicion += " AND TblConDocumentos.IntPeriodo <= 12";
					break;
			}

			StrCondicion += " AND TblConDocumentos.StrComprobante <> '0' ";
			StrCondicion += " AND TblConDetalleDocumentos.StrTercero <> '" + Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDian", autenticacion.App_Parametros.UsuarioCodigoEmpresa) + "'";

			StrCondicion += " AND TblPlanContable.IntBase = 1 ";
			StrCondicion = StrCondicion + PGrupoReporte.GruposReporte.GetCondicion();

			// Cl_FuncionesBD.ActualizaBases(StrCondicion)

			RelPlanContable.BolRelacion = true;
			Strsql = "SELECT TblConDetalleDocumentos.intEmpresa" + Environment.NewLine;
			Strsql += ",Sum(TblConDetalleDocumentos.IntDebito)  AS Debitos" + Environment.NewLine;
			Strsql += ",Sum(TblConDetalleDocumentos.IntCredito) AS Creditos" + Environment.NewLine;
			// Strsql += ",(TblConDetalleDocumentos.IntBase) as Base" & vbCrLf
			Strsql += ",Sum(CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase)  ELSE TblConDetalleDocumentos.IntBase * -1  END) AS 'Base'" + Environment.NewLine;
			// Strsql += ",Sum(CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase)  ELSE TblConDetalleDocumentos.IntBase   END) AS 'Base'" & vbCrLf
			//Strsql += ",'Valor/Base' as Porcentaje" + Environment.NewLine;
			//Strsql += ",0 as Porcentaje" + Environment.NewLine;

			int cantidad_numeros = 4;

			if (PGrupoReporte.Filtro1)
				cantidad_numeros = 5;

			//Strsql += ",CONVERT(decimal(38," + cantidad_numeros + "), Sum(TblConDetalleDocumentos.IntDebito + TblConDetalleDocumentos.IntCredito) / Sum(TblConDetalleDocumentos.IntBase)) as Porcentaje" + Environment.NewLine;


			Strsql += ",case Sum(TblConDetalleDocumentos.IntBase)" + Environment.NewLine;
			Strsql += "when  0 then 0" + Environment.NewLine;
			Strsql += "else ";
			Strsql += "CONVERT(decimal(38," + cantidad_numeros + "), Sum(TblConDetalleDocumentos.IntDebito + TblConDetalleDocumentos.IntCredito) / Sum(TblConDetalleDocumentos.IntBase))" + Environment.NewLine;
			Strsql += "End";
			Strsql += " as Porcentaje";


			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 1) + Environment.NewLine;

			Strsql += "From TblConDetalleDocumentos" + Environment.NewLine;
			Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" + Environment.NewLine;

			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += "GROUP BY TblConDetalleDocumentos.IntEmpresa";
			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 2) + Environment.NewLine;

			return Strsql;
		}


		private void LlenarCamposGrupoBases(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos, CondicionReporte PGrupoReporte)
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

			//AMTR Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo);
			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;

			if (StrCampo == "Detalle")
			{
				Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[13], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[14], Campo[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, string.Empty, true);
			}
			else
			{
				Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			string formato_porcentaje = "p2";

			if (PGrupoReporte.Filtro1)
				formato_porcentaje = "p3";

			// Informe.LlenarArr(VCampos(6), "Porcentaje", "Porcentaje" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "PorcentajeImp" & PintNivel)
			Informe.LlenarArr(VCampos[6], "Porcentaje", "Porcentaje" + PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", false, "PorcentajeImp" + PintNivel);
			Informe.StrScript += "Private Sub PorcentajeImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    Valor = math.abs(VGDebito - VGCredito)" + Environment.NewLine;
			// Informe.StrScript += "    Valor = math.abs(VGDebito + VGCredito)" & vbCrLf
			Informe.StrScript += "    If VGbase <> 0 then" + Environment.NewLine;
			Informe.StrScript += "       Valor = math.abs(Valor / VgBase)" + Environment.NewLine;

			if (PGrupoReporte.Filtro1)
				Informe.StrScript += "       Sender.Text = Valor.ToString(\"p3\")" + Environment.NewLine;
			else
				Informe.StrScript += "       Sender.Text = Valor.ToString(\"p2\")" + Environment.NewLine;

			Informe.StrScript += "    End if" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;



			Informe.LlenarArr(VCampos[3], "Debitos", "Debitos" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "DebitosImp" + PintNivel);
			/*Informe.StrScript += "Private Sub DebitosImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VGDebito = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGDebito = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;*/

			Informe.LlenarArr(VCampos[4], "Creditos", "Creditos" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "CreditosImp" + PintNivel);
			/*Informe.StrScript += "Private Sub CreditosImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VGCredito = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGCredito = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;*/

			Informe.LlenarArr(VCampos[5], "Base", "Base" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "BaseImp" + PintNivel);
			/*Informe.StrScript += "Private Sub BaseImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "    VGBase = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGBase = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			// Informe.StrScript += "    Sender.text = math.abs(Convert.ToDouble(Sender.text))" & vbCrLf
			// Informe.StrScript += "    Sender.Text = math.abs(vgbase).ToString(""n"")" & vbCrLf
			Informe.StrScript += "    Sender.Text = math.abs(vgbase).ToString(\"" + Cl_VariablesGlobales.FormatoIValor + "\")" + Environment.NewLine;

			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;*/



			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}


		/// <summary>
		/// Crea la lista de Campos (filtros) para el informe Bases.
		/// </summary>
		/// <returns></returns>
		public static List<ObjListaCampos> ListaCamposBases()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				//Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Comprobante", ruta_servicio = "api/Comprobantes/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Cuenta", ruta_servicio = "api/PlanContable/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Detalle", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });

				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		/// <summary>
		/// Crea la lista de campos (filtros) por defecto para el informe Bases
		/// </summary>
		/// <returns></returns>
		public static List<ObjListaCampos> ListaCamposDefectoBases()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Cuenta", ruta_servicio = "api/PlanContable/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar", Muestra = true, Alto = "15" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "", Muestra = false, Alto = "15" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

	}
}
