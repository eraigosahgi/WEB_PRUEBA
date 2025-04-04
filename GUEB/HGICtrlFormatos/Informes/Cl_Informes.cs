using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static HGICtrlUtilidades.Funciones.Cl_Mail;

namespace HGICtrlFormatos.Informes
{
	public class Cl_Informes
	{
		public ModeloAutenticacion autenticacion;
		public XtraReport Inf;
		public Cl_Informes(XtraReport Informe, ModeloAutenticacion modelo_auth)
		{
			autenticacion = modelo_auth;
			Inf = Informe;
		}

		public struct CamposInf
		{
			public string Nombre;
			public string Campo;
			public int Izq;
			public int Arr;
			public int Alto;
			public int Ancho;
			public byte Objeto;
			public byte TipoDato;
			public byte Alin;
			public byte Total;
			public string Fuente;
			public float Tamano;
			public bool Negrilla;
			public int Borde;
			public Color ColorFondo;
			public Color ColorTexto;
			public Color ColorBorde;
			public byte Rotacion;
			public string Formato;
			public bool Crece;
			public bool AjusteLinea;
			public string Script;
		}

		public CamposInf[] ACampos;
		public string StrScript;
		public static string RutaExp = string.Empty;

		public void ImprimeSeccion(GruposReporte PGruposReporte, NivelReporte Pnivel, byte PintNivel, Cl_VariablesGlobales.CamposInf[] VCampos, bool Psalto = false)
		{
			var Campos = new string[5];
			string Orden = "";
			bool Asc = true;
			bool Visible = true;
			Orden = Pnivel.CboOrdenC.Text;
			Asc = Pnivel.ChkAsc.Checked;
			Visible = Pnivel.ChkMuestra.Checked;

			if ((Pnivel.CboNivel.Text).Length == 0)
			{
				return;
			}

			//JAFM Asc = !Asc;
			try
			{

				Campos[1] = "StrCodigo" + PintNivel;
				Campos[2] = "StrDescripcion" + PintNivel;
				Campos[3] = "StrOrden" + PintNivel;
				Campos[4] = "StrDescripcion3" + PintNivel;
			}
			catch (Exception)
			{
			}

			string POrden = "";
			try
			{
				if (PintNivel == PGruposReporte.VUltimo)
				{
					switch (Orden)
					{
						case "":
						case "Codigo":
							{
								POrden = "StrCodigo" + PintNivel;
								break;
							}

						case "Descripcion":
							{
								POrden = "StrDescripcion" + PintNivel;
								break;
							}

						case "Descripcion3":
							{
								POrden = "StrCampo3" + PintNivel;
								break;
							}

						case "Fecha":
							{
								POrden = "StrCampo1" + PintNivel;
								break;
							}

						case "Orden":
							{
								POrden = "StrOrden" + PintNivel;
								break;
							}

						default:
							{
								POrden = Orden;
								break;
							}
					}
					CrearDetalle("Detalle", POrden, Asc, 5, Pnivel.PbolImprime, Pnivel.ChkSp.Checked, Psalto, 1);
				}
				else
				{
					CrearGrupo("Grupo" + PintNivel, false, Visible, Campos, Orden, Asc, PintNivel, 5, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked);
				}
			}
			catch (Exception ex)
			{
				var error = ex;
			}
		}

		public void ImprimeDetNewSoloGrupo(GruposReporte PGrupoNivel, NivelReporte Pnivel, byte PintNivel, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			string[] Campos = new string[3];
			string POrden = "";
			bool PAsc = true;
			switch (PintNivel)
			{
				case 1:
					{
						POrden = PGrupoNivel.Nivel1.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel1.ChkAsc.Checked;
						break;
					}

				case 2:
					{
						POrden = PGrupoNivel.Nivel2.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel2.ChkAsc.Checked;
						break;
					}

				case 3:
					{
						POrden = PGrupoNivel.Nivel3.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel3.ChkAsc.Checked;
						break;
					}

				case 4:
					{
						POrden = PGrupoNivel.Nivel4.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel4.ChkAsc.Checked;
						break;
					}

				case 5:
					{
						POrden = PGrupoNivel.Nivel5.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel5.ChkAsc.Checked;
						break;
					}

				case 6:
					{
						POrden = PGrupoNivel.Nivel6.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel6.ChkAsc.Checked;
						break;
					}

				case 7:
					{
						POrden = PGrupoNivel.Nivel7.CboOrdenC.Text;
						PAsc = PGrupoNivel.Nivel7.ChkAsc.Checked;
						break;
					}
			}
			PAsc = !(PAsc);
			try
			{
				// Campos(1) = StrCampo1
				// Campos(2) = StrCampo2
				Campos[1] = "StrCodigo" + PintNivel;
				Campos[2] = "StrDescripcion" + PintNivel;
			}
			// Campos(3) = "StrOrden" & PintNivel
			catch (Exception ex)
			{
			}
		}

		public void CrearGrupo(string PstrGrupo, bool PUltNivel, bool PVisible, string[] PCampo, string Porden, bool PAsc, byte PNivel, int PintAlto, bool PbolSaltaPagina, bool PbolRepiteEnPagina)
		{
			var Grupo = new DevExpress.XtraReports.UI.GroupHeaderBand();
			bool OrdenaCodDes = false;
			var EstiloPar = new DevExpress.XtraReports.UI.XRControlStyle();
			var EstiloImPar = new DevExpress.XtraReports.UI.XRControlStyle();
			Inf.StyleSheet.Add(EstiloPar);
			Inf.StyleSheet.Add(EstiloImPar);
			EstiloPar.Name = "EstiloPar" + PNivel;
			EstiloImPar.Name = "EstiloImPar";
			EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar;
			EstiloImPar.BackColor = Cl_VariablesGlobales.ColorIFondo;
			Grupo.StyleName = "EstiloImPar";
			Grupo.StylePriority.UseBackColor = true;
			Grupo.EvenStyleName = "EstiloImPar";
			Grupo.Visible = PVisible;
			var switchExpr = Porden;
			switch (switchExpr)
			{
				case "Codigo":
					{
						PCampo[0] = PCampo[1];
						Porden = PCampo[1];
						OrdenaCodDes = true;
						break;
					}

				case "Descripcion":
					{
						PCampo[0] = PCampo[2];
						Porden = PCampo[2];
						OrdenaCodDes = true;
						break;
					}

				case "Orden":
					{
						PCampo[0] = PCampo[3];
						Porden = PCampo[3];
						OrdenaCodDes = true;
						break;
					}

				default:
					{
						break;
					}

					// PCampo(0) = ""
			}

			int j;
			Grupo.Height = PintAlto;
			Grupo.Name = PstrGrupo;
			var loopTo = PCampo.Length - 1;
			for (j = 0; j <= loopTo; j++)
			{
				try
				{
					if ((PCampo[j]).Length > 0)
					{
						var Campogrupo = new DevExpress.XtraReports.UI.GroupField();
						Campogrupo.FieldName = PCampo[j];
						Grupo.GroupFields.Add(Campogrupo);
					}
				}
				catch (Exception)
				{
				}
			}

			Grupo.SortingSummary.Enabled = true;
			Grupo.SortingSummary.FieldName = Porden;
			if (OrdenaCodDes == true)
			{
				Grupo.SortingSummary.Function = SortingSummaryFunction.Custom;
			}
			else
			{
			}

			if (PAsc)
			{
				Grupo.SortingSummary.SortOrder = XRColumnSortOrder.Ascending;
			}
			else
			{
				Grupo.SortingSummary.SortOrder = XRColumnSortOrder.Descending;
			}

			// Grupo.Level = PNivel - 1  En la version 18, el nivel genera conflicto.
			Grupo.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail;
			Grupo.RepeatEveryPage = PbolRepiteEnPagina;
			if (PbolSaltaPagina == true)
			{
				if (PUltNivel)
				{
					this.StrScript += "Private Sub " + Grupo.Name + "Before(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs)" + System.Environment.NewLine;
					this.StrScript += "Valor +=1" + System.Environment.NewLine;
					this.StrScript += "If Valor Mod 2 = 0 Then" + System.Environment.NewLine;
					this.StrScript += "   " + Grupo.Name + ".StyleName = \"EstiloImPar\"" + System.Environment.NewLine;
					this.StrScript += "Else" + System.Environment.NewLine;
					this.StrScript += "   " + Grupo.Name + ".StyleName = \"EstiloPar\"" + System.Environment.NewLine;
					this.StrScript += "End If" + System.Environment.NewLine;

					this.StrScript += "End Sub" + System.Environment.NewLine;
				}
				else
				{
					Grupo.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand;
				}
			}

			Inf.Bands.Add(Grupo);
			var loopTo1 = ACampos.Length - 1;
			for (j = 0; j <= loopTo1; j++)
				CrearCampoGrupo(ref Grupo, PNivel, ACampos[j].Nombre, ACampos[j].Campo, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);

			Grupo.Scripts.OnBeforePrint = Grupo.Name + "Before";
		}

