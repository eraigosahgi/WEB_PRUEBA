using DevExpress.XtraReports;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_IInventarios
	{

		private void ImprimirKardex(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			Cl_VariablesGlobales.FormatoICantidad = tblempresa.StrFormatoICantidad;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			try
			{
				//AMTR Forma.GrupoReporte.ValidaGrupos();

				var VCampos = new Cl_VariablesGlobales.CamposInf[41];

				if (PGrupoReporte.Filtro1)
				{
					VCampos[1].Izquierda = 400;
					VCampos[1].Ancho = 100;
					Informe.SetAnchoCampo(ref VCampos, 2, 0);
					Informe.SetAnchoCampo(ref VCampos, 3, 0);
					Informe.SetAnchoCampo(ref VCampos, 4, 100);
					Informe.SetAnchoCampo(ref VCampos, 5, 0);
					Informe.SetAnchoCampo(ref VCampos, 6, 0);
					Informe.SetAnchoCampo(ref VCampos, 7, 100);
					Informe.SetAnchoCampo(ref VCampos, 8, 0);
					Informe.SetAnchoCampo(ref VCampos, 9, 0);
					Informe.SetAnchoCampo(ref VCampos, 10, 100);
					Informe.SetAnchoCampo(ref VCampos, 11, 0);
					Informe.SetAnchoCampo(ref VCampos, 12, 0);

					VCampos[20].Izquierda = 400;
					Informe.SetAnchoCampo(ref VCampos, 21, 100);
					Informe.SetAnchoCampo(ref VCampos, 22, 100);
					Informe.SetAnchoCampo(ref VCampos, 23, 100);
					Informe.SetAnchoCampo(ref VCampos, 24, 100);

					VCampos[31].Izquierda = 0;
					Informe.SetAnchoCampo(ref VCampos, 31, 100);
					Informe.SetAnchoCampo(ref VCampos, 32, 300);

					VCampos[35].Izquierda = 0;
					Informe.SetAnchoCampo(ref VCampos, 35, 60);
					Informe.SetAnchoCampo(ref VCampos, 36, 20);
					Informe.SetAnchoCampo(ref VCampos, 37, 210);
					Informe.SetAnchoCampo(ref VCampos, 38, 55);
					Informe.SetAnchoCampo(ref VCampos, 39, 55);
				}
				else
				{
					VCampos[1].Izquierda = 250;
					VCampos[1].Ancho = 50;
					Informe.SetAnchoCampo(ref VCampos, 2, 70);
					Informe.SetAnchoCampo(ref VCampos, 3, 80);
					Informe.SetAnchoCampo(ref VCampos, 4, 50);
					Informe.SetAnchoCampo(ref VCampos, 5, 70);
					Informe.SetAnchoCampo(ref VCampos, 6, 80);
					Informe.SetAnchoCampo(ref VCampos, 7, 50);
					Informe.SetAnchoCampo(ref VCampos, 8, 70);
					Informe.SetAnchoCampo(ref VCampos, 9, 80);
					Informe.SetAnchoCampo(ref VCampos, 10, 50);
					Informe.SetAnchoCampo(ref VCampos, 11, 70);
					Informe.SetAnchoCampo(ref VCampos, 12, 80);

					VCampos[20].Izquierda = 250;
					Informe.SetAnchoCampo(ref VCampos, 21, 200);
					Informe.SetAnchoCampo(ref VCampos, 22, 200);
					Informe.SetAnchoCampo(ref VCampos, 23, 200);
					Informe.SetAnchoCampo(ref VCampos, 24, 200);

					VCampos[31].Izquierda = 0;
					Informe.SetAnchoCampo(ref VCampos, 31, 100);
					Informe.SetAnchoCampo(ref VCampos, 32, 150);

					VCampos[35].Izquierda = 0;
					Informe.SetAnchoCampo(ref VCampos, 35, 60);
					Informe.SetAnchoCampo(ref VCampos, 36, 20);
					Informe.SetAnchoCampo(ref VCampos, 37, 60);
					Informe.SetAnchoCampo(ref VCampos, 38, 55);
					Informe.SetAnchoCampo(ref VCampos, 39, 55);
				}

				nombre_informe = "Kardex";

				//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

				StrSql = SqlKardex(PGrupoReporte, (byte)tblempresa.IntCostoLote);

				// If RelProducto.BolMuestra = False Then
				if (PGrupoReporte.GruposReporte.MuestraDetalle("Producto") == false)
				{
					// If RelProducto.BolRelacion = False Then
					//AMTR Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el Producto");					
					return;
				}

				PstrInforme = PGrupoReporte.Titulo_Informe;

				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

				if (IntExpresado > 1)
					PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

				PstrInforme = PstrInforme.ToUpper();
				PstrCaracteristicas = PstrCaracteristicas.ToUpper();

				Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

				if (PGrupoReporte.Filtro1 == false)
					Informe.Horizontal(true);

				Array.Resize(ref Informe.ACampos, 0);
				PintAlto = 15;
				PintArr = 82;

				// If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento") Then
				if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento"))
				{
					Informe.LlenarArr(VCampos[35], "FECHA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[36], "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[37], "DOCUM", "DOCUM", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[38], "DOCREF", "DOCREF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[39], "PEDIDO", "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}
				else
				{
					Informe.LlenarArr(VCampos[31], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[32], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}
				Informe.LlenarArr(VCampos[21], "SALDO INICIAL", "SINICIAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "ENTRADAS", "ENTRADAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[23], "SALIDAS", "SALIDAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[24], "SALDO FINAL", "SFINAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				PintArr = 97;
				Informe.LlenarArr(VCampos[1], "Cant.", "CantI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[2], "V.Unit", "VUnitI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[3], "V.Total", "VTotalI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[4], "Cant.", "CantE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[5], "V.Unit", "VUnitE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[6], "V.Total", "VTotalE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[7], "Cant.", "CantS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[8], "V.Unit", "VUnitS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[9], "V.Total", "VTotalS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[10], "Cant.", "CantF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[11], "V.Unit", "VUnitF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], "V.Total", "VTotalF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

				Informe.StrScript += "Private Valor As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGEntradas As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGVTEntradas As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGSalidas As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGVTSalidas As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGSaldoII As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGVTSaldoII As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGSaldoFF As Decimal = 0" + Environment.NewLine;
				Informe.StrScript += "Private VGVTSaldoFF As Decimal = 0" + Environment.NewLine;

				byte i;
				int j;
				var loopTo = PGrupoReporte.GruposReporte.VUltimo;
				for (j = 1; j <= loopTo; j++)
				{
					i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
					LlenarCamposGrupoKardex(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
				}

				int PintNivel = 0;
				bool Pbolnegrilla = true;
				int Pborde = 0;
				Array.Resize(ref Informe.ACampos, 0);
				PintArr = 10;
				PintAlto = 15;
				Informe.LlenarArr(VCampos[32], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				Informe.LlenarArr(VCampos[1], "SaldoII", "SaldoII", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
				Informe.LlenarArr(VCampos[2], "VUSaldoII", "VUSaldoII", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
				Informe.LlenarArr(VCampos[3], "VTSaldoII", "VTSaldoII", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				// Informe.LlenarArr(VCampos(4), "Entradas", "Entradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				// Informe.LlenarArr(VCampos(5), "VUEntradas", "VUEntradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
				// Informe.LlenarArr(VCampos(6), "VTEntradas", "VTEntradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				// Informe.LlenarArr(VCampos(7), "Salidas", "Salidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				// Informe.LlenarArr(VCampos(8), "VUSalidas", "VUSalidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
				// Informe.LlenarArr(VCampos(9), "VTSalidas", "VTSalidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				Informe.LlenarArr(VCampos[10], "SaldoFF", "SaldoFF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
				Informe.LlenarArr(VCampos[11], "VUSaldoFF", "VUSaldoFF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
				Informe.LlenarArr(VCampos[12], "VTSaldoFF", "VTSaldoFF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				Informe.LlenarArr(VCampos[5], "VUEntradas", "VUEntradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VUEntradasImp" + PintNivel);
				Informe.StrScript += "Private Sub VUEntradasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    Valor = 0" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VGVTEntradas / VGEntradas) " + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "  Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[4], "Entradas", "Entradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "EntradasImp" + PintNivel);
				Informe.StrScript += "Private Sub EntradasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    VGEntradas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "    VGEntradas = 0" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[6], "VTEntradas", "VTEntradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VTEntradasImp" + PintNivel);
				Informe.StrScript += "Private Sub VTEntradasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    VGVTEntradas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "    VGVTEntradas = 0" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[8], "VUSalidas", "VUSalidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "VUSalidasImp" + PintNivel);
				Informe.StrScript += "Private Sub VUSalidasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    Valor = 0" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VGVTSalidas / VGSalidas) " + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "  Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[7], "Salidas", "Salidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "SalidasImp" + PintNivel);
				Informe.StrScript += "Private Sub SalidasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    VGSalidas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "    VGSalidas = 0" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[9], "VTSalidas", "VTSalidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VTSalidasImp" + PintNivel);
				Informe.StrScript += "Private Sub VTSalidasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    VGVTSalidas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "    VGVTSalidas = 0" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.CrearTotal("Total", 5, Informe.ACampos);

				Inf.ScriptsSource = Informe.StrScript;

				//AMTR Informe.MostrarInformeScript();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string SqlKardex(CondicionReporte PGruponivel, byte PCostoXLote)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql;
			string StrCondicion;
			string Strsql1;
			string Strsql2;
			string StrGrupox;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			// EvaluarCamposKardex(PGruponivel)
			PTransaccion.BolRelacion = true;
			RelProducto.BolRelacion = true;
			// RelLote1.BolRelacion = True

			//Usuario con el que se va a crear las vistas para que no genere error el .com 
			//de los usuarios que manejan correos
			string usuario_vistas = autenticacion.App_Usuario;
			try
			{
				usuario_vistas = usuario_vistas.Split('@').FirstOrDefault();
				usuario_vistas = Regex.Replace(usuario_vistas, @"[^0-9a-zA-Z]+", "");
			}
			catch (Exception)
			{
			}


			StrCondicion = " Where TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

			if (PGruponivel.OptIntervalo == "Periodo")
			{
				StrCondicion += "And TblDocumentos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
				StrCondicion += "And TblDocumentos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			}
			else
			{
				StrCondicion += "And TblDocumentos.DatFecha >= '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
				StrCondicion += "And TblDocumentos.DatFecha <= '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
			}

			StrCondicion += "And TblProductos.intKardex = 1" + Environment.NewLine;
			StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" + Environment.NewLine;

			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion();

			Strsql1 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
			Strsql1 += ",TblDetalleDocumentos.StrProducto " + Environment.NewLine;
			if (PCostoXLote == 1)
				Strsql1 += ",TblDetalleDocumentos.StrLote " + Environment.NewLine;
			Strsql1 += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;
			Strsql1 += ",TblDetalleDocumentos.StrSerie" + Environment.NewLine;
			Strsql1 += ",TblDetalleDocumentos.StrSerie1" + Environment.NewLine;
			Strsql1 += ",(TblDetalleDocumentos.IntSaldoI) as SaldoII" + Environment.NewLine;
			Strsql1 += ",(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoII" + Environment.NewLine;
			Strsql1 += ",(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoII" + Environment.NewLine;
			Strsql1 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" + Environment.NewLine;
			if (PCostoXLote == 1)
				Strsql1 += ",TblDetalleDocumentos.StrLote";
			Strsql1 += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;

			Strsql1 += Cl_FuncionesBD.GetOrdenKardex(true, tblempresa.IntCostoLote, autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + Environment.NewLine;

			Strsql1 += ")  NroReg" + Environment.NewLine;
			Strsql1 += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" + Environment.NewLine;
			Strsql1 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" + Environment.NewLine;

			Strsql1 += EvaluarRelaciones() + Environment.NewLine;
			Strsql1 += StrCondicion + Environment.NewLine;

			Strsql1 += ") Q" + Environment.NewLine;
			Strsql1 += "Where nroreg = 1" + Environment.NewLine;

			Cl_FuncionesBD.ActualizaConsulta(string.Format("QryK1{0}", usuario_vistas), Strsql1, conexion_sql);

			Strsql2 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
			Strsql2 += ",TblProductos.StrLinea " + Environment.NewLine;
			Strsql2 += ",TblProductos.StrGrupo " + Environment.NewLine;
			Strsql2 += ",TblDetalleDocumentos.StrProducto " + Environment.NewLine;

			if (PCostoXLote == 1)
				Strsql2 += ",TblDetalleDocumentos.StrLote " + Environment.NewLine;

			Strsql2 += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;
			Strsql2 += ",TblDetalleDocumentos.StrSerie" + Environment.NewLine;
			Strsql2 += ",TblDetalleDocumentos.StrSerie1" + Environment.NewLine;
			Strsql2 += ",(TblDetalleDocumentos.IntSaldoF) as SaldoFF" + Environment.NewLine;
			Strsql2 += ",(TblDetalleDocumentos.IntVUSaldoF) as VUSaldoFF" + Environment.NewLine;
			Strsql2 += ",(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) as VTSaldoFF" + Environment.NewLine;
			Strsql2 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" + Environment.NewLine;

			if (PCostoXLote == 1)
				Strsql2 += ",TblDetalleDocumentos.StrLote";
			Strsql2 += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;

			Strsql2 += Cl_FuncionesBD.GetOrdenKardex(false, tblempresa.IntCostoLote, autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + Environment.NewLine;

			Strsql2 += ")  NroReg" + Environment.NewLine;
			Strsql2 += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" + Environment.NewLine;
			Strsql2 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" + Environment.NewLine;
			Strsql2 += EvaluarRelaciones() + Environment.NewLine;
			Strsql2 += StrCondicion + Environment.NewLine;

			Strsql2 += ") Q" + Environment.NewLine;
			Strsql2 += "Where nroreg = 1" + Environment.NewLine;
			Cl_FuncionesBD.ActualizaConsulta(string.Format("QryK2{0}", usuario_vistas), Strsql2, conexion_sql);

			StrGrupox = "TblDetalleDocumentos.IntEmpresa";
			StrGrupox += ",TblProductos.StrIdProducto";
			if (PCostoXLote == 1)
				StrGrupox += ",TblDetalleDocumentos.StrLote";
			StrGrupox += ",TblDetalleDocumentos.IntBodega";

			// StrGrupox += ",TblDetalleDocumentos.StrSerie"
			// StrGrupox += ",TblDetalleDocumentos.StrSerie1"
			StrGrupox += ",TblProductos.StrLinea";
			StrGrupox += ",TblProductos.StrGrupo";

			Strsql = "Select TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
			// Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf

			Strsql += ",Sum(TblDetalleDocumentos.IntSaldoI) as SaldoI" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoI" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoI" + Environment.NewLine;

			Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Entradas" + Environment.NewLine;
			Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Salidas" + Environment.NewLine;

			Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VuEntradas" + Environment.NewLine;
			Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VUSalidas" + Environment.NewLine;

			Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTEntradas" + Environment.NewLine;
			// Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 20 THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTSalidas" & vbCrLf
			Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTSalidas" + Environment.NewLine;

			// Strsql += ",Sum(TblDetalleDocumentos.IntCantidad) as Entradas" & vbCrLf
			// Strsql += ",Sum(TblDetalleDocumentos.IntVrUnitarioW) as VuEntradas" & vbCrLf
			// Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntVrUnitarioW) as VTEntradas" & vbCrLf

			// Strsql += ",Sum(TblDetalleDocumentos.IntSalidas) as Salidas" & vbCrLf
			// Strsql += ",Sum(TblDetalleDocumentos.IntVUSalidas) as VUSalidas" & vbCrLf
			// Strsql += ",Sum(TblDetalleDocumentos.IntSalidas * TblDetalleDocumentos.IntVUSalidas) as VTSalidas" & vbCrLf

			Strsql += ",Sum(TblDetalleDocumentos.IntSaldoF) SaldoF" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntVUSaldoF) as VuSaldoF" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) as VTSaldoF" + Environment.NewLine;
			// If PDocumento.BolRelacion = True Then

			if (BolDocumento == true)
				StrGrupox = "TblDetalleDocumentos.IntEmpresa" + Cl_Informes.SelectGNiv(GrupoReporte, 2);
			else
				StrGrupox = "TblDetalleDocumentos.IntEmpresa" + Cl_Informes.SelectGNiv(GrupoReporte, 1);
			// StrGrupox += ",TblDetalleDocumentos.StrProducto"

			Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupox + " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN max(QryK1.SaldoII)  ELSE 0 END) AS SaldoII" + Environment.NewLine;
			Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupox + " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK1.VUSaldoII)  ELSE 0 END) AS VUSaldoII" + Environment.NewLine;
			Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupox + " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK1.VTSaldoII)  ELSE 0 END) AS VTSaldoII" + Environment.NewLine;
			Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupox + " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.SaldoFF)  ELSE 0 END) AS SaldoFF" + Environment.NewLine;
			Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupox + " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.VUSaldoFF)  ELSE 0 END) AS VUSaldoFF" + Environment.NewLine;
			Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " + StrGrupox + " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.VTSaldoFF)  ELSE 0 END) AS VTSaldoFF" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 1) + Environment.NewLine;
			Strsql += " FROM QryDetalleDocumentosCosto as TblDetalleDocumentos " + Environment.NewLine;
			Strsql += " inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" + Environment.NewLine;
			Strsql += " inner join " + string.Format("QryK1{0}", usuario_vistas) + " As QryK1  on TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa and TblDetalleDocumentos.StrProducto = QryK1.StrProducto" + Environment.NewLine;
			if (PCostoXLote == 1)
				Strsql += "And TblDetalleDocumentos.StrLote = QryK1.StrLote ";
			Strsql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega " + Environment.NewLine;


			Strsql += "inner join " + string.Format("QryK2{0}", usuario_vistas) + " As QryK2 on TblDetalleDocumentos.IntEmpresa = QryK2.intEmpresa and TblDetalleDocumentos.StrProducto = QryK2.StrProducto" + Environment.NewLine;
			if (PCostoXLote == 1)
				Strsql += "And TblDetalleDocumentos.StrLote = QryK2.StrLote ";
			Strsql += "And TblDetalleDocumentos.IntBodega = QryK2.intBodega " + Environment.NewLine;

			// Strsql += " inner join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  on TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa and TblDetalleDocumentos.StrProducto = QryK1.StrProducto And TblDetalleDocumentos.StrLote = QryK1.StrLote And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf
			// Strsql += " inner join QryK2" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK2 on TblDetalleDocumentos.IntEmpresa = QryK2.intEmpresa and TblDetalleDocumentos.StrProducto = QryK2.StrProducto And TblDetalleDocumentos.StrLote = QryK2.StrLote And TblDetalleDocumentos.IntBodega = QryK2.intBodega " & vbCrLf

			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += " GROUP BY TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
			// Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf

			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 2) + Environment.NewLine + Environment.NewLine;

			// Strsql += ",TblDetalleDocumentos.StrProducto"
			// If PDocumento.BolRelacion And PProducto.BolRelacion And PBodega.BolRelacion Then
			if (BolDocumento & RelProducto.BolRelacion & RelBodega.BolRelacion)
				Strsql += Cl_FuncionesBD.GetOrdenKardex(true, tblempresa.IntCostoLote, autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + Environment.NewLine;

			return Strsql;
		}


		private void LlenarCamposGrupoKardex(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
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

			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;

			switch (StrCampo)
			{
				case "Documento":
					{
						Informe.LlenarArr(VCampos[35], StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[36], Campo[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[37], Campo[2], PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[38], Campo[7], PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[39], Campo[8], PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						// Informe.LlenarArr(VCampos(38), " ", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

						Informe.LlenarArr(VCampos[1], "SaldoI", "SaldoI" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[2], "VUSaldoI", "VUSaldoI" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[3], "VTSaldoI", "VTSaldoI" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

						Informe.LlenarArr(VCampos[4], "Entradas", "Entradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[5], "VUEntradas", "VUEntradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[6], "VTEntradas", "VTEntradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

						Informe.LlenarArr(VCampos[7], "Salidas", "Salidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[8], "VUSalidas", "VUSalidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[9], "VTSalidas", "VTSalidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

						Informe.LlenarArr(VCampos[10], "SaldoF", "SaldoF" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[11], "VUSaldoF", "VUSaldoF" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[12], "VTSaldoF", "VTSaldoF" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						break;
					}

				default:
					{
						Informe.LlenarArr(VCampos[31], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[32], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						// Informe.LlenarArr(VCampos(1), "SaldoII", "SaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
						// Informe.LlenarArr(VCampos(2), "VUSaldoII", "VUSaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
						// Informe.LlenarArr(VCampos(3), "VTSaldoII", "VTSaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

						// Informe.LlenarArr(VCampos(10), "SaldoFF", "SaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
						// Informe.LlenarArr(VCampos(11), "VUSaldoFF", "VUSaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
						// Informe.LlenarArr(VCampos(12), "VTSaldoFF", "VTSaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

						Informe.LlenarArr(VCampos[2], "VUSaldoII", "VUSaldoII" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VUSaldoIIImp" + PintNivel);
						Informe.StrScript += "Private Sub VUSaldoIIImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    Valor = 0" + Environment.NewLine;
						Informe.StrScript += "       Valor = (VGVTSaldoII / VGSaldoII) " + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "  Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						// Informe.LlenarArr(VCampos(1), "SaldoII", "SaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "SaldoIIImp" & PintNivel)
						Informe.LlenarArr(VCampos[1], "SaldoII", "SaldoII" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "SaldoIIImp" + PintNivel);
						Informe.StrScript += "Private Sub SaldoIIImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGSaldoII = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGSaldoII = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						// Informe.StrScript += "  Sender.Text = (VGSALDOii).ToString(""" & Cl_VariablesGlobales.FormatoICantidad & """)" & vbCrLf
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[3], "VTSaldoII", "VTSaldoII" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VTSaldoIIImp" + PintNivel);
						Informe.StrScript += "Private Sub VTSaldoIIImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGVTSaldoII = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGVTSaldoII = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[11], "VUSaldoFF", "VUSaldoFF" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VUSaldoFFImp" + PintNivel);
						Informe.StrScript += "Private Sub VUSaldoFFImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    Valor = 0" + Environment.NewLine;
						Informe.StrScript += "       Valor = (VGVTSaldoFF / VGSaldoFF) " + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "  Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[10], "SaldoFF", "SaldoFF" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "SaldoFFImp" + PintNivel);
						Informe.StrScript += "Private Sub SaldoFFImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGSaldoFF = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGSaldoFF = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[12], "VTSaldoFF", "VTSaldoFF" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VTSaldoFFImp" + PintNivel);
						Informe.StrScript += "Private Sub VTSaldoFFImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGVTSaldoFF = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGVTSaldoFF = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[5], "VUEntradas", "VUEntradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VUEntradasImp" + PintNivel);
						Informe.StrScript += "Private Sub VUEntradasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    Valor = 0" + Environment.NewLine;
						Informe.StrScript += "       Valor = (VGVTEntradas / VGEntradas) " + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "  Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[4], "Entradas", "Entradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "EntradasImp" + PintNivel);
						Informe.StrScript += "Private Sub EntradasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGEntradas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGEntradas = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[6], "VTEntradas", "VTEntradas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VTEntradasImp" + PintNivel);
						Informe.StrScript += "Private Sub VTEntradasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGVTEntradas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGVTEntradas = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[8], "VUSalidas", "VUSalidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "VUSalidasImp" + PintNivel);
						Informe.StrScript += "Private Sub VUSalidasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    Valor = 0" + Environment.NewLine;
						Informe.StrScript += "       Valor = (VGVTSalidas / VGSalidas) " + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "  Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;

						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[7], "Salidas", "Salidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "SalidasImp" + PintNivel);
						Informe.StrScript += "Private Sub SalidasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGSalidas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGSalidas = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;

						Informe.LlenarArr(VCampos[9], "VTSalidas", "VTSalidas" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VTSalidasImp" + PintNivel);
						Informe.StrScript += "Private Sub VTSalidasImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGVTSalidas = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "    VGVTSalidas = 0" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;
						break;
					}
			}

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}

		public static List<ObjListaCampos> ListaCamposKardex()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "", Muestra = true, Alto = "15" });
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro1, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro2, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro3, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro4, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro5, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro6, ruta_servicio = "xxxxxxxxxxxxx" });
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoKardex()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar", Muestra = true, Alto = "30" });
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
