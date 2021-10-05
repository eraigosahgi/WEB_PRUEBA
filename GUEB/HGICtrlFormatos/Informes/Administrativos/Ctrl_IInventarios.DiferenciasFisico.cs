using DevExpress.XtraReports.UI;
using HGICtrlAdministrativo.Informes;
using HGICtrlGeneral;
using HGICtrlUtilidades.Funciones;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_IInventarios
	{

		private void ImprimirDifFisico(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			string StrSql = "";
			//AMTR Forma.GrupoReporte.ValidaGrupos();

			var VCampos = new Cl_VariablesGlobales.CamposInf[11];

			Informe.SetAnchoCampo(ref VCampos, 1, 100);
			Informe.SetAnchoCampo(ref VCampos, 2, 200);
			Informe.SetAnchoCampo(ref VCampos, 3, 100);
			Informe.SetAnchoCampo(ref VCampos, 4, 100);
			Informe.SetAnchoCampo(ref VCampos, 5, 100);
			Informe.SetAnchoCampo(ref VCampos, 6, 100);
			Informe.SetAnchoCampo(ref VCampos, 7, 100);

			if (PGrupoReporte.Filtro3)
			{
				Informe.SetAnchoCampo(ref VCampos, 8, 8);
				Informe.SetAnchoCampo(ref VCampos, 9, 242);
			}

			// AMTR
			nombre_informe = "Diferencias en Físico";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlDifFisico(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			PstrCaracteristicas = "Periodo " + auth.App_Parametros.UsuarioPeriodo + " de " + auth.App_Parametros.UsuarioAnyo;

			if (IntExpresado > 1)
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

			Informe.Horizontal(false);

			if (PGrupoReporte.Filtro3)
				Informe.Horizontal(true);

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;

			// If PGrupoReporte.MuestraDetalle("Documento") Then

			Informe.LlenarArr(VCampos[1], "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			// End If

			Informe.LlenarArr(VCampos[3], "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "FISICO", "FISICO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "DIFERENCIA", "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "VR UNITARIO", "VrUni", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "COSTO", "COSTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			if (PGrupoReporte.Filtro3)
			{
				Informe.LlenarArr(VCampos[8], "", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[9], "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;
			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoDifFisico(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, PGrupoReporte);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[2], "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Saldo", "TSAldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[4], "Fisico", "tFisico", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[5], "Diferencia", "TDiferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
			Informe.LlenarArr(VCampos[6], "Valor", "TVlrUni", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[7], "Costo", "TCosto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);

			//AMTR Informe.MostrarInformeScript();
		}

		public string SqlDifFisico(CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql;
			string StrCondicion;

			Cl_FuncionesInv proceso = new Cl_FuncionesInv();

			proceso.CalcularDiferenciasFisico(1, PGruponivel.Filtro1, autenticacion, tblempresa);

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn, PGruponivel);
			RelProducto.BolRelacion = true;

			StrCondicion = " Where TblFisicoInf.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

			// StrCondicion = StrCondicion & " And TblFisico.IntAno = " & Cl_VariablesGlobales.AgnoActual
			// StrCondicion = StrCondicion & " And TblFisico.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
			// StrCondicion = " Where TblFisicoInf.IntDiferencia <>0 " & vbCrLf

			StrCondicion = StrCondicion + PGruponivel.GruposReporte.GetCondicion();

			Strsql = "Select IntEmpresa" + Environment.NewLine;
			Strsql += ",Sum(TblFisicoInf.IntExistencia) As Fisico" + Environment.NewLine;
			Strsql += ",Sum(TblFisicoInf.IntKardex) As Saldo" + Environment.NewLine;
			Strsql += ",Sum(TblFisicoInf.IntDiferencia) As Diferencia" + Environment.NewLine;
			Strsql += ",Sum(TblFisicoInf.IntCosto) As Valor" + Environment.NewLine;
			Strsql += ",Sum(TblFisicoInf.IntCosto * TblFisicoInf.IntDiferencia) As Costo" + Environment.NewLine;
			// Strsql += ",Sum(TblProductos.IntUltimoCosto * TblFisicoInf.IntDiferencia) As Costo"

			if (PGruponivel.Filtro3)
				Strsql += ",StrObservaciones As Observacion" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 1) + Environment.NewLine;
			Strsql += "FROM TblFisicoInf " + Environment.NewLine;

			Strsql = Strsql + EvaluarRelaciones() + Environment.NewLine;
			Strsql = Strsql + StrCondicion + Environment.NewLine;

			switch (PGruponivel.RgTipo1)
			{
				case 0:
					{
						Strsql += "And Intdiferencia > 0" + Environment.NewLine;
						break;
					}
				case 1:
					{
						Strsql += "And Intdiferencia < 0" + Environment.NewLine;
						break;
					}
			}

			// If Forma.ChkFiltro1.Checked Then
			// Strsql += "And IntExistencia > 0" & vbCrLf
			// End If
			if (PGruponivel.Filtro2)
				Strsql += "And Intdiferencia <> 0" + Environment.NewLine;

			Strsql += "GROUP BY IntEmpresa" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(PGruponivel.GruposReporte, 2) + Environment.NewLine;

			if (PGruponivel.Filtro3)
				Strsql += ",StrObservaciones" + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoDifFisico(ref XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos, CondicionReporte condicion_reporte)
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
			switch (StrCampo)
			{
				case "Documento":
					{
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[1], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[2], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[3], "Saldo", "Saldo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[4], "Fisico", "Fisico" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[5], "Diferencia", "Diferencia" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, false);
						Informe.LlenarArr(VCampos[6], "VALOR", "VALOR" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[7], "Costo", "Costo" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

						if (condicion_reporte.Filtro3 & StrCampo == "Producto")
							Informe.LlenarArr(VCampos[9], "Observacion", "Observacion" + PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", true, "", true);

						break;
					}
			}
			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}

		private static List<ObjListaCampos> ListaCamposDiferenciasFisico()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Bodegas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Linea", ruta_servicio = "api/Lineas/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Grupo", ruta_servicio = "api/Grupos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Imprimir", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "Producto", ruta_servicio = "api/Productos/Consultar" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesLote, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesTalla, ruta_servicio = "xxxxxxxxxxxxx" });
				//Lista.Add(new ObjListaCampos() { Campo = Cl_VariablesGlobales.DesColor, ruta_servicio = "xxxxxxxxxxxxx" });

				return Lista;
			}
			catch (Exception)
			{
				throw;
			}
		}

		private static List<ObjListaCampos> ListaCamposDefectoDiferenciasFisico()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "api/Transacciones/Consultar", Muestra = true, Alto = "30" });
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
