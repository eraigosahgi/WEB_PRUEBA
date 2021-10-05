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
	public partial class Ctrl_IDocumentos
	{
		private void ImprimirDetalle(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{

			//******************************** TEMPORAL ********************************//
			PGrupoReporte.Combo1 = string.Empty;
			PGrupoReporte.Combo2 = "Cantidad";
			PGrupoReporte.Combo3 = "VrUnitario";
			PGrupoReporte.Combo4 = "SubTotal";
			PGrupoReporte.Combo5 = "Iva";
			PGrupoReporte.Combo6 = "Total";
			PGrupoReporte.Combo7 = string.Empty;
			PGrupoReporte.Combo8 = string.Empty;
			PGrupoReporte.Combo9 = string.Empty;

			PGrupoReporte.AnchoCombo1 = 0;
			PGrupoReporte.AnchoCombo2 = 80;
			PGrupoReporte.AnchoCombo3 = 80;
			PGrupoReporte.AnchoCombo4 = 80;
			PGrupoReporte.AnchoCombo5 = 80;
			PGrupoReporte.AnchoCombo6 = 80;
			PGrupoReporte.AnchoCombo7 = 0;
			PGrupoReporte.AnchoCombo8 = 0;
			PGrupoReporte.AnchoCombo9 = 0;

			/*GrupoReporte.ACampos[0].StrCampoO = null;
			GrupoReporte.ACampos[0].StrCampoC = null;
			GrupoReporte.ACampos[0].StrCampoD = null;
			GrupoReporte.ACampos[0].StrCampo1 = null;
			GrupoReporte.ACampos[0].StrCampo2 = null;
			GrupoReporte.ACampos[0].StrCampo3 = null;
			GrupoReporte.ACampos[0].StrCampo4 = null;
			GrupoReporte.ACampos[0].StrCampo5 = null;
			GrupoReporte.ACampos[0].StrCampo6 = null;
			GrupoReporte.ACampos[0].StrCampo7 = null;
			GrupoReporte.ACampos[0].StrCampoDO = null;
			GrupoReporte.ACampos[0].StrCampoDCA = null;
			GrupoReporte.ACampos[0].StrCampoDD = null;
			GrupoReporte.ACampos[0].StrCampoD1 = null;*/

			//******************************** TEMPORAL ********************************//

			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			//AMTR Forma.GrupoReporte.ValidaGrupos();

			var VCampos = new Cl_VariablesGlobales.CamposInf[41];

			Informe.SetAnchoCampo(ref VCampos, 1, 400);
			Informe.SetAnchoCampo(ref VCampos, 2, PGrupoReporte.AnchoCombo1);
			Informe.SetAnchoCampo(ref VCampos, 3, PGrupoReporte.AnchoCombo2);
			Informe.SetAnchoCampo(ref VCampos, 4, PGrupoReporte.AnchoCombo3);
			Informe.SetAnchoCampo(ref VCampos, 5, PGrupoReporte.AnchoCombo4);
			Informe.SetAnchoCampo(ref VCampos, 6, PGrupoReporte.AnchoCombo5);
			Informe.SetAnchoCampo(ref VCampos, 7, PGrupoReporte.AnchoCombo6);
			Informe.SetAnchoCampo(ref VCampos, 8, PGrupoReporte.AnchoCombo7);
			Informe.SetAnchoCampo(ref VCampos, 9, PGrupoReporte.AnchoCombo8);
			Informe.SetAnchoCampo(ref VCampos, 10, PGrupoReporte.AnchoCombo9);

			Informe.SetAnchoCampo(ref VCampos, 11, 24);
			VCampos[11].Izquierda = 0;
			VCampos[11].Ancho = 20;

			Informe.SetAnchoCampo(ref VCampos, 12, 74);
			Informe.SetAnchoCampo(ref VCampos, 13, 50);
			Informe.SetAnchoCampo(ref VCampos, 14, 60);
			Informe.SetAnchoCampo(ref VCampos, 15, 220);
			// Informe.SetAnchoCampo(VCampos, 15, 300)
			Informe.SetAnchoCampo(ref VCampos, 16, 180);
			Informe.SetAnchoCampo(ref VCampos, 21, 70);
			Informe.SetAnchoCampo(ref VCampos, 22, 330);
			Informe.SetAnchoCampo(ref VCampos, 35, 30);
			Informe.SetAnchoCampo(ref VCampos, 36, 140);
			Informe.SetAnchoCampo(ref VCampos, 37, 30);
			Informe.SetAnchoCampo(ref VCampos, 38, 80);

			PGrupoReporte.Informe = "Detalle";
			nombre_informe = "Detalle";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlDetalle(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			switch (PGrupoReporte.OptIntervalo)
			{
				case "Periodo":
					{
						PstrCaracteristicas = "Periodo " + autenticacion.App_Parametros.UsuarioPeriodo + " de " + autenticacion.App_Parametros.UsuarioAnyo;
						break;
					}

				case "Rango":
					{
						PstrCaracteristicas = "Entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet);
						break;
					}

				case "Fecha":
					{
						PstrCaracteristicas = "Fecha " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet);
						break;
					}
			}
			if (IntExpresado > 1)
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

			int Ancho;
			Ancho = VCampos[7].Izquierda;
			Ancho = Ancho + VCampos[7].Ancho;
			Ancho = Ancho + VCampos[8].Ancho;
			Ancho = Ancho + VCampos[9].Ancho;

			if (Ancho > 800)
				Informe.Horizontal(true);

			// If (VCampos(7).Izquierda + VCampos(7).Ancho) > 800 Then
			// Informe.Horizontal(True)
			// End If

			// If Len(PGruposReporte.Combo7) > 0 Then
			// Informe.Horizontal(True)
			// End If
			// If Len(PGruposReporte.Combo8) > 0 Then
			// Informe.Horizontal(True)
			// End If
			// If Len(PGruposReporte.Combo9) > 0 Then
			// Informe.Horizontal(True)
			// End If

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;


			if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento"))
			{
				Informe.LlenarArr(VCampos[11], "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[13], "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[14], "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[15], "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(VCampos[21], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			// If Len(PGruposReporte.Combo1) > 0 Then
			// Informe.LlenarArr(VCampos(15), PGruposReporte.Combo1, "ECol1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			// Else
			// Informe.LlenarArr(VCampos(15), "", "ECol1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			// End If
			Informe.LlenarArr(VCampos[2], PGrupoReporte.Combo1, "ECol1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], PGrupoReporte.Combo2, "ECol2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], PGrupoReporte.Combo3, "ECol3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], PGrupoReporte.Combo4, "ECol4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], PGrupoReporte.Combo5, "ECol5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], PGrupoReporte.Combo6, "ECol6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Combo7 != null)
				if (PGrupoReporte.Combo7.Length > 0)
					Informe.LlenarArr(VCampos[8], PGrupoReporte.Combo7, "ECol7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Combo8 != null)
				if (PGrupoReporte.Combo8.Length > 0)
					Informe.LlenarArr(VCampos[9], PGrupoReporte.Combo8, "ECol8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Combo9 != null)
				if (PGrupoReporte.Combo9.Length > 0)
					Informe.LlenarArr(VCampos[10], PGrupoReporte.Combo9, "ECol9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			//AMTR Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;
			//AMTR Informe.StrScript += "Private VGCantidad As Double = 0" + Environment.NewLine;
			//AMTR Informe.StrScript += "Private VGSubTotal As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoDetalle(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[22], "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], PGrupoReporte.Combo2, "TCol2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);

			if (PGrupoReporte.Filtro1)
				Informe.LlenarArr(VCampos[4], "Terceros", "Terceros", PintArr, PintAlto, 1, 1, 1, 15, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[5], PGrupoReporte.Combo4, "TCol4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[6], PGrupoReporte.Combo5, "TCol5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[7], PGrupoReporte.Combo6, "TCol6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlDetalle(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn, PGruponivel);

			StrCondicion = " Where TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

			switch (PGruponivel.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion += " And TblDocumentos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
						StrCondicion += " And TblDocumentos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
						break;
					}
				case "Rango":
				case "Fecha":
					{
						StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}
			if (PGruponivel.Filtro2)
				StrCondicion += "and TblDetalleDocumentos.IntCantidadDoc = 0" + Environment.NewLine;

			/*AMTR if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			StrCondicion += GrupoReporte.GetCondicion() + Environment.NewLine;

			// PGrupo.BolRelacion = True
			// PLinea.BolRelacion = True
			RelTercero.BolRelacion = true;
			Strsql = "SELECT TblDocumentos.IntEmpresa";
			Strsql += ",Sum(TblDetalleDocumentos.IntCantidadDoc*TblTransacciones.IntOperacionDoc) AS Cantidad" + Environment.NewLine;
			//Strsql += ",Sum(TblDetalleDocumentos.IntValorUnitario) / " + IntExpresado + "  AS VrUnitario" + Environment.NewLine;
			//Strsql += ",Sum(((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento) / TblDetalleDocumentos.IntCantidadDoc) *TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS VrUnitario" + Environment.NewLine;

			//AMTR Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)*TblTransacciones.IntOperacionDoc) / 1 / Sum (TblDetalleDocumentos.IntCantidadDoc*TblTransacciones.IntOperacionDoc) AS VrUnitario" + Environment.NewLine;

			string StrCantidadDoc = "Sum (TblDetalleDocumentos.IntCantidadDoc*TblTransacciones.IntOperacionDoc)";

			Strsql += ",case " + StrCantidadDoc + "" + Environment.NewLine;
			Strsql += "when  0 then Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)*TblTransacciones.IntOperacionDoc) / 1" + Environment.NewLine;
			Strsql += "else ";
			Strsql += "Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)*TblTransacciones.IntOperacionDoc) / 1 / " + StrCantidadDoc + "" + Environment.NewLine;
			Strsql += "End";
			Strsql += "  AS VrUnitario" + Environment.NewLine;

			Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal)*TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS Valor" + Environment.NewLine;

			Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)*TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS SubTotal" + Environment.NewLine;
			Strsql += ",Sum((TblDetalleDocumentos.IntValorDescuento) *TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS Descuento" + Environment.NewLine;
			Strsql += ",Sum((TblDetalleDocumentos.IntValorIva) *TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS Iva" + Environment.NewLine;
			Strsql += ",Sum((TblDetalleDocumentos.IntVrImpuesto1) *TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS Impuesto1" + Environment.NewLine;
			Strsql += ",Sum((TblDetalleDocumentos.IntValorCosto) *TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS Costo" + Environment.NewLine;
			Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento+TblDetalleDocumentos.intValorIva+TblDetalleDocumentos.intVrImpuesto1) * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " AS Total" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.intVrImpuesto1) AS IntVrImpuesto1 " + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.intFactor) AS Factor" + Environment.NewLine;
			Strsql += ",Min(TblDocumentos.StrReferencia1) AS Ref1" + Environment.NewLine;
			Strsql += ",Min(TblDocumentos.StrReferencia2) AS Ref2" + Environment.NewLine;
			Strsql += ",Min(TblDocumentos.StrReferencia3) AS Ref3" + Environment.NewLine;
			Strsql += ",Min(TblDetalleDocumentos.StrSerie) AS " + tblempresa.StrDescSerie + Environment.NewLine;
			Strsql += ",Min(TblDetalleDocumentos.StrSerie1) AS " + tblempresa.StrDescSerie1 + Environment.NewLine;
			Strsql += ",Min(TblDetalleDocumentos.StrSerie2) AS " + tblempresa.StrDescSerie2 + Environment.NewLine;
			Strsql += ",Min(TblDetalleDocumentos.DatFecha1) AS Fecha1" + Environment.NewLine;
			Strsql += ",Min(TblDetalleDocumentos.DatFecha2) AS Fecha2" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntCantidadDoc*TblTransacciones.IntOperacionDoc) * TblProductos.IntPeso as Peso " + Environment.NewLine;
			// .Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie1"))

			if (PGruponivel.Filtro1)
			{
				if (RelTercero.BolRelacion)
					Strsql += ",(TblDocumentos.StrTercero) As Terceros " + Environment.NewLine;
			}

			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 1) + Environment.NewLine;

			Strsql += "FROM TblDetalleDocumentos " + Environment.NewLine;
			Strsql += "INNER JOIN TblDocumentos On TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
			Strsql += "INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
			Strsql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion;
			// Strsql += "And TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
			Strsql += "GROUP BY TblDocumentos.IntEmpresa" + Environment.NewLine;
			Strsql += ", TblProductos.IntPeso" + Environment.NewLine;

			if (PGruponivel.Filtro1)
			{
				if (RelTercero.BolRelacion)
					Strsql += ",TblDocumentos.StrTercero" + Environment.NewLine;
			}

			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 2) + Environment.NewLine + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoDetalle(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			NivelReporte Pnivel = new NivelReporte();
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";

			var pBolNegrilla = default(bool);
			int PBorde = 0;
			string[] Campo = new string[10];
			byte TipoCol7;
			byte TipoCol8;
			byte TipoCol9;
			byte TipoDato;

			string combo7 = PGruposReporte.Combo7;
			if (combo7.Equals("Ref1") || combo7.Equals("Ref2") || combo7.Equals("Ref3"))
				TipoCol7 = 1;

			else if (combo7.Equals(tblempresa.StrDescSerie) || combo7.Equals(tblempresa.StrDescSerie1) || combo7.Equals(tblempresa.StrDescSerie2)
				 || combo7.Equals("Fecha1") || combo7.Equals("Fecha2") || combo7.Equals("Peso"))
				TipoCol7 = 2;

			else if (combo7.Equals("Celular") || combo7.Equals("Email") || combo7.Equals(tblempresa.StrParam1Producto) || combo7.Equals(tblempresa.StrParam2Producto) || combo7.Equals(tblempresa.StrParam3Producto))
				TipoCol7 = 3;
			else
				TipoCol7 = 0;

			string combo8 = PGruposReporte.Combo8;
			if (combo8.Equals("Ref1") || combo8.Equals("Ref2") || combo8.Equals("Ref3"))
				TipoCol8 = 1;

			else if (combo8.Equals(tblempresa.StrDescSerie) || combo8.Equals(tblempresa.StrDescSerie1) || combo8.Equals(tblempresa.StrDescSerie2)
				 || combo8.Equals("Fecha1") || combo8.Equals("Fecha2") || combo8.Equals("Peso"))
				TipoCol8 = 2;

			else if (combo8.Equals("Celular") || combo8.Equals("Email") || combo8.Equals(tblempresa.StrParam1Producto) || combo8.Equals(tblempresa.StrParam2Producto) || combo8.Equals(tblempresa.StrParam3Producto))
				TipoCol8 = 3;
			else
				TipoCol8 = 0;

			string combo9 = PGruposReporte.Combo9;
			if (combo9.Equals("Ref1") || combo9.Equals("Ref2") || combo9.Equals("Ref3"))
				TipoCol9 = 1;

			else if (combo9.Equals(tblempresa.StrDescSerie) || combo9.Equals(tblempresa.StrDescSerie1) || combo9.Equals(tblempresa.StrDescSerie2)
				 || combo9.Equals("Fecha1") || combo9.Equals("Fecha2") || combo9.Equals("Peso"))
				TipoCol9 = 2;

			else if (combo9.Equals("Celular") || combo9.Equals("Email") || combo9.Equals(tblempresa.StrParam1Producto) || combo9.Equals(tblempresa.StrParam2Producto) || combo9.Equals(tblempresa.StrParam3Producto))
				TipoCol9 = 3;
			else
				TipoCol9 = 0;

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 0;
			GrupoReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;
			switch (StrCampo)
			{
				case "Documento":
					{
						Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[13], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[14], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], Campo[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "", false);

						if (TipoCol7 == 1)
							Informe.LlenarArr(VCampos[8], PGruposReporte.Combo7, "Col7" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

						if (TipoCol8 == 1)
							Informe.LlenarArr(VCampos[9], PGruposReporte.Combo8, "Col8" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

						if (TipoCol9 == 1)
							Informe.LlenarArr(VCampos[10], PGruposReporte.Combo9, "Col9" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				case "Lote":
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, false);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						switch (StrCampo)
						{
							case "Producto":
								{
									switch (TipoCol7)
									{
										case 2:
											{
												switch (PGruposReporte.Combo7)
												{
													case "Fecha1":
													case "Fecha2":
														{
															TipoDato = 2; // Tipo Fecha
															break;
														}
													case "Peso":
														{
															TipoDato = 1; // tipo numero
															break;
														}
													default:
														{
															TipoDato = 0;
															break;
														}
												}
												Informe.LlenarArr(VCampos[8], PGruposReporte.Combo7, "Col7" + PintNivel, PintArr, PintAlto, 1, TipoDato, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
										case 3:
											{
												Informe.LlenarArr(VCampos[8], Campo[5], Campo[5] + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
									}

									switch (TipoCol8)
									{
										case 2:
											{
												switch (PGruposReporte.Combo8)
												{
													case "Fecha1":
													case "Fecha2":
														{
															TipoDato = 2; // Tipo Fecha
															break;
														}
													case "Peso":
														{
															TipoDato = 1; // tipo numero
															break;
														}
													default:
														{
															TipoDato = 0;
															break;
														}
												}
												Informe.LlenarArr(VCampos[9], PGruposReporte.Combo8, "Col8" + PintNivel, PintArr, PintAlto, 1, TipoDato, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
										case 3:
											{
												Informe.LlenarArr(VCampos[9], Campo[6], Campo[6] + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
									}

									switch (TipoCol9)
									{
										case 2:
											{
												switch (PGruposReporte.Combo9)
												{
													case "Fecha1":
													case "Fecha2":
														{
															TipoDato = 2; // Tipo Fecha
															break;
														}
													case "Peso":
														{
															TipoDato = 1; // tipo numero
															break;
														}
													default:
														{
															TipoDato = 0;
															break;
														}
												}
												Informe.LlenarArr(VCampos[10], PGruposReporte.Combo9, "Col9" + PintNivel, PintArr, PintAlto, 1, TipoDato, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}

										case 3:
											{
												Informe.LlenarArr(VCampos[10], Campo[7], Campo[7] + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
												break;
											}
									}



									switch (PGruposReporte.Combo1)
									{
										case "Detalle":
											{
												Informe.LlenarArr(VCampos[2], Campo[3], Campo[3] + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);
												break;
											}
									}

									break;
								}

							case "Tercero":
								{
									if (TipoCol7 == 3)
										Informe.LlenarArr(VCampos[8], Campo[3], Campo[3] + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									if (TipoCol8 == 3)
										Informe.LlenarArr(VCampos[9], Campo[4], Campo[4] + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									if (TipoCol9 == 3)
										Informe.LlenarArr(VCampos[10], Campo[5], Campo[5] + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									break;
								}
						}

						break;
					}
			}
			if (PGruposReporte.Filtro1)
				Informe.LlenarArr(VCampos[4], "Terceros", "Terceros" + PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			else
				switch (PGruposReporte.Combo3)
				{
					case "VrUnitario":
						{
							Informe.LlenarArr(VCampos[4], "VrUnitario", "VrUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "");
							//Informe.LlenarArr(VCampos[4], "VrUnitario", "VrUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "VrUnitarioImp" + PintNivel);
							/*Informe.StrScript += "Private Sub VrUnitarioImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
							Informe.StrScript += "  Try" + Environment.NewLine;
							Informe.StrScript += "    Valor = 0" + Environment.NewLine;
							Informe.StrScript += "    If VGCantidad <> 0 then" + Environment.NewLine;
							Informe.StrScript += "       Valor = (VGSubtotal / VGCantidad) " + Environment.NewLine;
							Informe.StrScript += "    End if" + Environment.NewLine;
							// Informe.StrScript += "    Sender.text = Valor.ToString(""n0"")" & vbCrLf
							Informe.StrScript += "    Sender.Text = Valor.ToString(\"" + Cl_VariablesGlobales.FormatoIValor + "\")" + Environment.NewLine;
							Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
							Informe.StrScript += "    Valor = 0" + Environment.NewLine;
							Informe.StrScript += "  End Try" + Environment.NewLine;
							Informe.StrScript += "End Sub" + Environment.NewLine;*/
							break;
						}
					default:
						{
							Informe.LlenarArr(VCampos[4], PGruposReporte.Combo3, "Col3" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "Col3" + PintNivel);
							break;
						}
				}
			switch (PGruposReporte.Combo4)
			{
				case "SubTotal":
					{
						Informe.LlenarArr(VCampos[5], "SubTotal", "SubTotal" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "SubTotalImp" + PintNivel);
						Informe.StrScript += "Private Sub SubTotalImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGSubTotal = 0" + Environment.NewLine;
						Informe.StrScript += "    VGSubTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[5], PGruposReporte.Combo4, "Col4" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "Col4" + PintNivel);
						break;
					}
			}

			switch (PGruposReporte.Combo2)
			{
				case "Cantidad":
					{
						Informe.LlenarArr(VCampos[3], "Cantidad", "Cantidad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "CantidadImp" + PintNivel);
						/*AMTR Informe.StrScript += "Private Sub CantidadImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGCantidad = 0 " + Environment.NewLine;
						Informe.StrScript += "    VGCantidad = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;*/
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[3], PGruposReporte.Combo2, "Col2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false, "Col2" + PintNivel);
						break;
					}
			}

			switch (PGruposReporte.Combo5)
			{
				case "SubTotal":
					{
						Informe.LlenarArr(VCampos[6], "SubTotal", "SubTotal" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false, "SubTotalImp" + PintNivel);
						/*AMTR Informe.StrScript += "Private Sub SubTotalImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
						Informe.StrScript += "  Try" + Environment.NewLine;
						Informe.StrScript += "    VGSubTotal = 0 " + Environment.NewLine;
						Informe.StrScript += "    VGSubTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
						Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
						Informe.StrScript += "  End Try" + Environment.NewLine;
						Informe.StrScript += "End Sub" + Environment.NewLine;*/
						break;
					}
				case "Telefono":
				case "Fax":
					{
						Informe.LlenarArr(VCampos[6], Campo[1], "Col5" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[6], PGruposReporte.Combo5, "Col5" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						break;
					}
			}

			// Select Case PGruposReporte.Combo5
			// Case "Telefono", "Fax"
			// Informe.LlenarArr(VCampos(6), Campo(1), "Col5" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			// Case Else
			// Informe.LlenarArr(VCampos(6), PGruposReporte.Combo5, "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			// End Select

			switch (PGruposReporte.Combo6)
			{
				case "Telefono":
				case "Fax":
					{
						Informe.LlenarArr(VCampos[7], Campo[2], "Col6" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[7], PGruposReporte.Combo6, "Col6" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						break;
					}
			}

			if (StrCampo == "TerceroD")
			{
				PintArr = PintArr + 30;
				Informe.LlenarArr(VCampos[35], "Dir.", "Dir" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[36], Campo[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[37], "Tel.", "Tel" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[38], Campo[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			if (PGruposReporte.Filtro1)
				Informe.ImprimeDetNewSoloGrupo(PGruposReporte.GruposReporte, Pnivel, PintNivel, VCampos);
			else
				Informe.ImprimeSeccion(PGruposReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}


		private static List<ObjListaCampos> ListaCamposDetalle()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Año", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Mes", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Dia", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "DiaSem", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Barrio", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Caja", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "BodegaDet", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "CcostoDet", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Ciudad", ruta_servicio = "api/Ciudades/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "CiudadDepDet", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Clase", ruta_servicio = "api/Clases/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "DocRef", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Dependencia", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "DependenciaDet", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Detalle", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Fecha1", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Gratis", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Inmueble", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesLote, ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "ProductoP", ruta_servicio = "api/Productos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Pedido", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Proveedor", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Sector", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "SectorDep", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Serie", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "SucursalDet", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "SubCCostoDet", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tarifa Iva", ruta_servicio = "api/TarifasIva/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroAux", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroDet", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TipoTercero", ruta_servicio = "api/TiposTerceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Unidad", ruta_servicio = "api/Unidades/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Usuario", ruta_servicio = "api/Usuarios/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Vendedor", ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "VendedorDet", ruta_servicio = "api/Vendedores/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Zona", ruta_servicio = "api/Transacciones/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.TerParametro1, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro2, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro3, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro4, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro5, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro6, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.Serie1, ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Imprimir", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Gestionado", ruta_servicio = "xxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroD", ruta_servicio = "api/Terceros/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.Serie2, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.ProdParametro1, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Talla", ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "Color", ruta_servicio = "xxxxxxxxxxxxx" });

				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		private static List<ObjListaCampos> ListaCamposDefectoDetalle()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "", Muestra = true, Alto = "30" });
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
