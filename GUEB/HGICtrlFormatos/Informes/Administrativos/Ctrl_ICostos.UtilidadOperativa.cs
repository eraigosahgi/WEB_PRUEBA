using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ICostos
	{
		private void ImprimirUtilidad(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = string.Empty;
			//AMTR Forma.GrupoReporte.ValidaGrupos();

			var VCampos = new Cl_VariablesGlobales.CamposInf[35];

			Informe.SetAnchoCampo(ref VCampos, 1, 70);
			Informe.SetAnchoCampo(ref VCampos, 2, 150);
			Informe.SetAnchoCampo(ref VCampos, 3, 40);
			Informe.SetAnchoCampo(ref VCampos, 4, 70);
			Informe.SetAnchoCampo(ref VCampos, 5, 80);
			Informe.SetAnchoCampo(ref VCampos, 6, 70);
			Informe.SetAnchoCampo(ref VCampos, 7, 80);
			Informe.SetAnchoCampo(ref VCampos, 8, 70);
			Informe.SetAnchoCampo(ref VCampos, 9, 70);
			Informe.SetAnchoCampo(ref VCampos, 10, 50);
			Informe.SetAnchoCampo(ref VCampos, 11, 50);
			Informe.SetAnchoCampo(ref VCampos, 21, 70);
			Informe.SetAnchoCampo(ref VCampos, 22, 250);
			Informe.SetAnchoCampo(ref VCampos, 31, 70);
			Informe.SetAnchoCampo(ref VCampos, 32, 50);
			Informe.SetAnchoCampo(ref VCampos, 33, 50);
			Informe.SetAnchoCampo(ref VCampos, 34, 50);

			// AMTR
			nombre_informe = "Utilidad Operativa";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlUtilidad(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			if (PGrupoReporte.OptIntervalo.Equals("Periodo"))
				PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;
			else
				PstrCaracteristicas = "Entre " + PGrupoReporte.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + " y " + PGrupoReporte.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet);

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
			}

			Informe.LlenarArr(VCampos[1], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "CANT.", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "VR.UNITARIO", "VRUNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "VR.TOTAL", "VRTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "CT.UNITARIO", "CTUNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "CT.TOTAL", "CTTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "UT.UNITARIO", "UTUNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "UT.TOTAL", "UTTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[10], "PAR", "PAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[11], "%UTIL", "POR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGCantidad As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGValorTotal As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGCostoTotal As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VGUtTotal As Double = 0" + Environment.NewLine;

			Informe.StrScript += "Private VTValorTotal As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VTCostoTotal As Double = 0" + Environment.NewLine;
			Informe.StrScript += "Private VTUtTotal As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoUtilidad(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			bool PbolNegrilla = true;
			int Pborde = 0;

			Informe.LlenarArr(VCampos[2], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Cantidad", "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.LlenarArr(VCampos[10], "Pareto", "TPareto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p0", false, "TParetoImp");
			Informe.StrScript += "Private Sub TParetoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    Valor = 0" + Environment.NewLine;
			Informe.StrScript += "    If VTUtTotal > 0 then" + Environment.NewLine;
			Informe.StrScript += "       Valor = (VTUtTotal / VTUtTotal) * 100 " + Environment.NewLine;
			Informe.StrScript += "    End if" + Environment.NewLine;

			Informe.StrScript += "    Sender.text = Valor.ToString(\"n2\")" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[11], "Porcentaje", "TPorcentaje", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p0", false, "TPorcentajeImp");

			Informe.StrScript += "Private Sub TPorcentajeImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    Valor = 0" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			if (Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
			{
				Informe.StrScript += "    If VTValorTotal > 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VTUtTotal / VTValorTotal) * 100 " + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
			}
			else
			{
				Informe.StrScript += "    If VTCostoTotal > 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VTUtTotal / VTCostoTotal) * 100" + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
			}
			Informe.StrScript += "    Sender.text = Valor.ToString(\"n2\")" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[5], "VrTotal", "TVrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "TVrTotalImp");
			Informe.StrScript += "Private Sub TVrTotalImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VTValorTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "    VGValorTotal = 0" + Environment.NewLine;
			Informe.StrScript += "    VGCantidad = 0" + Environment.NewLine;

			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[7], "CostoTotal", "TCostoTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "TCostoTotalImp");
			Informe.StrScript += "Private Sub TCostoTotalImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VTCostoTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "    VGCostoTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[9], "UtTotal", "TUtTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "TUtTotalImp");
			Informe.StrScript += "Private Sub TUtTotalImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VTUtTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "    VGUtTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "    VTUtTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			Inf.ScriptsSource = Informe.StrScript;
			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlUtilidad(CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql;
			string StrCondicion;
			byte Tipo = 0;
			string StrUtilidadT;
			string StrValorT;
			string StrCostoT;

			// Call Cl_FuncionesBD.GeneraCosto(Forma.Intervalo.FechaI.Text, Forma.Intervalo.FechaF.Text, 0, 1)

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

			PTransaccion.BolRelacion = true;

			StrCondicion = " Where TblDocumentos.IntEmpresa  = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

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

			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion();

			StrCondicion += "And TblTransacciones.IntFactura =1" + Environment.NewLine;
			StrCondicion += "And TblDetalleDocumentos.IntCantidadDoc <> 0" + Environment.NewLine;
			if (PGruponivel.Filtro1)
			{
				StrCondicion += " And TblProductos.IntKardex = 1" + Environment.NewLine;
				RelProducto.BolRelacion = true;
			}

			// Strsql = "SELECT  TblDocumentos.IntEmpresa as Empresa"
			// Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * tbltransacciones.IntUtilidad) as Cantidad" & vbCrLf
			// Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad) as VrTotal" & vbCrLf
			// Strsql += ",Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad) as CostoTotal" & vbCrLf
			// Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * tbltransacciones.IntUtilidad) - Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)   as UtTotal"
			
			StrValorT = "Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad)";
			StrCostoT = "Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)";
			StrUtilidadT = StrValorT + " - " + StrCostoT;
			StrValorT = "((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad)" + Environment.NewLine;
			StrCostoT = "(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)" + Environment.NewLine;
			StrUtilidadT = StrValorT + " - " + StrCostoT + Environment.NewLine;
			Strsql = "SELECT  TblDocumentos.IntEmpresa as Empresa";
			Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * tbltransacciones.IntUtilidad) as Cantidad" + Environment.NewLine;
			Strsql += ",Sum(" + StrValorT + ") as VrTotal" + Environment.NewLine;
			Strsql += ",Sum(" + StrCostoT + ") as CostoTotal" + Environment.NewLine;
			Strsql += ",Sum(" + StrUtilidadT + ") as UtTotal" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			if (Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
			{
				Strsql += ",case Sum(" + StrValorT + ")" + Environment.NewLine;
				Strsql += "when  0 then 0" + Environment.NewLine;
				Strsql += "else ";
				Strsql += "Sum(" + StrUtilidadT + ") / (Sum(" + StrValorT + ") + .0001) * 100 " + Environment.NewLine;
				Strsql += "End";
				Strsql += " as porcentaje";
			}
			else
			{
				Strsql += ",case Sum(" + StrCostoT + ")" + Environment.NewLine;
				Strsql += "when  0 then 0" + Environment.NewLine;
				Strsql += "else ";
				Strsql += "Sum(" + StrUtilidadT + ") / (Sum(" + StrCostoT + ") + .0001) * 100 " + Environment.NewLine;
				Strsql += "End";
				Strsql += " as porcentaje";
			}

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;

			Strsql += "FROM TblDetalleDocumentos " + Environment.NewLine;
			Strsql += "Inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion and TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += " GROUP BY TblDocumentos.IntEmpresa" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoUtilidad(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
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

			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);

			if ((Pnivel.CboNivel.Text).Length == 0)
				return;

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;

			if (StrCampo == "Documento")
			{
				Informe.LlenarArr(VCampos[31], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[32], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[33], Campo[1], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[34], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			// Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			if (StrCampo == "Producto")
			{
				Informe.LlenarArr(VCampos[4], "VrUnitario", "VrUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VrUnitarioImp" + PintNivel);
				Informe.StrScript += "Private Sub VrUnitarioImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    Valor = 0" + Environment.NewLine;
				Informe.StrScript += "    If VGCantidad <> 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VGValorTotal / VGCantidad) " + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
				Informe.StrScript += "    Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
				// Informe.StrScript += "  Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[6], "CostoUnitario", "CostoUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "CostoUnitarioImp" + PintNivel);
				Informe.StrScript += "Private Sub CostoUnitarioImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    Valor = 0" + Environment.NewLine;
				Informe.StrScript += "    If VGCantidad <> 0 then" + Environment.NewLine;
				// Informe.StrScript += "       Valor = Convert.ToDecimal(VGCostoTotal * VGCantidad) / VGCantidad / VGCantidad" & vbCrLf
				Informe.StrScript += "       Valor = (VGCostoTotal / VGCantidad) " + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
				Informe.StrScript += "    Sender.text = Valor.ToString(\"n2\")" + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;

				Informe.LlenarArr(VCampos[8], "UtUnitario", "UtUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "UtUnitarioImp" + PintNivel);
				Informe.StrScript += "Private Sub UtUnitarioImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
				Informe.StrScript += "  Try" + Environment.NewLine;
				Informe.StrScript += "    Valor = 0" + Environment.NewLine;
				Informe.StrScript += "    If VGCantidad <> 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VGUtTotal / VGCantidad) " + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
				Informe.StrScript += "    If VGUtTotal = 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = 0 " + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
				Informe.StrScript += "    Sender.text = Valor.ToString(\"n0\")" + Environment.NewLine;
				Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
				Informe.StrScript += "  End Try" + Environment.NewLine;
				Informe.StrScript += "End Sub" + Environment.NewLine;
			}
			else
			{
				Informe.LlenarArr(VCampos[4], "", "ValorUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[6], "", "CostoUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[8], "", "UtUnitario" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			Informe.LlenarArr(VCampos[3], "Cantidad", "Cantidad" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, tblempresa.StrFormatoICantidad, false, "CantidadImp" + PintNivel);

			Informe.StrScript += "Private Sub CantidadImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VGCantidad = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGCantidad = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[11], "Porcentaje", "Porcentaje" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", false, "PorcentajeImp" + PintNivel);
			Informe.StrScript += "Private Sub PorcentajeImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    Valor = 0" + Environment.NewLine;

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			if (Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql) == 1)
			{
				Informe.StrScript += "    If VGValorTotal <> 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VGUtTotal / VGValorTotal) * 100 " + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
			}
			else
			{
				Informe.StrScript += "    If VGCostoTotal <> 0 then" + Environment.NewLine;
				Informe.StrScript += "       Valor = (VGUtTotal / VGCostoTotal) * 100" + Environment.NewLine;
				Informe.StrScript += "    End if" + Environment.NewLine;
			}

			Informe.StrScript += "    Sender.text = Valor.ToString(\"n2\")" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[10], "Pareto", "Pareto" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p0", false, "ParetoImp" + PintNivel);

			Informe.StrScript += "Private Sub ParetoImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    Valor = 0" + Environment.NewLine;
			Informe.StrScript += "    If VTUtTotal <> 0 then" + Environment.NewLine;
			Informe.StrScript += "       Valor = (VGUtTotal / VTUtTotal) * 100 " + Environment.NewLine;
			Informe.StrScript += "    End if" + Environment.NewLine;
			Informe.StrScript += "    Sender.text = Valor.ToString(\"n2\")" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[5], "VrTotal", "VrTotal" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "VrTotalImp" + PintNivel);

			Informe.StrScript += "Private Sub VrTotalImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VGValorTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGValorTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[7], "CostoTotal", "CostoTotal" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "CostoTotalImp" + PintNivel);

			Informe.StrScript += "Private Sub CostoTotalImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VGCostoTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGCostoTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.LlenarArr(VCampos[9], "UtTotal", "UtTotal" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, "UtTotalImp" + PintNivel);

			Informe.StrScript += "Private Sub UtTotalImp" + PintNivel + "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" + Environment.NewLine;
			Informe.StrScript += "  VGUtTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  Try" + Environment.NewLine;
			Informe.StrScript += "    VGUtTotal = Convert.ToDouble(Sender.text)" + Environment.NewLine;
			Informe.StrScript += "  Catch ex As Exception" + Environment.NewLine;
			Informe.StrScript += "    VGUtTotal = 0" + Environment.NewLine;
			Informe.StrScript += "  End Try" + Environment.NewLine;
			Informe.StrScript += "End Sub" + Environment.NewLine;

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}


		public static List<ObjListaCampos> ListaCamposUtilidadOperativa(ModeloAutenticacion auth)
		{
			try
			{
				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(auth);
				TblEmpresas tblempresa = ctrl_empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "BodegaDet", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "api/CentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "api/SubCentrosCostos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "api/Sucursales/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Unidad", ruta_servicio = "api/Unidades/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Vendedor", ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = tblempresa.StrTerceroParametro1, ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = tblempresa.StrTerceroParametro2, ruta_servicio = "api/Vendedores/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "VendedorDetalle", ruta_servicio = "api/Vendedores/Consultar" });
				return Lista;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoUtilidadOperativa()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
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
