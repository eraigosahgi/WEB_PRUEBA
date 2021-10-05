using DevExpress.XtraReports.UI;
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
	public partial class Ctrl_ICartera
	{
		private void ImprimirPagosDet(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			var VCampos = new Cl_VariablesGlobales.CamposInf[23];

			//AMTR Forma.GrupoReporte.ValidaGrupos();
			Informe.SetAnchoCampo(ref VCampos, 1, 20);
			Informe.SetAnchoCampo(ref VCampos, 2, 60);
			Informe.SetAnchoCampo(ref VCampos, 3, 70);
			Informe.SetAnchoCampo(ref VCampos, 4, 70);
			Informe.SetAnchoCampo(ref VCampos, 5, 480);
			Informe.SetAnchoCampo(ref VCampos, 6, 100);
			Informe.SetAnchoCampo(ref VCampos, 21, 70);
			Informe.SetAnchoCampo(ref VCampos, 22, 630);

			nombre_informe = "PagosDet";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlPagos(PGrupoReporte);

			PstrInforme = PstrInforme = PGrupoReporte.Titulo_Informe + "   " + PGrupoReporte.RgTipoCartera; ;
			PstrCaracteristicas = "Periodo " + autenticacion.App_Parametros.UsuarioPeriodo + " de " + autenticacion.App_Parametros.UsuarioAnyo;

			switch (PGrupoReporte.OptIntervalo)
			{
				case "Fecha":
					{
						PstrCaracteristicas += "  Fecha  " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet);
						break;
					}
				case "Rango":
					{
						PstrCaracteristicas += "  Entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet);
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

			if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento") | PGrupoReporte.GruposReporte.MuestraDetalle("Pago") | PGrupoReporte.GruposReporte.MuestraDetalle("Tipo") | PGrupoReporte.GruposReporte.MuestraDetalle("Cuota"))
			{
				Informe.LlenarArr(VCampos[1], "TR", "TRP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[2], "DOC", "DOCP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[3], "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[4], "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[5], "DETALLE", "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(VCampos[21], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			
			Informe.LlenarArr(VCampos[6], "PAGO", "PAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(12), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoPagosDet(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[22], "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(10), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos[10], "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//AMTR Informe.MostrarInformeScript();
		}

		private void LlenarCamposGrupoPagosDet(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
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
				case "Pago":
				case "Tipo":
				case "Cuota":
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[3], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[4], Campo[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[5], Campo[4], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}
			Informe.LlenarArr(VCampos[6], "Total", "Total" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}


	}
}
