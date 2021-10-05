using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	partial class Ctrl_IInventarios
	{
		private void ImprimirSaldos(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			int AnchoDes;
			//AMTR Forma.GrupoReporte.ValidaGrupos();
			var VCampos = new Cl_VariablesGlobales.CamposInf[11];

			AnchoDes = 430;

			if (PGrupoReporte.Combo1.Equals(tblempresa.StrParam1Producto) || PGrupoReporte.Combo1.Equals(tblempresa.StrParam2Producto) || PGrupoReporte.Combo1.Equals(tblempresa.StrParam3Producto))
			{
				AnchoDes = AnchoDes - 100;
			}

			switch (PGrupoReporte.Combo1)
			{
				case "": { break; }
				case "CodAlterno":
				case "Ean":
				case "Grupo":
				case "Lote":
				case "Unidad":
				case "Ubicacion":
				case "Ubic_Lote":
					{
						AnchoDes = AnchoDes - 100;
						break;
					}
				default: { break; }
			}

			switch (PGrupoReporte.Combo2)
			{
				case "Precio1":
				case "Precio2":
				case "Precio3":
				case "Precio4":
				case "Precio5":
				case "Precio6":
				case "Precio7":
				case "Precio8":
				case "PrecioCompra":
				case "Costo":
				case "Ubicacion":
					{
						AnchoDes = AnchoDes - 80;
						break;
					}
			}

			switch (PGrupoReporte.Combo3)
			{
				case "Precio1":
				case "Precio2":
				case "Precio3":
				case "Precio4":
				case "Precio5":
				case "Precio6":
				case "Precio7":
				case "Precio8":
				case "PrecioCompra":
				case "Costo":
				case "Ubicacion":
					{
						AnchoDes = AnchoDes - 80;
						break;
					}
			}

			if (!PGrupoReporte.Filtro4)
				AnchoDes = AnchoDes + 180;

			Informe.SetAnchoCampo(ref VCampos, 1, 120);
			Informe.SetAnchoCampo(ref VCampos, 2, AnchoDes);

			if (PGrupoReporte.Combo1.Equals(tblempresa.StrParam1Producto) || PGrupoReporte.Combo1.Equals(tblempresa.StrParam2Producto) || PGrupoReporte.Combo1.Equals(tblempresa.StrParam3Producto))
			{
				Informe.SetAnchoCampo(ref VCampos, 3, 100);
			}

			switch (PGrupoReporte.Combo1)
			{
				case "":
					{
						Informe.SetAnchoCampo(ref VCampos, 3, 0);
						break;
					}
				case "CodAlterno":
				case "Ean":
				case "Grupo":
				case "Unidad":
				case "Lote":
				case "Ubicacion":
				case "Ubic_Lote":
					{
						Informe.SetAnchoCampo(ref VCampos, 3, 100);
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						Informe.SetAnchoCampo(ref VCampos, 3, 0);
						break;
					}
			}

			Informe.SetAnchoCampo(ref VCampos, 4, 70);
			// If Forma.ChkFiltro2.Checked Then
			// Informe.SetAnchoCampo(VCampos, 5, 80)
			// Else
			// Informe.SetAnchoCampo(VCampos, 5, 0)
			// End If

			switch (PGrupoReporte.Combo2)
			{
				case "":
					{
						Informe.SetAnchoCampo(ref VCampos, 5, 0);
						break;
					}
				case "Precio1":
				case "Precio2":
				case "Precio3":
				case "Precio4":
				case "Precio5":
				case "Precio6":
				case "Precio7":
				case "Precio8":
				case "PrecioCompra":
				case "Costo":
				case "Ubicacion":
					{
						Informe.SetAnchoCampo(ref VCampos, 5, 80);
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						Informe.SetAnchoCampo(ref VCampos, 5, 0);
						break;
					}
			}

			switch (PGrupoReporte.Combo3)
			{
				case "":
					{
						Informe.SetAnchoCampo(ref VCampos, 6, 0);
						break;
					}
				case "Precio1":
				case "Precio2":
				case "Precio3":
				case "Precio4":
				case "Precio5":
				case "Precio6":
				case "Precio7":
				case "Precio8":
				case "PrecioCompra":
				case "Costo":
				case "Ubicacion":
				case "Ubic_Lote":
					{
						Informe.SetAnchoCampo(ref VCampos, 6, 80);
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						Informe.SetAnchoCampo(ref VCampos, 6, 0);
						break;
					}
			}

			if (PGrupoReporte.Filtro4)
			{
				Informe.SetAnchoCampo(ref VCampos, 7, 80);
				Informe.SetAnchoCampo(ref VCampos, 8, 100);
			}
			else
			{
				Informe.SetAnchoCampo(ref VCampos, 7, 0);
				Informe.SetAnchoCampo(ref VCampos, 8, 0);
			}

			nombre_informe = "Saldos";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlSaldos(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

			if (IntExpresado > 1)
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

			Informe.Horizontal(false);
			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;

			// If PGrupoReporte.MuestraDetalle("Documento") Then

			Informe.LlenarArr(VCampos[1], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			// End If
			Informe.LlenarArr(VCampos[3], PGrupoReporte.Combo1, "Campo1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "CANT.", "Cant", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], PGrupoReporte.Combo2, "Campo2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], PGrupoReporte.Combo3, "Campo3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "V.UNIT", "VUnit", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "V.TOTAL", "VTotal", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private Cantidad As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VrTotal As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private TCantidad As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private TVrTotal As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoSaldos(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, PGrupoReporte);
			}

			Array.Resize(ref Informe.ACampos, 0);
			bool PBolNegrilla = true;
			int Pborde = 0;
			PintArr = 10;
			PintAlto = 15;

			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(4), "Cantidad", "CantT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			// Informe.LlenarArr(VCampos(6), "VrUnitario", "VrUnitario", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
			// Informe.LlenarArr(VCampos(7), "VrTotal", "VrTotT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)

			// Informe.LlenarArr(VCampos(7), "VrUnitario", "TVrUnitario", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False, "TVrUnitarioImp")
			// Informe.StrScript += "Private Sub TVrUnitarioImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			// Informe.StrScript += "  Try" & vbCrLf
			// Informe.StrScript += "    Valor = TVrTotal / TCantidad " & vbCrLf
			// Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			// Informe.StrScript += "    Valor = 0" & vbCrLf
			// Informe.StrScript += "  End Try" & vbCrLf
			// Informe.StrScript += "  Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor1 & """)" & vbCrLf
			// Informe.StrScript += "End Sub" & vbCrLf

			Informe.LlenarArr(VCampos[4], "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#,###", false);

			Informe.StrScript += "Private Sub TCantidadImp" + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    TCantidad = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[8], "VrTotal", "TVrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "TVrTotalImp");
			Informe.StrScript += "Private Sub TVrTotalImp" + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    TVrTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			// Select Case Forma.CboColumna2.Text
			// Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "Costo"
			// Informe.LlenarArr(VCampos(5), Forma.CboColumna2.Text, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
			// End Select
			// Select Case Forma.CboColumna3.Text
			// Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "Costo"
			// Informe.LlenarArr(VCampos(6), Forma.CboColumna3.Text, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
			// End Select

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			Inf.ScriptsSource = Informe.StrScript;
			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlSaldos(CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql, StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn, PGruponivel);
			RelProducto.BolRelacion = false;


			StrCondicion = " Where TblSaldosInv.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			StrCondicion += " And TblSaldosInv.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
			StrCondicion += " And TblSaldosInv.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion();

			StrCondicion += " And (TblSaldosInv.IntCantidadFinal <> TblSaldosInv.IntCantidadFinal" + Environment.NewLine;

			if (PGruponivel.Filtro1)
				StrCondicion += "Or TblSaldosInv.IntCantidadFinal > 0" + Environment.NewLine;
			if (PGruponivel.Filtro2)
				StrCondicion += "Or TblSaldosInv.IntCantidadFinal < 0" + Environment.NewLine;
			if (PGruponivel.Filtro3)
				StrCondicion += "Or TblSaldosInv.IntCantidadFinal = 0" + Environment.NewLine;

			StrCondicion += " )";

			if (Convert.ToInt32(PGruponivel.Texto1) != 0)
				StrCondicion += "And TblSaldosInv.IntCantidadFinal < " + Convert.ToString(PGruponivel.Texto1) + Environment.NewLine;

			Strsql = "Select TblSaldosInv.IntEmpresa" + Environment.NewLine;
			Strsql += ",Sum(TblSaldosInv.IntCantidadFinal) as Cantidad" + Environment.NewLine;
			// Strsql += ",Avg(TblSaldosInv.IntValorFinal) as Costo" & vbCrLf
			switch (PGruponivel.Combo4)
			{
				case "Costo":
					{
						Strsql += ",Avg(TblSaldosInv.IntValorFinal) as VrUnitario" + Environment.NewLine;
						Strsql += ",Sum(TblSaldosInv.IntValorTotalFinal) as VrTotal" + Environment.NewLine;
						break;
					}
				default:
					{
						Strsql += ",Avg(TblProductos.Int" + PGruponivel.Combo4 + ") as VrUnitario" + Environment.NewLine;
						Strsql += ",Sum(TblProductos.Int" + PGruponivel.Combo4 + " * TblSaldosInv.IntCantidadFinal) as VrTotal" + Environment.NewLine;
						break;
					}
			}

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;

			Strsql += "FROM QrySaldosInv as TblSaldosInv " + Environment.NewLine;
			Strsql += "Inner Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;

			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;

			Strsql += "GROUP BY TblSaldosInv.IntEmpresa" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoSaldos(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos, CondicionReporte PGrupoReporte)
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

			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			StrCampo = Pnivel.CboNivel.Text;

			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;
			Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (StrCampo.Equals(tblempresa.StrNombreLote))
			{
				Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, false);
			}
			else
			{
				Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			if (PGrupoReporte.Combo1.Equals(tblempresa.StrParam1Producto) || PGrupoReporte.Combo1.Equals(tblempresa.StrParam2Producto) || PGrupoReporte.Combo1.Equals(tblempresa.StrParam3Producto))
			{
				Informe.LlenarArr(VCampos[3], Campo[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			switch (PGrupoReporte.Combo1)
			{
				case "": { break; }
				case "CodAlterno":
				case "Ean":
				case "Grupo":
				case "Unidad":
				case "Lote":
				case "Ubicacion":
				case "Ubic_Lote":
					{
						Informe.LlenarArr(VCampos[3], Campo[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				case "UltimoCosto":
					{
						Informe.LlenarArr(VCampos[3], Campo[1], PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, false);
						break;
					}
				default:
					{
						//AMTR Cl_FuncionesForms.NoCampo();
						break;
					}
			}

			switch (PGrupoReporte.Combo2)
			{
				case "Precio1":
				case "Precio2":
				case "Precio3":
				case "Precio4":
				case "Precio5":
				case "Precio6":
				case "Precio7":
				case "Precio8":
				case "PrecioCompra":
				case "Costo":
				case "Ubicacion":
				case "UltimoCosto":
					{
						Informe.LlenarArr(VCampos[5], Campo[3], PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, false);
						break;
					}
			}

			switch (PGrupoReporte.Combo3)
			{
				case "Precio1":
				case "Precio2":
				case "Precio3":
				case "Precio4":
				case "Precio5":
				case "Precio6":
				case "Precio7":
				case "Precio8":
				case "PrecioCompra":
				case "Costo":
				case "Ubicacion":
				case "Ubic_Lote":
				case "UltimoCosto":
					{
						Informe.LlenarArr(VCampos[6], Campo[4], PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, false);
						break;
					}
			}

			// Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			// Informe.LlenarArr(VCampos(7), "VrUnitario", "VrUnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
			// Informe.LlenarArr(VCampos(8), "VrTotal", "VrTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)

			Informe.LlenarArr(VCampos[7], "VrUnitario", "VrUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "VrUnitarioImp" + PintNivel);
			Informe.StrScript += "Private Sub VrUnitarioImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    if Cantidad <> 0 then" + Environment.NewLine;
			Informe.StrScript += "       Valor = VrTotal / Cantidad " + Environment.NewLine;
			Informe.StrScript += "    Else" + Environment.NewLine;
			// Informe.StrScript += "       Valor = 0 " & vbCrLf
			Informe.StrScript += "       Valor = Sender.Text " + Environment.NewLine;
			Informe.StrScript += "    End if" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "    Valor = 0" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "  Sender.Text = Valor.ToString(\"" + Cl_VariablesGlobales.FormatoIValor + "\")" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;
			Informe.LlenarArr(VCampos[4], "Cantidad", "Cantidad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "CantidadImp" + PintNivel);
			Informe.StrScript += "Private Sub CantidadImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Cantidad = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    Cantidad = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[8], "VrTotal", "VrTotal" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "VrTotalImp" + PintNivel);
			Informe.StrScript += "Private Sub VrTotalImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VrTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VrTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}

		/// <summary>
		/// Crea la lista de Campos (filtros) para el informe de Saldos - Inventarios
		/// </summary>
		/// <returns></returns>
		public static List<ObjListaCampos> ListaCamposSaldos()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Clase", ruta_servicio = "api/Clases/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Estado", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "LoteFecha", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Proveedor", ruta_servicio = "xxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Tipo", ruta_servicio = "api/Tipos/Consultar" });
				/*Lista.Add(new ObjListaCampos() { Campo = "Ubicacion", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "UbicacionInv", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Ubic_Lote", ruta_servicio = "" });*/
				Lista.Add(new ObjListaCampos() { Campo = "Tarifa Iva", ruta_servicio = "api/TarifasIva/Consultar" });
				/*Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesLote, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesTalla, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesColor, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro1, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro2, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro3, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro4, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro5, ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro6, ruta_servicio = "" });*/

				return Lista;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoSaldos()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar", Muestra = true, Alto = "15" });

				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

	}
}
