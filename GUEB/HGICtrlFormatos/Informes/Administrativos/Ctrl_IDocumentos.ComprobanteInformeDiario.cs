using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_IDocumentos
	{

		#region Imprimir

		private void ImprimirComprobanteDiario(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			//******************************** TEMPORAL ********************************//
			PGrupoReporte.Combo6 = "Total";

			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			//AMTR Cl_Informes Informe = new Cl_Informes(Forma);
			string StrSql;

			//AMTR PGrupoReporte.GruposReporte.ValidaGrupos();

			/*AMTR if (Forma.GrupoReporte.ValidaCampos(PGrupoReporte.Informe, "Tarifa Iva") == false)
			{
				Cl_FuncionesForms.MensajeCritico("En este Informe deben incluirse todas las tarifas de iva");
				return;
			}*/

			var VCampos = new Cl_VariablesGlobales.CamposInf[44];

			// VCampos(1).Izquierda = 580
			Informe.SetAnchoCampo(ref VCampos, 1, 70);
			Informe.SetAnchoCampo(ref VCampos, 2, 180);
			Informe.SetAnchoCampo(ref VCampos, 3, 80);
			Informe.SetAnchoCampo(ref VCampos, 4, 80);
			Informe.SetAnchoCampo(ref VCampos, 5, 60);
			Informe.SetAnchoCampo(ref VCampos, 6, 50);
			Informe.SetAnchoCampo(ref VCampos, 7, 70);
			Informe.SetAnchoCampo(ref VCampos, 8, 70);
			Informe.SetAnchoCampo(ref VCampos, 9, 60);
			Informe.SetAnchoCampo(ref VCampos, 10, 80);
			Informe.SetAnchoCampo(ref VCampos, 11, 80);
			Informe.SetAnchoCampo(ref VCampos, 12, 80);
			Informe.SetAnchoCampo(ref VCampos, 13, 80);

			Informe.SetAnchoCampo(ref VCampos, 21, 20);
			Informe.SetAnchoCampo(ref VCampos, 22, 50);
			Informe.SetAnchoCampo(ref VCampos, 23, 50);
			Informe.SetAnchoCampo(ref VCampos, 24, 180);
			Informe.SetAnchoCampo(ref VCampos, 25, 200);
			Informe.SetAnchoCampo(ref VCampos, 26, 60);

			Informe.SetAnchoCampo(ref VCampos, 31, 70);
			Informe.SetAnchoCampo(ref VCampos, 32, 260);
			Informe.SetAnchoCampo(ref VCampos, 33, 60);
			Informe.SetAnchoCampo(ref VCampos, 34, 100);

			Informe.SetAnchoCampo(ref VCampos, 41, 70);
			Informe.SetAnchoCampo(ref VCampos, 42, 70);
			Informe.SetAnchoCampo(ref VCampos, 43, 640);

			// AMTR
			nombre_informe = "Comprobante Informe Diario";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			QryDocsComprobanteDiario(PGrupoReporte);
			StrSql = SqlComprobanteDiario(PGrupoReporte);

			PstrInforme = PGrupoReporte.Titulo_Informe; //PstrInforme = Forma.Informe.Titulo.Text;

			switch (PGrupoReporte.OptIntervalo)
			{
				case "Periodo":
					{
						PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;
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

			//AMTR Informe.CrearInforme(StrSql, PstrInforme);
			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa); //AMTR

			// If Len(Forma.CboColumna7.Text) > 0 Then
			// Informe.Horizontal(True)
			// End If
			// If Len(Forma.CboColumna8.Text) > 0 Then
			// Informe.Horizontal(True)
			// End If
			// If Len(Forma.CboColumna9.Text) > 0 Then
			// Informe.Horizontal(True)
			// End If

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;

			Informe.LlenarArr(VCampos[1], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "DCTOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "ITEMS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[7], "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "IVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "IMP1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(10), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Informe.LlenarArr(VCampos[10], PGrupoReporte.Combo6, "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoComprobanteDiario(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;

			Informe.LlenarArr(VCampos[32], "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "IntCantidad", "TIntCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[7], "Valor", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "Iva", "TIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "Impuesto1", "TImpuesto1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[10], PGrupoReporte.Combo6, "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			if (PGrupoReporte.Filtro1)
			{
				double tamano = Convert.ToDouble(PTamano);
				// se crea primero el panel  que muestra los totales de la izquierda
				ImprimirTotalesComprobanteDiario(ref Informe, ref PFuente, ref tamano, PintArr + 30, PGrupoReporte);
				// se resta los 30  para que inicie en la misma linea  que la seccion anterior que serian 15 del titulo y 15 del registro.
				PintArr = PintArr - 30;
			}
			else
				PintArr = PintArr + 30;

			Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

			DataTable Lector = new DataTable();
			string Codigo;
			string Descripcion;
			double Cantidad;
			double Valor;
			var pBolNegrilla = default(bool);
			int Pborde = 0;
			double TotalCan = 0;
			double TotalVal = 0;
			double Cambio;
			string StrSqlT;

			Cambio = SqlComprobanteDiarioCambio(PGrupoReporte);
			StrSqlT = SqlComprobanteDiarioPagos(PGrupoReporte) + Environment.NewLine;

			StrSqlT += "Union all" + Environment.NewLine;

			StrSqlT += SqlComprobanteDiarioNoPagos(PGrupoReporte) + Environment.NewLine;

			// StrSqlT += "Union all" & vbCrLf
			// StrSqlT += SqlComprobanteDiarioRetenciones(Forma.GrupoReporte) & vbCrLf

			// StrSqlT = "SElect 0 as fp, 0 as Descripcion, 0 as Cantidad,0 as valor"

			StrSql = "Select Fp" + Environment.NewLine;
			StrSql += ", Descripcion" + Environment.NewLine;
			StrSql += ", Sum(Cantidad)as Cantidad" + Environment.NewLine;
			StrSql += ", Sum(Valor) as Valor" + Environment.NewLine;

			StrSql += "from (" + Environment.NewLine;
			StrSql += StrSqlT + Environment.NewLine;
			StrSql += ")" + Environment.NewLine;

			StrSql += "Total" + Environment.NewLine;
			StrSql += "Group by Fp" + Environment.NewLine;
			StrSql += ", Descripcion" + Environment.NewLine;

			Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables[0];
			Informe.LlenarArr(VCampos[1], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[32], "F.PAGO", "FPAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[33], "# TR.", "TR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[34], "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			for (j = 0; j <= Lector.Rows.Count - 1; j++)
			{
				try
				{
					PintArr = PintArr + 15;
					Codigo = Convert.ToString(Lector.Rows[j]["Fp"]);
					Descripcion = Convert.ToString(Lector.Rows[j]["Descripcion"]);
					Cantidad = Convert.ToDouble(Lector.Rows[j]["Cantidad"]);
					try
					{
						Valor = Convert.ToDouble(Lector.Rows[j]["Valor"]);
					}
					catch (Exception ex)
					{
						Valor = 0;
					}

					if (Codigo == "1")
						Valor = Valor - Cambio;

					TotalVal = TotalVal + Valor;
					TotalCan = TotalCan + Cantidad;
					Informe.LlenarArr(VCampos[1], Codigo, "CampoC" + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[32], Descripcion, "CampoD" + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[33], Cantidad.ToString("#,###"), "Campo1" + j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[34], Valor.ToString("#,###"), "Campo2" + j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}
				catch (Exception ex)
				{
					//AMTR Cl_Funciones.DesplegarError(ex);
				}
			}

			PintArr = PintArr + 30;
			pBolNegrilla = true;
			Informe.LlenarArr(VCampos[32], "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(23), Format(TotalCan, "#,###"), "Campo1u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos[34], TotalVal.ToString("#,###"), "Campo2u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			// Invetario de Equipos
			PintArr = PintArr + 30;
			Cl_EjecutarSQL Cmd1 = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

			DataTable Lector1 = new DataTable();
			string StrSqlT1 = "";
			string Descripcion1;
			string Serial;
			string Ubicacion;

			StrSqlT1 += SqlComprobanteDiarioInventario(PGrupoReporte) + Environment.NewLine;

			Lector1 = Cmd1.SelectSqlDataSet(StrSqlT1, "TB1").Tables[0];
			Informe.LlenarArr(VCampos[1], "EQUIPO", "EQUIPO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[32], "SERIAL", "SERIAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[33], "", "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[34], "UBICACION", "UBICACI", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			for (j = 0; j <= Lector1.Rows.Count - 1; j++)
			{
				try
				{
					PintArr = PintArr + 15;
					Ubicacion = Convert.ToString(Lector1.Rows[j]["Ubicacion"]);
					Descripcion1 = Convert.ToString(Lector1.Rows[j]["Descripcion"]);
					Serial = Convert.ToString(Lector1.Rows[j]["Serial"]);

					Informe.LlenarArr(VCampos[1], Descripcion1, "CampoCI" + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[32], Serial, "Campo1I" + j, PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
					Informe.LlenarArr(VCampos[34], Ubicacion, "CampoDI" + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, pBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				}
				catch (Exception ex)
				{
					//Cl_Funciones.DesplegarError(ex);
				}
			}


			Informe.CrearTotal("Total", 5, Informe.ACampos);


			//AMTR Informe.MostrarInformeScript();
		}

		private void ImprimirTotalesComprobanteDiario(ref Cl_Informes Informe, ref string PFuente, ref double PTamano, int PInicia, CondicionReporte PGrupoReporte)
		{
			string StrSql;
			Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

			DataTable Lector2 = new DataTable();
			Cl_VariablesGlobales.CamposInf[] VCampos = new Cl_VariablesGlobales.CamposInf[5];
			int j = 0;
			bool PbolNegrilla = default(bool);
			int Pborde = 0;
			double campo1 = 0;
			double campo2 = 0;
			double campo3 = 0;

			VCampos[1].Izquierda = 500;
			VCampos[1].Ancho = 100;
			Informe.SetAnchoCampo(ref VCampos, 2, 100);
			Informe.SetAnchoCampo(ref VCampos, 3, 100);
			Informe.SetAnchoCampo(ref VCampos, 4, 35);

			StrSql = SqlTotalesComprobanteDiario(PGrupoReporte);

			PbolNegrilla = false;
			PintArr = PInicia;
			// ImprimirLinea(Informe, PFuente, PTamano, "Totales", VCampos(1).Izquierda, 300)
			Lector2 = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables[0];

			Informe.LlenarArr(VCampos[1], PGrupoReporte.Combo7, "Colx", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], PGrupoReporte.Combo8, "Coly", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], PGrupoReporte.Combo9, "Colz", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			IncLinea(1);
			try
			{
				campo1 = Convert.ToDouble(Lector2.Rows[j][PGrupoReporte.Combo7]);
			}
			catch (Exception ex) { }

			try
			{
				campo2 = Convert.ToDouble(Lector2.Rows[j][PGrupoReporte.Combo8]);
			}
			catch (Exception ex) { }

			try
			{
				campo3 = Convert.ToDouble(Lector2.Rows[j][PGrupoReporte.Combo9]);
			}
			catch (Exception ex) { }

			Informe.LlenarArr(VCampos[1], campo1.ToString(tblempresa.StrFormatoIValor), "Campo1", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, null/* Conversion error: Set to default value for this argument */);
			Informe.LlenarArr(VCampos[2], campo2.ToString(tblempresa.StrFormatoIValor), "Campo2", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[3], campo3.ToString(tblempresa.StrFormatoIValor), "Campo3", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			IncLinea(1);
		}

		#endregion

		#region Qry

		public void QryDocsComprobanteDiario(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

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

			string[] array = { "Establecimiento" };
			StrCondicion = StrCondicion + GrupoReporte.GetCondicion(array) + Environment.NewLine;

			Strsql = "SELECT TblDocumentos.IntEmpresa, TblDocumentos.IntTransaccion" + Environment.NewLine;
			Strsql += ",max(TblDocumentos.IntDocumento) - min(TblDocumentos.IntDocumento) + 1 Doc" + Environment.NewLine;
			Strsql += ",Count(DISTINCT TblDetalleDocumentos.StrProducto) Items" + Environment.NewLine;
			Strsql += ",min(TblDocumentos.IntDocumento) DocI" + Environment.NewLine;
			Strsql += ",max(TblDocumentos.IntDocumento) DocF" + Environment.NewLine;
			Strsql += "From TblDetalleDocumentos" + Environment.NewLine;

			// se valida si la relacion de produto esta activa  para incluirla en el la consulta
			if (RelProducto.BolRelacion == false)
				Strsql += RelProducto.StrRelacion;

			// se valida si la relacion de documento esta activa  para incluirla en el la consulta
			if (RelDetalledocumentos.BolRelacion == false)
				Strsql += RelDetalledocumentos.StrRelacion;

			// Strsql += "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto " & vbCrLf
			// Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  and  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += " GROUP BY TblDocumentos.IntEmpresa, TblDocumentos.IntTransaccion" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			Cl_FuncionesBD.ActualizaConsulta(string.Format("QryDocsComprobanteDiario{0}", usuario_vistas), Strsql, conexion_sql);
		}

		#endregion

		#region Sql

		public string SqlComprobanteDiario(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;
			string StrCondicion1;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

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

			StrCondicion1 = " Where TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			switch (PGruponivel.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion1 += " And TblDocumentos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
						StrCondicion1 += " And TblDocumentos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
						break;
					}

				case "Rango":
				case "Fecha":
					{
						StrCondicion1 += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}

			/* AMTR if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion1 += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			string[] array = { "Establecimiento" };
			StrCondicion = StrCondicion1 + PGruponivel.GruposReporte.GetCondicion(array) + Environment.NewLine;


			Strsql = "SELECT " + Environment.NewLine;
			Strsql += " Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * TblTransacciones.IntOperacionDoc) AS Valor" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntValorIva  * TblTransacciones.IntOperacionDoc) AS Iva" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto1  * TblTransacciones.IntOperacionDoc) AS Impuesto1" + Environment.NewLine;
			Strsql += ",Sum(TblDetalleDocumentos.IntValorDescuento  * TblTransacciones.IntOperacionDoc) AS Dscto " + Environment.NewLine;
			Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal -  TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva + TblDetalleDocumentos.IntVrImpuesto1)  * TblTransacciones.IntOperacionDoc) AS Total" + Environment.NewLine;
			// se valida si es el informe de tirilla para incluir el filtro el valor 1 

			if (PGruponivel.Informe == "23104118")
			{
				Strsql += ", (SELECT sum(TblDocumentos.IntValorPar1) from TblDocumentos  " + Environment.NewLine;
				Strsql += StrCondicion1 + Environment.NewLine;

				// se valida si en el filtro de los niles esta  transaccion o documento
				switch (PGruponivel.GruposReporte.Nivel1.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel1.Combo, PGruponivel.GruposReporte.Nivel1.Combo.LblNombre.Text);
							break;
						}
				}
				switch (PGruponivel.GruposReporte.Nivel2.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel2.Combo, PGruponivel.GruposReporte.Nivel2.Combo.LblNombre.Text);
							break;
						}
				}
				switch (PGruponivel.GruposReporte.Nivel3.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel3.Combo, PGruponivel.GruposReporte.Nivel3.Combo.LblNombre.Text);
							break;
						}
				}
				switch (PGruponivel.GruposReporte.Nivel4.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel4.Combo, PGruponivel.GruposReporte.Nivel4.Combo.LblNombre.Text);
							break;
						}
				}
				switch (PGruponivel.GruposReporte.Nivel5.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel5.Combo, PGruponivel.GruposReporte.Nivel5.Combo.LblNombre.Text);
							break;
						}
				}
				switch (PGruponivel.GruposReporte.Nivel6.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel6.Combo, PGruponivel.GruposReporte.Nivel6.Combo.LblNombre.Text);
							break;
						}
				}
				switch (PGruponivel.GruposReporte.Nivel7.CboNivel.Text)
				{
					case "Transaccion":
					case "Documento":
						{
							Strsql += Cl_Informes.GetCondCombo(PGruponivel.GruposReporte.Nivel7.Combo, PGruponivel.GruposReporte.Nivel7.Combo.LblNombre.Text);
							break;
						}
				}
				Strsql += " ) as  Tvalor1 ";
			}

			// 'Strsql += ",Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) As Tvalor1 " & vbCrLf

			if (RelTransaccion.BolRelacion == true)
			{
				Strsql += ",TblTransacciones.StrPrefijo + '- ' + CAST( Min(QryDocsComprobanteDiario.DocI) as varchar) AS DocI" + Environment.NewLine;
				Strsql += ",TblTransacciones.StrPrefijo + '- ' + CAST( Max(QryDocsComprobanteDiario.DocF)as varchar) AS DocF" + Environment.NewLine;
			}
			else
			{
				Strsql += ",Min(TblDocumentos.IntDocumento) AS DocI" + Environment.NewLine;
				Strsql += ",Max(TblDocumentos.IntDocumento) AS DocF" + Environment.NewLine;
			}

			Strsql += ",Max(QryDocsComprobanteDiario.doc) AS Docs" + Environment.NewLine;
			Strsql += ",Max(QryDocsComprobanteDiario.items) AS Items" + Environment.NewLine;
			Strsql += ",Count(DISTINCT TblDetalleDocumentos.StrProducto) AS Prod" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;

			Strsql += "From TblDetalleDocumentos" + Environment.NewLine;
			// se valida si la relacion de produto esta activa  para incluirla en el la consulta
			if (RelProducto.BolRelacion == false)
				Strsql += RelProducto.StrRelacion;
			// se valida si la relacion de documento esta activa  para incluirla en el la consulta
			if (RelDetalledocumentos.BolRelacion == false)
				Strsql += RelDetalledocumentos.StrRelacion;
			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += "INNER JOIN QryDocsComprobanteDiario" + usuario_vistas + " as QryDocsComprobanteDiario ON QryDocsComprobanteDiario.IntEmpresa = TblDocumentos.IntEmpresa  and QryDocsComprobanteDiario.IntTransaccion = TblDocumentos.IntTransaccion" + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			if (RelTransaccion.BolRelacion == true)
				Strsql += " GROUP BY TblDocumentos.IntEmpresa,TblTransacciones.StrPrefijo" + Environment.NewLine;
			else
				Strsql += " GROUP BY TblDocumentos.IntEmpresa" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine + Environment.NewLine;

			return Strsql;
		}

		public string SqlTotalesComprobanteDiario(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;
			string StrCondicion1;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

			StrCondicion1 = " Where TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			switch (PGruponivel.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion1 += " And TblDocumentos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
						StrCondicion1 += " And TblDocumentos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
						break;
					}

				case "Rango":
				case "Fecha":
					{
						StrCondicion1 += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}

			/*AMTR if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			// se excluye  dentro de las llaves los filtros que no tendrá en cuenta
			string[] array = { "Producto", "Establecimiento", "Linea", "Grupo", "Tipo" };
			StrCondicion = StrCondicion1 + PGruponivel.GruposReporte.GetCondicion(array) + Environment.NewLine;

			Strsql = "SELECT " + Environment.NewLine;
			Strsql += " Sum(TblDocumentos.Intvalor * TblTransacciones.IntOperacionDoc) as Valor" + Environment.NewLine;
			Strsql += " ,Sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) as Dscto" + Environment.NewLine;
			Strsql += " ,Sum(TblDocumentos.IntSubtotal  * TblTransacciones.IntOperacionDoc) as SubTotal" + Environment.NewLine;
			Strsql += " ,Sum(TblDocumentos.IntIva  * TblTransacciones.IntOperacionDoc) as Iva" + Environment.NewLine;
			Strsql += " ,Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) as Impuesto1" + Environment.NewLine;
			Strsql += " ,Sum(TblDocumentos.IntRetFte * TblTransacciones.IntOperacionDoc) as RetFte" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetCree * TblTransacciones.IntOperacionDoc) as RetCree" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetIva * TblTransacciones.IntOperacionDoc) as RetIva" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetIca * TblTransacciones.IntOperacionDoc) as RetIca" + Environment.NewLine;
			Strsql += " ,Sum(TblDocumentos.IntCostoAgregado * TblTransacciones.IntOperacionDoc) as CostoA" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntNeto * TblTransacciones.IntOperacionDoc) as Neto" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) as Total" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) as Valor1" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar2 * TblTransacciones.IntOperacionDoc) as Valor2" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar3 * TblTransacciones.IntOperacionDoc) as Valor3" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar4 * TblTransacciones.IntOperacionDoc) as Valor4" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntIntereses * TblTransacciones.IntOperacionDoc ) as Intereses" + Environment.NewLine;

			Strsql += "From TblDocumentos" + Environment.NewLine;
			Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;

			Strsql += StrCondicion + Environment.NewLine;

			return Strsql;
		}

		public double SqlComprobanteDiarioCambio(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			// EvaluarListas(PGruponivel)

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

			/*AMTR if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			string[] array = { "Producto", "Establecimiento", "Linea", "Grupo", "Tipo" };
			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion(array) + Environment.NewLine;

			Strsql = "select Sum(TblDocumentos.IntCambio  * TblTransacciones.IntOperacionDoc) as Cambio" + Environment.NewLine;
			Strsql += "from TblDocumentos" + Environment.NewLine;
			Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" + Environment.NewLine;
			// Strsql += EvaluarRelaciones() & vbCrLf
			Strsql += StrCondicion;

			try
			{
				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

				return Convert.ToDouble(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
			}
			catch (Exception ex)
			{
				return 0;
			}
		}

		public string SqlComprobanteDiarioPagos(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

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

			/*if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			// con esta linea se excluyen de la condicion los filtros que esten dentro de las llaves
			string[] array = { "Producto", "Establecimiento", "Linea", "Grupo", "Tipo" };
			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion(array) + Environment.NewLine;

			Strsql = "select TblDocumentosPago.IntForPago as Fp" + Environment.NewLine;
			Strsql += ",TblFormasDepago.StrDescripcion as Descripcion" + Environment.NewLine;
			Strsql += ",Count(TblDocumentosPago.IntEmpresa)as Cantidad" + Environment.NewLine;
			Strsql += ",Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)as Valor" + Environment.NewLine;
			Strsql += "from TblDocumentosPago" + Environment.NewLine;
			Strsql += "inner join TblFormasDepago on TblDocumentosPago.IntForPago = TblFormasDepago.intIdFormapago" + Environment.NewLine;
			Strsql += "inner join TblDocumentos on TblDocumentosPago.IntEmpresa = TblDocumentos.intEmpresa and TblDocumentosPago.IntTransaccion = TblDocumentos.intTransaccion And TblDocumentosPago.IntDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
			Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" + Environment.NewLine;
			// If RelDetalledocumentos.BolRelacion = True Or RelProducto.BolRelacion Then
			// Strsql += " INNER Join TblDetalleDocumentos   ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
			// End If
			// If RelProducto.BolRelacion Then
			// Strsql += RelProducto.StrRelacion & vbCrLf
			// End If
			// If RelGrupo.BolRelacion Then
			// Strsql += RelGrupo.StrRelacion & vbCrLf
			// End If
			// If RelLinea.BolRelacion Then
			// Strsql += RelLinea.StrRelacion & vbCrLf
			// End If
			// If PTipoPr.BolRelacion Then
			// Strsql += PTipoPr.StrRelacion & vbCrLf
			// End If
			Strsql += StrCondicion;
			Strsql += "Group by TblDocumentosPago.IntForPago , TblFormasDepago.StrDescripcion" + Environment.NewLine;

			return Strsql;
		}

		public string SqlComprobanteDiarioNoPagos(CondicionReporte PGruponivel)
		{
			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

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

			/*AMTR if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + Environment.NewLine;
			}*/

			string[] array = { "Producto", "Establecimiento", "Linea", "Grupo", "Tipo" };
			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion(array) + Environment.NewLine;

			Strsql = "select TblFormasDepago.IntIdFormaPago as Fp" + Environment.NewLine;
			Strsql += ",TblFormasDepago.StrDescripcion as Descripcion" + Environment.NewLine;
			Strsql += ",Count(TblDocumentos.IntEmpresa )as Cantidad" + Environment.NewLine;
			Strsql += ",CASE IntSoloNeto When  1 THEN Sum(TblDocumentos.IntNeto  * TblTransacciones.IntOperacionDoc)  ELSE Sum(TblDocumentos.IntTotal  * TblTransacciones.IntOperacionDoc)  END as Valor" + Environment.NewLine;
			Strsql += "from TblFormasdePAgo, TblDocumentos" + Environment.NewLine;
			Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" + Environment.NewLine;
			Strsql += "Left outer join TblDocumentosPago on TblDocumentos.IntEmpresa = TblDocumentosPago.intEmpresa and TblDocumentos.IntTransaccion = TblDocumentosPago.intTransaccion and TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" + Environment.NewLine;
			// If RelDetalledocumentos.BolRelacion = True Or RelProducto.BolRelacion Then
			// Strsql += " INNER Join TblDetalleDocumentos   ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
			// End If
			// If RelProducto.BolRelacion Then
			// Strsql += RelProducto.StrRelacion & vbCrLf
			// End If
			// If RelGrupo.BolRelacion Then
			// Strsql += RelGrupo.StrRelacion & vbCrLf
			// End If
			// If RelLinea.BolRelacion Then
			// Strsql += RelLinea.StrRelacion & vbCrLf
			// End If
			// If PTipoPr.BolRelacion Then
			// Strsql += PTipoPr.StrRelacion & vbCrLf
			// End If
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += "And TblFormasDepago.IntFpGrupo = 5" + Environment.NewLine;
			Strsql += "and TblDocumentosPago.IntEmpresa is null" + Environment.NewLine;
			Strsql += "Group by TblFormasDepago.IntIdFormaPago , TblFormasDepago.StrDescripcion, TblTransacciones.IntSoloNeto" + Environment.NewLine;

			return Strsql;
		}

		public string SqlComprobanteDiarioInventario(CondicionReporte PGruponivel)
		{
			string Strsql;
			string StrCondicion = "";

			StrCondicion += PGruponivel.GruposReporte.GetIncluirCondicion("Establecimiento") + Environment.NewLine;

			Strsql = "select isnull(TblEstacionesPos.StrDescripcion,'') as Descripcion" + Environment.NewLine;
			Strsql += ",isnull(StrSerial,'') as Serial" + Environment.NewLine;
			Strsql += ",isnull(StrUbicacion,'') as Ubicacion" + Environment.NewLine;
			Strsql += "from TblEstacionesPos" + Environment.NewLine;
			Strsql += "inner join TblEstablecimientos on TblEstablecimientos.StrIdEstablecimiento=TblEstacionesPos.StrEstablecimiento" + Environment.NewLine;
			Strsql += "where StrIdEstacion=StrIdEstacion" + Environment.NewLine;
			Strsql += StrCondicion;

			return Strsql;
		}

		#endregion

		private void LlenarCamposGrupoComprobanteDiario(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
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
				case "Documento":
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[23], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[24], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[25], Campo[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}

				default:
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						if (StrCampo == "Transaccion")
						{
							Informe.LlenarArr(VCampos[3], "DocI", "DocI" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[4], "DocF", "DocF" + PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[5], "Docs", "DocS" + PintNivel, PintArr, PintAlto, 1, 0, 2, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
							Informe.LlenarArr(VCampos[6], "Items", "ProdD" + PintNivel, PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						}

						break;
					}
			}
			// Informe.LlenarArr(VCampos(2), "Valor", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos[7], "Valor", "Valor" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[8], "Iva", "Iva" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[9], "Impuesto1", "Impuesto1" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[10], PGrupoReporte.Combo6, "Col6" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			if (PGrupoReporte.Filtro1)
				Informe.LlenarArr(VCampos[3], "Terceros", "Terceros" + PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			switch (StrCampo)
			{
				case "Transaccion":
					{
						PintArr = PintArr + 15;
						Informe.LlenarArr(VCampos[41], "", "Espa" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[42], "Res. Dian", "Res" + PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[43], Campo[1], "Res1" + PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}

		public static List<ObjListaCampos> ListaCamposComprobanteInformeDiario()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tarifa Iva", ruta_servicio = "api/TarifasIva/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				//Lista.Add(new ObjListaCampos() { Campo = "Establecimiento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Caja", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tipo", ruta_servicio = "api/Tipos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Usuario", ruta_servicio = "api/Usuarios/Consultar" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoComprobanteInformeDiario()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Tarifa Iva", ruta_servicio = "api/TarifasIva/Consultar", Muestra = true, Alto = "15" });

				return Lista;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception);
			}
		}
	}
}
