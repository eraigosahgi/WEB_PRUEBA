using DevExpress.DataAccess.Sql;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using static HGIWebApi.GruposReporte;
using static NivelReporte.ComboClass;

namespace HGIWebApi
{
	public class Ctrl_IDocumentos
	{
		public DevExpress.XtraReports.UI.XtraReport Inf;
		public GruposReporte GrupoReporte;
		public string nombre_informe;
		public ModeloAutenticacion autenticacion;
		public TblEmpresas tblempresa;

		Int32 PintAlto = 0;
		Int32 PintArr = 0;
		long IntExpresado = 1;

		public Ctrl_IDocumentos(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
		{
			autenticacion = modelo_auth;
			tblempresa = empresa;
		}

		public struct Relaciones
		{
			public string StrRelacion;
			public bool BolRelacion;
		}

		private Relaciones RelSucursal;
		private Relaciones RelCcosto;
		private Relaciones PSubCCosto;
		private Relaciones RelZona;
		private Relaciones RelCiudad;
		private Relaciones RelBarrio;
		private Relaciones RelRegimenTrib;
		private Relaciones RelSector;
		private Relaciones RelSectorDep;
		private Relaciones RelCiudadDepDet;
		private Relaciones RelTercero;
		private Relaciones RelTerceroDet;
		private Relaciones RelTerceroAux;
		private Relaciones RelTipoTercero;
		private Relaciones RelDependencia;
		private Relaciones RelDependenciaDet;
		private Relaciones RelDetalledocumentos;
		private Relaciones RelDocParametro1;
		private Relaciones RelTransaccion;
		private Relaciones PTransaccionQ;
		private Relaciones RelVendedor;
		private Relaciones RelSupervisor;
		private Relaciones RelVendedorDet;
		private Relaciones RelUsuario;
		private Relaciones RelClase;
		private Relaciones RelTerParametro1;
		private Relaciones RelTerParametro2;
		private Relaciones RelTerParametro3;
		private Relaciones RelTerParametro4;
		private Relaciones RelTerParametro5;
		private Relaciones RelInmueble;
		private Relaciones RelProducto;
		private Relaciones RelProductoP;
		private Relaciones RelLinea;
		private Relaciones RelLote;
		private Relaciones RelTipo;
		private Relaciones RelTipoEvento;
		private Relaciones RelGrupo;
		private Relaciones RelProdParametro1;
		private Relaciones RelProdParametro2;
		private Relaciones RelProdParametro3;
		private Relaciones RelProdParametro4;
		private Relaciones RelProdParametro5;
		private Relaciones RelProdParametro6;
		private Relaciones RelProveedor;
		private Relaciones PTipoPr;
		private Relaciones RelBodega;
		private Relaciones RelBodegaDet;
		private Relaciones RelBodegaAux;
		private Relaciones RelUnidad;
		private Relaciones RelIva;
		private Relaciones PReferencia;
		private Relaciones PDocumentosPago;
		private Relaciones PFormaPago;
		private Relaciones PUsuario;
		private Relaciones RelDiaSem;
		private int Hora;
		private int HoraI = 7;
		private int HoraF = 12;
		private int HoraDif = 0;
		private Relaciones RelCcostoDet;
		private Relaciones RelEstacion;
		private Relaciones RelTalla;
		private Relaciones RelColor;
		private Relaciones RelDocumento;
		private Relaciones RelDocPagos;
		private Relaciones RelTransDoc;
		private Relaciones RelCaja;
		private Relaciones RelTurno;
		public double TEntrada = 0;
		public double TSalida = 0;
		private Relaciones RelSucursalDet;
		private Relaciones RelSubCCostoDet;


		public DevExpress.XtraReports.UI.XtraReport GenerarInforme(DevExpress.XtraReports.UI.XtraReport Inf, ModeloAutenticacion auth, CondicionReporte condicion_grupo_reporte)
		{

			GrupoReporte = new GruposReporte(condicion_grupo_reporte);

			string sql = "";
			byte UltSecc = 0;
			string PstrCaracteristicas = "";
			string Fuente = tblempresa.StrFuenteNombre;
			float Tamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			//GrupoReporte.GetParametros();
			try
			{
				//JAFM PstrCaracteristicas = "Periodo " + Cl_VariablesGlobales.PeriodoActual + " de " + Cl_VariablesGlobales.AgnoActual;                
				//var switchExpr = Informe.CboInforme.Text;
				//switch (switchExpr)
				//{
				//    case "Documentos":
				//        {


				

				ImprimirDocumentos(ref Inf, condicion_grupo_reporte, Fuente, Tamano, auth);
				//    break;
				//}

				//case "Detalle":
				//    {
				//        ImprimirDetalle[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "DetalleT":
				//    {
				//        ImprimirDetalleT[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Comparativo":
				//    {
				//        ImprimirComparativo[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Consecutivos":
				//    {
				//        ImprimirConsecutivos[GrupoReporte, Fuente, Tamano, ChkFiltro1.Checked];
				//        break;
				//    }

				//case "Comprobante Informe Diario-T":
				//    {
				//        ImprimirComprobanteDiarioT[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Comprobante Informe Diario":
				//    {
				//        ImprimirComprobanteDiario[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "DocumentosT":
				//    {
				//        ImprimirDocumentosT[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Cuadre":
				//    {
				//        ImprimirCuadre[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Documentos-Pago":
				//    {
				//        ImprimirDocumentosPago[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Documentos-Detalle":
				//    {
				//        ImprimirDocumentosDetalle[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Horas":
				//    {
				//        ImprimirHoras[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Cierre Diario":
				//    {
				//        ImprimirCierreDiario[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Documentos Activos":
				//    {
				//        ImprimirDocActivados[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Admon Turno":
				//    {
				//        ImprimirAdmonTurnos[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Puntos Colombia":
				//    {
				//        ImprimirDocumentosPuntosColombia[GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//default:
				//    {
				//        Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text);
				//        break;
				//    }
				// }

				return Inf;
			}

			catch (Exception ex)
			{
				var error = ex;
				//JAFM Cl_Funciones.DesplegarError(ex);
				return Inf;
			}
		}

		/*
        private void ImprimirDocumentos(ref DevExpress.XtraReports.UI.XtraReport Inf, GruposReporte PGrupoReporte, string PFuente, float PTamano)
        {
            string PstrCaracteristicas = "PERIODO 4 DE 2020";
            var VCampos = new CamposInf[31];
            VCampos[1].Izquierda = 400;
            VCampos[1].Ancho = 80;

            string PstrInforme = "DOCUMENTOS";

            List<Cl_Informes.CamposInf> campos = new List<Cl_Informes.CamposInf>();


            Cl_Informes Informe = new Cl_Informes();

            CrearInforme(ref Inf, "", "DOCUMENTOS");


            Informe.CrearEnc(ref Inf, "Encabezado", 100, PstrInforme, PstrCaracteristicas, true, true, PFuente, PTamano);




        }
        */


		private void ImprimirDocumentos(ref DevExpress.XtraReports.UI.XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{


			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			//JAFM var Informe = new Cl_Informes(Forma);
			string StrSql = "";
			//JAFM GrupoReporte.ValidaGrupos();
			var VCampos = new Cl_VariablesGlobales.CamposInf[31];
			VCampos[1].Izquierda = 400;
			VCampos[1].Ancho = 80;
			Informe.SetAnchoCampo(ref VCampos, 2, 80);
			Informe.SetAnchoCampo(ref VCampos, 3, 80);
			Informe.SetAnchoCampo(ref VCampos, 4, 80);
			Informe.SetAnchoCampo(ref VCampos, 5, 80);
			Informe.SetAnchoCampo(ref VCampos, 6, 80);
			Informe.SetAnchoCampo(ref VCampos, 7, 80);
			Informe.SetAnchoCampo(ref VCampos, 8, 90);

			Informe.SetAnchoCampo(ref VCampos, 11, 20);
			Informe.SetAnchoCampo(ref VCampos, 12, 60);
			Informe.SetAnchoCampo(ref VCampos, 13, 50);
			Informe.SetAnchoCampo(ref VCampos, 14, 55);

			/*JAFM
            if (ChkFiltro2A.Checked)
            {
                Informe.SetAnchoCampo(ref VCampos, 15, 60);
                Informe.SetAnchoCampo(ref VCampos, 16, 170);
            }
            else
            {*/
			Informe.SetAnchoCampo(ref VCampos, 15, 0);
			Informe.SetAnchoCampo(ref VCampos, 16, 230);
			/*JAFM}
            */
			Informe.SetAnchoCampo(ref VCampos, 21, 70);
			Informe.SetAnchoCampo(ref VCampos, 22, 330);


			// JAFM
			PGrupoReporte.Informe = "Documentos";
			nombre_informe = "Documentos";
			//Agrega nombre de tabla y tambien tabla con campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			//JAFM

			StrSql = SqlDocumentos(PGrupoReporte);
			PstrInforme = PGrupoReporte.Informe;
			var switchExpr = PGrupoReporte.OptIntervalo;
			switch (switchExpr)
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

			/*JAFM
			if (IntExpresado > 1)
			{
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + ExpresadoEn.Text;
			}
			*/
			//PstrCaracteristicas = "Periodo " + Cl_VariablesGlobales.PeriodoActual + " de " + Cl_VariablesGlobales.AgnoActual; //JAFM
			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			//JAFM Informe.CrearInforme(StrSql, PstrInforme);
			CrearInforme(ref Inf, StrSql, "DOCUMENTOS", auth); //JAFM


			/*
            if (Len(CboColumna7.Text) > 0)
            {
                Informe.Horizontal(true);
            }

            if (Len(CboColumna8.Text) > 0)
            {
                Informe.Horizontal(true);
            }

            if (Len(CboColumna9.Text) > 0)
            {
                Informe.Horizontal(true);
            }
            */
			Array.Resize(ref Informe.ACampos, 0);

			PintAlto = 15;
			PintArr = 82;
			if (PGrupoReporte.GruposReporte.MuestraDetalle("Documento"))
			{
				Informe.LlenarArr(VCampos[11], "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[12], "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[13], "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				//JAFM Informe.LlenarArr(VCampos[14], CboColumna1.Text, "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[14], "Doc Ref", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);//JAFM
				Informe.LlenarArr(VCampos[15], "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[16], "", "Espacio2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}
			else
			{
				Informe.LlenarArr(VCampos[21], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
				Informe.LlenarArr(VCampos[22], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			}

			//JAFM DESDE LA COLUMNA 2 HASTA LA 6   Informe.LlenarArr(VCampos[1], CboColumna2.Text, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[1], "Valor", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "Dscto", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Sub Total", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "Iva", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "Total", "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			/*JAFM
            if (Len(CboColumna7.Text) > 0)
            {
                Informe.LlenarArr(VCampos[6], CboColumna7.Text, "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            }

            if (Len(CboColumna8.Text) > 0)
            {
                Informe.LlenarArr(VCampos[7], CboColumna8.Text, "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            }

            if (Len(CboColumna9.Text) > 0)
            {
                Informe.LlenarArr(VCampos[8], CboColumna9.Text, "Col9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            }
            */

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + System.Environment.NewLine;


			byte i;
			int j;
			var loopTo = PGrupoReporte.GruposReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
				LlenarCamposGrupoDocumentos(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[22], "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			//JAFM DESDE LA 2 HASTA 6 Informe.LlenarArr(VCampos[1], CboColumna2.Text, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[1], "Valor", "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[2], "Dscto", "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[3], "SubTotal", "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[4], "Iva", "Col5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[5], "Total", "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			/*JAFM
            if (Len(CboColumna7.Text) > 0)
            {
                Informe.LlenarArr(VCampos[6], CboColumna7.Text, "Col7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
            }

            if (Len(CboColumna8.Text) > 0)
            {
                Informe.LlenarArr(VCampos[7], CboColumna8.Text, "Col8", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
            }

            if (Len(CboColumna9.Text) > 0)
            {
                Informe.LlenarArr(VCampos[8], CboColumna9.Text, "Col9", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
            }
            */

			Informe.CrearTotal("Total", 5, Informe.ACampos);
			//JAFM Informe.MostrarInformeScript();

		}



		private void LlenarCamposGrupoDocumentos(ref DevExpress.XtraReports.UI.XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos)
		{

			//*****************************JAFM
			string CboColumna2 = "Valor";
			string CboColumna3 = "Dscto";
			string CboColumna4 = "Subtotal";
			string CboColumna5 = "Iva";
			string CboColumna6 = "Total";
			string CboColumna7 = "";
			string CboColumna8 = "";
			string CboColumna9 = "";
			//*********************************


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
			//JAFM GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo);

			PGruposReporte.EvaluaNivelGrupoNew(PintNivel, ref Pnivel, ref pBolNegrilla, ref PintArr, ref StrCodigo, ref StrDescripcion, ref Campo);


			if ((Pnivel.CboNivel.Text).Length == 0)
			{
				return;
			}

			StrCampo = Pnivel.CboNivel.Text;
			PBorde = Pnivel.CboBorde.EditValue;
			PintAlto = Pnivel.TxtAlto.EditValue;
			switch (StrCampo)
			{
				case "Documento":
				case "Tipo":
					{
						// Case "Documento", "DocRef", "Tipo"

						Informe.LlenarArr(VCampos[11], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[12], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[13], Campo[1], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						var switchExpr = "Doc Ref";//JAFM CboColumna1.Text;
						switch (switchExpr)
						{
							case "Vence":
								{
									Informe.LlenarArr(VCampos[14], Campo[2], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									break;
								}

							default:
								{
									Informe.LlenarArr(VCampos[14], Campo[2], PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
									break;
								}
						}

						Informe.LlenarArr(VCampos[15], Campo[3], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[16], Campo[4], PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}

				case "Fecha":
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}

				default:
					{
						Informe.LlenarArr(VCampos[21], StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						Informe.LlenarArr(VCampos[22], StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
						break;
					}
			}

			switch (StrCampo)
			{
				case "FormaPago":
					{
						Informe.LlenarArr(VCampos[5], Campo[1], "Col6" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						break;
					}

				default:
					{
						Informe.LlenarArr(VCampos[1], CboColumna2, "Col2" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[2], CboColumna3, "Col3" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[3], CboColumna4, "Col4" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[4], CboColumna5, "Col5" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						Informe.LlenarArr(VCampos[5], CboColumna6, "Col6" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

						if (CboColumna7.Length > 0)
						{
							Informe.LlenarArr(VCampos[6], CboColumna7, "Col7" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						}

						if (CboColumna8.Length > 0)
						{
							Informe.LlenarArr(VCampos[7], CboColumna8, "Col8" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						}

						if (CboColumna9.Length > 0)
						{
							Informe.LlenarArr(VCampos[8], CboColumna9, "Col9" + PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
						}

						break;
					}
			}

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos);
		}


		public void EvaluarListas(GruposReporte PGrupoNivel)
		{
			IntExpresado = 1;
			var switchExpr = "Pesos";//JAFM Forma.ExpresadoEn.Text;
			switch (switchExpr)
			{
				case "Miles":
					{
						IntExpresado = 1000;
						break;
					}

				case "Millones":
					{
						IntExpresado = 1000000;
						break;
					}
			}

			EvaluarCampos(ref PGrupoNivel, false);
		}


		public string SqlDocumentos(CondicionReporte PGruponivel)
		{




			CargarComboLista(nombre_informe);

			string Strsql;
			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte);

			StrCondicion = " Where TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + System.Environment.NewLine;
			var switchExpr = PGruponivel.OptIntervalo;
			switch (switchExpr)
			{
				case "Periodo":
					{
						StrCondicion += " And TblDocumentos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + System.Environment.NewLine;
						StrCondicion += " And TblDocumentos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + System.Environment.NewLine;
						break;
					}

				case "Rango":
				case "Fecha":
					{
						StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + System.Environment.NewLine;
						break;
					}
			}


			StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " + System.Environment.NewLine;
			/*
			if (ChkFiltro1.Checked)
			{
				StrCondicion += " And TblDocumentos.IntEstado = 2" + System.Environment.NewLine;
			}
			
			if (Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
				{
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + System.Environment.NewLine;
				}
			}
			*/
			StrCondicion += GrupoReporte.GetCondicion() + System.Environment.NewLine;

			var datos = PGruponivel.GruposReporte.Nivel2.Combo.TxtClave.Text;
			datos = PGruponivel.GruposReporte.Nivel2.Combo.LblNombre.Text;

			RelTransaccion.BolRelacion = true;
			RelTercero.BolRelacion = true;

			Strsql = "SELECT  TblDocumentos.IntEmpresa" + System.Environment.NewLine;
			Strsql += ",sum(TblDocumentos.IntValor * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Valor" + System.Environment.NewLine;
			Strsql += ",sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Dscto" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as SubTotal" + System.Environment.NewLine;
			Strsql += ",Sum(QryDocumentosDetalle.IntCosto * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Costo" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntCostoAgregado * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as CostoA" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntIntereses * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Intereses" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetFte * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as RetFte" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetCree * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as RetCree" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetIva * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as RetIva" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntRetIca * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as RetIca" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntIva * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Iva" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Impuesto1" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntNeto * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Neto" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Total" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Valor1" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar2 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Valor2" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar3 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Valor3" + System.Environment.NewLine;
			Strsql += ",Sum(TblDocumentos.IntValorPar4 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Valor4" + System.Environment.NewLine;
			Strsql += ",Count(TblDocumentos.IntDocumento) as Documentos" + System.Environment.NewLine;
			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 1) + System.Environment.NewLine;
			Strsql += "FROM TblDocumentos " + System.Environment.NewLine;
			Strsql += "lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion  And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento ";
			Strsql += EvaluarRelaciones() + System.Environment.NewLine;
			Strsql += StrCondicion + System.Environment.NewLine;
			Strsql += "GROUP BY TblDocumentos.IntEmpresa" + System.Environment.NewLine;
			Strsql += Cl_Informes.SelectGNiveles(GrupoReporte, 2) + System.Environment.NewLine;
			return Strsql;
		}


		private string EvaluarRelaciones()
		{
			string Strsql = "";
			if (RelDetalledocumentos.BolRelacion)
			{
				Strsql += RelDetalledocumentos.StrRelacion;
			}

			if (RelTransaccion.BolRelacion)
			{
				Strsql += RelTransaccion.StrRelacion;
			}

			if (PTransaccionQ.BolRelacion)
			{
				Strsql += PTransaccionQ.StrRelacion;
			}

			if (RelTercero.BolRelacion)
			{
				Strsql += RelTercero.StrRelacion;
			}

			if (RelTerceroDet.BolRelacion)
			{
				Strsql += RelTerceroDet.StrRelacion;
			}

			if (RelTerceroAux.BolRelacion)
			{
				Strsql += RelTerceroAux.StrRelacion;
			}

			if (RelTipoTercero.BolRelacion)
			{
				Strsql += RelTipoTercero.StrRelacion;
			}

			if (RelDependencia.BolRelacion)
			{
				Strsql += RelDependencia.StrRelacion;
			}

			if (RelSectorDep.BolRelacion)
			{
				Strsql += RelSectorDep.StrRelacion;
			}

			if (RelDependenciaDet.BolRelacion)
			{
				Strsql += RelDependenciaDet.StrRelacion;
			}

			if (RelSucursal.BolRelacion)
			{
				Strsql += RelSucursal.StrRelacion;
			}

			if (RelSucursalDet.BolRelacion)
			{
				Strsql += RelSucursalDet.StrRelacion;
			}

			if (RelCcosto.BolRelacion)
			{
				Strsql += RelCcosto.StrRelacion;
			}

			if (RelCcostoDet.BolRelacion)
			{
				Strsql += RelCcostoDet.StrRelacion;
			}

			if (PSubCCosto.BolRelacion)
			{
				Strsql += PSubCCosto.StrRelacion;
			}

			if (RelSubCCostoDet.BolRelacion)
			{
				Strsql += RelSubCCostoDet.StrRelacion;
			}

			if (RelCiudad.BolRelacion)
			{
				Strsql += RelCiudad.StrRelacion;
			}

			if (RelBarrio.BolRelacion)
			{
				Strsql += RelBarrio.StrRelacion;
			}

			if (RelRegimenTrib.BolRelacion)
			{
				Strsql += RelRegimenTrib.StrRelacion;
			}

			if (RelSector.BolRelacion)
			{
				Strsql += RelSector.StrRelacion;
			}

			if (RelCiudadDepDet.BolRelacion)
			{
				Strsql += RelCiudadDepDet.StrRelacion;
			}

			if (RelZona.BolRelacion)
			{
				Strsql += RelZona.StrRelacion;
			}

			if (RelVendedor.BolRelacion)
			{
				Strsql += RelVendedor.StrRelacion;
			}

			if (RelSupervisor.BolRelacion)
			{
				Strsql += RelSupervisor.StrRelacion;
			}

			if (RelVendedorDet.BolRelacion)
			{
				Strsql += RelVendedorDet.StrRelacion;
			}

			if (RelUsuario.BolRelacion)
			{
				Strsql += RelUsuario.StrRelacion;
			}

			if (RelClase.BolRelacion)
			{
				Strsql += RelClase.StrRelacion;
			}

			if (RelTerParametro1.BolRelacion)
			{
				Strsql += RelTerParametro1.StrRelacion;
			}

			if (RelTerParametro2.BolRelacion)
			{
				Strsql += RelTerParametro2.StrRelacion;
			}

			if (RelTerParametro3.BolRelacion)
			{
				Strsql += RelTerParametro3.StrRelacion;
			}

			if (RelTerParametro4.BolRelacion)
			{
				Strsql += RelTerParametro4.StrRelacion;
			}

			if (RelTerParametro5.BolRelacion)
			{
				Strsql += RelTerParametro5.StrRelacion;
			}

			if (RelDocParametro1.BolRelacion)
			{
				Strsql += RelDocParametro1.StrRelacion;
			}

			if (RelInmueble.BolRelacion)
			{
				Strsql += RelInmueble.StrRelacion;
			}

			if (RelProducto.BolRelacion)
			{
				Strsql += RelProducto.StrRelacion;
			}

			if (RelProductoP.BolRelacion)
			{
				Strsql += RelProductoP.StrRelacion;
			}

			if (RelGrupo.BolRelacion)
			{
				Strsql += RelGrupo.StrRelacion;
			}

			if (RelLinea.BolRelacion)
			{
				Strsql += RelLinea.StrRelacion;
			}

			if (RelLote.BolRelacion)
			{
				Strsql += RelLote.StrRelacion;
			}

			if (RelTipo.BolRelacion)
			{
				Strsql += RelTipo.StrRelacion;
			}

			if (RelProdParametro1.BolRelacion)
			{
				Strsql += RelProdParametro1.StrRelacion;
			}

			if (RelProdParametro2.BolRelacion)
			{
				Strsql += RelProdParametro2.StrRelacion + System.Environment.NewLine;
			}

			if (RelProdParametro3.BolRelacion)
			{
				Strsql += RelProdParametro3.StrRelacion + System.Environment.NewLine;
			}

			if (RelProdParametro4.BolRelacion)
			{
				Strsql += RelProdParametro4.StrRelacion + System.Environment.NewLine;
			}

			if (RelProdParametro5.BolRelacion)
			{
				Strsql += RelProdParametro5.StrRelacion + System.Environment.NewLine;
			}

			if (RelProdParametro6.BolRelacion)
			{
				Strsql += RelProdParametro6.StrRelacion + System.Environment.NewLine;
			}

			if (RelProveedor.BolRelacion)
			{
				Strsql += RelProveedor.StrRelacion + System.Environment.NewLine;
			}

			if (RelTipoEvento.BolRelacion)
			{
				Strsql += RelTipoEvento.StrRelacion;
			}

			if (PTipoPr.BolRelacion)
			{
				Strsql += PTipoPr.StrRelacion;
			}

			if (RelBodega.BolRelacion)
			{
				Strsql += RelBodega.StrRelacion;
			}

			if (RelBodegaDet.BolRelacion)
			{
				Strsql += RelBodegaDet.StrRelacion;
			}

			if (RelBodegaAux.BolRelacion)
			{
				Strsql += RelBodegaAux.StrRelacion;
			}

			if (RelUnidad.BolRelacion)
			{
				Strsql += RelUnidad.StrRelacion;
			}

			if (RelIva.BolRelacion)
			{
				Strsql += RelIva.StrRelacion;
			}

			if (PReferencia.BolRelacion)
			{
				Strsql += PReferencia.StrRelacion;
			}

			if (PDocumentosPago.BolRelacion)
			{
				Strsql += PDocumentosPago.StrRelacion;
			}

			if (PFormaPago.BolRelacion)
			{
				Strsql += PFormaPago.StrRelacion;
			}

			if (PUsuario.BolRelacion)
			{
				Strsql += PUsuario.StrRelacion;
			}

			if (RelDiaSem.BolRelacion)
			{
				Strsql += RelDiaSem.StrRelacion;
			}

			if (RelEstacion.BolRelacion)
			{
				Strsql += RelEstacion.StrRelacion;
			}

			if (RelColor.BolRelacion)
			{
				Strsql += RelColor.StrRelacion;
			}

			if (RelTalla.BolRelacion)
			{
				Strsql += RelTalla.StrRelacion;
			}

			if (RelDocumento.BolRelacion)
			{
				Strsql += RelDocumento.StrRelacion;
			}

			if (RelDocPagos.BolRelacion)
			{
				Strsql += RelDocPagos.StrRelacion;
			}

			if (RelTransDoc.BolRelacion)
			{
				Strsql += RelTransDoc.StrRelacion;
			}

			if (RelCaja.BolRelacion)
			{
				Strsql += RelCaja.StrRelacion;
			}

			if (RelTurno.BolRelacion)
			{
				Strsql += RelTurno.StrRelacion;
			}

			return Strsql;
		}



		private void QuitaRelaciones()
		{
			RelSucursal.BolRelacion = false;
			RelCcosto.BolRelacion = false;
			PSubCCosto.BolRelacion = false;
			RelCiudad.BolRelacion = false;
			RelBarrio.BolRelacion = false;
			RelSector.BolRelacion = false;
			RelZona.BolRelacion = false;
			RelTercero.BolRelacion = false;
			RelRegimenTrib.BolRelacion = false;
			RelTerceroDet.BolRelacion = false;
			RelTerceroAux.BolRelacion = false;
			RelTipoTercero.BolRelacion = false;
			RelDependencia.BolRelacion = false;
			RelDetalledocumentos.BolRelacion = false;
			RelSectorDep.BolRelacion = false;
			RelDependenciaDet.BolRelacion = false;
			RelCiudadDepDet.BolRelacion = false;
			RelTransaccion.BolRelacion = false;
			PTransaccionQ.BolRelacion = false;
			RelVendedor.BolRelacion = false;
			RelSupervisor.BolRelacion = false;
			RelVendedorDet.BolRelacion = false;
			RelUsuario.BolRelacion = false;
			RelClase.BolRelacion = false;
			RelTerParametro1.BolRelacion = false;
			RelTerParametro2.BolRelacion = false;
			RelTerParametro3.BolRelacion = false;
			RelTerParametro4.BolRelacion = false;
			RelTerParametro5.BolRelacion = false;
			RelDocParametro1.BolRelacion = false;
			RelInmueble.BolRelacion = false;
			RelProducto.BolRelacion = false;
			RelLinea.BolRelacion = false;
			RelLote.BolRelacion = false;
			RelTipo.BolRelacion = false;
			RelTipoEvento.BolRelacion = false;
			RelGrupo.BolRelacion = false;
			RelProdParametro1.BolRelacion = false;
			RelProdParametro2.BolRelacion = false;
			RelProdParametro3.BolRelacion = false;
			RelProdParametro4.BolRelacion = false;
			RelProdParametro5.BolRelacion = false;
			RelProdParametro6.BolRelacion = false;
			RelProveedor.BolRelacion = false;
			PTipoPr.BolRelacion = false;
			RelBodega.BolRelacion = false;
			RelBodegaDet.BolRelacion = false;
			RelBodegaAux.BolRelacion = false;
			RelUnidad.BolRelacion = false;
			RelIva.BolRelacion = false;
			PReferencia.BolRelacion = false;
			PDocumentosPago.BolRelacion = false;
			PFormaPago.BolRelacion = false;
			PUsuario.BolRelacion = false;
			RelDiaSem.BolRelacion = false;
			RelCcostoDet.BolRelacion = false;
			RelEstacion.BolRelacion = false;
			RelTalla.BolRelacion = false;
			RelColor.BolRelacion = false;
			RelDocumento.BolRelacion = false;
			RelDocPagos.BolRelacion = false;
			RelTransDoc.BolRelacion = false;
			RelCaja.BolRelacion = false;
			RelTurno.BolRelacion = false;
			RelSucursalDet.BolRelacion = false;
			RelSubCCostoDet.BolRelacion = false;
		}


		private void SetRelaciones()
		{
			RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + System.Environment.NewLine;
			RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + System.Environment.NewLine;
			RelTipoTercero.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" + System.Environment.NewLine;
			RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + System.Environment.NewLine;
			RelSupervisor.StrRelacion = "LEFT JOIN TblVendedores as TblSupervisores ON TblVendedores.StrSupervisor = TblSupervisores.StrIdVendedor" + System.Environment.NewLine;
			RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
			RelSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + System.Environment.NewLine;
			RelCcosto.StrRelacion = "LEFT JOIN TblCCosto ON TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" + System.Environment.NewLine;
			RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + System.Environment.NewLine;
			RelBarrio.StrRelacion = "LEFT JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" + System.Environment.NewLine;
			RelRegimenTrib.StrRelacion = "LEFT JOIN TblRegimenTrib ON TblTerceros.IntRegimen = TblRegimenTrib.IntIdRegimen" + System.Environment.NewLine;
			RelSector.StrRelacion = "LEFT JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" + System.Environment.NewLine;
			RelZona.StrRelacion = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona" + System.Environment.NewLine;
			PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + System.Environment.NewLine;
			RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado and TblDocumentos.StrTercero = TblVinculados.StrTercero" + System.Environment.NewLine;
			RelSectorDep.StrRelacion = "LEFT JOIN TblSectores as TblSectoresDep ON TblVinculados.StrSector = TblSectoresDep.StrIdSector" + System.Environment.NewLine;
			RelUsuario.StrRelacion = "LEFT JOIN TblUsuarios ON TblDocumentos.StrUsuarioGra = TblUsuarios.StrIdUsuario" + System.Environment.NewLine;
			RelDiaSem.StrRelacion = "lEFT JOIN QryDiasSem ON DatePart(weekday,TblDocumentos.DatFecha) = QryDiasSem.Codigo" + System.Environment.NewLine;
			var switchExpr = nombre_informe;
			switch (switchExpr)
			{
				case "Documentos":
				case "DocumentosT":
				case "Horas":
				case "Cierre Diario":
					{
						RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" + System.Environment.NewLine;
						PReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + System.Environment.NewLine;
						PDocumentosPago.StrRelacion = "LEFT JOIN TblDocumentosPago ON TblDocumentos.IntEmpresa = TblDocumentosPago.IntEmpresa And TblDocumentos.IntTransaccion = TblDocumentosPago.IntTransaccion And TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" + System.Environment.NewLine;
						PFormaPago.StrRelacion = "LEFT JOIN TblFormasDePago ON TblDocumentosPago.IntForPago = TblFormasDePago.IntIdFormaPago" + System.Environment.NewLine;
						RelBodega.StrRelacion = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" + System.Environment.NewLine;
						RelBodegaAux.StrRelacion = "LEFT JOIN TblBodegas AS TblBodegasAux ON TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" + System.Environment.NewLine;
						RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + System.Environment.NewLine;
						RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" + System.Environment.NewLine;
						RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" + System.Environment.NewLine;
						RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" + System.Environment.NewLine;
						RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" + System.Environment.NewLine;
						RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" + System.Environment.NewLine;
						RelDocParametro1.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo" + System.Environment.NewLine;
						RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" + System.Environment.NewLine;
						RelTipoEvento.StrRelacion = "lEFT JOIN TblTiposEvento ON TblDocumentos.StrTipoEvento = TblTiposEvento.StrIdTipo" + System.Environment.NewLine;
						RelEstacion.StrRelacion = "LEFT JOIN TblEstacionesPos on TblEstacionesPos.StrIdEstacion=TblDocumentos.IntCaja" + System.Environment.NewLine;
						break;
					}

				case "Detalle":
				case "DetalleT":
					{
						RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" + System.Environment.NewLine;
						RelLinea.StrRelacion = "lEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + System.Environment.NewLine;
						RelLote.StrRelacion = "lEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto AND TblDetalleDocumentos.StrLote = TblLotes.StrLote AND TblDetalleDocumentos.StrTalla = TblLotes.StrTalla AND ";
						RelLote.StrRelacion += " TblDetalleDocumentos.StrColor = TblLotes.StrColor" + System.Environment.NewLine;
						RelTipo.StrRelacion = "lEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" + System.Environment.NewLine;
						RelGrupo.StrRelacion = "lEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + System.Environment.NewLine;
						RelProdParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" + System.Environment.NewLine;
						RelProdParametro2.StrRelacion = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" + System.Environment.NewLine;
						RelProdParametro3.StrRelacion = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" + System.Environment.NewLine;
						RelProdParametro4.StrRelacion = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" + System.Environment.NewLine;
						RelProdParametro5.StrRelacion = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" + System.Environment.NewLine;
						RelProdParametro6.StrRelacion = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" + System.Environment.NewLine;
						RelProveedor.StrRelacion = "INNER JOIN TblTerceros as TblProveedores ON TblProductos.StrProveedor = TblProveedores.StrIdTercero" + System.Environment.NewLine;
						RelBodega.StrRelacion = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" + System.Environment.NewLine;
						RelBodegaDet.StrRelacion = "lEFT JOIN TblBodegas as TblBodegasDet ON TblDetalleDocumentos.IntBodega = TblBodegasDet.IntIdBodega" + System.Environment.NewLine;
						RelBodegaAux.StrRelacion = "LEFT JOIN TblBodegas AS TblBodegasAux ON TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" + System.Environment.NewLine;
						RelUnidad.StrRelacion = "lEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" + System.Environment.NewLine;
						RelIva.StrRelacion = "lEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" + System.Environment.NewLine;
						// RelVinculado.StrRelacion = " Left JOIN TblVinculados ON TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado and TblDocumentos.StrTercero = TblVinculados.StrTercero" & vbCrLf
						RelDependenciaDet.StrRelacion = "lEFT JOIN TblVinculados as TblVinculadosDet ON TblDetalleDocumentos.StrVinculado = TblVinculadosDet.IntIdVinculado and TblDocumentos.StrTercero = TblVinculadosDet.StrTercero" + System.Environment.NewLine;
						RelCiudadDepDet.StrRelacion = "lEFT JOIN TblCiudades AS TblCiudadesDepDet ON TblVinculadosDet.StrZona = TblCiudadesDepDet.StrIdCiudad" + System.Environment.NewLine;
						PReferencia.StrRelacion = "lEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + System.Environment.NewLine;
						RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" + System.Environment.NewLine;
						RelVendedorDet.StrRelacion = " INNER JOIN TblVendedores as TblVendedoresDet ON TblDetalleDocumentos.StrVendedor = TblVendedoresDet.StrIdVendedor" + System.Environment.NewLine;
						RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" + System.Environment.NewLine;
						RelTerceroDet.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosDet ON TblDetalleDocumentos.StrTercero = TblTercerosDet.StrIdTercero" + System.Environment.NewLine;
						RelCcostoDet.StrRelacion = "LEFT JOIN TblCCosto as TblCCostoDet ON TblDetalleDocumentos.StrCCosto = TblCCostoDet.StrIdCCosto" + System.Environment.NewLine;
						RelColor.StrRelacion = "lEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor" + System.Environment.NewLine;
						RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla" + System.Environment.NewLine;
						RelSucursalDet.StrRelacion = "LEFT JOIN TblSucursales as SucursalD  ON TblDetalleDocumentos.StrSucursal = SucursalD.StrIdSucursal" + System.Environment.NewLine;
						RelSubCCostoDet.StrRelacion = "LEFT JOIN TblSubCCosto as SubCCostoD ON TblDetalleDocumentos.StrSubCCosto = SubCCostoD.StrIdSubCCosto" + System.Environment.NewLine;
						RelProductoP.StrRelacion = "INNER JOIN TblProductos TblProductosP ON TblDocumentos.StrProductoP  = TblProductosP.StrIdProducto " + System.Environment.NewLine;
						break;
					}

				case "Consecutivos":
					{
						RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocs.IntEmpresa = TblTransacciones.IntEmpresa and QryDocs.IntTransaccion = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
						PTransaccionQ.StrRelacion = "  INNER JOIN TblTransacciones ON QryConsecutivos.IntEmpresa = TblTransacciones.IntEmpresa and QryConsecutivos.StrComprobante = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
						break;
					}

				case "Comprobante Informe Diario":
				case "Comprobante Informe Diario-T":
					{
						RelIva.StrRelacion = "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" + System.Environment.NewLine;
						RelLinea.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + System.Environment.NewLine;
						RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + System.Environment.NewLine;
						PTipoPr.StrRelacion = "INNER JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" + System.Environment.NewLine;
						RelProducto.StrRelacion = "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto " + System.Environment.NewLine;
						RelDetalledocumentos.StrRelacion = "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  and  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " + System.Environment.NewLine;
						break;
					}

				case "Cuadre":
					{
						RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
						PUsuario.StrRelacion = "Left JOIN TblUsuarios ON QryDocumentos.StrUsuario = TblUsuarios.StrIdUsuario" + System.Environment.NewLine;
						RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON QryDocumentos.StrTercero = TblTerceros.StrIdTercero" + System.Environment.NewLine;
						break;
					}

				case "Documentos-Pago":
					{
						RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
						PFormaPago.StrRelacion = "LEFT JOIN TblFormasDePago ON QryDocumentosPago.IntForPago = TblFormasDePago.IntIdFormaPago" + System.Environment.NewLine;
						break;
					}

				case "Documentos-Detalle":
					{
						RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocumentosDetalle.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentosDetalle.IntTransaccion = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
						break;
					}

				case "Documentos Activos":
					{
						RelDocumento.StrRelacion = "LEFT JOIN QryDocumentos on QryDocumentos.inttransaccion = TblDocumentos.IntTransaccion and QryDocumentos.IntDocumento=TblDocumentos.IntDocumento" + System.Environment.NewLine;
						RelDocPagos.StrRelacion = "INNER JOIN QryDocumentos ON QryDocumentos.IntEmpresa = TblDocPagos.IntEmpresa AND QryDocumentos.IntTransaccion = TblDocPagos.IntTipoRecibo AND QryDocumentos.IntDocumento = TblDocPagos.IntRecibo" + System.Environment.NewLine;
						RelTransDoc.StrRelacion = "left JOIN TblTransacciones ON QryDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + System.Environment.NewLine;
						break;
					}

				case "Admon Turno":
					{
						RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblCambioTurno.StrProducto = TblProductos.StrIdProducto" + System.Environment.NewLine;
						RelCaja.StrRelacion = "INNER JOIN TblCajas ON TblCambioTurno.StrCaja = TblCajas.StrIdCaja" + System.Environment.NewLine;
						RelTurno.StrRelacion = "INNER JOIN TblTurnos ON TblCambioTurno.IntTurno = TblTurnos.IntIdTurno" + System.Environment.NewLine;
						RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblCambioTurno.StrVendedor = TblVendedores.StrIdVendedor" + System.Environment.NewLine;
						break;
					}

				case "Puntos Colombia":
					{
						break;
					}

				default:
					{
						//JAFM Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text);
						break;
					}
			}
		}


		public void CrearInforme(ref DevExpress.XtraReports.UI.XtraReport Inf, string StrSql, string NombreInf1, ModeloAutenticacion auth)
		{

			try
			{
				SqlCommand cmd = new SqlCommand();
				SqlConnection cn = new SqlConnection();

				cn.ConnectionString = string.Format("Data Source={0}; User ID={1}; Password= {2}; Initial Catalog= {3};", auth.BD_Servidor, auth.BD_Usuario, auth.BD_Clave, auth.BD_Nombre);
				cn.Open();

				SqlDataAdapter sqlDocumentosAdap = new SqlDataAdapter(StrSql, cn);

				DataSet dtset = new DataSet("DatasetInformes");

				dtset.EnforceConstraints = false;
				sqlDocumentosAdap.FillSchema(dtset, SchemaType.Source, "Datos");
				sqlDocumentosAdap.Fill(dtset, "Datos");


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
				Inf.ExportOptions.Xls.SheetName = "HgiNet";
				Inf.ExportOptions.Xlsx.TextExportMode = TextExportMode.Text;
				Inf.ExportOptions.Xlsx.SheetName = "HgiNet";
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
			catch (Exception ex)
			{

				throw;
			}
		}



		public void CargarComboLista(string Pinforme)
		{
			try
			{
				switch (Pinforme)
				{
					case "Documentos":
					case "DocumentosT":
						{

							GrupoReporte.ALista = new string[43];

							GrupoReporte.ALista[0] = "Año";
							GrupoReporte.ALista[1] = "Bodega";
							GrupoReporte.ALista[2] = "BodegaAux";
							GrupoReporte.ALista[3] = "Caja";
							GrupoReporte.ALista[4] = "Cartera";
							GrupoReporte.ALista[5] = "CCosto";
							GrupoReporte.ALista[6] = "Ciudad";
							GrupoReporte.ALista[7] = "Clase";
							GrupoReporte.ALista[8] = "Dependencia";
							GrupoReporte.ALista[9] = "Dia";
							GrupoReporte.ALista[10] = "DiaSem";
							GrupoReporte.ALista[11] = "Documento";
							GrupoReporte.ALista[12] = "DocRef";
							GrupoReporte.ALista[13] = "Fecha";
							GrupoReporte.ALista[14] = "Gestionado";
							GrupoReporte.ALista[15] = "Imprimir";
							GrupoReporte.ALista[16] = "Inmueble";
							GrupoReporte.ALista[17] = "Mes";
							GrupoReporte.ALista[18] = "Pedido";
							GrupoReporte.ALista[19] = "Regimen";
							GrupoReporte.ALista[20] = "Referencia";
							GrupoReporte.ALista[21] = "Referencia1";
							GrupoReporte.ALista[22] = "Referencia2";
							GrupoReporte.ALista[23] = "Referencia3";
							GrupoReporte.ALista[24] = "Sector";
							GrupoReporte.ALista[25] = "SectorDep";
							GrupoReporte.ALista[26] = "Sucursal";
							GrupoReporte.ALista[27] = "SubCCosto";
							GrupoReporte.ALista[28] = "Supervisor";
							GrupoReporte.ALista[29] = "Tercero";
							GrupoReporte.ALista[30] = "TerceroAux";
							GrupoReporte.ALista[31] = "TipoEvento";
							GrupoReporte.ALista[32] = "TipoTercero";
							GrupoReporte.ALista[33] = "Transaccion";
							GrupoReporte.ALista[34] = "Usuario";
							GrupoReporte.ALista[35] = "Vendedor";
							GrupoReporte.ALista[36] = "Zona";
							GrupoReporte.ALista[37] = Cl_VariablesGlobales.DocParametro1;
							GrupoReporte.ALista[38] = Cl_VariablesGlobales.TerParametro1;
							GrupoReporte.ALista[39] = Cl_VariablesGlobales.TerParametro2;
							GrupoReporte.ALista[40] = Cl_VariablesGlobales.TerParametro3;
							GrupoReporte.ALista[41] = Cl_VariablesGlobales.TerParametro4;
							GrupoReporte.ALista[42] = Cl_VariablesGlobales.TerParametro5;
							break;
						}
					/*
				case "Detalle":
				case "DetalleT":
					{



						GrupoReporte.ALista[0) = "Año";
						GrupoReporte.ALista[1) = "Barrio";
						GrupoReporte.ALista[2) = "Bodega";
						GrupoReporte.ALista[3) = "BodegaDet";
						GrupoReporte.ALista[4) = "Caja";
						GrupoReporte.ALista[5) = "CCosto";
						GrupoReporte.ALista[6) = "CcostoDet";
						GrupoReporte.ALista[7) = "Ciudad";
						GrupoReporte.ALista[8) = "CiudadDepDet";
						GrupoReporte.ALista[9) = "Clase";
						GrupoReporte.ALista[10) = "Color";
						GrupoReporte.ALista[11) = "Dia";
						GrupoReporte.ALista[12) = "DiaSem";
						GrupoReporte.ALista[13) = "Dependencia";
						GrupoReporte.ALista[14) = "DependenciaDet";
						GrupoReporte.ALista[15) = "DocRef";
						GrupoReporte.ALista[16) = "DocRefD";
						GrupoReporte.ALista[17) = "Documento";
						GrupoReporte.ALista[18) = "Fecha1";
						GrupoReporte.ALista[19) = "Gestionado";
						GrupoReporte.ALista[20) = "Grupo";
						GrupoReporte.ALista[21) = "Imprimir";
						GrupoReporte.ALista[22) = "Inmueble";
						GrupoReporte.ALista[23) = "Linea";
						GrupoReporte.ALista[24) = "Mes";
						GrupoReporte.ALista[25) = "Pedido";
						GrupoReporte.ALista[26) = "Producto";
						GrupoReporte.ALista[27) = "ProductoP";
						GrupoReporte.ALista[28) = "Proveedor";
						GrupoReporte.ALista[29) = "Referencia";
						GrupoReporte.ALista[30) = "Sector";
						GrupoReporte.ALista[31) = "SectorDep";
						GrupoReporte.ALista[32) = "Sucursal";
						GrupoReporte.ALista[33) = "SucursalDet";
						GrupoReporte.ALista[34) = "SubCCosto";
						GrupoReporte.ALista[35) = "SubCCostoDet";
						GrupoReporte.ALista[36) = "Talla";
						GrupoReporte.ALista[37) = "Tarifa Iva";
						GrupoReporte.ALista[38) = "Tercero";
						GrupoReporte.ALista[39) = "TerceroAux";
						GrupoReporte.ALista[40) = "TerceroD";
						GrupoReporte.ALista[41) = "TerceroDet";
						GrupoReporte.ALista[42) = "Tipo";
						GrupoReporte.ALista[43) = "TipoTercero";
						GrupoReporte.ALista[44) = "Transaccion";
						GrupoReporte.ALista[45) = "Unidad";
						GrupoReporte.ALista[46) = "Usuario";
						GrupoReporte.ALista[47) = "Vendedor";
						GrupoReporte.ALista[48) = "VendedorDet";
						GrupoReporte.ALista[49) = "Zona";
						GrupoReporte.ALista[50) = Cl_VariablesGlobales.TerParametro1;
						GrupoReporte.ALista[51) = Cl_VariablesGlobales.DesLote;
						GrupoReporte.ALista[52) = Cl_VariablesGlobales.Serie;
						GrupoReporte.ALista[53) = Cl_VariablesGlobales.Serie1;
						GrupoReporte.ALista[54) = Cl_VariablesGlobales.Serie2;
						GrupoReporte.ALista[55) = Cl_VariablesGlobales.ProdParametro1;
						GrupoReporte.ALista[56) = Cl_VariablesGlobales.ProdParametro2;
						GrupoReporte.ALista[57) = Cl_VariablesGlobales.ProdParametro3;
						GrupoReporte.ALista[58) = Cl_VariablesGlobales.ProdParametro4;
						GrupoReporte.ALista[59) = Cl_VariablesGlobales.ProdParametro5;
						GrupoReporte.ALista[60) = Cl_VariablesGlobales.ProdParametro6;
						break;
					}

				case "Consecutivos":
					{

						GrupoReporte.ALista[0) = "Transaccion";
						GrupoReporte.ALista[1) = "Documento";
						break;
					}

				case "Comprobante Informe Diario":
				case "Comprobante Informe Diario-T":
					{

						GrupoReporte.ALista[0) = "Caja";
						GrupoReporte.ALista[1) = "Documento";
						GrupoReporte.ALista[2) = "Establecimiento";
						GrupoReporte.ALista[3) = "Grupo";
						GrupoReporte.ALista[4) = "Linea";
						GrupoReporte.ALista[5) = "Producto";
						GrupoReporte.ALista[6) = "Tarifa Iva";
						GrupoReporte.ALista[7) = "Tipo";
						GrupoReporte.ALista[8) = "Transaccion";
						GrupoReporte.ALista[9) = "Usuario";
						break;
					}

				case "Cuadre":
					{

						GrupoReporte.ALista[0) = "Transaccion";
						GrupoReporte.ALista[1) = "Documento";
						GrupoReporte.ALista[2) = "Caja";
						GrupoReporte.ALista[3) = "Usuario";
						break;
					}

				case "Documentos-Pago":
					{

						GrupoReporte.ALista[0) = "Transaccion";
						GrupoReporte.ALista[1) = "Documento";
						GrupoReporte.ALista[2) = "FormaPago";
						break;
					}

				case "Documentos-Detalle":
					{

						GrupoReporte.ALista[0) = "Transaccion";
						GrupoReporte.ALista[1) = "Documento";
						break;
					}

				case "Horas":
					{

						GrupoReporte.ALista[0) = "Fecha";
						GrupoReporte.ALista[1) = "Transaccion";
						GrupoReporte.ALista[2) = "Año";
						GrupoReporte.ALista[3) = "Mes";
						break;
					}

				case "Cierre Diario":
					{

						GrupoReporte.ALista[0) = "Documento";
						GrupoReporte.ALista[1) = "Transaccion";
						GrupoReporte.ALista[2) = "Caja";
						GrupoReporte.ALista[3) = "FormaPago";
						break;
					}

				case "Documentos Activos":
					{

						GrupoReporte.ALista[0) = "Documento";
						GrupoReporte.ALista[1) = "Transaccion";
						break;
					}

				case "Admon Turno":
					{

						GrupoReporte.ALista[0) = "Caja";
						GrupoReporte.ALista[1) = "Turno";
						GrupoReporte.ALista[2) = "Producto";
						GrupoReporte.ALista[3) = "Vendedor";
						break;
					}

				case "Puntos Colombia":
					{

						GrupoReporte.ALista[0) = "Transaccion";
						GrupoReporte.ALista[1) = "Documento";
						GrupoReporte.ALista[2) = "Ciudad";
						GrupoReporte.ALista[3) = "CCosto";
						GrupoReporte.ALista[4) = "Tercero";
						GrupoReporte.ALista[5) = "Tipo de Proceso";
						// GrupoReporte.ALista[7) = "Clase"
						// GrupoReporte.ALista[8) = "Dependencia"
						// GrupoReporte.ALista[9) = "Dia"
						// GrupoReporte.ALista[10) = "DiaSem"
						// GrupoReporte.ALista[11) = "Documento"
						// GrupoReporte.ALista[12) = "DocRef"
						// GrupoReporte.ALista[13) = "Fecha"
						// GrupoReporte.ALista[14) = "Gestionado"
						// GrupoReporte.ALista[15) = "Imprimir"
						// GrupoReporte.ALista[16) = "Inmueble"
						// GrupoReporte.ALista[17) = "Mes"
						// GrupoReporte.ALista[18) = "Pedido"
						// GrupoReporte.ALista[19) = "Regimen"
						// GrupoReporte.ALista[20) = "Referencia"
						// GrupoReporte.ALista[21) = "Referencia1"
						// GrupoReporte.ALista[22) = "Referencia2"
						// GrupoReporte.ALista[23) = "Referencia3"
						// GrupoReporte.ALista[24) = "Sector"
						// GrupoReporte.ALista[25) = "SectorDep"
						// GrupoReporte.ALista[26) = "Sucursal"
						// GrupoReporte.ALista[27) = "SubCCosto"
						// GrupoReporte.ALista[28) = "Supervisor"
						// GrupoReporte.ALista[29) = "Tercero"
						// GrupoReporte.ALista[30) = "TerceroAux"
						// GrupoReporte.ALista[31) = "TipoEvento"
						// GrupoReporte.ALista[32) = "TipoTercero"
						// GrupoReporte.ALista[33) = "Transaccion"
						// GrupoReporte.ALista[34) = "Usuario"
						// GrupoReporte.ALista[35) = "Vendedor"
						// GrupoReporte.ALista[36) = "Zona"
						// GrupoReporte.ALista[37) = Cl_VariablesGlobales.DocParametro1
						// GrupoReporte.ALista[38) = Cl_VariablesGlobales.TerParametro1
						// GrupoReporte.ALista[39) = Cl_VariablesGlobales.TerParametro2
						// GrupoReporte.ALista[40) = Cl_VariablesGlobales.TerParametro3
						// GrupoReporte.ALista[41) = Cl_VariablesGlobales.TerParametro4
						// GrupoReporte.ALista[42) = Cl_VariablesGlobales.TerParametro5
						GrupoReporte.ALista[6) = "Estatus";
						break;
					}
					*/
					default:
						{
							//JAFM Cl_FuncionesForms.NoCampo(Informe.CboInforme.Text);
							break;
						}
				}
			}
			catch (Exception ex)
			{
			}
		}


		private void EvaluarCampos(ref GruposReporte PGrupoReporte, bool Ptipo)
		{
			int j;
			try
			{
				var loopTo = PGrupoReporte.VItems;
				for (j = 0; j <= loopTo - 1; j++)
				{
					//JAFM PGrupoReporte.LimpiarCampos(j);
					if (PGrupoReporte.AGrupoRep[j].Campo != "")
					{
						{
							var switchExpr = nombre_informe;
							switch (switchExpr)
							{
								case "Documentos":
								case "DocumentosT":
								case "Horas":
									{
										var switchExpr1 = PGrupoReporte.AGrupoRep[j].Campo;
										switch (switchExpr1)
										{
											case "Año":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "datePart(year,TblDocumentos.DatFecha)";
													break;
												}
											// .StrCampoC = "cast(left(TblDocumentos.DatFecha,11) as date)"
											case "Mes":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "datePart(Month,TblDocumentos.DatFecha)";
													break;
												}

											case "Dia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "datePart(Day,TblDocumentos.DatFecha)";
													break;
												}

											case "DiaSem":
												{
													// .StrCampoC = "datePart(Weekday,TblDocumentos.DatFecha)"
													PGrupoReporte.ACampos[j].StrCampoC = "QryDiasSem.Codigo";
													PGrupoReporte.ACampos[j].StrCampoD = "QryDiasSem.Descripcion";
													RelDiaSem.BolRelacion = true;
													break;
												}

											case "Bodega":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblBodegas.IntIdBodega ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblBodegas.StrBodega ";
													RelBodega.BolRelacion = true;
													break;
												}

											case "BodegaAux":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblBodegasAux.IntIdBodega ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblBodegasAux.StrBodega ";
													RelBodegaAux.BolRelacion = true;
													break;
												}

											case "Caja":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntCaja ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntCaja ";
													break;
												}

											case "Cartera":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntCartera ";
													break;
												}
											// .StrCampoD = " TblDocumentos.IntCartera "

											case "CCosto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblCCosto.StrIdCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblCCosto.StrDescripcion ";
													RelCcosto.BolRelacion = true;
													break;
												}

											case "Ciudad":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblCiudades.StrIdCiudad ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblCiudades.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelCiudad.BolRelacion = true;
													break;
												}

											case "Clase":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblClases.StrIdClase ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblClases.StrDescripcion ";
													RelClase.BolRelacion = true;
													break;
												}

											case "Dependencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblVinculados.IntIdVinculado ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblVinculados.StrNombre ";
													RelDependencia.BolRelacion = true;
													break;
												}

											case "Documento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento";
													PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.DatFecha";
													var switchExpr2 = "Doc Ref";//JAFM Forma.CboColumna1.Text;
													switch (switchExpr2)
													{
														case "Vence":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.DatVencimiento";
																break;
															}

														case "Doc Ref":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.IntDocRef";
																break;
															}

														case "Pedido":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.IntPedido";
																break;
															}

														case "Referencia":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.StrReferencia";
																break;
															}

														case "Referencia1":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.StrReferencia1";
																break;
															}

														case "Referencia2":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.StrReferencia2";
																break;
															}

														case "Referencia3":
															{
																PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.StrReferencia3";
																break;
															}
													}

													PGrupoReporte.ACampos[j].StrCampo3 = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampo4 = " TblTerceros.StrNombre";
													RelTercero.BolRelacion = true;
													break;
												}

											case "DocRef":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntDocRef";
													break;
												}

											case "Fecha":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.DatFecha";
													PGrupoReporte.ACampos[j].StrCampoC = "cast(left(TblDocumentos.DatFecha,11) as date)";
													break;
												}

											case "FormaPago":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblFormasDePago.IntIdFormaPago ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblFormasDePago.StrDescripcion ";
													PGrupoReporte.ACampos[j].StrCampo1 = " Sum(TblDocumentosPago.IntValor) ";
													PGrupoReporte.ACampos[j].StrCampo1 = " TblDocumentosPago.IntValor ";
													PDocumentosPago.BolRelacion = true;
													PFormaPago.BolRelacion = true;
													break;
												}

											case "Inmueble":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblLocales.StrIdLocal";
													PGrupoReporte.ACampos[j].StrCampoD = "TblLocales.StrDescripcion";
													RelInmueble.BolRelacion = true;
													break;
												}

											case "Pedido":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntPedido ";
													break;
												}

											case "Regimen":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblRegimenTrib.IntIdRegimen ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblRegimenTrib.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelRegimenTrib.BolRelacion = true;
													break;
												}

											case "Referencia":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblReferencias.StrIdReferencia ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblReferencias.StrDescripcion ";
													PReferencia.BolRelacion = true;
													break;
												}

											case "Referencia1":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.StrReferencia1 ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.StrReferencia1 ";
													break;
												}

											case "Referencia2":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.StrReferencia2 ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.StrReferencia2 ";
													break;
												}

											case "Referencia3":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.StrReferencia3 ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.StrReferencia3 ";
													break;
												}

											case "Sector":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSectores.StrIdSector";
													PGrupoReporte.ACampos[j].StrCampoD = "TblSectores.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelSector.BolRelacion = true;
													break;
												}