		private void CrearCampoGrupo(ref DevExpress.XtraReports.UI.GroupHeaderBand Banda, byte Pnivel, string PNombre, string PCampo, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		{
			dynamic Campo = null;
			try
			{
				AdicionarCampo(2, Pnivel, ref Campo, PCampo, PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
				Banda.Controls.Add((XRControl)Campo);
			}
			catch (Exception ex)
			{
				var error = ex;
			}
		}

		public void CrearTotal(string PstrTotal, int PintAlto, CamposInf[] ApCampos)
		{
			var Total = new DevExpress.XtraReports.UI.ReportFooterBand();
			int j;
			Total.Height = PintAlto;
			Total.Name = PstrTotal;
			Inf.Bands.Add(Total);
			var loopTo = ACampos.Length - 1;
			for (j = 0; j <= loopTo; j++)
				try
				{
					CrearCampoTotal(ref Total, 0, ACampos[j].Campo, ACampos[j].Nombre, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
				}
				catch (Exception exception)
				{
					throw;
				}


		}

		private void CrearCampoTotal(ref DevExpress.XtraReports.UI.ReportFooterBand Banda, byte Pnivel, string PCampo, string PNombre, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		{
			object Campo = null;
			AdicionarCampo(4, Pnivel, ref Campo, PCampo, "T" + PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
			Banda.Controls.Add((XRControl)Campo);
		}

		public void CrearTotalGrupo1(string PstrGrupo, byte PNivel, int PintAlto, bool PbolNegrilla, CamposInf[] ACampos)
		{
			DevExpress.XtraReports.UI.GroupFooterBand Grupo = new DevExpress.XtraReports.UI.GroupFooterBand();
			// Dim Grupo As New DevExpress.XtraReports.UI.GroupFooterUnion
			int j;
			Grupo.Height = PintAlto;
			Grupo.Name = PstrGrupo;
			Grupo.GroupUnion = GroupFooterUnion.None;

			Grupo.Level = PNivel;

			// Grupo.RepeatEveryPage = True

			Inf.Bands.Add(Grupo);
			for (j = 0; j <= ACampos.Length - 1; j++)
				CrearCampoTotalGrupo(ref Grupo, PNivel, ACampos[j].Nombre, ACampos[j].Campo, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
		}

		private void CrearCampoTotalGrupo(ref GroupFooterBand Banda, byte Pnivel, string PNombre, string PCampo, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, Color PColorFondo, Color PcolorTexto, Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		{
			object Campo = null;
			try
			{
				AdicionarCampo(2, Pnivel, ref Campo, PCampo, PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
				Banda.Controls.Add((XRControl)Campo);
			}
			catch (Exception ex)
			{
			}
		}

		public void CrearDetalle(string PstrDetalle, string PstrCampoOrden, bool PAsc, int PintAlto, bool PbolVisible, bool PBolEstilo, bool PbolSalto, int PColumnas)
		{
			var Detalle = new DevExpress.XtraReports.UI.DetailBand();
			var Campogrupo = new DevExpress.XtraReports.UI.GroupField();
			int j;
			try
			{
				var EstiloPar = new DevExpress.XtraReports.UI.XRControlStyle();
				Campogrupo.FieldName = PstrCampoOrden;
				if (PAsc)
				{
					Campogrupo.SortOrder = XRColumnSortOrder.Ascending;
				}
				else
				{
					Campogrupo.SortOrder = XRColumnSortOrder.Descending;
				}

				if (PbolSalto)
				{
					Detalle.PageBreak = PageBreak.AfterBand;
				}

				if (PColumnas > 1)
				{
					Detalle.MultiColumn.ColumnCount = PColumnas;
					Detalle.MultiColumn.Mode = MultiColumnMode.UseColumnCount;
					Detalle.MultiColumn.ColumnSpacing = 10;
					Detalle.MultiColumn.Layout = ColumnLayout.AcrossThenDown;
				}

				if (PBolEstilo)
				{
					Inf.StyleSheet.Add(EstiloPar);
					EstiloPar.Name = "EstiloPar";
					EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar;
					Detalle.Styles.EvenStyle = EstiloPar;
				}

				Detalle.Height = PintAlto;
				Detalle.Name = "Detalle";
				if (!string.IsNullOrEmpty(PstrCampoOrden))
				{
					Detalle.SortFields.Add(Campogrupo);
				}

				Inf.Bands.Add(Detalle);
				try
				{
					var loopTo = ACampos.Length - 1;
					for (j = 0; j <= loopTo; j++)
						CrearCampoDet(ref Detalle, 1, ACampos[j].Nombre, ACampos[j].Campo, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
				}
				catch (Exception ex)
				{
					var error = ex;
					//JAFM Cl_Funciones.DesplegarError(ex);
				}

				Detalle.Visible = PbolVisible;
			}
			catch (Exception ex)
			{
				var error = ex;
				//JAFM Cl_Funciones.DesplegarError(ex);
			}
		}



		private void CrearCampoDet(ref DevExpress.XtraReports.UI.DetailBand Banda, byte Pnivel, string PNombre, string PCampo, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		{
			dynamic Campo = null;
			AdicionarCampo(3, Pnivel, ref Campo, PCampo, "D" + PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
			Banda.Controls.Add((XRControl)Campo);
		}




		//public void CrearEnc(string PstrEncabezado, int PintAlto, string PstrInforme, string PstrCaracteristicas, List<CamposInf> ApCampos, bool PBolDefault, bool PBolPaginacion, string PFuente, float PTamano, bool PBolLogo = true)
		public void CrearEnc(string PstrEncabezado, int PintAlto, string PstrInforme, string PstrCaracteristicas, CamposInf[] ApCampos, bool PBolDefault, bool PBolPaginacion, string PFuente, float PTamano, bool PBolLogo = true)
		{
			var Encabezado = new DevExpress.XtraReports.UI.PageHeaderBand();
			bool PoneLogo;
			string Nit;
			int Izq;
			int j;
			Encabezado.Height = PintAlto;
			Encabezado.Name = PstrEncabezado;



			Ctrl_Empresas empresa = new Ctrl_Empresas(autenticacion);

			TblEmpresas tblempresa = empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

			PoneLogo = (tblempresa.LogoEnInformes == 1) ? true : false;//   ;//JAFMCl_FuncionesBD.GetEmpresaCampoBoolean("LogoEnInformes");
			if (PBolLogo == false)
			{
				PoneLogo = false;
			}

			Izq = 0;
			if (PBolDefault)
			{
				if (PoneLogo)
				{
					CrearCampoEnc(ref Encabezado, 0, "Logo", "Logo", 1, 1, 150, 78, 4, 0, 0, 0, PFuente, PTamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
					Izq = 152;
				}

				try
				{
					Nit = string.Format(tblempresa.StrNit, "#,###");
				}
				catch (Exception)
				{
					Nit = "Invalido";
				}

				Nit += "-" + tblempresa.StrDV;
				//JAFM CrearCampoEnc(Encabezado, 0, Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa"), "Empresa", Izq, 0, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
				CrearCampoEnc(ref Encabezado, 0, tblempresa.StrEmpresa, "Empresa", Izq, 0, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
				CrearCampoEnc(ref Encabezado, 0, "Nit  " + Nit, "Nit", Izq, 20, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
				CrearCampoEnc(ref Encabezado, 0, PstrInforme, "Informe", Izq, 40, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
				CrearCampoEnc(ref Encabezado, 0, PstrCaracteristicas, "Caracteristicas", Izq, 60, 600, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
				Izq = 700;
				if (Inf.Landscape)
				{
					if (Inf.PaperKind == System.Drawing.Printing.PaperKind.Legal)
					{
						Izq = 1240;
					}
					else
					{
						Izq = 950;
					}
				}

				if (PBolPaginacion)
				{
					CrearCampoEnc(ref Encabezado, 0, "Fecha", "FechaPag", Izq, 0, 100, 20, 3, 2, 1, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
					CrearCampoEnc(ref Encabezado, 0, "Hora", "HoraPag", Izq, 20, 100, 20, 3, 3, 1, 0, PFuente, PTamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
					CrearCampoEnc(ref Encabezado, 0, "Pagina", "PaginaPag", Izq, 40, 100, 20, 3, 4, 1, 0, PFuente, PTamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
				}
			}

			Inf.Bands.Add(Encabezado);
			var loopTo = ACampos.Length - 1;
			for (j = 0; j <= loopTo; j++)
				CrearCampoEnc(ref Encabezado, 0, ACampos[j].Campo, ACampos[j].Nombre, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorTexto, ACampos[j].ColorBorde, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
		}

		public void CrearGrupoAnt(string PstrGrupo, string PstrCampo1, string PstrCampo2, byte PNivel, int PintAlto, bool PbolNegrilla, bool PbolSaltaPagina, bool PbolRepiteEnPagina, CamposInf[] ApCampos)
		{
			GroupHeaderBand Grupo = new GroupHeaderBand();
			GroupField Campogrupo1 = new GroupField();
			GroupField Campogrupo2 = new GroupField();

			int j;

			Grupo.Height = PintAlto;
			Grupo.Name = PstrGrupo;
			Campogrupo1.FieldName = PstrCampo1;
			Campogrupo2.FieldName = PstrCampo2;

			Grupo.GroupFields.Add(Campogrupo1);
			Grupo.GroupFields.Add(Campogrupo2);

			Grupo.Level = PNivel;

			Grupo.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail;
			Grupo.RepeatEveryPage = PbolRepiteEnPagina;

			if (PbolSaltaPagina == true)
				Grupo.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand;
			Inf.Bands.Add(Grupo);
			for (j = 0; j <= ACampos.Length - 1; j++)
				CrearCampoGrupo(ref Grupo, PNivel, ACampos[j].Nombre, ACampos[j].Campo, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
		}


		public void LlenarArr(Cl_VariablesGlobales.CamposInf Campos, string PCampo, int Arr, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, double PTamano, bool PNegrilla, int PBorde, System.Drawing.Color PColorFondo, System.Drawing.Color PColorTexto, System.Drawing.Color PColorBorde, byte PRotacion, string PFormato, bool PCrece, string PScript = "", bool PAjusteLinea = false)
		{
			int j;
			try
			{
				if (Campos.Ancho == 0)
				{
					return;
				}

				j = ACampos.Length;
				Array.Resize(ref ACampos, j + 1);
				ACampos[j].Campo = PCampo;
				ACampos[j].Nombre = PCampo;
				ACampos[j].Izq = Campos.Izquierda;
				ACampos[j].Arr = Arr;
				ACampos[j].Ancho = Campos.Ancho;
				ACampos[j].Alto = Alto;
				ACampos[j].Objeto = PObjeto;
				ACampos[j].TipoDato = PTipoDato;
				ACampos[j].Alin = PAlin;
				// ACampos[j].Fuente = PFuente
				// ACampos[j].Tamano = PTamano
				ACampos[j].Fuente = Cl_VariablesGlobales.FuenteInf.Name;
				ACampos[j].Tamano = Cl_VariablesGlobales.FuenteInf.Size;
				ACampos[j].Negrilla = PNegrilla;
				ACampos[j].Borde = PBorde;
				ACampos[j].ColorFondo = PColorFondo;
				ACampos[j].ColorTexto = PColorTexto;
				ACampos[j].ColorBorde = PColorBorde;
				ACampos[j].Rotacion = PRotacion;
				ACampos[j].Total = PTotal;
				ACampos[j].Formato = PFormato;
				ACampos[j].Crece = PCrece;
				ACampos[j].AjusteLinea = PAjusteLinea;
				ACampos[j].Script = PScript;
			}
			catch (Exception ex)
			{
				var error = ex;
				//JAFM Cl_Funciones.DesplegarError(ex);
			}
		}

		/// <summary>
		/// Llena el arreglo con los campos para el informe
		/// </summary>
		/// <param name="Campos">Campos</param>
		/// <param name="PCampo">Campo</param>
		/// <param name="PNombre"></param>
		/// <param name="Arr"></param>
		/// <param name="Alto">Alto</param>
		/// <param name="PObjeto">0 Label, 1 Campo, 2 Linea, 3 PageInfo, 4 Imagen, 5 Shape, 6 Codigo Barra, 7 Campo Calculado , 8 Texto Enriquecido, 9 CheckBox, 10 Salto de pag</param>
		/// <param name="PTipoDato">0 Texto, 1 Numero, 2 Fecha, 3 Hora (PI), 4 Pagina (PI), 5 Rectangulo Ov (sh), 6 Rectangula (Sh)</param>
		/// <param name="PAlin">0 Izquierda, 1 Derecha, 2 Centro, 3 Justificado</param>
		/// <param name="PTotal">1 Suma, 2 Promedio, 3 Máximo, 4 Mínimo, 5 Cuenta, 6 Porcentaje, 11 Suma Dif, 15 Cuenta Dif</param>
		/// <param name="PFuente">Fuente</param>
		/// <param name="PTamano">Tamaño</param>
		/// <param name="PNegrilla">True o False</param>
		/// <param name="PBorde">0 Ninguno, 1 Izquierda, 2 Arriba, 4 Derecha, 8 Abajo, 15 todo, 14 Izquieda-Derecha, 28 Arriba-Abajo, 29 Izquieda-Derecha-Arriba</param>
		/// <param name="PColorFondo">Color de fondo</param>
		/// <param name="PColorTexto">Color de texto</param>
		/// <param name="PColorBorde">Color de borde</param>
		/// <param name="PRotacion">Rotación</param>
		/// <param name="PFormato">Formato</param>
		/// <param name="PCrece">True o False</param>
		/// <param name="PScript">Script</param>
		/// <param name="PAjusteLinea">True o False</param>
		public void LlenarArr(Cl_VariablesGlobales.CamposInf Campos, string PCampo, string PNombre, int Arr, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, double PTamano, bool PNegrilla, int PBorde, System.Drawing.Color PColorFondo, System.Drawing.Color PColorTexto, System.Drawing.Color PColorBorde, byte PRotacion, string PFormato, bool PCrece, string PScript = "", bool PAjusteLinea = false)
		{
			int j;
			try
			{
				if (Campos.Ancho == 0)
				{
					return;
				}

				j = ACampos.Length;
				Array.Resize(ref ACampos, j + 1);
				ACampos[j].Nombre = PNombre;
				ACampos[j].Campo = PCampo;
				ACampos[j].Izq = Campos.Izquierda;
				ACampos[j].Arr = Arr;
				ACampos[j].Ancho = Campos.Ancho;
				ACampos[j].Alto = Alto;
				ACampos[j].Objeto = PObjeto;
				ACampos[j].TipoDato = PTipoDato;
				ACampos[j].Alin = PAlin;
				// ACampos[j].Fuente = PFuente
				// ACampos[j].Tamano = PTamano

				ACampos[j].Fuente = Cl_VariablesGlobales.FuenteInf.Name;
				ACampos[j].Tamano = Cl_VariablesGlobales.FuenteInf.Size;
				ACampos[j].Negrilla = PNegrilla;
				ACampos[j].Borde = PBorde;
				ACampos[j].ColorFondo = PColorFondo;
				ACampos[j].ColorTexto = PColorTexto;
				ACampos[j].ColorBorde = PColorBorde;
				ACampos[j].Rotacion = PRotacion;
				ACampos[j].Total = PTotal;
				ACampos[j].Formato = PFormato;
				ACampos[j].Crece = PCrece;
				ACampos[j].AjusteLinea = PAjusteLinea;
				ACampos[j].Script = PScript;
			}
			catch (Exception ex)
			{
				var error = ex;
				//JAFM Cl_Funciones.DesplegarError(ex);
			}
		}


		public void SetAnchoCampo(ref Cl_VariablesGlobales.CamposInf[] Campo, int J, int Ancho)
		{
			Campo[J].Ancho = Ancho;
			if (J > 1)
			{
				Campo[J].Izquierda = Campo[J - 1].Izquierda + Campo[J - 1].Ancho;
			}
			else
			{
				Campo[J].Izquierda = 0;
			}
		}


		public void Horizontal(bool Aplica)
		{
			Inf.Landscape = Aplica;
		}

		private void CrearCampoEnc(ref DevExpress.XtraReports.UI.PageHeaderBand Banda, byte Pnivel, string PCampo, string PNombre, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		{
			//object Campo = null;
			dynamic Campo = null;
			try
			{
				PCampo = PCampo.ToUpper();
				AdicionarCampo(1, Pnivel, ref Campo, PCampo, "E" + PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
				Banda.Controls.Add((XRControl)Campo);
			}
			catch (Exception ex)
			{
				var datos = ex;
				//jafm Cl_Funciones.DesplegarError(ex);
			}
		}

		//JAFM private void AdicionarCampo(byte PSeccion, byte PNivel, ref dynamic Campo, string PCampo, string PNombre, BindingSource Lector, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PBolNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		private void AdicionarCampo(byte PSeccion, byte PNivel, ref dynamic Campo, string PCampo, string PNombre, DataSet Lector, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PBolNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
		{


			switch (PObjeto)
			{
				case 0:
					{
						Campo = new DevExpress.XtraReports.UI.XRLabel();
						Campo.BackColor = PColorFondo;
						Campo.Text = PCampo;
						break;
					}

				case 1:
					{
						var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
						Campo = new DevExpress.XtraReports.UI.XRLabel();
						Campo.Name = PNombre;

						Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Text", Lector, PCampo));
						Campo.CanGrow = false;
						Campo1.ProcessDuplicatesTarget = (ProcessDuplicatesTarget)ValueSuppressType.Suppress;
						Campo.Text = PCampo;
						var datos = Campo.Value;
						break;
					}

				// Campo.BackColor = PColorFondo

				case 2:
					{
						Campo = new DevExpress.XtraReports.UI.XRLine();
						break;
					}

				case 3:
					{
						Campo = new DevExpress.XtraReports.UI.XRPageInfo();
						Campo.Text = PCampo;
						break;
					}

				case 4:
					{
						Campo = new DevExpress.XtraReports.UI.XRPictureBox();
						var switchExpr = PCampo.ToUpper();
						switch (switchExpr)
						{
							case "LOGO":
								{
									//JAFM Campo.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0);
									Ctrl_Empresas empresa = new Ctrl_Empresas(autenticacion);

									var bytes = empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa).Logo;
									var ms = new MemoryStream(bytes);
									Bitmap bm;
									bm = new Bitmap(ms);
									Campo.Image = bm;
									break;
								}

							case "LOGO1":
								{
									//JAFM Campo.Image = Cl_FuncionesArchivos.GetLogoEmpresa(1);
									break;
								}

							default:
								{
									//JAFM Campo.Image = Cl_FuncionesArchivos.GetImagendeArchivo(PCampo);
									break;
								}
						}

						switch (PTipoDato)
						{
							case 0:
								{
									Campo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
									break;
								}

							default:
								{
									Campo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Normal;
									break;
								}
						}

						Campo.Text = PCampo;
						break;
					}

				case 5:
					{
						Campo = new DevExpress.XtraReports.UI.XRShape();
						Campo.Text = PCampo;
						break;
					}

				case 6:
					{
						var Campo1 = new DevExpress.XtraReports.UI.XRBarCode();
						Campo = new DevExpress.XtraReports.UI.XRBarCode();
						Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Text", Lector, PCampo));
						Campo.Text = PCampo;
						break;
					}

				case 7:
					{
						var Campo1 = new DevExpress.XtraReports.UI.CalculatedField();
						Campo1 = new DevExpress.XtraReports.UI.CalculatedField();
						Campo1.DisplayName = PNombre;
						Campo1.Expression = PCampo;
						Campo1.FieldType = DevExpress.XtraReports.UI.FieldType.Float;
						Campo1.Name = PNombre;
						Campo1.DisplayName = PNombre;
						Inf.CalculatedFields.Add(Campo1);
						Campo = new DevExpress.XtraReports.UI.XRLabel();
						Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Text", Lector, Campo1.Name));
						Campo.Text = PCampo;
						break;
					}
				// Campo.BackColor = PColorFondo
				case 8:
					{
						Campo = new DevExpress.XtraReports.UI.XRRichText();
						Campo.BackColor = PColorFondo;
						Campo.Text = PCampo;
						break;
					}

				case 9:
					{
						var Campo1 = new DevExpress.XtraReports.UI.XRCheckBox();
						Campo = new DevExpress.XtraReports.UI.XRCheckBox();
						Campo.BackColor = PColorFondo;
						Campo.Text = "";
						Campo.TextAlignment = TextAlignment.BottomLeft;
						switch (PAlin)
						{
							case 0:
								{
									Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near;
									break;
								}

							case 1:
								{
									Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
									break;
								}

							case 2:
								{
									Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Center;
									break;
								}

							case 3:
								{
									Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
									break;
								}
						}
						// Campo.GlyphAlignment = PAlin



						Campo.Name = PNombre;
						Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Checked", Lector, PCampo));
						break;
					}

				case 10:
					{
						var Campo1 = new DevExpress.XtraReports.UI.XRPageBreak();
						Campo = new DevExpress.XtraReports.UI.XRPageBreak();
						break;
					}


					// Campo.BackColor = PColorFondo
					// Campo.Text = PCampo


			}

			try
			{
				Campo.Location = new System.Drawing.Point(izq, Arr);
				Campo.Size = new System.Drawing.Size(Ancho, Alto);
			}
			catch (Exception ex)
			{
				var error = ex;
			}

			switch (PAlin)
			{
				case 0:
					{
						var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
						Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
						break;
					}
				// Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
				case 1:
					{
						Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomRight;
						break;
					}
				// Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
				case 2:
					{
						Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomCenter;
						break;
					}
				// Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
				case 3:
					{
						Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomJustify;
						break;
					}
					// Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify

			}

			if (PTotal > 0)
			{
				switch (PSeccion)
				{
					case 2:
						{
							Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
							break;
						}

					case 4:
						{
							Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
							break;
						}

					case 5:
						{
							Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
							break;
						}
				}

				if (!string.IsNullOrEmpty(PFormato))
				{
					Campo.Summary.FormatString = "{0:" + PFormato + "}";
				}
				else
				{
					Campo.Summary.FormatString = "{0:#,#}";
				}
			}

			var Campo2 = new DevExpress.XtraReports.UI.XRLabel();
			switch (PTotal)
			{
				case 1:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Sum;
						break;
					}

				case 2:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg;
						break;
					}

				case 3:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Max;
						break;
					}

				case 4:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Min;
						break;
					}

				case 5:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Count;
						break;
					}

				case 6:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Percentage;
						Campo.Summary.Running = SummaryRunning.Group;
						break;
					}

				case 11:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DSum;
						break;
					}

				case 12:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DAvg;
						break;
					}

				case 15:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DCount;
						break;
					}

				case 20:
					{
						Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Custom;
						break;
					}
			}

			if (Pborde > 0)
			{
				switch (PTipoDato)
				{
					case 0:
					case 1:
					case 2:
					case 3:
						{
							DevExpress.XtraPrinting.BorderSide borde;

							// borde = CType(DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right, DevExpress.XtraPrinting.BorderSide)

							var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
							switch (Pborde)
							{
								case 1:
									{
										Campo.Borders = DevExpress.XtraPrinting.BorderSide.Left;
										break;
									}
								case 2:
									{
										//Arriba
										Campo.Borders = DevExpress.XtraPrinting.BorderSide.Top;
										break;
									}
								case 4:
									{
										//Derecha
										Campo.Borders = DevExpress.XtraPrinting.BorderSide.Right;
										break;
									}
								case 8:
									{
										//Abajo
										Campo.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
										break;
									}
								case 14:
									{
										borde = (DevExpress.XtraPrinting.BorderSide)(DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right);
										Campo.Borders = borde;
										break;
									}
								case 15:
									{
										Campo.Borders = DevExpress.XtraPrinting.BorderSide.All;
										break;
									}

								case 28:
									{
										//Arriba y Abajo
										borde = (DevExpress.XtraPrinting.BorderSide)(DevExpress.XtraPrinting.BorderSide.Top | DevExpress.XtraPrinting.BorderSide.Bottom);
										Campo.Borders = borde;
										break;
									}

								case 29:
									{
										borde = (DevExpress.XtraPrinting.BorderSide)(DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Top);
										Campo.Borders = borde;
										break;
									}

								default:
									{
										Campo.Borders = Pborde;
										break;
									}


									// se quita para que no crezca en los maestros
									// PBolCrece = True




							}

							break;
						}
				}
			}

			switch (PTipoDato)
			{
				case 1:
					{
						switch (PObjeto)
						{
							case 0:
								{
									var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
									if (!string.IsNullOrEmpty(PFormato))
									{
									}
									// Campo.FormatString = "{0:" & PFormato1 & "}"
									// Campo.Text = String.Format(PFormato1, Campo.Text)

									// Convert.ToDouble(this.GetCurrentColumnValue("FieldName")).ToString("c2");
									else
									{
										Campo.Summary.FormatString = "{0:#,#}";
									}

									break;
								}

							case 1:
							case 7:
								{
									if (!string.IsNullOrEmpty(PFormato))
									{
										Campo.DataBindings[0].FormatString = "{0:" + PFormato + "}";
										var texto = Campo.Text;
										var valor = Campo.Value;
									}
									else
									{
										Campo.DataBindings[0].FormatString = "{0:#,#}";
									}

									break;
								}

							default:
								{
									break;
								}
						}

						break;
					}

				case 2:
					{
						if (PObjeto == 3)
						{
							try
							{
								Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
								Campo.Format = "{0:yyyy-MM-dd}";
							}
							catch (Exception ex)
							{
								var error = ex;
							}
						}
						else if (!string.IsNullOrEmpty(PFormato))
						{
							Campo.DataBindings[0].FormatString = "{0:" + PFormato + "}";
							var texto = Campo.Text;
							var valor = Campo.Value;
						}
						else
						{
							Campo.DataBindings[0].FormatString = "{0:yy-MM-dd}";
							var texto = Campo.Text;
							var valor = Campo.Value;
						}

						break;
					}

				case 3:
					{
						// Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
						// Campo.format = "{0:hh:mm tt}"


						if (PObjeto == 3)
						{
							Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
							Campo.Format = "{0:hh:mm tt}";
						}
						else if (!string.IsNullOrEmpty(PFormato))
						{
							Campo.DataBindings[0].FormatString = "{0:" + PFormato + "}";
							var texto = Campo.Text;
							var valor = Campo.Value;
						}
						else
						{
							Campo.DataBindings[0].FormatString = "{0:hh:mm tt}";
							var texto = Campo.Text;
							var valor = Campo.Value;
						}

						break;
					}

				case 4:
					{
						Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.NumberOfTotal;
						Campo.Format = "Página {0} de {1}";
						break;
					}

				case 5:
					{
						var Rectangulo = new DevExpress.XtraPrinting.Shape.ShapeRectangle();
						Rectangulo.Fillet = 10;
						Campo.Shape = Rectangulo;
						break;
					}

				case 6:
					{
						var Rectangulo = new DevExpress.XtraPrinting.Shape.ShapeRectangle();
						Rectangulo.Fillet = 0;
						Campo.Shape = Rectangulo;
						break;
					}
			}

			if (string.IsNullOrEmpty(PFuente))
			{
				PFuente = "Arial";
			}

			if (PTamano == 0)
			{
				PTamano = 7.5F;
			}

			if (PBolNegrilla)
			{
				try
				{
					Campo.Font = new System.Drawing.Font(PFuente, PTamano, FontStyle.Bold);
				}
				catch (Exception)
				{
				}
			}
			else
			{
				Campo.Font = new System.Drawing.Font(PFuente, PTamano);
			}

			try
			{
				Campo.Name = PNombre;
			}
			catch (Exception)
			{
			}


			// Dim Carateres() As String = {".", ",", "#"}
			// Campo.Name = Cl_FuncionesTexto.QuitaCaracteres(PNombre, Carateres)


			// Campo.CanShrink = False
			try
			{
				var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
				Campo.CanShrink = false;
				Campo.CanGrow = PCrece;
				Campo.WordWrap = PAjusteLinea;
			}


			// Campo.cangrow = False
			// Campo.WordWrap = False

			// Campo.ProcessDuplicates = ValueSuppressType.Suppress
			catch (Exception ex)
			{
				var error = ex;
			}

			// Dim Campo3 As New DevExpress.XtraReports.UI.XRLabel

			try
			{
				Campo.Scripts.OnPrintOnPage = PScript;
			}
			catch (Exception)
			{
			}

		}



		public static string SelectGNiveles(GruposReporte pGrupoReporte, byte Ptipo)
		{
			string Strsql = "";
			int i;
			switch (Ptipo)
			{
				case 1:
					{
						var loopTo = pGrupoReporte.VItems;
						int j = 1;
						for (i = 0; i <= loopTo - 1; i++)
						{
							// If pGrupoReporte.AGrupoRep(j).Muestra = pGrupoReporte.AGrupoRep(j).Muestra Then
							{

								j = i + 1;
								if (pGrupoReporte.ACampos[i].StrCampoC != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampoC + " as StrCodigo" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampoD != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampoD + " as StrDescripcion" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo1 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo1 + " as StrCampo1" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo2 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo2 + " as StrCampo2" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo3 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo3 + " as StrCampo3" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo4 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo4 + " as StrCampo4" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo5 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo5 + " as StrCampo5" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo6 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo6 + " as StrCampo6" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo7 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo7 + " as StrCampo7" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo8 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo8 + " as StrCampo8" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo9 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo9 + " as StrCampo9" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo10 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo10 + " as StrCampo10" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo11 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo11 + " as StrCampo11" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo12 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo12 + " as StrCampo12" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo13 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo13 + " as StrCampo13" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo14 != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampo14 + " as StrCampo14" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampo15 != "")
								{
									Strsql = Strsql + "," + pGrupoReporte.ACampos[i].StrCampo15 + " as StrCampo15" + j + System.Environment.NewLine;
								}

								if (pGrupoReporte.ACampos[i].StrCampoO != "")
								{
									Strsql += "," + pGrupoReporte.ACampos[i].StrCampoO + " as StrOrden" + j + System.Environment.NewLine;
								}
							}

							// End If
						}

						break;
					}

				case 2:
					{
						var loopTo1 = pGrupoReporte.VItems;
						int j = 1;
						for (i = 0; i <= loopTo1 - 1; i++)
						{
							{
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampoC, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampoD, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo1, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo2, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo3, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo4, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo5, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo6, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo7, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo8, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo9, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo10, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo11, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo12, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo13, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo14, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampo15, ref Strsql);
								EvaluaTextoGrupo(pGrupoReporte.ACampos[i].StrCampoO, ref Strsql);
							}
						}

						break;
					}
			}

			return Strsql;
		}

		public static string SelectGNiv(GruposReporte pGrupoReporte, byte PResta)
		{
			string Strsql = "";
			int j;
			for (j = 0; j <= pGrupoReporte.VUltimo - PResta; j++)
			{
				if (pGrupoReporte.AGrupoRep[j].Muestra == true)
				{
					{
						var withBlock = pGrupoReporte.ACampos[j];
						if (withBlock.StrCampoC.Length > 0)
							Strsql += "," + withBlock.StrCampoC + Environment.NewLine;
						if (withBlock.StrCampoD.Length > 0)
							Strsql += "," + withBlock.StrCampoD + Environment.NewLine;
						if (withBlock.StrCampo1.Length > 0)
							Strsql += "," + withBlock.StrCampo1 + Environment.NewLine;
						if (withBlock.StrCampo2.Length > 0)
							Strsql += "," + withBlock.StrCampo2 + Environment.NewLine;
						if (withBlock.StrCampo3.Length > 0)
							Strsql += "," + withBlock.StrCampo3 + Environment.NewLine;
						if (withBlock.StrCampo4.Length > 0)
							Strsql += "," + withBlock.StrCampo4 + Environment.NewLine;
						if (withBlock.StrCampo5.Length > 0)
							Strsql += "," + withBlock.StrCampo5 + Environment.NewLine;
						if (withBlock.StrCampo6.Length > 0)
							Strsql += "," + withBlock.StrCampo6 + Environment.NewLine;
						if (withBlock.StrCampo7.Length > 0)
							Strsql += "," + withBlock.StrCampo7 + Environment.NewLine;
						if (withBlock.StrCampo8.Length > 0)
							Strsql += "," + withBlock.StrCampo8 + Environment.NewLine;
						if (withBlock.StrCampo9.Length > 0)
							Strsql += "," + withBlock.StrCampo9 + Environment.NewLine;
						if (withBlock.StrCampo10.Length > 0)
							Strsql += "," + withBlock.StrCampo10 + Environment.NewLine;
						if (withBlock.StrCampo11.Length > 0)
							Strsql += "," + withBlock.StrCampo11 + Environment.NewLine;
						if (withBlock.StrCampo12.Length > 0)
							Strsql += "," + withBlock.StrCampo12 + Environment.NewLine;
						if (withBlock.StrCampo13.Length > 0)
							Strsql += "," + withBlock.StrCampo13 + Environment.NewLine;
						if (withBlock.StrCampo14.Length > 0)
							Strsql += "," + withBlock.StrCampo14 + Environment.NewLine;
						if (withBlock.StrCampo15.Length > 0)
							Strsql += "," + withBlock.StrCampo15 + Environment.NewLine;
					}
				}
			}

			return Strsql;
		}

		public static bool EvaluaTextoGrupo(string PTexto, ref string pStrSql)
		{
			bool EvaluaTextoGrupoRet;
			bool Evaluar;
			Evaluar = true;
			EvaluaTextoGrupoRet = true;
			if (string.IsNullOrEmpty(PTexto))
			{
				Evaluar = false;
			}

			if (PTexto == "''")
			{
				Evaluar = false;
			}

			if (PTexto == "''")
			{
				Evaluar = false;
			}

			if (PTexto == "'0'")
			{
				Evaluar = false;
			}

			//JAFM if (string.ToUpper(Strings.Left(PTexto, 3)) == "MIN")
			if (PTexto.ToUpper() == "MIN")
			{
				Evaluar = false;
			}

			if (Evaluar)
			{
				pStrSql += "," + PTexto + System.Environment.NewLine;
			}
			else
			{
			}

			return Evaluar;
		}


		//public static string GetCondCombo(HgiComboTabla hgicombo, string Pcond)
		public static string GetCondCombo(NivelReporte.ComboClass hgicombo, string Pcond)
		{
			string GetCondComboRet;
			GetCondComboRet = "";
			string StrCond = "";
			string Simbolo = string.Empty;
			string Datos;
			string Lista;
			string RangoI;
			string RangoF;
			int Pos;
			if (string.IsNullOrEmpty(Pcond))
			{
				return Pcond;
			}

			//Simbolo = Strings.Left(hgicombo.TxtClave.Text, 1);

			hgicombo.TxtClave.Text = (hgicombo.TxtClave.Text == "") ? "*" : hgicombo.TxtClave.Text;

			try
			{
				Simbolo = hgicombo.TxtClave.Text.Substring(0, 1);
			}
			catch (Exception)
			{
			}

			try
			{
				Datos = hgicombo.TxtClave.Text.Substring(1, 1);
			}
			catch (Exception)
			{
			}

			var switchExpr = hgicombo.TxtClave.Text;
			switch (switchExpr)
			{
				case "*V":
				case "*v":
					{
						if (hgicombo.Tabla == "TblTransacciones")
						{
							StrCond += "And " + Pcond + " IN " + System.Environment.NewLine;
							StrCond += "(Select IntIdTransaccion From TblTransacciones " + System.Environment.NewLine;
							StrCond += "Where  IntEmpresa = " + Cl_VariablesGlobales.EmpresaActual + System.Environment.NewLine;
							StrCond += "And  IntFactura = 1)" + System.Environment.NewLine;
						}

						break;
					}

				default:
					{
						switch (Simbolo)
						{

							case "*":
								{
									break;
								}
							/*JAFM
						case "=":
							{
								StrCond += " And " + Pcond + " = '" + Datos + "'" + System.Environment.NewLine;
								break;
							}

					case "(":
						{
							Lista = "'" + Cl_FuncionesTexto.ReemplazaCaracter(Datos, ",", "','") + "'";
							StrCond += "And " + Pcond + " IN (" + Lista + ")" + System.Environment.NewLine;
							break;
						}

					case ")":
						{
							Lista = "'" + Cl_FuncionesTexto.ReemplazaCaracter(Datos, ",", "','") + "'";
							StrCond += "And " + Pcond + " NOT IN (" + Lista + ")" + System.Environment.NewLine;
							break;
						}

					case "-":
						{
							Pos = Strings.InStr(Datos, "-");
							RangoI = Strings.Left(Datos, Pos - 1);
							RangoF = Strings.Mid(Datos, Pos + 1);
							StrCond += "And (" + Pcond + " >= '" + RangoI + "' And " + Pcond + " <= '" + RangoF + "')" + System.Environment.NewLine;
							break;
						}

					case ".":
						{
							Pos = Strings.InStr(Datos, "-");
							RangoI = Strings.Left(Datos, Pos - 1);
							RangoF = Strings.Mid(Datos, Pos + 1);
							StrCond += "And (" + Pcond + " <'" + RangoI + "' OR " + Pcond + " > '" + RangoF + "')" + System.Environment.NewLine;
							break;
						}

					case ":":
						{
							StrCond += "And " + Pcond + " <> '" + Datos + "'" + System.Environment.NewLine;
							break;
						}

					case ">":
						{
							StrCond += "And " + Pcond + " > '" + Datos + "'" + System.Environment.NewLine;
							break;
						}

					case "<":
						{
							StrCond += "And " + Pcond + " < '" + Datos + "'" + System.Environment.NewLine;
							break;
						}

					case "$":
						{
							if (hgicombo.Tabla == "TblBodegas")
							{
								StrCond += "And " + Pcond + " IN " + System.Environment.NewLine;
								StrCond += "(Select IntIdBodega From TblBodegas " + System.Environment.NewLine;
								StrCond += "Where  IntEstado = " + Datos + System.Environment.NewLine;
								StrCond += ")" + System.Environment.NewLine;
							}

							break;
						}
						*/
							default:
								{
									StrCond += "And " + Pcond + " = '" + hgicombo.TxtClave.Text + "'" + System.Environment.NewLine;
									break;
								}
						}

						break;
					}
			}
			/*/*JAFM
			var switchExpr1 = hgicombo.Tabla;
			switch (switchExpr1)
			{
				
				case "TblBodegas":
					{
						string Bodegas;
						Bodegas = Cl_Versiones.PermisosExtras(3, 0, 0);
						if (Bodegas != "NO")
						{
							StrCond += "And " + Pcond + " IN(" + Bodegas + ")" + System.Environment.NewLine;
						}

						break;
					}
					
				case "TblTransacciones":
					{
						string Transacciones= string.Empty;
						//JAFM Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0);
						if (Transacciones != "NO")
						{
							StrCond += "And " + Pcond + " IN(" + Transacciones + ")" + System.Environment.NewLine;
							
						}

						break;
					}
			}
			*/
			return StrCond;
		}



		public void CrearInforme(ref XtraReport Inf, string StrSql, string NombreInf1, ModeloAutenticacion auth, TblEmpresas tblempresa)
		{
			SqlCommand cmd = new SqlCommand();
			SqlConnection cn = new SqlConnection();

			cn.ConnectionString = string.Format("Data Source={0}; User ID={1}; Password= {2}; Initial Catalog= {3};", auth.BD_Servidor, auth.BD_Usuario, auth.BD_Clave, auth.BD_Nombre);
			cn.Open();

			SqlDataAdapter sqlAdap = new SqlDataAdapter(StrSql, cn);

			DataSet dtset = new DataSet("DatasetInformes");

			dtset.EnforceConstraints = false;
			sqlAdap.FillSchema(dtset, SchemaType.Source, "Datos");
			sqlAdap.Fill(dtset, "Datos");

			//cdm = new Cl_EjecutarSQL();
			//BindingSource lector = new BindingSource();
			int VMizq;
			int VMDer;
			int VMSup;
			int VMInf;
			VMizq = tblempresa.IntMargenIzq;
			VMDer = tblempresa.IntMargenDer;
			VMSup = tblempresa.IntMargenSup;
			VMInf = tblempresa.IntMargenInf;
			Inf.ExportOptions.Xls.TextExportMode = TextExportMode.Text;
			Inf.ExportOptions.Xls.SheetName = "HGI";

			Inf.ExportOptions.Xlsx.TextExportMode = TextExportMode.Text;
			Inf.ExportOptions.Xlsx.SheetName = "HGI";

			Inf.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic;

			Inf.Margins = new System.Drawing.Printing.Margins(VMizq, VMDer, VMSup, VMInf);

			Inf.Name = NombreInf1;
			Inf.Name = "INFORME";
			Inf.PageHeight = 1100;
			Inf.PageWidth = 850;
			//lector.DataSource = cdm.SelectSql(StrSql);
			Inf.DataSource = dtset;
			Inf.Landscape = false;
		}

		/// <summary>
		/// Muestra el informe sin detalle 
		/// </summary>
		/// <param name="PFormato"></param>
		/// <param name="SQL1"></param>
		/// <param name="Reporte"></param>
		/// <param name="PMail"></param>
		/// <param name="PEnvio"></param>
		/// <param name="PDestino"></param>
		/// <param name="Empleado"></param>
		/// <param name="PProceso">Codigo del proceso que llama el envio *=Todos;1=Administrativo;2=Contable;3=Nomina;4CRM</param>
		/// <param name="auth"></param>
		public void ImprimeDocumentoSinSubReporte(int PFormato, string SQL1, ref XtraReport Reporte, bool PMail, int PEnvio, int PDestino, string Empleado, string PProceso, ModeloAutenticacion auth)
		{
			Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);

			try
			{
				Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos");
				
				//Consultamos la Empresa  para tomar el logo
				Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
				TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                try
                {
                    //Eliminamos la columna ya que existe, pero como string
                    Cmd.ds.Tables["Datos"].Columns.Remove("EmpresaLogo");
                    //Creamos la columna EmpresaLogo con tipo de datos byte
                    Cmd.ds.Tables["Datos"].Columns.Add("EmpresaLogo", typeof(byte[]));


                    //Asignamos el logo en byte a cada registro de la consulta
                    foreach (DataRow item in Cmd.ds.Tables["Datos"].Rows)
                    {
                        item["EmpresaLogo"] = empresa.Logo;
                    }
                }
                catch (Exception)
                {
                }
				
				

				Reporte.DataSource = Cmd.ds.Tables["Datos"];
				//Reporte.DataMember = "Datos";

				if (Cmd.ds.Tables["Datos"].Rows.Count > 0)
				{
					try
					{
						Reporte.Watermark.Text = Cmd.ds.Tables[0].Rows[0]["MarcaAgua"].ToString();
					}
					catch (Exception ex) { }

					Reporte.CreateDocument();

					if (PMail)
						DesplegarFormatoLote(ref Reporte, PFormato, PDestino, false, true, PEnvio, Empleado, "", 0, PProceso, auth);
					else
						DesplegarFormato(ref Reporte, PDestino, true, Empleado, false, "0", auth);
				}
				else
					throw new ApplicationException("El Documento no tiene datos");
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}


		public void ImprimeDato(string SQL1, ref XtraReport Reporte, int PDestino, ModeloAutenticacion auth)
		{
			Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
			try
			{
				Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos");
				Reporte.DataSource = Cmd.ds.Tables["Datos"];
				Reporte.DataMember = "Datos";

				if (Cmd.ds.Tables["Datos"].Rows.Count > 0)
				{
					try
					{
						Reporte.Watermark.Text = Cmd.ds.Tables[0].Rows[0]["MarcaAgua"].ToString(); ;
					}
					catch (Exception ex)
					{
					}

					Reporte.CreateDocument();

					DesplegarFormato(ref Reporte, PDestino, true, "0", false, "0", auth);
				}
				else
					throw new ApplicationException("El Documento no tiene datos");
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}


		public void DesplegarFormato(ref XtraReport Reporte, int destino, bool Mostrardialogo, string Ndoc, bool ImpLote, string PTransaccion, ModeloAutenticacion auth)
		{
			// Public Sub DesplegarFormato(ByRef Reporte As InformeDocumentosHgi, ByVal destino As Integer, ByVal Mostrardialogo As Boolean, ByVal Ndoc As String, ByVal ImpLote As Boolean)
			Cursor currentCursor = Cursor.Current;

			try
			{
				Cursor.Current = Cursors.WaitCursor;

				// Reporte.Watermark.Text = "DOCUMENTO ANULADO"
				// Reporte.Watermark.TextDirection = DirectionMode.ForwardDiagonal
				// Reporte.Watermark.Font = New Font(Reporte.Watermark.Font.FontFamily, 40)
				// Reporte.Watermark.ForeColor = Color.Red
				// Reporte.Watermark.ImageTransparency = 150
				// Reporte.Watermark.TextTransparency = 150
				// Reporte.Watermark.ShowBehind = True
				// Reporte.Watermark.PageRange = "1,3-5"

				switch (destino)
				{
					case 0:
						{
							//		AMTR
							//		FrmInforme FrmMuestraInformes = new FrmInforme();
							//		FrmMuestraInformes.PrintControl1.PrintingSystem = Reporte.PrintingSystem;
							//		// Dim ps As PrintingSystemBase = Reporte.PrintingSystem
							//		// ps.SetCommandVisibility()
							//		// FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility(New PrintingSystemCommand() {PrintingSystemCommand.ExportCsv, _
							//		// PrintingSystemCommand.ExportTxt}, CommandVisibility.All)
							//		// FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.ExportPdf, CommandVisibility.None)
							//		FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility({
							//			PrintingSystemCommand.ExportCsv,
							//                   PrintingSystemCommand.ExportTxt,                        PrintingSystemCommand.ExportGraphic,
							//                   PrintingSystemCommand.ExportHtm,                        PrintingSystemCommand.ExportMht,
							//                   PrintingSystemCommand.SendMht,                        PrintingSystemCommand.SendRtf,
							//                   PrintingSystemCommand.SendXls,                        PrintingSystemCommand.SendXlsx,
							//                   PrintingSystemCommand.SendCsv,                        PrintingSystemCommand.SendTxt,
							//                   PrintingSystemCommand.SendGraphic
							//				                   }, CommandVisibility.None);
							//		FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility({
							//			PrintingSystemCommand.ExportPdf,
							//                   PrintingSystemCommand.SendPdf,
							//                   PrintingSystemCommand.ExportRtf,
							//                   PrintingSystemCommand.ExportXlsx
							//}, CommandVisibility.All);

							//		if (ImpLote)
							//		{
							//			FrmMuestraInformes.GExportar.Visible = false;
							//			FrmMuestraInformes.GImprimir.Visible = false;
							//			FrmMuestraInformes.GSetup.Visible = false;
							//			FrmMuestraInformes.GFondoPagina.Visible = false;
							//		}
							//		else
							//		{
							//			FrmMuestraInformes.GExportar.Visible = true;
							//			FrmMuestraInformes.GImprimir.Visible = true;
							//			FrmMuestraInformes.GSetup.Visible = true;
							//			FrmMuestraInformes.GFondoPagina.Visible = true;
							//		}

							//		bool Dialogo = false;
							//		if (Dialogo)
							//		{
							//			// FrmMuestraInformes.MinimizeBox = False
							//			// FrmMuestraInformes.MaximizeBox = False
							//			FrmMuestraInformes.WindowState = FormWindowState.Maximized;
							//			FrmMuestraInformes.ShowDialog();
							//		}
							//		else
							//		{
							//			FrmMuestraInformes.MdiParent = Cl_VariablesGlobales.FormaPpal;
							//			FrmMuestraInformes.Show();
							//		}

							break;
						}

					case 1:
						{
							//Reporte.Print();
							break;
						}
					case 2:
						{
							RutaExp = Cl_Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", auth.App_Parametros.UsuarioCodigoEmpresa), auth.Empresa_Identificacion, "1", auth.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Documento, true) + @"\" + PTransaccion + "-" + Ndoc + ".pdf";

							Reporte.ExportToPdf(RutaExp);
							/*AMTR if (Mostrardialogo & Cl_VariablesGlobales.IdAplicativo < 5)
							{
								Cursor.Current = currentCursor;
								if (Cl_FuncionesForms.MensajeInterrogacion("El documento se exporto exitosamente,Desea Abrir el documento guardado?", false) == DialogResult.Yes)
									Cl_FuncionesArchivos.AbrirArchivo(RutaExp);
							}*/
							break;
						}
					case 3:
						{
							// Dim ruta As String = LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(String.Format("{0}\FacturaElectronica", Cl_VariablesGlobales.RutaDocumentos))
							RutaExp = Cl_Directorio.CrearDirectorio(string.Format(@"{0}\FacturaElectronica", Cl_Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", auth.App_Parametros.UsuarioCodigoEmpresa), auth.Empresa_Identificacion, "1", auth.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Documento, true))) + PTransaccion + "-" + Ndoc + ".pdf";

							Reporte.ExportToPdf(RutaExp);
							break;
						}
				}

				// Si el documento es vacio es por que es un formato anexo de FacturaE, viene del proceso de imprimir y no lo exporta de nuevo, lo hace en el proceso de grabar
				if (Cl_VariablesGlobales.ExportarAlImprimir == true & Ndoc != "")
				{
					RutaExp = Cl_Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", auth.App_Parametros.UsuarioCodigoEmpresa), auth.Empresa_Identificacion, "1", auth.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Documento, true) + @"\" + PTransaccion + "-" + Ndoc + ".pdf";
					Reporte.ExportToPdf(RutaExp);
				}
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
			//AMTR Cl_Funciones.PararBarraProgreso();
		}


		public void DesplegarFormatoLote(ref XtraReport Reporte, int PFormato, int PDestino, bool Mostrardialogo, bool ImpLote, int PEnvio, string PTercero, string PTransaccion, long Pdocumento, string PProceso, ModeloAutenticacion auth, bool PNomFacE = false, string PstrCorreoDestino = "")
		{
			DataTable Dt = new DataTable();
			string EPCuenta = "";
			string EPDeDir = "";
			string EPDeNombre = "";
			string EPPwd = "";
			bool EPSSL = false;
			string EPHostEnvio = "";
			string EPCC = "";
			int EPPuerto = 0;
			string RutaExp = "";
			Cursor currentCursor = Cursor.Current;
			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);
			try
			{
				Cursor.Current = Cursors.WaitCursor;

				switch (PDestino)
				{
					case 0:
						{
							/*AMTR FrmInforme FrmMuestraInformes = new FrmInforme();
							FrmMuestraInformes.PrintControl1.PrintingSystem = Reporte.PrintingSystem;
							if (ImpLote)
							{
								FrmMuestraInformes.GExportar.Visible = false;
								FrmMuestraInformes.GImprimir.Visible = false;
								FrmMuestraInformes.GSetup.Visible = false;
								FrmMuestraInformes.GFondoPagina.Visible = false;
							}
							else
							{
								FrmMuestraInformes.GExportar.Visible = true;
								FrmMuestraInformes.GImprimir.Visible = true;
								FrmMuestraInformes.GSetup.Visible = true;
								FrmMuestraInformes.GFondoPagina.Visible = true;
							}

							bool Dialogo = false;
							if (Dialogo)
							{
								// FrmMuestraInformes.MinimizeBox = False
								// FrmMuestraInformes.MaximizeBox = False
								FrmMuestraInformes.WindowState = FormWindowState.Maximized;
								FrmMuestraInformes.ShowDialog();
							}
							else
							{
								FrmMuestraInformes.MdiParent = Cl_VariablesGlobales.FormaPpal;
								FrmMuestraInformes.Show();
							}*/

							break;
						}
					case 1:
						{
							// 'Reporte.PrintDialog()
							// Valida si la impresora predeterminada  esta  dentro de las permitidas
							// If Cl_Impresoras.GetPermiteImprimir Then
							//AMTR Reporte.Print();
							break;
						}
					case 2:
					case 3:
					case 4:
						{
							//AMTR byte TipoFormato;
							int TipoFormato;
							byte AplFormato;
							string Titulo = "";
							string CuerpoHtml = "";
							string Semestre = "Primer";
							TipoFormato = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntTipo", conexion_sql);

							switch (TipoFormato)
							{
								case 1:
									{
										Titulo = "Envío de Documento";
										CuerpoHtml = "<p> Adjuntamos Documento  " + Pdocumento + "<p>" + Environment.NewLine;
										// If Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, Pdocumento, "StrFacturaECufe") <> "0" And Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, Pdocumento, "StrFacturaECufe") <> "" Then
										// AdJunto += "http://facturae.hginet.co/pages/facturae/AcuseRecibo.aspx?id=" & Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, Pdocumento, "StrFacturaEGuid") & vbCrLf
										// End If
										AplFormato = 1;
										break;
									}
								case 2:
								case 3:
								case 4:
									{
										AplFormato = 2;
										break;
									}
								case 5:
									{
										Titulo = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrTitulo", " Where IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + " And IntTipoPlantilla = 1", conexion_sql);

										Ctrl_CalendarioNom ctrl_calendario_nom = new Ctrl_CalendarioNom(auth);
										TblCalendarioNom datos_calendario = ctrl_calendario_nom.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

										if (datos_calendario != null)
										{
											string MensajePlanilla = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrMensaje", " Where IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + " And IntTipoPlantilla = 1", conexion_sql);

											CuerpoHtml = "<p>" + MensajePlanilla + " " + datos_calendario.DatFechaInicial.Value.ToString(Cl_Fecha.formato_fecha_hginet)
												+ " y " + datos_calendario.DatFechaFinal.Value.ToString(Cl_Fecha.formato_fecha_hginet) + "</p>" + Environment.NewLine;
										}

										AplFormato = 3;
										break;
									}
								case 8:
									{
										Titulo = "Envío de Registro de Puntos";
										CuerpoHtml = "<p>A continuación encontrará la información para la acumulación de puntos en nuestro sistema." + "</p>" + Environment.NewLine;
										AplFormato = 3;
										break;
									}
								case 10:
									{
										Titulo = "Planilla de pago de Cesantias";
										CuerpoHtml = "<p> Adjuntamos Planilla de Pago de Cesantias del Año  " + auth.App_Parametros.UsuarioAnyo + "</p>";
										AplFormato = 3;
										break;
									}
								case 11:
									{
										Titulo = "Liquidación Definitiva";
										CuerpoHtml = "<p>Adjuntamos Liquidación Definitiva </p>";
										AplFormato = 3;
										break;
									}
								case 12:
									{
										Titulo = "Cierre de Caja";
										CuerpoHtml = "<p>Adjuntamos el Informe del cierre de Caja </p> ";
										AplFormato = 0;
										break;
									}
								case 13:
									{
										if (auth.App_Parametros.UsuarioPeriodo > 6)
											Semestre = "<p>Segundo </p>";
										Titulo = "Planilla de Pago de Prima";

										CuerpoHtml = "<p>Adjuntamos Planilla de Pago de Prima se Servicios del " + Semestre + " Semestre de " + auth.App_Parametros.UsuarioAnyo + "</p>";
										AplFormato = 3;
										break;
									}
								case 17:
									{
										Titulo = "Saldo Contable";
										CuerpoHtml = "<p>Adjuntamos el Saldo Contable </p>";
										AplFormato = 3;
										break;
									}
								case 19:
									{
										Titulo = "Renovación de contratos ";
										AplFormato = 4;
										break;
									}
								default:
									{
										AplFormato = 0;
										break;
									}
							}

							switch (AplFormato)
							{
								case 1:
								case 2:
									{
										string RutaDocumentos = Cl_Dms.ObtenerCarpeta(string.Empty, auth.Empresa_Identificacion, "1", auth.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Documento, true);

										if (ImpLote == false)
											RutaExp = RutaDocumentos + @"\" + PTransaccion + "-" + Pdocumento + ".pdf";
										else if (PNomFacE == false)
											RutaExp = RutaDocumentos + @"\" + PTransaccion + "-" + PFormato + "-" + Pdocumento + ".pdf";
										else
										{
											// Convierte el consecutivo de la factura en hexadecimal
											string hexdecimal_documento = Pdocumento.ToString("X10");
											string nitempresa = auth.Empresa_Identificacion;
											string prefijo = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "StrPrefijo", auth.App_Parametros.UsuarioCodigoEmpresa);
											// Crea el nombre segun se requiere para FacturaE, solo lo hace para Documentos de Factura
											var nombre_archivo = string.Format("face_f{0}{1}{2}", nitempresa, prefijo, hexdecimal_documento);
											RutaExp = RutaDocumentos + @"\" + nombre_archivo + ".pdf";
											// Creo la Carpeta que FacturaElectronica
											Cl_Directorio.CrearDirectorio(RutaDocumentos);
										}

										break;
									}
								case 3:
								case 0:
									{
										string RutaTempo = Cl_Dms.ObtenerCarpeta(string.Empty, auth.Empresa_Identificacion, "1", auth.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Temporales, true);

										RutaExp = RutaTempo + @"\Doc" + PTercero + "-" + auth.App_Parametros.UsuarioPeriodo + ".pdf";
										break;
									}
								case 4:
									{
										string RutaTempo = Cl_Dms.ObtenerCarpeta(string.Empty, auth.Empresa_Identificacion, "1", auth.App_Parametros.UsuarioCodigoEmpresa, Cl_Dms.DmsTipo.Temporales, true);

										RutaExp = RutaTempo + @"\VenCont" + PTercero + "-" + PEnvio + ".html";
										AplFormato = 4;
										break;
									}
							}

							PdfExportOptions OpcionesPdf = new PdfExportOptions();
							OpcionesPdf.DocumentOptions.Title = Titulo;
							if (AplFormato != 4)
							{
								OpcionesPdf.DocumentOptions.Application = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(auth.App_Codigo));
								OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", auth.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
								OpcionesPdf.PasswordSecurityOptions.PermissionsOptions.ChangingPermissions = ChangingPermissions.None;
								// OpcionesPdf.PasswordSecurityOptions.PermissionsPassword = "a12"
								// OpcionesPdf.PasswordSecurityOptions.OpenPassword = "a12"
								Reporte.ExportToPdf(RutaExp, OpcionesPdf);
							}
							else
							{
								DevExpress.XtraPrinting.HtmlExportOptions opcionesHtml = new DevExpress.XtraPrinting.HtmlExportOptions();
								opcionesHtml.Title = Titulo;
								opcionesHtml.ExportMode = HtmlExportMode.SingleFilePageByPage;
								opcionesHtml.TableLayout = true;
								opcionesHtml.PageBorderWidth = 0;
								// opcionesHtml.EmbedImagesInHTML = False
								Reporte.ExportToHtml(RutaExp, opcionesHtml);

								FileInfo file = new FileInfo(RutaExp);
								string mensaje = "";
								mensaje = file.OpenText().ReadToEnd();
								CuerpoHtml = mensaje;
							}

							if (PDestino == 3 | PDestino == 4)
							{
								Dt = Cl_FuncionesBD.GetParametrosCorreo(PProceso, auth.App_Parametros.UsuarioCodigoEmpresa, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
								if (Dt.Rows.Count > 0)
								{
									try
									{
										EPCuenta = string.Format("{0}", Dt.Rows[0]["StrCuentaEnvio"]);
										EPDeDir = string.Format("{0}", Dt.Rows[0]["StrMailEnvio"]);
										EPDeNombre = string.Format("{0}", Dt.Rows[0]["StrMailEnvioNombre"]);
										try
										{
											EPPwd = string.Format("{0}", Dt.Rows[0]["StrPwdMailEnvio"]);
										}
										catch (Exception ex)
										{
										}
										EPSSL = Convert.ToBoolean(Dt.Rows[0]["BitSSlEnvio"]);
										try
										{
											EPHostEnvio = string.Format("{0}", Dt.Rows[0]["StrHostEnvio"]);

											if (string.IsNullOrWhiteSpace(EPHostEnvio))
												EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios", conexion_sql);
										}
										catch (Exception ex)
										{
											EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios");
										}
									}
									catch (Exception ex)
									{
										throw ex;
										return;
									}

									try
									{
										EPCC = string.Format("{0}", Dt.Rows[0]["StrMailEnvioCCo"]);
									}
									catch (Exception ex)
									{
										EPCC = "";
									}

									EPPuerto = Convert.ToInt32(Dt.Rows[0]["IntPuertoEnvio"]);
								}
								else
								{
								}

								CamposMail PCamposMail = new CamposMail();

								{
									var withBlock = PCamposMail;
									withBlock.Envio = PEnvio;
									withBlock.Asunto = OpcionesPdf.DocumentOptions.Title;
									withBlock.Cuerpo = "";
									withBlock.Tercero = PTercero;
									withBlock.Cuerpo += "<Html>" + Environment.NewLine;
									withBlock.Cuerpo += " <head>" + Environment.NewLine;
									withBlock.Cuerpo += "</head>" + Environment.NewLine;
									withBlock.Cuerpo += "<Body>" + Environment.NewLine;
									switch (AplFormato)
									{
										case 0:
											{
												if (PstrCorreoDestino == "")
													withBlock.Cuenta = Cl_FuncionesBD.GetUsuarioCampoString(PTercero, "StrMail", conexion_sql);
												else
													withBlock.Cuenta = PstrCorreoDestino;

												withBlock.Cuerpo += "<p>Señores: <br> " + Environment.NewLine;

												withBlock.Cuerpo += Cl_FuncionesBD.GetUsuarioCampoString(PTercero, "StrNombre", conexion_sql) + Environment.NewLine + Environment.NewLine;
												break;
											}

										case 1:
											{
												if (PstrCorreoDestino == "")
													withBlock.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrMail", conexion_sql);
												else
													withBlock.Cuenta = PstrCorreoDestino;

												withBlock.Cuerpo += "<p>Señores: <br>" + Environment.NewLine;

												withBlock.Cuerpo += Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrNombre", conexion_sql) + Environment.NewLine + Environment.NewLine;
												break;
											}

										case 3:
											{
												withBlock.Cuenta = Cl_FuncionesBD.GetEmpleadoCampoString(PTercero, "StrMail", conexion_sql);
												if (Cl_FuncionesBD.GetEmpleadoCampoInteger(PTercero, "BolSexo", conexion_sql) == 1)
													withBlock.Cuerpo += " <p>Estimado ";
												else
													withBlock.Cuerpo += "<p>Estimada ";
												withBlock.Cuerpo += Cl_FuncionesBD.GetEmpleadoCampoString(PTercero, "StrPNombre", conexion_sql) + "</p>" + Environment.NewLine;
												break;
											}

										case 4:
											{
												withBlock.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrMail", conexion_sql);
												break;
											}
									}

									if (AplFormato != 4)
									{
										withBlock.Cuerpo += Environment.NewLine;
										withBlock.Cuerpo += Environment.NewLine;
										withBlock.Cuerpo += CuerpoHtml;
										withBlock.Cuerpo += Environment.NewLine;
										withBlock.Cuerpo += Environment.NewLine;
										withBlock.Cuerpo += "<P>Cordialmente: <br>" + Environment.NewLine;
										withBlock.Cuerpo += Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) + "</p>" + Environment.NewLine;
										withBlock.Cuerpo += @"</body>
                                            </html>";

										withBlock.Adjunto = new string[1];
										withBlock.Adjunto[0] = RutaExp;

										Cl_Mail.enviar(withBlock, true, true, EPCuenta, EPDeDir, EPDeNombre, ref EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0", auth.Empresa_Identificacion, auth.App_Usuario, auth.App_Codigo, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, true, false);
									}
									else
									{
										withBlock.Cuerpo += CuerpoHtml;
										Cl_Mail.enviar(withBlock, true, true, EPCuenta, EPDeDir, EPDeNombre, ref EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0", auth.Empresa_Identificacion, auth.App_Usuario, auth.App_Codigo, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, true, false);
									}
								}
							}

							break;
						}
				}
			}

			catch (Exception ex)
			{
				//AMTR Cl_Funciones.DesplegarError(ex);
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}


		public void FinalizaImpresionLote(int PDestino, int PEnvio, ModeloAutenticacion auth, ref DataTable dt)
		{
			switch (PDestino)
			{
				case 2:
					{
						string Pmensaje;
						Pmensaje = "Proceso Finalizado" + Environment.NewLine;
						if (auth.App_Codigo == 3)
							Pmensaje += "Documento(s) Genenerados en " + Cl_VariablesGlobales.RutaTempo;
						else
							Pmensaje += "Documento(s) Genenerados en " + Cl_VariablesGlobales.RutaDocumentos;
						//AMTR Cl_FuncionesForms.MensajeSatisfactorio(Pmensaje);
						break;
					}
				case 3:
				case 4:
					{
						dt = Cl_FuncionesBD.MuestraResultadoMail(PEnvio, auth.App_Parametros.UsuarioCodigoEmpresa, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
						break;
					}
			}
		}

	}

}
