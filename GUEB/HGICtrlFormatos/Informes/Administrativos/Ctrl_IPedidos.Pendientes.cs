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
	public partial class Ctrl_IPedidos
	{

		private void ImprimirPendientesConcantidadDetalle(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			Cl_VariablesGlobales.FormatoICantidad = tblempresa.StrFormatoICantidad;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";

			var VCampos = new Cl_VariablesGlobales.CamposInf[19];
			//AMTR Forma.GrupoReporte.ValidaGrupos();

			Informe.SetAnchoCampo(ref VCampos, 1, 80);
			Informe.SetAnchoCampo(ref VCampos, 2, 280);
			Informe.SetAnchoCampo(ref VCampos, 3, 54);
			Informe.SetAnchoCampo(ref VCampos, 4, 54);
			Informe.SetAnchoCampo(ref VCampos, 5, 54);
			Informe.SetAnchoCampo(ref VCampos, 6, 54);
			Informe.SetAnchoCampo(ref VCampos, 7, 54);
			Informe.SetAnchoCampo(ref VCampos, 7, 54);
			Informe.SetAnchoCampo(ref VCampos, 8, 54);
			Informe.SetAnchoCampo(ref VCampos, 9, 80);
			Informe.SetAnchoCampo(ref VCampos, 12, 30);
			Informe.SetAnchoCampo(ref VCampos, 13, 50);
			Informe.SetAnchoCampo(ref VCampos, 14, 50);
			Informe.SetAnchoCampo(ref VCampos, 15, 50);
			Informe.SetAnchoCampo(ref VCampos, 16, 50);
			Informe.SetAnchoCampo(ref VCampos, 17, 60);
			Informe.SetAnchoCampo(ref VCampos, 18, 50);

			if (PGrupoReporte.Filtro3 == true & PGrupoReporte.Filtro2 == true)
			{
				Informe.SetAnchoCampo(ref VCampos, 10, 142);
				Informe.SetAnchoCampo(ref VCampos, 11, 142);
			}
			else if (PGrupoReporte.Filtro3)
			{
				Informe.SetAnchoCampo(ref VCampos, 10, 10);
				Informe.SetAnchoCampo(ref VCampos, 11, 270);
			}
			else if (PGrupoReporte.Filtro2)
			{
				Informe.SetAnchoCampo(ref VCampos, 10, 250);
				Informe.SetAnchoCampo(ref VCampos, 11, 0);
			}
			else
			{
				Informe.SetAnchoCampo(ref VCampos, 3, 60);
				Informe.SetAnchoCampo(ref VCampos, 4, 60);
				Informe.SetAnchoCampo(ref VCampos, 5, 60);
				Informe.SetAnchoCampo(ref VCampos, 6, 60);
				Informe.SetAnchoCampo(ref VCampos, 7, 60);
				Informe.SetAnchoCampo(ref VCampos, 7, 60);
				Informe.SetAnchoCampo(ref VCampos, 8, 60);
				Informe.SetAnchoCampo(ref VCampos, 9, 80);
			}

			nombre_informe = "Pendientes";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlPendientescantidadDetalle(PGrupoReporte);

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

			if (PGrupoReporte.Filtro3 | PGrupoReporte.Filtro2)
				Informe.Horizontal(true);

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;

			// If PGrupoReporte.Nivel4.ChkMuestra.Checked = True And (PGrupoReporte.Nivel4.CboNivel.Text = "Documento" Or PGrupoReporte.Nivel4.CboNivel.Text = "Tipo" Or PGrupoReporte.Nivel4.CboNivel.Text = "Cuota") Then
			Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "CANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "ANTER", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "DESPACHA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "CANCEL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Filtro2)
				Informe.LlenarArr(VCampos[10], "Detalle", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			else
				Informe.LlenarArr(VCampos[10], "", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Filtro3)
				Informe.LlenarArr(VCampos[11], "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoPendientesCantidadDetalle(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[4], "Anterior", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Pedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[6], "Despachado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[7], "Cancelado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[8], "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[9], "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);

			//AMTR Informe.MostrarInformeScript();
		}

		private void ImprimirPendientes(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			Cl_VariablesGlobales.FormatoICantidad = tblempresa.StrFormatoICantidad;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas;
			string StrSql;

			var VCampos = new Cl_VariablesGlobales.CamposInf[17];

			//AMTR Forma.GrupoReporte.ValidaGrupos();

			Informe.SetAnchoCampo(ref VCampos, 1, 80);
			Informe.SetAnchoCampo(ref VCampos, 2, 290);
			Informe.SetAnchoCampo(ref VCampos, 3, 70);
			Informe.SetAnchoCampo(ref VCampos, 4, 70);
			Informe.SetAnchoCampo(ref VCampos, 5, 70);
			Informe.SetAnchoCampo(ref VCampos, 6, 70);
			Informe.SetAnchoCampo(ref VCampos, 7, 70);
			Informe.SetAnchoCampo(ref VCampos, 8, 80);

			Informe.SetAnchoCampo(ref VCampos, 11, 30);
			Informe.SetAnchoCampo(ref VCampos, 12, 50);
			Informe.SetAnchoCampo(ref VCampos, 13, 50);
			Informe.SetAnchoCampo(ref VCampos, 14, 50);
			Informe.SetAnchoCampo(ref VCampos, 15, 50);
			Informe.SetAnchoCampo(ref VCampos, 9, 250);

			nombre_informe = "Pendientes";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlPendientes(PGrupoReporte);

			// PstrInforme = "Informe de " & Forma.Informe.CboInforme.Text & "   " & Forma.HgiReadioGrupo1.EditValue
			PstrInforme = PGrupoReporte.Informe;

			PstrCaracteristicas = "Periodo " + autenticacion.App_Parametros.UsuarioPeriodo + " de " + autenticacion.App_Parametros.UsuarioAnyo;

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

			if (PGrupoReporte.Filtro3)
				Informe.Horizontal(true);

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;

			// If PGrupoReporte.Nivel4.ChkMuestra.Checked = True And (PGrupoReporte.Nivel4.CboNivel.Text = "Documento" Or PGrupoReporte.Nivel4.CboNivel.Text = "Tipo" Or PGrupoReporte.Nivel4.CboNivel.Text = "Cuota") Then
			Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "ANTERIOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "DESPACHADO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "CANCELADO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Filtro3)
				Informe.LlenarArr(VCampos[9], "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, nombre_informe, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoPendientes(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;

			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Anterior", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[4], "Pedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Despachado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[6], "Cancelado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[7], "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[8], "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.CrearTotal("Total", 5, Informe.ACampos);

			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlPendientescantidadDetalle(CondicionReporte PGrupoReporte)
		{
			CargarComboLista(PGrupoReporte.Informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGrupoReporte.GruposReporte, PGrupoReporte);

			if (PGrupoReporte.Filtro2)
				RelDetalle.BolRelacion = true;

			StrCondicion = "Where TblSaldoPedidos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			StrCondicion += "And TblSaldoPedidos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
			StrCondicion += "And TblSaldoPedidos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

			// StrCondicion = StrCondicion & " And TblSaldoPedidos.IntValorSaldo <> 0"
			// StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.FceFechaCorte.EditValue & "'"

			switch (PGrupoReporte.OptIntervalo)
			{
				case "Rango":
					{
						StrCondicion += "And TblSaldoPedidos.DatVence >= '" + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						StrCondicion += "And TblSaldoPedidos.DatVence <= '" + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
				case "Fecha":
					{
						StrCondicion += "And TblSaldoPedidos.DatVence <= '" + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}

			StrCondicion = StrCondicion + PGrupoReporte.GruposReporte.GetCondicion();

			// If Len(Forma.HgiCombo1.Text) > 0 Then
			// StrCondicion = StrCondicion & " And TblCartera.IntCuota = " & Forma.HgiCombo1.Text
			// End If
			// Se hace validacion para que muestre el informe segun el saldo final del pedido
			switch (PGrupoReporte.Combo1)
			{
				case "Saldos":
					{
						StrCondicion += " And TblSaldoPedidos.IntSaldoFinal > 0" + Environment.NewLine;
						break;
					}
				case "Cumplidos":
					{
						StrCondicion += " And TblSaldoPedidos.IntSaldoFinal = 0" + Environment.NewLine;
						break;
					}

				case "Sobre Pedido":
					{
						StrCondicion += " And TblSaldoPedidos.IntSaldoFinal < 0" + Environment.NewLine;
						break;
					}
			}
			// If Forma.ChkFiltro1.Checked Then
			// StrCondicion += " And TblSaldoPedidos.IntSaldoFinal <> 0" & vbCrLf
			// End If

			Strsql = "SELECT  TblSaldoPedidos.IntEmpresa" + Environment.NewLine;
			Strsql += ",SUM(TblDetalleDocumentos.Intcantidad) as Cantidad" + Environment.NewLine;

			if (tblempresa.IntPedidosXSerie == 1 | PGrupoReporte.GruposReporte.MuestraDetalle("Producto") == false)
			{
				Strsql += ",SUM(TblSaldoPedidos.IntPedidoInicial) as Inicial" + Environment.NewLine;
				Strsql += ",SUM(TblSaldoPedidos.IntSaldoAnterior) as Anterior" + Environment.NewLine;
				Strsql += ",SUM(TblSaldoPedidos.IntPedido) as Pedido" + Environment.NewLine;
				Strsql += ",SUM(TblSaldoPedidos.IntDespachado) as Despachado" + Environment.NewLine;
				// Strsql += ",Sum(TblDespachado.IntCantidadDoc) as Despachado" & vbCrLf
				Strsql += ",SUM(TblSaldoPedidos.IntCancelado) as Cancelado" + Environment.NewLine;
				Strsql += ",SUM(TblSaldoPedidos.IntSaldoFinal) as Saldo" + Environment.NewLine;
				// Strsql += ",Sum(TblSaldoPedidos.IntValor) as Valor" & vbCrLf
				Strsql += ",SUM(TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) as Valor1" + Environment.NewLine;
				Strsql += " , SUM((CASE When TblDetalleDocumentos.IntCantidadDoc = 0 THEN TblDetalleDocumentos.IntValorTotal  ELSE (TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)/TblDetalleDocumentos.IntCantidadDoc end)  * TblSaldoPedidos.IntSaldoFinal) as Valor" + Environment.NewLine;
			}
			else
			{
				Strsql += ",Max(TblSaldoPedidos.IntPedidoInicial) as Inicial" + Environment.NewLine;
				Strsql += ",MAx(TblSaldoPedidos.IntSaldoAnterior) as Anterior" + Environment.NewLine;
				Strsql += ",Max(TblSaldoPedidos.IntPedido) as Pedido" + Environment.NewLine;
				Strsql += ",Max(TblSaldoPedidos.IntDespachado) as Despachado" + Environment.NewLine;
				// Strsql += ",Sum(TblDespachado.IntCantidadDoc) as Despachado" & vbCrLf
				Strsql += ",Max(TblSaldoPedidos.IntCancelado) as Cancelado" + Environment.NewLine;
				Strsql += ",Max(TblSaldoPedidos.IntSaldoFinal) as Saldo" + Environment.NewLine;
				// Strsql += ",Sum(TblSaldoPedidos.IntValor) as Valor" & vbCrLf
				Strsql += ",MAX(TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) as Valor1" + Environment.NewLine;
				Strsql += " , avg((CASE When TblDetalleDocumentos.IntCantidadDoc = 0 THEN TblDetalleDocumentos.IntValorTotal  ELSE (TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)/TblDetalleDocumentos.IntCantidadDoc end)  * TblSaldoPedidos.IntSaldoFinal) as Valor" + Environment.NewLine;
			}

			// Strsql += ",Sum((TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) - (TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) * TblSaldoPedidos.IntPorDescuento ) as Valor" & vbCrLf
			if (PGrupoReporte.Filtro3)
				Strsql += ",TblDocumentos.StrObservaciones as Observacion" + Environment.NewLine;
			if (PGrupoReporte.Filtro2)
				Strsql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 1) + Environment.NewLine;

			Strsql += "FROM QrySaldoPedidos as TblSaldoPedidos " + Environment.NewLine;
			Strsql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " + Environment.NewLine;
			Strsql += EvaluarRelaciones();
			Strsql += StrCondicion;
			Strsql += "GROUP BY TblSaldoPedidos.IntEmpresa" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 2) + Environment.NewLine;

			if (PGrupoReporte.Filtro3)
				Strsql += ",TblDocumentos.StrObservaciones" + Environment.NewLine;
			if (PGrupoReporte.Filtro2)
				Strsql += ",TblDetalleDocumentos.StrDescripcion1" + Environment.NewLine;
			return Strsql;
		}

		public string SqlPendientes(CondicionReporte PGrupoReporte)
		{
			CargarComboLista(PGrupoReporte.Informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGrupoReporte.GruposReporte, PGrupoReporte);

			StrCondicion = "Where TblSaldoPedidos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			StrCondicion += "And TblSaldoPedidos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
			StrCondicion += "And TblSaldoPedidos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			// StrCondicion = StrCondicion & " And TblSaldoPedidos.IntValorSaldo <> 0"
			// StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.FceFechaCorte.EditValue & "'"

			switch (PGrupoReporte.OptIntervalo)
			{
				case "Rango":
					{
						StrCondicion += "And TblSaldoPedidos.DatVence >= '" + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						StrCondicion += "And TblSaldoPedidos.DatVence <= '" + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
				case "Fecha":
					{
						StrCondicion += "And TblSaldoPedidos.DatVence <= '" + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}

			StrCondicion = StrCondicion + PGrupoReporte.GruposReporte.GetCondicion();

			// If Len(Forma.HgiCombo1.Text) > 0 Then
			// StrCondicion = StrCondicion & " And TblCartera.IntCuota = " & Forma.HgiCombo1.Text
			// End If
			// Se hace validacion para que muestre el informe segun el saldo final del pedido
			switch (PGrupoReporte.Combo1)
			{
				case "Saldos":
					{
						StrCondicion += " And TblSaldoPedidos.IntSaldoFinal > 0" + Environment.NewLine;
						break;
					}
				case "Cumplidos":
					{
						StrCondicion += " And TblSaldoPedidos.IntSaldoFinal = 0" + Environment.NewLine;
						break;
					}
				case "Sobre Pedido":
					{
						StrCondicion += " And TblSaldoPedidos.IntSaldoFinal < 0" + Environment.NewLine;
						break;
					}
			}

			Strsql = "SELECT  TblSaldoPedidos.IntEmpresa" + Environment.NewLine;
			Strsql += ",Sum(TblSaldoPedidos.IntPedidoInicial) as Inicial" + Environment.NewLine;
			Strsql += ",Sum(TblSaldoPedidos.IntSaldoAnterior) as Anterior" + Environment.NewLine;
			Strsql += ",Sum(TblSaldoPedidos.IntPedido) as Pedido" + Environment.NewLine;
			Strsql += ",Sum(TblSaldoPedidos.IntDespachado) as Despachado" + Environment.NewLine;
			// Strsql += ",Sum(TblDespachado.IntCantidadDoc) as Despachado" & vbCrLf
			Strsql += ",Sum(TblSaldoPedidos.IntCancelado) as Cancelado" + Environment.NewLine;
			Strsql += ",Sum(TblSaldoPedidos.IntSaldoFinal) as Saldo" + Environment.NewLine;
			// Strsql += ",Sum(TblSaldoPedidos.IntValor) as Valor" & vbCrLf
			// Strsql += ",Sum(TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) as Valor" & vbCrLf
			Strsql += ",Sum((TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) - (TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) * TblSaldoPedidos.IntPorDescuento ) as Valor" + Environment.NewLine;

			if (PGrupoReporte.Filtro3)
				Strsql += ",TblDocumentos.StrObservaciones as Observacion" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 1) + Environment.NewLine;

			Strsql += "FROM QrySaldoPedidos as TblSaldoPedidos " + Environment.NewLine;
			Strsql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " + Environment.NewLine;
			Strsql += EvaluarRelaciones();
			Strsql += StrCondicion;
			Strsql += "GROUP BY TblSaldoPedidos.IntEmpresa" + Environment.NewLine;
			Strsql += Cl_Informes.SelectGNiveles(PGrupoReporte.GruposReporte, 2) + Environment.NewLine;

			if (PGrupoReporte.Filtro3)
				Strsql += ",TblDocumentos.StrObservaciones" + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoPendientesCantidadDetalle(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			NivelReporte Pnivel = new NivelReporte();
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";
			var pBolNegrilla = default(bool);
			int PBorde = 0;
			string[] Campo = new string[10];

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
				case "Pedido":
					{
						Informe.LlenarArr(VCampos[12], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[13], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[14], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[15], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[16], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

						if (PGrupoReporte.Filtro2)
							Informe.LlenarArr(VCampos[10], "Detalle", "Detalle" + PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);

						if (PGrupoReporte.Filtro3)
							Informe.LlenarArr(VCampos[11], "Observacion", "Observacion" + PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.LlenarArr(VCampos[3], "Cantidad", "Cantidad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[4], "Anterior", "Anterior" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Pedido", "Pedido" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[6], "Despachado", "Despachado" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[7], "Cancelado", "Cancelado" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[8], "Saldo", "Saldo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[9], "Valor", "Valor" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}

		private void LlenarCamposGrupoPendientes(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			NivelReporte Pnivel = new NivelReporte();
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";
			var pBolNegrilla = default(bool);
			int PBorde = 0;
			string[] Campo = new string[10];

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
				case "Pedido":
					{
						Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[13], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[14], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[15], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

						if (PGrupoReporte.Filtro3)
							Informe.LlenarArr(VCampos[9], "Observacion", "Observacion" + PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.LlenarArr(VCampos[3], "Anterior", "Anterior" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[4], "Pedido", "Pedido" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Despachado", "Despachado" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[6], "Cancelado", "Cancelado" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[7], "Saldo", "Saldo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[8], "Valor", "Valor" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}


		public static List<ObjListaCampos> ListaCamposPendientes()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Ciudad", ruta_servicio = "api/Ciudades/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Clase", ruta_servicio = "api/Clases/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Dependencia", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Lote", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Talla", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Color", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Pedido", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Serie", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroAux", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Vendedor", ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Gestion", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "TipoEvento", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Tipo", ruta_servicio = "api/Tipos/Consultar" });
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

		public static List<ObjListaCampos> ListaCamposDefectoPendientes()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Pedido", ruta_servicio = "", Muestra = true, Alto = "15" });
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
