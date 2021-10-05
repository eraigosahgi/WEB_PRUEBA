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
		private void ImprimirDocumentosPago(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			//AMTR Cl_Informes Informe = new Cl_Informes(Forma);
			string StrSql;
			//AMTR Forma.GrupoReporte.ValidaGrupos();
			var VCampos = new Cl_VariablesGlobales.CamposInf[23];

			VCampos[1].Izquierda = 640;
			VCampos[1].Ancho = 80;

			// VCampos(1).Izquierda = 0
			// VCampos(1).Ancho = 0

			Informe.SetAnchoCampo(ref VCampos, 2, 80);
			Informe.SetAnchoCampo(ref VCampos, 3, 80);
			Informe.SetAnchoCampo(ref VCampos, 4, 80);
			Informe.SetAnchoCampo(ref VCampos, 5, 80);

			Informe.SetAnchoCampo(ref VCampos, 11, 20);
			Informe.SetAnchoCampo(ref VCampos, 12, 76);
			Informe.SetAnchoCampo(ref VCampos, 13, 570);

			Informe.SetAnchoCampo(ref VCampos, 21, 70);
			Informe.SetAnchoCampo(ref VCampos, 22, 570);

			// AMTR
			nombre_informe = "Documentos-Pago";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlDocumentosPago(PGrupoReporte);

			PstrInforme = PGrupoReporte.Titulo_Informe;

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

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);


			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;


			if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento"))
			{
				Informe.LlenarArr(VCampos[11], "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[13], "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(VCampos[21], "CÓDIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "DESCRIPCIÓN", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			Informe.LlenarArr(VCampos[1], "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "PAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + Environment.NewLine;

			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoDocumentosPago(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;

			Informe.LlenarArr(VCampos[22], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[1], "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "Pago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.CrearTotal("Total", 5, Informe.ACampos);

			//Informe.MostrarInformeScript();
		}

		public string SqlDocumentosPago(CondicionReporte PGruponivel)
		{
			CargarComboLista(PGruponivel.Informe);

			string Strsql;
			string StrCondicion = "";
			string StrCondicion1 = "";

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);


			StrCondicion = " Where QryDocumentosPago.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;

			switch (PGruponivel.OptIntervalo)
			{
				case "Periodo":
					{
						StrCondicion += " And QryDocumentosPago.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
						StrCondicion += " And QryDocumentosPago.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
						break;
					}
				case "Rango":
				case "Fecha":
					{
						StrCondicion += " And cast(left(QryDocumentosPago.DatFecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;
						break;
					}
			}

			StrCondicion += " And QryDocumentosPago.IntTransaccion <> '0' " + Environment.NewLine;

			if (PGruponivel.Filtro1)
				StrCondicion1 = "Having Sum(QryDocumentosPago.IntValor) <> Sum(QryDocumentosPago.IntPago)" + Environment.NewLine;

			StrCondicion += GrupoReporte.GetCondicion() + Environment.NewLine;

			RelTransaccion.BolRelacion = true;
			// PTercero.BolRelacion = True

			Strsql = "SELECT  QryDocumentosPago.IntEmpresa" + Environment.NewLine;
			Strsql += ",Sum(QryDocumentosPago.IntValor) as Valor" + Environment.NewLine;
			Strsql += ",Sum(QryDocumentosPago.IntPago) as Pago" + Environment.NewLine;

			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 1) + Environment.NewLine;

			Strsql += "FROM QryDocumentosPago " + Environment.NewLine;
			Strsql += EvaluarRelaciones() + Environment.NewLine;
			Strsql += StrCondicion + Environment.NewLine;
			Strsql += "GROUP BY QryDocumentosPago.IntEmpresa" + Environment.NewLine;
			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 2) + Environment.NewLine + Environment.NewLine;
			Strsql += StrCondicion1 + Environment.NewLine;

			return Strsql;
		}

		private void LlenarCamposGrupoDocumentosPago(ref XtraReport Inf, Cl_Informes Informe, CondicionReporte PGrupoReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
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
				case "Tipo":
					{
						Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[13], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
				default:
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			Informe.LlenarArr(VCampos[1], "Valor", "Valor" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[2], "Pago", "Pago" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.ImprimeSeccion(PGrupoReporte.GruposReporte, Pnivel, PintNivel, VCampos);
		}


		private static List<ObjListaCampos> ListaCamposDocumentosPago()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
				Lista.Add(new ObjListaCampos() { Campo = "FormaPago", ruta_servicio = "api/FormasPago/Consultar" });

				return Lista;
			}
			catch (Exception)
			{
				throw;
			}
		}

		private static List<ObjListaCampos> ListaCamposDefectoDocumentosPago()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar", Muestra = true, Alto = "30" });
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