											case "SectorDep":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblSectoresDep.StrIdSector";
													PGrupoReporte.ACampos[j].StrCampoD = "TblSectoresDep.StrDescripcion";
													RelTercero.BolRelacion = true;
													RelDependencia.BolRelacion = true;
													RelSectorDep.BolRelacion = true;
													break;
												}

											case "SubCCosto":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
													PSubCCosto.BolRelacion = true;
													break;
												}

											case "Sucursal":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSucursales.StrIdSucursal ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSucursales.StrDescripcion ";
													RelSucursal.BolRelacion = true;
													break;
												}

											case "Tercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";

													//if (Forma.ChkFiltro3.Checked)
													//{
													//	PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombreComercial" + System.Environment.NewLine; JAFM
													//}

													RelTercero.BolRelacion = true;
													break;
												}

											case "TerceroAux":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTercerosAux.StrIdTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTercerosAux.StrNombre ";
													RelTerceroAux.BolRelacion = true;
													break;
												}

											case "TipoEvento":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTiposEvento.StrIdTipo ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTiposEvento.StrDescripcion ";
													RelTipoEvento.BolRelacion = true;
													break;
												}

											case "TipoTercero":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTiposTercero.IntIdTipoTercero ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTiposTercero.StrDescripcion ";
													RelTipoTercero.BolRelacion = true;
													RelTercero.BolRelacion = true;
													break;
												}

											case "Transaccion":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
													RelTransaccion.BolRelacion = true;
													break;
												}

											case "Supervisor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblSupervisores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblSupervisores.StrNombre ";
													RelVendedor.BolRelacion = true;
													RelSupervisor.BolRelacion = true;
													break;
												}

											case "Usuario":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblUsuarios.StrIdUsuario ";
													PGrupoReporte.ACampos[j].StrCampoD = "TblUsuarios.StrNombre ";
													RelUsuario.BolRelacion = true;
													break;
												}

											case "Vendedor":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
													RelVendedor.BolRelacion = true;
													break;
												}

											case "Zona":
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblZonas.StrIdZona ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblZonas.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelCiudad.BolRelacion = true;
													RelZona.BolRelacion = true;
													break;
												}
											/* JAFM
											case var @case when @case == Cl_VariablesGlobales.DocParametro1:
                                        {
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocParametro1.StrIdCodigo";
													PGrupoReporte.ACampos[j].StrCampoD = " TblDocParametro1.StrDescripcion ";
													RelDocParametro1.BolRelacion = true;
													break;
												}

											case var case1 when case1 == Cl_VariablesGlobales.TerParametro1:
                                        {
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerParametro1.StrIdParametro ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerParametro1.StrDescripcion ";
													RelTerParametro1.BolRelacion = true;
													RelTercero.BolRelacion = true;
													break;
												}

											case var case2 when case2 == Cl_VariablesGlobales.TerParametro2:
                                        {
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerParametro2.StrIdParametro ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerParametro2.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelTerParametro2.BolRelacion = true;
													break;
												}

											case var case3 when case3 == Cl_VariablesGlobales.TerParametro3:
                                        {
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerParametro3.StrIdParametro ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerParametro3.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelTerParametro3.BolRelacion = true;
													break;
												}

											case var case4 when case4 == Cl_VariablesGlobales.TerParametro4:
                                        {
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerParametro4.StrIdParametro ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerParametro4.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelTerParametro4.BolRelacion = true;
													break;
												}

											case var case5 when case5 == Cl_VariablesGlobales.TerParametro5:
                                        {
													PGrupoReporte.ACampos[j].StrCampoC = " TblTerParametro5.StrIdParametro ";
													PGrupoReporte.ACampos[j].StrCampoD = " TblTerParametro5.StrDescripcion ";
													RelTercero.BolRelacion = true;
													RelTerParametro5.BolRelacion = true;
													break;
												}
												*/
											case "Imprimir":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.Impresiones";
													break;
												}

											case "Gestionado":
												{
													PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntGestion";
													break;
												}

											case "":
												{
													break;
												}

											default:
												{
													PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntDocumento ";
													//JAFM Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
													break;
												}
										}

										RelTransaccion.BolRelacion = true;
										break;
									}
								/* JAFM
						case "Detalle":
						case "DetalleT":
							{
								var switchExpr3 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr3)
								{
									case "Año":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "datePart(year,TblDocumentos.DatFecha)";
											break;
										}
									// .StrCampoC = "cast(left(TblDocumentos.DatFecha,11) as date)"
									case "Mes":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "datePart(Month,TblDocumentos.DatFecha)";
											break;
										}

									case "Dia":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "datePart(Day,TblDocumentos.DatFecha)";
											break;
										}

									case "DiaSem":
										{
											// .StrCampoC = "datePart(Weekday,TblDocumentos.DatFecha)"
											PGrupoReporte.ACampos[j].StrCampoC = "QryDiasSem.Codigo";
											PGrupoReporte.ACampos[j].StrCampoD = "QryDiasSem.Descripcion";
											RelDiaSem.BolRelacion = true;
											break;
										}

									case "Barrio":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblBarrios.StrIdBarrio";
											PGrupoReporte.ACampos[j].StrCampoD = "TblBarrios.StrDescripcion";
											RelTercero.BolRelacion = true;
											RelBarrio.BolRelacion = true;
											break;
										}

									case "Bodega":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblBodegas.IntIdBodega";
											PGrupoReporte.ACampos[j].StrCampoD = "TblBodegas.StrBodega";
											RelBodega.BolRelacion = true;
											break;
										}

									case "BodegaDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblBodegasDet.IntIdBodega ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblBodegasDet.StrBodega ";
											RelBodegaDet.BolRelacion = true;
											break;
										}

									case "BodegaAux":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblBodegasAux.IntIdBodega ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblBodegasAux.StrBodega ";
											RelBodegaAux.BolRelacion = true;
											break;
										}

									case "Caja":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntCaja ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.IntCaja ";
											break;
										}

									case "CCosto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblCCosto.StrIdCCosto ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblCCosto.StrDescripcion ";
											RelCcosto.BolRelacion = true;
											break;
										}

									case "CcostoDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblCCostoDet.StrIdCCosto ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblCCostoDet.StrDescripcion ";
											RelCcostoDet.BolRelacion = true;
											break;
										}

									case "Ciudad":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblCiudades.StrIdCiudad";
											PGrupoReporte.ACampos[j].StrCampoD = "TblCiudades.StrDescripcion";
											RelTercero.BolRelacion = true;
											RelCiudad.BolRelacion = true;
											break;
										}

									case "CiudadDepDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblCiudadesDepDet.StrIdCiudad";
											PGrupoReporte.ACampos[j].StrCampoD = "TblCiudadesDepDet.StrDescripcion";
											RelDependenciaDet.BolRelacion = true;
											RelCiudadDepDet.BolRelacion = true;
											break;
										}

									case "Clase":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblClases.StrIdClase";
											PGrupoReporte.ACampos[j].StrCampoD = " TblClases.StrDescripcion ";
											RelClase.BolRelacion = true;
											break;
										}

									case "Dependencia":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblVinculados.IntIdVinculado ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblVinculados.StrNombre ";
											RelDependencia.BolRelacion = true;
											break;
										}

									case "DependenciaDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblVinculadosDet.IntIdVinculado ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblVinculadosDet.StrNombre ";
											RelDependenciaDet.BolRelacion = true;
											break;
										}

									case "DocRef":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntDocRef ";
											break;
										}

									case "DocRefD":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDetalleDocumentos.IntDocRefD";
											break;
										}
									// Case "Detalle"
									// .StrCampoC = " TblDetalleDocumentos.IntId "
									// .StrCampoD = " TblDetalleDocumentos.StrDescripcion1 "


									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento ";
											PGrupoReporte.ACampos[j].StrCampo1 = "TblDocumentos.DatFecha ";
											PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.DatVencimiento";
											var switchExpr4 = Forma.CboColumna1.Text;
											switch (switchExpr4)
											{
												case "Tercero":
													{
														PGrupoReporte.ACampos[j].StrCampo3 = "TblTerceros.StrNombre";
														break;
													}

												case "Detalle":
													{
														break;
													}
												// .StrCampo3 = "TblDetalleDocumentos.StrDescripcion1"
												case "Observacion":
													{
														PGrupoReporte.ACampos[j].StrCampo3 = "TblDocumentos.StrObservaciones";
														break;
													}

												case "":
													{
														break;
													}

												default:
													{
														break;
													}
											}

											// .StrCampo4 = "TblTerceros.StrTelefono"
											// .StrCampo3 = "TblTerceros.StrNombre + '   ' + TblTerceros.StrTelefono"
											RelTercero.BolRelacion = true;
											break;
										}

									case "Fecha1":
										{
											// .StrCampoC = "Cast(TblDetalleDocumentos.DatFecha1,11 )"
											PGrupoReporte.ACampos[j].StrCampoC = "cast(left(TblDetalleDocumentos.DatFecha1,11) as date)";
											PGrupoReporte.ACampos[j].StrCampoD = "";
											break;
										}

									case "Grupo":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
											RelGrupo.BolRelacion = true;
											break;
										}

									case "Inmueble":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblLocales.StrIdLocal ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblLocales.StrDescripcion ";
											RelInmueble.BolRelacion = true;
											break;
										}

									case "Linea":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblLineas.StrIdLinea ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblLineas.StrDescripcion ";
											RelLinea.BolRelacion = true;
											break;
										}

									case var case6 when case6 == Cl_VariablesGlobales.DesLote: // Lote
								{
											PGrupoReporte.ACampos[j].StrCampoC = " TblLotes.StrLote ";
											if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntFechaLote") == 1)
											{
												PGrupoReporte.ACampos[j].StrCampoD = " TblLotes.DatVencimiento ";
											}

											RelLote.BolRelacion = true;
											break;
										}

									case "Producto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProductos.StrIdProducto ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProductos.StrDescripcion ";
											PGrupoReporte.ACampos[j].StrCampoO = "TblProductos.StrOrden ";
											PGrupoReporte.ACampos[j].StrCampo5 = Forma.CboColumna7.Tag;
											PGrupoReporte.ACampos[j].StrCampo6 = Forma.CboColumna8.Tag;
											PGrupoReporte.ACampos[j].StrCampo7 = Forma.CboColumna9.Tag;
											// .StrCampo1 = "TblDetalleDocumentos.StrDescripcion1 "
											var switchExpr5 = Forma.CboColumna1.Text;
											switch (switchExpr5)
											{
												case "Tercero":
													{
														break;
													}
												// StrCampo3 = "TblTerceros.StrNombre"
												case "Detalle":
													{
														PGrupoReporte.ACampos[j].StrCampo3 = "TblDetalleDocumentos.StrDescripcion1";
														break;
													}

												case "":
													{
														break;
													}

												default:
													{
														break;
													}
											}

											break;
										}

									case "ProductoP":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProductosP.StrIdProducto ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProductosP.StrDescripcion ";
											RelProductoP.BolRelacion = true;
											break;
										}

									case "Pedido":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntPedido";
											// .StrCampoD = "TblDocumentos.IntPedido"
											RelTercero.BolRelacion = true;
											break;
										}

									case "Proveedor":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProveedores.StrIdtercero";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProveedores.StrNombre";
											RelProveedor.BolRelacion = true;
											break;
										}

									case "Regimen":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblRegimenTrib.IntIdRegimen ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblRegimenTrib.StrDescripcion ";
											RelTercero.BolRelacion = true;
											RelRegimenTrib.BolRelacion = true;
											break;
										}

									case "Referencia":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblReferencias.StrIdReferencia";
											PGrupoReporte.ACampos[j].StrCampoD = "TblReferencias.StrDescripcion";
											PReferencia.BolRelacion = true;
											break;
										}

									case "Sector":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblSectores.StrIdSector";
											PGrupoReporte.ACampos[j].StrCampoD = "TblSectores.StrDescripcion";
											RelTercero.BolRelacion = true;
											RelSector.BolRelacion = true;
											break;
										}

									case "SectorDep":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblSectoresDep.StrIdSector";
											PGrupoReporte.ACampos[j].StrCampoD = "TblSectoresDep.StrDescripcion";
											RelTercero.BolRelacion = true;
											RelDependencia.BolRelacion = true;
											RelSectorDep.BolRelacion = true;
											break;
										}

									case "SubCCosto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblSubCCosto.StrIdSubCCosto  ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblSubCCosto.StrDescripcion";
											PSubCCosto.BolRelacion = true;
											break;
										}

									case "SubCCostoDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "SubCCostoD.StrIdSubCCosto ";
											PGrupoReporte.ACampos[j].StrCampoD = "SubCCostoD.StrDescripcion ";
											RelSubCCostoDet.BolRelacion = true;
											break;
										}

									case "Sucursal":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblSucursales.StrIdSucursal ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblSucursales.StrDescripcion ";
											RelSucursal.BolRelacion = true;
											break;
										}

									case "SucursalDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "SucursalD.StrIdSucursal ";
											PGrupoReporte.ACampos[j].StrCampoD = "SucursalD.StrDescripcion ";
											RelSucursalDet.BolRelacion = true;
											break;
										}

									case "Tarifa Iva":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblIvas.IntIdIva ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblIvas.StrDescripcion ";
											RelIva.BolRelacion = true;
											break;
										}

									case "Tercero":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre ";
											PGrupoReporte.ACampos[j].StrCampo1 = Forma.CboColumna5.Tag;
											PGrupoReporte.ACampos[j].StrCampo2 = Forma.CboColumna6.Tag;
											PGrupoReporte.ACampos[j].StrCampo3 = Forma.CboColumna7.Tag;
											PGrupoReporte.ACampos[j].StrCampo4 = Forma.CboColumna8.Tag;
											PGrupoReporte.ACampos[j].StrCampo5 = Forma.CboColumna9.Tag;
											RelTercero.BolRelacion = true;
											break;
										}

									case "TerceroD":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTerceros.StrIdTercero ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombre ";
											PGrupoReporte.ACampos[j].StrCampo1 = "TblTerceros.StrTelefono ";
											PGrupoReporte.ACampos[j].StrCampo2 = "TblTerceros.StrDireccion";
											RelTercero.BolRelacion = true;
											break;
										}

									case "TerceroAux":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTercerosAux.StrIdTercero ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTercerosAux.StrNombre ";
											RelTerceroAux.BolRelacion = true;
											break;
										}

									case "TerceroDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTercerosDet.StrIdTercero ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTercerosDet.StrNombre ";
											RelTerceroDet.BolRelacion = true;
											break;
										}

									case "Tipo":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTipos.StrIdTipo ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTipos.StrDescripcion ";
											RelTipo.BolRelacion = true;
											break;
										}

									case "TipoTercero":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTiposTercero.IntIdTipoTercero ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTiposTercero.StrDescripcion ";
											RelTipoTercero.BolRelacion = true;
											RelTercero.BolRelacion = true;
											break;
										}

									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTransacciones.IntIdTransaccion";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTransacciones.StrDescripcion";
											break;
										}

									case "Unidad":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblUnidades.StrIdUnidad";
											PGrupoReporte.ACampos[j].StrCampoD = "TblUnidades.StrDescripcion";
											RelUnidad.BolRelacion = true;
											break;
										}

									case "Usuario":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblUsuarios.StrIdUsuario";
											PGrupoReporte.ACampos[j].StrCampoD = "TblUsuarios.StrNombre";
											RelUsuario.BolRelacion = true;
											break;
										}

									case "Vendedor":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblVendedores.StrIdVendedor ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblVendedores.StrNombre ";
											RelVendedor.BolRelacion = true;
											break;
										}

									case "VendedorDet":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblVendedoresDet.StrIdVendedor ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblVendedoresDet.StrNombre ";
											RelVendedorDet.BolRelacion = true;
											break;
										}

									case "Zona":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblZonas.StrIdZona";
											PGrupoReporte.ACampos[j].StrCampoD = "TblZonas.StrDescripcion";
											RelCiudad.BolRelacion = true;
											RelZona.BolRelacion = true;
											break;
										}

									case "Imprimir":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.Impresiones";
											break;
										}

									case "Gestionado":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntGestion";
											break;
										}

									case "":
										{
											break;
										}

									case var case7 when case7 == Cl_VariablesGlobales.TerParametro1:
								{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTerParametro1.StrIdParametro ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTerParametro1.StrDescripcion ";
											RelTercero.BolRelacion = true;
											RelTerParametro1.BolRelacion = true;
											break;
										}

									case var case8 when case8 == Cl_VariablesGlobales.Serie:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDetalleDocumentos.StrSerie";
											PGrupoReporte.ACampos[j].StrCampoD = "TblDetalleDocumentos.StrDescripcion1";
											break;
										}

									case var case9 when case9 == Cl_VariablesGlobales.Serie1:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDetalleDocumentos.StrSerie1";
											PGrupoReporte.ACampos[j].StrCampoD = "";
											break;
										}

									case var case10 when case10 == Cl_VariablesGlobales.Serie2:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDetalleDocumentos.StrSerie2";
											PGrupoReporte.ACampos[j].StrCampoD = "";
											break;
										}

									case var case11 when case11 == Cl_VariablesGlobales.ProdParametro1:
								{
											PGrupoReporte.ACampos[j].StrCampoC = " TblProdParametro1.StrIdPParametro1 ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblProdParametro1.StrDescripcion ";
											RelProdParametro1.BolRelacion = true;
											break;
										}

									case var case12 when case12 == Cl_VariablesGlobales.ProdParametro2:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro2.StrIdPParametro";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro2.StrDescripcion";
											RelProdParametro2.BolRelacion = true;
											break;
										}

									case var case13 when case13 == Cl_VariablesGlobales.ProdParametro3:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro3.StrIdPParametro";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro3.StrDescripcion";
											RelProdParametro3.BolRelacion = true;
											break;
										}

									case var case14 when case14 == Cl_VariablesGlobales.ProdParametro4:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro4.StrIdPParametro";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro4.StrDescripcion";
											RelProdParametro4.BolRelacion = true;
											break;
										}

									case var case15 when case15 == Cl_VariablesGlobales.ProdParametro5:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro5.StrIdPParametro";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro5.StrDescripcion";
											RelProdParametro5.BolRelacion = true;
											break;
										}

									case var case16 when case16 == Cl_VariablesGlobales.ProdParametro6:
								{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProdParametro6.StrIdPParametro";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProdParametro6.StrDescripcion";
											RelProdParametro6.BolRelacion = true;
											break;
										}

									case "Talla":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblTallas.StrIdTalla";
											PGrupoReporte.ACampos[j].StrCampoD = "TblTallas.StrDescripcion";
											RelTalla.BolRelacion = true;
											break;
										}

									case "Color":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblColores.StrIdColor";
											PGrupoReporte.ACampos[j].StrCampoD = "TblColores.StrDescripcion";
											RelColor.BolRelacion = true;
											break;
										}

									default:
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntDocumento ";
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Consecutivos":
							{
								var switchExpr6 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr6)
								{
									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											if (Ptipo)
											{
												PTransaccionQ.BolRelacion = true;
											}
											else
											{
												RelTransaccion.BolRelacion = true;
											}

											break;
										}

									case "Documento":
										{
											if (Ptipo)
											{
												PGrupoReporte.ACampos[j].StrCampoC = " QryConsecutivos.IntDocumento ";
											}
											else
											{
												PGrupoReporte.ACampos[j].StrCampoC = " QryDocs.IntDocumento ";
												PGrupoReporte.ACampos[j].StrCampo1 = " QryDocs.DatFecha ";
											}

											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Comparativo":
							{
								break;
							}

						case "Comprobante Informe Diario":
						case "Comprobante Informe Diario-T":
							{
								var switchExpr7 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr7)
								{
									case "Caja":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntCaja ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.IntCaja ";
											break;
										}

									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.IntDocumento ";
											PGrupoReporte.ACampos[j].StrCampo1 = " TblDocumentos.DatFecha ";
											PGrupoReporte.ACampos[j].StrCampo2 = " TblDocumentos.DatVencimiento";
											PGrupoReporte.ACampos[j].StrCampo3 = " TblTerceros.StrNombre";
											RelTercero.BolRelacion = true;
											break;
										}

									case "Establecimiento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "";
											PGrupoReporte.ACampos[j].StrCampoD = "";
											break;
										}

									case "Grupo":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblGrupos.StrIdGrupo ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblGrupos.StrDescripcion ";
											RelGrupo.BolRelacion = true;
											RelProducto.BolRelacion = true;
											RelDetalledocumentos.BolRelacion = true;
											break;
										}

									case "Linea":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblLineas.StrIdLinea ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblLineas.StrDescripcion ";
											RelLinea.BolRelacion = true;
											RelProducto.BolRelacion = true;
											RelDetalledocumentos.BolRelacion = true;
											break;
										}

									case "Producto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
											RelProducto.BolRelacion = true;
											break;
										}

									case "Tarifa Iva":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblIvas.IntIdIva ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblIvas.StrDescripcion ";
											RelIva.BolRelacion = true;
											break;
										}

									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											PGrupoReporte.ACampos[j].StrCampo1 = " TblTransacciones.StrResolucion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "Tipo":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTipos.StrIdTipo ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTipos.StrDescripcion ";
											PTipoPr.BolRelacion = true;
											RelProducto.BolRelacion = true;
											RelDetalledocumentos.BolRelacion = true;
											break;
										}

									case "Usuario":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblUsuarios.StrIdUsuario";
											PGrupoReporte.ACampos[j].StrCampoD = "TblUsuarios.StrNombre";
											RelUsuario.BolRelacion = true;
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntDocumento ";
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Cuadre":
							{
								var switchExpr8 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr8)
								{
									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " QryDocumentos.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " QryDocumentos.IntDocumento ";
											PGrupoReporte.ACampos[j].StrCampo1 = " QryDocumentos.DatFecha ";
											PGrupoReporte.ACampos[j].StrCampo2 = " TblTerceros.StrIdTercero ";
											PGrupoReporte.ACampos[j].StrCampo3 = " TblTerceros.StrNombre ";
											RelTercero.BolRelacion = true;
											break;
										}

									case "Caja":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " QryDocumentos.IntCaja";
											PGrupoReporte.ACampos[j].StrCampoD = " QryDocumentos.IntCaja";
											break;
										}

									case "Usuario":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblUsuarios.StrIdUsuario ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblUsuarios.StrNombre ";
											PUsuario.BolRelacion = true;
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Documentos-Pago":
							{
								var switchExpr9 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr9)
								{
									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " QryDocumentosPago.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " QryDocumentosPago.IntDocumento ";
											PGrupoReporte.ACampos[j].StrCampo1 = " QryDocumentosPago.DatFecha ";
											break;
										}

									case "FormaPago":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblFormasDePago.IntIdFormaPago ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblFormasDePago.StrDescripcion ";
											PFormaPago.BolRelacion = true;
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Documentos-Detalle":
							{
								var switchExpr10 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr10)
								{
									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " QryDocumentosDetalle.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " QryDocumentosDetalle.IntDocumento ";
											break;
										}
									// .StrCampo1 = " QryDocumentosPago.DatFecha "
									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Cierre Diario":
							{
								var switchExpr11 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr11)
								{
									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblDocumentos.IntDocumento ";
											PGrupoReporte.ACampos[j].StrCampo1 = " TblTerceros.StrIdTercero ";
											RelTercero.BolRelacion = true;
											break;
										}

									case "Producto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblProductos.StrIdProducto ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblProductos.StrDescripcion ";
											PGrupoReporte.ACampos[j].StrCampoO = "TblProductos.StrOrden ";
											break;
										}

									case "Caja":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblEstacionesPos.StrIdestacion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblEstacionesPos.StrDescripcion ";
											RelEstacion.BolRelacion = true;
											break;
										}

									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "FormaPago":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblFormasDePago.IntIdFormaPago ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblFormasDePago.StrDescripcion ";
											PFormaPago.BolRelacion = true;
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								RelTransaccion.BolRelacion = true;
								break;
							}

						case "Documentos Activos":
							{
								var switchExpr12 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr12)
								{
									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " QryDocumentos.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " QryDocumentos.IntDocumento ";
											break;
										}

									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Admon Turno":
							{
								var switchExpr13 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr13)
								{
									case "Producto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblProductos.StrIdProducto ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblProductos.StrDescripcion ";
											RelProducto.BolRelacion = true;
											break;
										}

									case "Caja":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblCajas.StrIdCaja ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblCajas.StrDescripcion ";
											RelCaja.BolRelacion = true;
											break;
										}

									case "Turno":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTurnos.IntIdTurno ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTurnos.StrDescripcion ";
											RelTurno.BolRelacion = true;
											break;
										}

									case "Vendedor":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblVendedores.StrIdVendedor ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblVendedores.StrNombre ";
											RelVendedor.BolRelacion = true;
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								break;
							}

						case "Puntos Colombia":
							{
								var switchExpr14 = PGrupoReporte.AGrupoRep[j].Campo;
								switch (switchExpr14)
								{
									case "CCosto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblCCosto.StrIdCCosto ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblCCosto.StrDescripcion ";
											RelCcosto.BolRelacion = true;
											break;
										}

									case "Ciudad":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblCiudades.StrIdCiudad ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblCiudades.StrDescripcion ";
											RelTercero.BolRelacion = true;
											RelCiudad.BolRelacion = true;
											break;
										}

									case "Documento":
										{
											PGrupoReporte.ACampos[j].StrCampoC = "TblDocumentos.IntTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = "TblDocumentos.IntDocumento";
											PGrupoReporte.ACampos[j].StrCampo1 = "TblTransaccionesPuntosColombia.DatFechaHora";
											PGrupoReporte.ACampos[j].StrCampo2 = "TblDocumentos.IntDocRef";
											PGrupoReporte.ACampos[j].StrCampo4 = " TblTerceros.StrNombre";
											RelTercero.BolRelacion = true;
											break;
										}

									case "SubCCosto":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblSubCCosto.StrIdSubCCosto ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblSubCCosto.StrDescripcion ";
											PSubCCosto.BolRelacion = true;
											break;
										}

									case "Tercero":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTerceros.StrIdTercero ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTerceros.StrNombre ";
											if (Forma.ChkFiltro3.Checked)
											{
												PGrupoReporte.ACampos[j].StrCampoD = "TblTerceros.StrNombreComercial" + System.Environment.NewLine;
											}

											RelTercero.BolRelacion = true;
											break;
										}

									case "Transaccion":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblTransacciones.IntIdTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " TblTransacciones.StrDescripcion ";
											RelTransaccion.BolRelacion = true;
											break;
										}

									case "Estatus":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " tbltransaccionespuntoscolombia.IntExitoso ";
											PGrupoReporte.ACampos[j].StrCampoD = " case when tbltransaccionespuntoscolombia.IntExitoso =1 then  'Exitoso' else 'Fallido' end ";
											break;
										}

									case "Tipo de Proceso":
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion ";
											PGrupoReporte.ACampos[j].StrCampoD = " case when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 2 then  'Redención' when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 3 then  'Acumulación' when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 4 then  'Anulación' end ";
											break;
										}

									case "":
										{
											break;
										}

									default:
										{
											PGrupoReporte.ACampos[j].StrCampoC = " TblDocumentos.IntDocumento ";
											Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
											break;
										}
								}

								RelTransaccion.BolRelacion = true;
								break;
							}
							*/
								default:
									{
										//JAFM Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep[j].Campo);
										break;
									}
							}

						}

						PGrupoReporte.ValidaCamposSel(j);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}







		public struct CamposInf
		{
			public int Izquierda;
			public int Ancho;
		}




		public void LlenarCombo(NivelReporte Pnivel)
		{
			try
			{
				//Pnivel.Combo.TxtClave.Text = (Pnivel.Combo.TxtClave.Text=="")? "*": Pnivel.Combo.TxtClave.Text;
				//Pnivel.Combo.CboDatos.Visible = true;
				Pnivel.Combo.Tabla = "";
				Pnivel.Combo.LblNombre.Text = "";
				//JAFM Pnivel.CboOrdenC.Properties.Items.Clear();
				//JAFM Pnivel.CboOrdenC.Properties.Items.Add("Codigo");
				//JAFM Pnivel.CboOrdenC.Properties.Items.Add("Descripcion");
				var switchExpr = nombre_informe;
				switch (switchExpr)
				{
					case "Documentos":
					case "DocumentosT":
					case "Horas":
						{
							//JAFM Pnivel.CboOrdenC.Properties.Items.Add("Total");
							var switchExpr1 = Pnivel.CboNivel.Text;
							switch (switchExpr1)
							{
								case "Año":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(year,TblDocumentos.DatFecha)";

										break;
									}

								case "Mes":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(month,TblDocumentos.DatFecha)";

										break;
									}

								case "Dia":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(Day,TblDocumentos.DatFecha)";

										break;
									}

								case "DiaSem":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(weekday,TblDocumentos.DatFecha)";

										break;
									}

								case "Bodega":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodega";
										break;
									}

								case "BodegaAux":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodegaDes";
										break;
									}

								case "Caja":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja";

										break;
									}

								case "Cartera":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCartera";

										break;
									}

								case "CCosto":
									{
										Pnivel.Combo.Tabla = "TblCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto";
										break;
									}

								case "Ciudad":
									{
										Pnivel.Combo.Tabla = "TblCiudades";
										Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad";
										break;
									}

								case "Clase":
									{
										Pnivel.Combo.Tabla = "TblClases";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrClase";
										break;
									}

								case "Dependencia":
									{
										Pnivel.Combo.Tabla = "TblDependencias";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado";
										break;
									}

								case "Documento":
									{
										//JAFM Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3");
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";

										break;
									}

								case "DocRef":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef";

										break;
									}

								case "Fecha":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.DatFecha";

										break;
									}

								case "FormaPago":
									{
										Pnivel.Combo.Tabla = "TblFormasDePago";
										Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago";
										break;
									}

								case "Gestionado":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion";

										break;
									}

								case "Imprimir":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.Impresiones";

										break;
									}

								case "Inmueble":
									{
										Pnivel.Combo.Tabla = "TblLocales";
										Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal";
										break;
									}

								case "Pedido":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntPedido";

										break;
									}

								case "Regimen":
									{
										Pnivel.Combo.Tabla = "TblRegimenTrib";
										Pnivel.Combo.LblNombre.Text = "TblRegimenTrib.IntIdRegimen";
										break;
									}

								case "Referencia":
									{
										Pnivel.Combo.Tabla = "TblReferencias";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia";
										break;
									}

								case "Referencia1":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia1";

										break;
									}

								case "Referencia2":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia2";

										break;
									}

								case "Referencia3":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrReferencia3";

										break;
									}

								case "Sector":
									{
										Pnivel.Combo.Tabla = "TblSectores";
										Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector";
										break;
									}

								case "SectorDep":
									{
										Pnivel.Combo.Tabla = "TblSectores";
										Pnivel.Combo.LblNombre.Text = "TblSectoresDep.StrIdSector";
										break;
									}

								case "SubCCosto":
									{
										Pnivel.Combo.Tabla = "TblSubCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto";
										break;
									}

								case "Sucursal":
									{
										Pnivel.Combo.Tabla = "TblSucursales";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal";
										break;
									}

								case "Supervisor":
									{
										Pnivel.Combo.Tabla = "TblVendedores";
										Pnivel.Combo.LblNombre.Text = "TblSupervisores.StrIDVendedor";
										break;
									}

								case "Tercero":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
										break;
									}

								case "TerceroAux":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero";
										break;
									}

								case "TipoEvento":
									{
										Pnivel.Combo.Tabla = "TblTiposEvento";
										Pnivel.Combo.LblNombre.Text = "TblTiposEvento.StrIdTipo";
										break;
									}

								case "TipoTercero":
									{
										Pnivel.Combo.Tabla = "TblTiposTercero";
										Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero";
										break;
									}

								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
										break;
									}

								case "Usuario":
									{
										Pnivel.Combo.Tabla = "TblUsuarios";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrUsuarioGra";
										break;
									}
								// Case "Vendedor"
								// Pnivel.Combo.Tabla = "TblVendedores"
								// Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrDVendedor"
								case "Vendedor":
									{
										Pnivel.Combo.Tabla = "TblVendedores";
										Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
										break;
									}

								case "Zona":
									{
										Pnivel.Combo.Tabla = "TblZonas";
										Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona";
										break;
									}
								/*JAFM
							case var @case when @case == Cl_VariablesGlobales.DocParametro1:
						{
									Pnivel.Combo.Tabla = "TblDocParametro1";
									Pnivel.Combo.LblNombre.Text = "TblDocParametro1.StrIdCodigo";
									break;
								}

							case var case1 when case1 == Cl_VariablesGlobales.TerParametro1:
						{
									Pnivel.Combo.Tabla = "TblTerParametro1";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro";
									break;
								}

							case var case2 when case2 == Cl_VariablesGlobales.TerParametro2:
						{
									Pnivel.Combo.Tabla = "TblTerParametro2";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro";
									break;
								}

							case var case3 when case3 == Cl_VariablesGlobales.TerParametro3:
						{
									Pnivel.Combo.Tabla = "TblTerParametro3";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro3.StrIdParametro";
									break;
								}

							case var case4 when case4 == Cl_VariablesGlobales.TerParametro4:
						{
									Pnivel.Combo.Tabla = "TblTerParametro4";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro4.StrIdParametro";
									break;
								}

							case var case5 when case5 == Cl_VariablesGlobales.TerParametro5:
						{
									Pnivel.Combo.Tabla = "TblTerParametro5";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro5.StrIdParametro";
									break;
								}
								*/
								case "":
									{
										break;
									}

								default:
									{
										//JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Detalle":
					case "DetalleT":
						{
							var switchExpr2 = Pnivel.CboNivel.Text;
							switch (switchExpr2)
							{
								case "Año":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(year,TblDocumentos.DatFecha)";

										break;
									}

								case "Mes":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(month,TblDocumentos.DatFecha)";

										break;
									}

								case "Dia":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(Day,TblDocumentos.DatFecha)";

										break;
									}

								case "DiaSem":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "DatePart(weekday,TblDocumentos.DatFecha)";

										break;
									}

								case "Barrio":
									{
										Pnivel.Combo.Tabla = "TblBarrios";
										Pnivel.Combo.LblNombre.Text = "TblBarrios.StrIdBarrio";
										break;
									}

								case "Caja":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja";

										break;
									}

								case "Bodega":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntBodega";
										break;
									}

								case "BodegaDet":
									{
										Pnivel.Combo.Tabla = "TblBodegas";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntBodega";
										break;
									}

								case "CCosto":
									{
										Pnivel.Combo.Tabla = "TblCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto";
										break;
									}

								case "CcostoDet":
									{
										Pnivel.Combo.Tabla = "TblCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrCCosto";
										break;
									}

								case "Ciudad":
									{
										Pnivel.Combo.Tabla = "TblCiudades";
										Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad";
										break;
									}

								case "CiudadDepDet":
									{
										Pnivel.Combo.Tabla = "TblCiudades";
										Pnivel.Combo.LblNombre.Text = "TblCiudadesDepDet.StrIdCiudad";
										break;
									}

								case "Clase":
									{
										Pnivel.Combo.Tabla = "TblClases";
										Pnivel.Combo.LblNombre.Text = "TblClases.StridClase";
										break;
									}

								case "DocRef":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocRef";

										break;
									}

								case "DocRefD":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntDocRefD";

										break;
									}

								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";

										break;
									}

								case "Dependencia":
									{
										Pnivel.Combo.Tabla = "TblDependencias";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntVinculado";
										break;
									}

								case "DependenciaDet":
									{
										Pnivel.Combo.Tabla = "TblDependencias";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrVinculado";
										break;
									}

								case "Detalle":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.IntId";
										Pnivel.Combo.TxtClave.Text = "*";
										// Pnivel.Combo.TxtClave.Enabled = False


										break;
									}

								case "Fecha1":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.DatFecha1";

										break;
									}

								case "Grupo":
									{
										Pnivel.Combo.Tabla = "TblGrupos";
										Pnivel.Combo.LblNombre.Text = "TblGrupos.StridGrupo";
										break;
									}

								case "Inmueble":
									{
										Pnivel.Combo.Tabla = "TblLocales";
										Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal";
										break;
									}

								case "Linea":
									{
										Pnivel.Combo.Tabla = "TblLineas";
										Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
										break;
									}
								/*JAFM
							case var case6 when case6 == Cl_VariablesGlobales.DesLote: // Lote
						{
									Pnivel.Combo.Tabla = "";
									Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrLote";

									break;
								}*/

								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										//JAFM //JAFM Pnivel.CboOrdenC.Properties.Items.Add("Orden");
										break;
									}

								case "ProductoP":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductosP.StrIdProducto";
										break;
									}

								case "Pedido":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntPedido";

										break;
									}

								case "Proveedor":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblProveedores.StrIdTercero";
										break;
									}

								case "Referencia":
									{
										Pnivel.Combo.Tabla = "TblReferencias";
										Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia";
										break;
									}

								case "Sector":
									{
										Pnivel.Combo.Tabla = "TblSectores";
										Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector";
										break;
									}

								case "SectorDep":
									{
										Pnivel.Combo.Tabla = "TblSectores";
										Pnivel.Combo.LblNombre.Text = "TblSectoresDep.StrIdSector";
										break;
									}

								case "Serie":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSerie";

										break;
									}

								case "Sucursal":
									{
										Pnivel.Combo.Tabla = "TblSucursales";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSucursal";
										break;
									}

								case "SucursalDet":
									{
										Pnivel.Combo.Tabla = "TblSucursales";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSucursal";
										break;
									}

								case "SubCCosto":
									{
										Pnivel.Combo.Tabla = "TblSubCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto";
										break;
									}

								case "SubCCostoDet":
									{
										Pnivel.Combo.Tabla = "TblSubCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSubCCosto";
										break;
									}

								case "Tarifa Iva":
									{
										Pnivel.Combo.Tabla = "TblIvas";
										Pnivel.Combo.LblNombre.Text = "TblProductos.IntIva";
										break;
									}

								case "Tercero":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
										break;
									}

								case "TerceroAux":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTercerosAux.StrIdTercero";
										break;
									}

								case "TerceroDet":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTercerosDet.StrIdTercero";
										break;
									}

								case "Tipo":
									{
										Pnivel.Combo.Tabla = "TblTipos";
										Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo";
										break;
									}

								case "TipoTercero":
									{
										Pnivel.Combo.Tabla = "TblTiposTercero";
										Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero";
										break;
									}

								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
										break;
									}

								case "Unidad":
									{
										Pnivel.Combo.Tabla = "TblUnidades";
										Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrUnidad";
										break;
									}

								case "Usuario":
									{
										Pnivel.Combo.Tabla = "TblUsuarios";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrUsuarioGra";
										break;
									}

								case "Vendedor":
									{
										Pnivel.Combo.Tabla = "TblVendedores";
										Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
										break;
									}

								case "VendedorDet":
									{
										Pnivel.Combo.Tabla = "TblVendedores";
										Pnivel.Combo.LblNombre.Text = "TblVendedoresDet.StrIdVendedor";
										break;
									}

								case "Zona":
									{
										Pnivel.Combo.Tabla = "TblZonas";
										Pnivel.Combo.LblNombre.Text = "TblZonas.StrIdZona";
										break;
									}
								/* JAFM
							case var case7 when case7 == Cl_VariablesGlobales.TerParametro1:
						{
									Pnivel.Combo.Tabla = "TblTerParametro1";
									Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro";
									break;
								}

							case var case8 when case8 == Cl_VariablesGlobales.ProdParametro2:
						{
									Pnivel.Combo.Tabla = "TblProdParametro2";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro2.StrIDPParametro";
									break;
								}

							case var case9 when case9 == Cl_VariablesGlobales.ProdParametro3:
						{
									Pnivel.Combo.Tabla = "TblProdParametro3";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro3.StrIDPParametro";
									break;
								}

							case var case10 when case10 == Cl_VariablesGlobales.ProdParametro4:
						{
									Pnivel.Combo.Tabla = "TblProdParametro4";
									Pnivel.Combo.LblNombre.Text = "TblProdParametro4.StrIDPParametro";
									break;
								}

						case var case11 when case11 == Cl_VariablesGlobales.ProdParametro5:
					{
								Pnivel.Combo.Tabla = "TblProdParametro5";
								Pnivel.Combo.LblNombre.Text = "TblProdParametro5.StrIDPParametro";
								break;
							}

						case var case12 when case12 == Cl_VariablesGlobales.ProdParametro6:
					{
								Pnivel.Combo.Tabla = "TblProdParametro6";
								Pnivel.Combo.LblNombre.Text = "TblProdParametro6.StrIDPParametro";
								break;
							}

						case var case13 when case13 == Cl_VariablesGlobales.Serie1:
					{
								Pnivel.Combo.Tabla = "";
								Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSerie1";

								break;
							}
							*/
								case "Imprimir":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.Impresiones";

										break;
									}

								case "Gestionado":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntGestion";

										break;
									}

								case "TerceroD":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.StridTercero";
										break;
									}

								case "":
									{
										break;
									}
								/*JAFM
																case var case14 when case14 == Cl_VariablesGlobales.Serie2:
															{
																		Pnivel.Combo.Tabla = "";
																		Pnivel.Combo.LblNombre.Text = "TblDetalleDocumentos.StrSerie2";

																		break;
																	}

																case var case15 when case15 == Cl_VariablesGlobales.ProdParametro1:
															{
																		Pnivel.Combo.Tabla = "TblProdParametro1";
																		Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrIDPParametro1";
																		break;
																	}
																	*/
								case "Talla":
									{
										Pnivel.Combo.Tabla = "TblTallas";
										Pnivel.Combo.LblNombre.Text = "TblTallas.StrIdTalla";
										break;
									}

								case "Color":
									{
										Pnivel.Combo.Tabla = "TblColores";
										Pnivel.Combo.LblNombre.Text = "TblColores.StrIdColor";
										break;
									}

								default:
									{
										//JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Consecutivos":
						{
							var switchExpr3 = Pnivel.CboNivel.Text;
							switch (switchExpr3)
							{
								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										// Pnivel.Combo.LblNombre.Text = "QryDocs.IntTransaccion"
										Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion";
										break;
									}

								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										// Pnivel.Combo.LblNombre.Text = "QryDocs.IntDocumento"
										Pnivel.Combo.LblNombre.Text = "IntDocumento";

										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Comparativo":
						{
							break;
						}

					case "Comprobante Informe Diario":
					case "Comprobante Informe Diario-T":
						{
							var switchExpr4 = Pnivel.CboNivel.Text;
							switch (switchExpr4)
							{
								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
										break;
									}

								case "Tarifa Iva":
									{
										Pnivel.Combo.Tabla = "TblIvas";
										Pnivel.Combo.LblNombre.Text = "TblIvas.IntIdIva";
										break;
									}

								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";

										break;
									}

								case "Establecimiento":
									{
										Pnivel.Combo.Tabla = "TblEstablecimientos";
										Pnivel.Combo.LblNombre.Text = "TblEstablecimientos.StrIdEstablecimiento";
										break;
									}

								case "Caja":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja";

										break;
									}

								case "Linea":
									{
										Pnivel.Combo.Tabla = "TblLineas";
										Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea";
										break;
									}

								case "Grupo":
									{
										Pnivel.Combo.Tabla = "TblGrupos";
										Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo";
										break;
									}

								case "Tipo":
									{
										Pnivel.Combo.Tabla = "TblTipos";
										Pnivel.Combo.LblNombre.Text = "TblTipos.StrIdTipo";
										break;
									}

								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										break;
									}

								case "Usuario":
									{
										Pnivel.Combo.Tabla = "TblUsuarios";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrUsuarioGra";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Cuadre":
						{
							var switchExpr5 = Pnivel.CboNivel.Text;
							switch (switchExpr5)
							{
								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntTransaccion";
										break;
									}

								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntDocumento";

										break;
									}

								case "Caja":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntCaja";
										break;
									}

								case "Usuario":
									{
										Pnivel.Combo.Tabla = "TblUsuarios";
										Pnivel.Combo.LblNombre.Text = "QryDocumentos.StrUsuario";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Documentos-Pago":
						{
							var switchExpr6 = Pnivel.CboNivel.Text;
							switch (switchExpr6)
							{
								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "QryDocumentosPago.IntTransaccion";
										break;
									}

								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "QryDocumentosPago.IntDocumento";
										break;
									}

								case "FormaPago":
									{
										Pnivel.Combo.Tabla = "TblFormasDePago";
										Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Documentos-Detalle":
						{
							var switchExpr7 = Pnivel.CboNivel.Text;
							switch (switchExpr7)
							{
								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "QryDocumentosDetalle.IntTransaccion";
										break;
									}

								case "Documento":
									{
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "QryDocumentosDetalle.IntDocumento";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Cierre Diario":
						{
							var switchExpr8 = Pnivel.CboNivel.Text;
							switch (switchExpr8)
							{
								case "Caja":
									{
										Pnivel.Combo.Tabla = "TblEstacionesPos";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntCaja";
										break;
									}

								case "Documento":
									{
										//JAFM //JAFM Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3");
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";
										break;
									}

								case "FormaPago":
									{
										Pnivel.Combo.Tabla = "TblFormasDePago";
										Pnivel.Combo.LblNombre.Text = "TblFormasDePago.IntIdFormaPago";
										break;
									}

								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Documentos Activos":
						{
							var switchExpr9 = Pnivel.CboNivel.Text;
							switch (switchExpr9)
							{
								case "Documento":
									{
										//JAFM //JAFM Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3");
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntDocumento";
										break;
									}

								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "QryDocumentos.IntTransaccion";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Admon Turno":
						{
							var switchExpr10 = Pnivel.CboNivel.Text;
							switch (switchExpr10)
							{
								case "Caja":
									{
										Pnivel.Combo.Tabla = "TblCajas";
										Pnivel.Combo.LblNombre.Text = "TblCajas.StrIdCaja";
										break;
									}

								case "Producto":
									{
										Pnivel.Combo.Tabla = "TblProductos";
										Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto";
										break;
									}

								case "Turno":
									{
										Pnivel.Combo.Tabla = "TblTurnos";
										Pnivel.Combo.LblNombre.Text = "TblTurnos.IntIdTurno";
										break;
									}

								case "Vendedor":
									{
										Pnivel.Combo.Tabla = "TblVendedores";
										Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					case "Puntos Colombia":
						{
							// //JAFM Pnivel.CboOrdenC.Properties.Items.Add("Total")

							var switchExpr11 = Pnivel.CboNivel.Text;
							switch (switchExpr11)
							{
								case "CCosto":
									{
										Pnivel.Combo.Tabla = "TblCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrCCosto";
										break;
									}

								case "Ciudad":
									{
										Pnivel.Combo.Tabla = "TblCiudades";
										Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad";
										break;
									}

								case "Documento":
									{
										//JAFM //JAFM Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3");
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntDocumento";
										//JAFM 
										break;
									}

								case "SubCCosto":
									{
										Pnivel.Combo.Tabla = "TblSubCCosto";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.StrSubCCosto";
										break;
									}

								case "Tercero":
									{
										Pnivel.Combo.Tabla = "TblTerceros";
										Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero";
										break;
									}

								case "Transaccion":
									{
										Pnivel.Combo.Tabla = "TblTransacciones";
										Pnivel.Combo.LblNombre.Text = "TblDocumentos.IntTransaccion";
										break;
									}

								case "Estatus":
									{
										// //JAFM Pnivel.CboOrdenC.Properties.Items.Add("Descripcion3")
										Pnivel.Combo.Tabla = "";
										Pnivel.Combo.LblNombre.Text = "tbltransaccionespuntoscolombia.IntExitoso";
										break;
									}

								case "Tipo de Proceso":
									{
										Pnivel.Combo.Tabla = "TblTipoProcesoPuntosColombia";
										Pnivel.Combo.LblNombre.Text = "TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion";
										break;
									}

								case "":
									{
										break;
									}

								default:
									{
										//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
										break;
									}
							}

							break;
						}

					default:
						{
							//JAFM Informe.CboInforme.Text = Informe.CboInforme.Text;
							//JAFM //JAFM Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text);
							break;
						}
				}
			}
			catch (Exception ex)
			{
			}
		}




		//****************************************************

	}
}