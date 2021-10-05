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
	public partial class Ctrl_ICartera
	{
		private void ImprimirPagos(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			var VCampos = new Cl_VariablesGlobales.CamposInf[39];

			//AMTR Forma.GrupoReporte.ValidaGrupos();

			Informe.SetAnchoCampo(ref VCampos, 1, 20);
			Informe.SetAnchoCampo(ref VCampos, 2, 50);
			Informe.SetAnchoCampo(ref VCampos, 3, 70);
			Informe.SetAnchoCampo(ref VCampos, 4, 70);
			Informe.SetAnchoCampo(ref VCampos, 5, 70);
			Informe.SetAnchoCampo(ref VCampos, 6, 30);
			Informe.SetAnchoCampo(ref VCampos, 7, 70);
			Informe.SetAnchoCampo(ref VCampos, 8, 70);
			Informe.SetAnchoCampo(ref VCampos, 9, 70);
			Informe.SetAnchoCampo(ref VCampos, 10, 70);
			Informe.SetAnchoCampo(ref VCampos, 11, 70);
			Informe.SetAnchoCampo(ref VCampos, 12, 70);
			Informe.SetAnchoCampo(ref VCampos, 13, 70);

			Informe.SetAnchoCampo(ref VCampos, 21, 70);
			Informe.SetAnchoCampo(ref VCampos, 22, 210);


			VCampos[30].Izquierda = 0;
			VCampos[30].Ancho = 0;

			Informe.SetAnchoCampo(ref VCampos, 31, 70);

			// Informe.SetAnchoCampo(VCampos, 32, 140)
			Informe.SetAnchoCampo(ref VCampos, 32, 250);
			Informe.SetAnchoCampo(ref VCampos, 33, 70);
			Informe.SetAnchoCampo(ref VCampos, 34, 250);
			Informe.SetAnchoCampo(ref VCampos, 35, 30);
			Informe.SetAnchoCampo(ref VCampos, 36, 140);
			Informe.SetAnchoCampo(ref VCampos, 37, 30);
			Informe.SetAnchoCampo(ref VCampos, 38, 80);

			if (PGrupoReporte.GruposReporte.MuestraDetalle("Pago") == false)
			{
				//AMTR Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el filtro Pago");
				return;
			}

			nombre_informe = "Pagos";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlPagos(PGrupoReporte);

			PstrInforme = PGrupoReporte.Titulo_Informe + "   " + PGrupoReporte.RgTipoCartera;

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

			if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento") | PGrupoReporte.GruposReporte.MuestraDetalle("Tipo"))
			{
				Informe.LlenarArr(VCampos[1], "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[2], "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[3], "REF", "REF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[4], "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[5], "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(VCampos[21], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			Informe.LlenarArr(VCampos[6], "Edad", "Edad", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "Pago", "Pago", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "ReteIva", "ReteIva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "ReteFte", "ReteFte", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[10], "Nota", "Nota", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[11], "Desnto", "Desnto", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[12], "Otro", "Otro", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[13], "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoPagos(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}


			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[22], "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "Edad", "TEdad", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "ReteIva", "TReteIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "ReteFte", "TReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[10], "Nota", "TNota", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[11], "Descuento", "TDescuento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[12], "Otro", "TOtro", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[13], "Total", "TTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlPagos(CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql = string.Empty, StrCondicion = string.Empty;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel);

			StrCondicion = " Where TblDocPagos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			// If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			// StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			// StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			// Else
			// StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
			// StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
			// End If

			switch (PGruponivel.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion += "And TblDocPagos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
						StrCondicion += "And TblDocPagos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
						break;
					}
				case "Rango":
					{
						StrCondicion += "And TblDocPagos.DatFecha >= '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'";
						StrCondicion += "And TblDocPagos.DatFecha <= '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'";
						break;
					}
				case "Fecha":
					{
						StrCondicion += "And TblDocPagos.DatFecha = '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "'";
						break;
					}
			}

			if (PGruponivel.Filtro1)
				StrCondicion += "And TblDocPagos.IntEstado = 2" + Environment.NewLine;

			/*if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			StrCondicion += PGruponivel.GruposReporte.GetCondicion() + Environment.NewLine;

			RelTrPago.BolRelacion = true;
			RelTercero.BolRelacion = true;
			RelDocumento.BolRelacion = true;
			// PVendedor.BolRelacion = True

			Strsql = "SELECT  TblDocPagos.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblDocPagos.DatFechaPago as fecha" + Environment.NewLine;
			Strsql += ",Sum(CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago  END) / " + IntExpresado + " as Total" + Environment.NewLine;
			Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 1 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " + IntExpresado + "  ELSE 0 END) AS 'Pago'" + Environment.NewLine;
			Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 2 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " + IntExpresado + "  ELSE 0 END) AS 'ReteIva'" + Environment.NewLine;
			Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 3 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " + IntExpresado + "  ELSE 0 END) AS 'ReteFte'" + Environment.NewLine;
			Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 4 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " + IntExpresado + "  ELSE 0 END) AS 'Nota'" + Environment.NewLine;
			Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 5 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " + IntExpresado + "  ELSE 0 END) AS 'Descuento'" + Environment.NewLine;
			Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 6 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " + IntExpresado + "  ELSE 0 END) AS 'Otro'" + Environment.NewLine;
			// If PDocPago.BolRelacion = True Or PTipo1.BolRelacion = True Then
			if (RelCuota.BolRelacion == false)
				Strsql += ",avg(" + Cl_FuncionesBD.StringEdadPago() + ") as Edad " + Environment.NewLine;
			else
				Strsql += ",Case when TblDocumentos.IntCartera=1 then  avg(DATEDIFF(day,TblDocumentosCuotas.DatVencimiento,TblDocPagos.datFecha)) else avg(" + Cl_FuncionesBD.StringEdadPago() + ") end as Edad " + Environment.NewLine;

			if (PGruponivel.Filtro1)
			{
				Strsql += ",TblTerceros.StrIdTercero as Tercero" + Environment.NewLine;
				Strsql += ",TblTerceros.StrNombre as TerceroNom" + Environment.NewLine;
				Strsql += ",TblDetallePagos.IntTransaccion as Transaccion" + Environment.NewLine;
				Strsql += ",TblDetallePagos.IntDocumento as Documento" + Environment.NewLine;
				Strsql += ",TblDetallePagos.IntDocRef as DocRef" + Environment.NewLine;
			}
			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;
			Strsql += "FROM TblDocPagos " + Environment.NewLine;
			Strsql += "INNER JOIN TblDetallePagos ON (TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and  TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo)" + Environment.NewLine;
			Strsql += "lEFT JOIN TblConceptosPago ON (TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago)" + Environment.NewLine;
			// Strsql += "Left JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND  TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf

			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += "GROUP BY TblDocPagos.IntEmpresa" + Environment.NewLine;
			Strsql += ",TblDocPagos.DatFechaPago " + Environment.NewLine;
			// Strsql += "," & Cl_FuncionesBD.StringEdadPago & vbCrLf
			// If PDocPago.BolRelacion = True Or PTipo1.BolRelacion = True Then

			if (PGruponivel.Filtro1)
			{
				Strsql += ",TblTerceros.StrIdTercero" + Environment.NewLine;
				Strsql += ",TblTerceros.StrNombre" + Environment.NewLine;
				Strsql += ",TblDetallePagos.IntTransaccion" + Environment.NewLine;
				Strsql += ",TblDetallePagos.IntDocumento" + Environment.NewLine;
				Strsql += ",TblDetallePagos.IntDocRef" + Environment.NewLine;
			}

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine;

			if (RelCuota.BolRelacion == true)
				Strsql += ",TblDocumentos.IntCartera" + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoPagos(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{
			NivelReporte Pnivel = new NivelReporte();
			string StrCampo = "";
			string StrCodigo = "";
			string StrDescripcion = "";
			var pBolNegrilla = default(bool);
			int PBorde = 0;
			var Campo1 = new string[10];

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 0;

			PGrupoReporte.GruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo1);

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;

			switch (StrCampo)
			{
				case "Pago":
				case "Tipo":
				case "Documento":
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[3], Campo1[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[4], Campo1[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[5], Campo1[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				case "Documento1":
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[3], Campo1[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[4], "", "Espacio1" + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[5], "", "Espacio2" + PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				case "Cuota":
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[4], Campo1[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, false);
						break;
					}
				default:
					{
						switch (StrCampo)
						{
							case "Fecha":
							case "Fecha Pago":
								{
									Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, false);
									break;
								}
							default:
								{
									Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									break;
								}
						}
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.LlenarArr(VCampos[6], "Edad", "Edad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[7], "Pago", "Pago" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[8], "ReteIva", "ReteIva" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[9], "ReteFte", "ReteFte" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[10], "Nota", "Nota" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[11], "Descuento", "Descuento" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[12], "Otro", "Otro" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[13], "Total", "Total" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			if (StrCampo == "TerceroD" | StrCampo == "DependenciaD")
			{
				PintArr = PintArr + 15;
				Informe.LlenarArr(VCampos[33], "Contacto", "Contacto" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[34], Campo1[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[11], "Cupo", "Cupo" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], Campo1[6], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				Informe.LlenarArr(VCampos[31], "Nombre C.", "NombreC" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[32], Campo1[4], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				PintArr = PintArr + 15;

				Informe.LlenarArr(VCampos[31], "Dir.", "Dir" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[32], Campo1[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[33], "Tel.", "Tel" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[34], Campo1[3], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[11], "Plazo", "Plazo" + PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], Campo1[7], PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

				PintArr = PintArr + 15;
			}

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}


		public static List<ObjListaCampos> ListaCamposPagos()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Ciudad", ruta_servicio = "api/Ciudades/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Concepto", ruta_servicio = "api/ConceptosPago/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Cuota", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Dependencia", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = "DependenciaD", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "DocRef", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "DocRefPago", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Fecha", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Fecha Pago", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Imprimir", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Inmueble", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Pago", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });
				Lista.Add(new ObjListaCampos() { Campo = "Sector", ruta_servicio = "api/Sectores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroD", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroDet", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TerceroAux", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tipo", ruta_servicio = "api/Tipos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "TrPago", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Vendedor", ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "VendedorTer", ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "VendedorTerDet", ruta_servicio = "api/Vendedores/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = "Recaudador", ruta_servicio = "xxxxxxxxxxxxxxxxxxxxxxxxxxx" });

				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoPagos()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Pago", ruta_servicio = "", Muestra = true, Alto = "15" });
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

	}
}
