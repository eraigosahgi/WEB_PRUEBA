using DevExpress.DataAccess.Sql;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;

namespace HGIWebApi
{
	public class Ctrl_IDocumentos
	{
		public DevExpress.XtraReports.UI.XtraReport Inf;
		Int32 PintAlto = 0;
		Int32 PintArr = 0;
		long IntExpresado = 1;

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


		public DevExpress.XtraReports.UI.XtraReport GenerarInforme(DevExpress.XtraReports.UI.XtraReport Inf, ModeloAutenticacion auth)
		{

			GruposReporte GrupoReporte = new GruposReporte();

			NivelReporte nivel1 = new NivelReporte();
			nivel1.CboNivel.Text = "Transaccion";
			nivel1.TxtAlto.EditValue = 30;
			nivel1.CboOrdenC.Text = "Codigo";
			nivel1.ChkAsc.Checked = false;
			nivel1.ChkMuestra.Checked = true;
			nivel1.PbolImprime = true;
			nivel1.ChkSp.Checked = false;
			nivel1.ChkRepite.Checked = false;
			nivel1.CboBorde.EditValue = 0;

			NivelReporte nivel2 = new NivelReporte();
			nivel2.CboNivel.Text = "Documento";
			nivel2.TxtAlto.EditValue = 15;
			nivel2.CboOrdenC.Text = "Codigo";
			nivel2.ChkAsc.Checked = false;
			nivel2.ChkMuestra.Checked = true;
			nivel2.PbolImprime = true;
			nivel2.ChkSp.Checked = false;
			nivel2.ChkRepite.Checked = false;
			nivel2.CboBorde.EditValue = 0;


			GrupoReporte.Nivel1 = nivel1;
			GrupoReporte.Nivel2 = nivel2;
			GrupoReporte.VUltimo = 2;


			//string sql = "";
			//byte UltSecc = 0;
			//string PstrCaracteristicas = "";
			//var cmd = new Cl_EjecutarSQL(1);
			string Fuente = "Arial";//JAFMCl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre");
			float Tamano = 8;//JAFMCl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano");
							 // Forma.GrupoReporte.GetParametros();
			try
			{
				//JAFM PstrCaracteristicas = "Periodo " + Cl_VariablesGlobales.PeriodoActual + " de " + Cl_VariablesGlobales.AgnoActual;                
				//var switchExpr = Forma.Informe.CboInforme.Text;
				//switch (switchExpr)
				//{
				//    case "Documentos":
				//        {
				ImprimirDocumentos(ref Inf, GrupoReporte, Fuente, Tamano, auth);
				//    break;
				//}

				//case "Detalle":
				//    {
				//        ImprimirDetalle[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "DetalleT":
				//    {
				//        ImprimirDetalleT[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Comparativo":
				//    {
				//        ImprimirComparativo[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Consecutivos":
				//    {
				//        ImprimirConsecutivos[Forma.GrupoReporte, Fuente, Tamano, Forma.ChkFiltro1.Checked];
				//        break;
				//    }

				//case "Comprobante Informe Diario-T":
				//    {
				//        ImprimirComprobanteDiarioT[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Comprobante Informe Diario":
				//    {
				//        ImprimirComprobanteDiario[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "DocumentosT":
				//    {
				//        ImprimirDocumentosT[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Cuadre":
				//    {
				//        ImprimirCuadre[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Documentos-Pago":
				//    {
				//        ImprimirDocumentosPago[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Documentos-Detalle":
				//    {
				//        ImprimirDocumentosDetalle[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Horas":
				//    {
				//        ImprimirHoras[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Cierre Diario":
				//    {
				//        ImprimirCierreDiario[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Documentos Activos":
				//    {
				//        ImprimirDocActivados[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Admon Turno":
				//    {
				//        ImprimirAdmonTurnos[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//case "Puntos Colombia":
				//    {
				//        ImprimirDocumentosPuntosColombia[Forma.GrupoReporte, Fuente, Tamano];
				//        break;
				//    }

				//default:
				//    {
				//        Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text);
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


		private void ImprimirDocumentos(ref DevExpress.XtraReports.UI.XtraReport Inf, GruposReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{
			Cl_Informes Informe = new Cl_Informes(Inf,auth);
			string PstrInforme;
			string PstrCaracteristicas = "";
			//JAFM var Informe = new Cl_Informes(Forma);
			string StrSql="";
			//JAFM Forma.GrupoReporte.ValidaGrupos();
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
			Informe.SetAnchoCampo(ref VCampos, 12, 50);
			Informe.SetAnchoCampo(ref VCampos, 13, 50);
			Informe.SetAnchoCampo(ref VCampos, 14, 55);

			/*JAFM
            if (Forma.ChkFiltro2A.Checked)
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




			StrSql = SqlDocumentos(PGrupoReporte);
			PstrInforme = "Documentos";//Forma.Informe.Titulo.Text;
									   /*JAFM
									   var switchExpr = Forma.Intervalo.OptIntervalo.SelectedIndex;            
									   switch (switchExpr)
									   {
										   case 0:
											   {
												   PstrCaracteristicas = "Periodo " + Cl_VariablesGlobales.PeriodoActual + " de " + Cl_VariablesGlobales.AgnoActual;
												   break;
											   }

										   case 1:
											   {
												   PstrCaracteristicas = "Entre " + Forma.Intervalo.FechaI.EditValue + " y " + Forma.Intervalo.FechaF.EditValue;
												   break;
											   }

										   case 2:
											   {
												   PstrCaracteristicas = "Fecha " + Forma.Intervalo.FechaI.EditValue;
												   break;
											   }
									   }

									   if (IntExpresado > 1)
									   {
										   PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + Forma.ExpresadoEn.Text;
									   }
									   */
			PstrCaracteristicas = "Periodo " + Cl_VariablesGlobales.PeriodoActual + " de " + Cl_VariablesGlobales.AgnoActual; //JAFM
			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			//JAFM Informe.CrearInforme(StrSql, PstrInforme);
			CrearInforme(ref Inf, "", "DOCUMENTOS",auth); //JAFM


			/*
            if (Len(Forma.CboColumna7.Text) > 0)
            {
                Informe.Horizontal(true);
            }

            if (Len(Forma.CboColumna8.Text) > 0)
            {
                Informe.Horizontal(true);
            }

            if (Len(Forma.CboColumna9.Text) > 0)
            {
                Informe.Horizontal(true);
            }
            */
			Array.Resize(ref Informe.ACampos, 0);

			PintAlto = 15;
			PintArr = 82;
			//if (PGrupoReporte.MuestraDetalle("Documento")) JAFM
			//{                
			Informe.LlenarArr(VCampos[11], "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[12], "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[13], "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			//JAFM Informe.LlenarArr(VCampos[14], Forma.CboColumna1.Text, "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[14], "Doc Ref", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);//JAFM
			Informe.LlenarArr(VCampos[15], "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[16], "", "Espacio2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			//}JAFM
			//else
			//{
			//    Informe.LlenarArr(VCampos[21], "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			//    Informe.LlenarArr(VCampos[22], "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			//}

			//JAFM DESDE LA COLUMNA 2 HASTA LA 6   Informe.LlenarArr(VCampos[1], Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[1], "Valor", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "Dsto", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "Sub Total", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "Iva", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "Total", "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);

			/*JAFM
            if (Len(Forma.CboColumna7.Text) > 0)
            {
                Informe.LlenarArr(VCampos[6], Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            }

            if (Len(Forma.CboColumna8.Text) > 0)
            {
                Informe.LlenarArr(VCampos[7], Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            }

            if (Len(Forma.CboColumna9.Text) > 0)
            {
                Informe.LlenarArr(VCampos[8], Forma.CboColumna9.Text, "Col9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            }
            */

			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
			Informe.StrScript += "Private Valor As Double = 0" + System.Environment.NewLine;


			byte i;
			int j;
			var loopTo = PGrupoReporte.VUltimo;
			for (j = 1; j <= loopTo; j++)
			{
				i = Convert.ToByte(PGrupoReporte.VUltimo - j + 1);
				LlenarCamposGrupoDocumentos(ref Inf, Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos);
			}

			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;
			Informe.LlenarArr(VCampos[22], "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			//JAFM DESDE LA 2 HASTA 6 Informe.LlenarArr(VCampos[1], Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[1], "Valor", "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[2], "Dsto", "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[3], "Sub Total", "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[4], "Iva", "Col5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[5], "Total", "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			/*JAFM
            if (Len(Forma.CboColumna7.Text) > 0)
            {
                Informe.LlenarArr(VCampos[6], Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
            }

            if (Len(Forma.CboColumna8.Text) > 0)
            {
                Informe.LlenarArr(VCampos[7], Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
            }

            if (Len(Forma.CboColumna9.Text) > 0)
            {
                Informe.LlenarArr(VCampos[8], Forma.CboColumna9.Text, "Col9", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
            }
            */

			Informe.CrearTotal( "Total", 5, Informe.ACampos);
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
			//JAFM Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo);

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
						var switchExpr = "Doc Ref";//JAFM Forma.CboColumna1.Text;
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


		
		public string SqlDocumentos(GruposReporte PGruponivel)
		{			
			string Strsql;
			string StrCondicion;
			/*
			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel);
			

			StrCondicion = " Where TblDocumentos.IntEmpresa = " + Cl_VariablesGlobales.EmpresaActual + System.Environment.NewLine;
			var switchExpr = Forma.Intervalo.OptIntervalo.SelectedIndex;
			switch (switchExpr)
			{
				case 0:
					{
						StrCondicion += " And TblDocumentos.IntAno = " + Cl_VariablesGlobales.AgnoActual + System.Environment.NewLine;
						StrCondicion += " And TblDocumentos.IntPeriodo = " + Cl_VariablesGlobales.PeriodoActual + System.Environment.NewLine;
						break;
					}

				case 1:
				case 2:
					{
						StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" + Forma.Intervalo.FechaI.Text + "' AND '" + Forma.Intervalo.FechaF.Text + "'" + System.Environment.NewLine;
						break;
					}
			}

			StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " + System.Environment.NewLine;
			if (Forma.ChkFiltro1.Checked)
			{
				StrCondicion += " And TblDocumentos.IntEstado = 2" + System.Environment.NewLine;
			}

			if (Forma.Permisos.Gestion.Tag == false)
			{
				if (Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") == 1)
				{
					StrCondicion += "And TblDocumentos.StrDVendedor = '" + Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") + "'" + System.Environment.NewLine;
				}
			}

			StrCondicion += Forma.GrupoReporte.GetCondicion + System.Environment.NewLine;
			RelTransaccion.BolRelacion = true;
			RelTercero.BolRelacion = true;
			*/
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
			//JAFM Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) + System.Environment.NewLine;
			Strsql += "FROM TblDocumentos " + System.Environment.NewLine;
			Strsql += "lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion  And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento ";
			//JAFM Strsql += EvaluarRelaciones() + System.Environment.NewLine;
			//JAFM Strsql += StrCondicion + System.Environment.NewLine;
			Strsql += "GROUP BY TblDocumentos.IntEmpresa" + System.Environment.NewLine;
			//JAFM Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) + System.Environment.NewLine;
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


		public void CrearInforme(ref DevExpress.XtraReports.UI.XtraReport Inf, string StrSql, string NombreInf1, ModeloAutenticacion auth)
		{

			try
			{
				SqlCommand cmd = new SqlCommand();
				SqlConnection cn = new SqlConnection();





				cn.ConnectionString = string.Format("Data Source={0}; User ID={1}; Password= {2}; Initial Catalog= {3};", auth.BD_Servidor, auth.BD_Usuario, auth.BD_Clave, auth.BD_Nombre);
				cn.Open();

				//SqlDataAdapter sqlDocumentosAdap = new SqlDataAdapter("SELECT  TblDocumentos.IntEmpresa,sum(TblDocumentos.IntValor * TblTransacciones.IntOperacionDoc) / 1 as Valor,sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) / 1 as Dscto,Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / 1 as SubTotal,Sum(QryDocumentosDetalle.IntCosto * TblTransacciones.IntOperacionDoc) / 1 as Costo,Sum(TblDocumentos.IntCostoAgregado * TblTransacciones.IntOperacionDoc) / 1 as CostoA,Sum(TblDocumentos.IntIntereses * TblTransacciones.IntOperacionDoc) / 1 as Intereses,Sum(TblDocumentos.IntRetFte * TblTransacciones.IntOperacionDoc) / 1 as RetFte,Sum(TblDocumentos.IntRetCree * TblTransacciones.IntOperacionDoc) / 1 as RetCree,Sum(TblDocumentos.IntRetIva * TblTransacciones.IntOperacionDoc) / 1 as RetIva,Sum(TblDocumentos.IntRetIca * TblTransacciones.IntOperacionDoc) / 1 as RetIca,Sum(TblDocumentos.IntIva * TblTransacciones.IntOperacionDoc) / 1 as Iva,Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) / 1 as Impuesto1,Sum(TblDocumentos.IntNeto * TblTransacciones.IntOperacionDoc) / 1 as Neto,Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / 1 as Total,Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) / 1 as Valor1,Sum(TblDocumentos.IntValorPar2 * TblTransacciones.IntOperacionDoc) / 1 as Valor2,Sum(TblDocumentos.IntValorPar3 * TblTransacciones.IntOperacionDoc) / 1 as Valor3,Sum(TblDocumentos.IntValorPar4 * TblTransacciones.IntOperacionDoc) / 1 as Valor4,Count(TblDocumentos.IntDocumento) as Documentos, TblTransacciones.IntIdTransaccion  as StrCodigo1, TblTransacciones.StrDescripcion  as StrDescripcion1,TblDocumentos.IntTransaccion  as StrCodigo2,TblDocumentos.IntDocumento as StrDescripcion2,TblDocumentos.DatFecha as StrCampo12,TblDocumentos.IntDocRef as StrCampo22, TblTerceros.StrIdTercero  as StrCampo32, TblTerceros.StrNombre as StrCampo42 FROM TblDocumentos lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion   And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero Where TblDocumentos.IntEmpresa = 1 And TblDocumentos.IntAno = 2020 And TblDocumentos.IntPeriodo = 4 And TblDocumentos.IntTransaccion <> '0' GROUP BY TblDocumentos.IntEmpresa, TblTransacciones.IntIdTransaccion , TblTransacciones.StrDescripcion ,TblDocumentos.IntTransaccion ,TblDocumentos.IntDocumento,TblDocumentos.DatFecha,TblDocumentos.IntDocRef, TblTerceros.StrIdTercero , TblTerceros.StrNombre", cn);
				SqlDataAdapter sqlDocumentosAdap = new SqlDataAdapter("SELECT  TblDocumentos.IntEmpresa,sum(TblDocumentos.IntValor * TblTransacciones.IntOperacionDoc) / 1 as Valor,sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) / 1 as Dscto,Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / 1 as SubTotal,Sum(QryDocumentosDetalle.IntCosto * TblTransacciones.IntOperacionDoc) / 1 as Costo,Sum(TblDocumentos.IntCostoAgregado * TblTransacciones.IntOperacionDoc) / 1 as CostoA,Sum(TblDocumentos.IntIntereses * TblTransacciones.IntOperacionDoc) / 1 as Intereses,Sum(TblDocumentos.IntRetFte * TblTransacciones.IntOperacionDoc) / 1 as RetFte,Sum(TblDocumentos.IntRetCree * TblTransacciones.IntOperacionDoc) / 1 as RetCree,Sum(TblDocumentos.IntRetIva * TblTransacciones.IntOperacionDoc) / 1 as RetIva,Sum(TblDocumentos.IntRetIca * TblTransacciones.IntOperacionDoc) / 1 as RetIca,Sum(TblDocumentos.IntIva * TblTransacciones.IntOperacionDoc) / 1 as Iva,Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) / 1 as Impuesto1,Sum(TblDocumentos.IntNeto * TblTransacciones.IntOperacionDoc) / 1 as Neto,Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / 1 as Total,Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) / 1 as Valor1,Sum(TblDocumentos.IntValorPar2 * TblTransacciones.IntOperacionDoc) / 1 as Valor2,Sum(TblDocumentos.IntValorPar3 * TblTransacciones.IntOperacionDoc) / 1 as Valor3,Sum(TblDocumentos.IntValorPar4 * TblTransacciones.IntOperacionDoc) / 1 as Valor4,Count(TblDocumentos.IntDocumento) as Documentos, TblTransacciones.IntIdTransaccion  as StrCodigo1, TblTransacciones.StrDescripcion  as StrDescripcion1,TblDocumentos.IntTransaccion  as StrCodigo2,TblDocumentos.IntDocumento as StrDescripcion2,TblDocumentos.DatFecha as StrCampo12,TblDocumentos.IntDocRef as StrCampo22, TblTerceros.StrIdTercero  as StrCampo32, TblTerceros.StrNombre as StrCampo42 FROM TblDocumentos lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion   And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero Where TblDocumentos.IntEmpresa = 1 GROUP BY TblDocumentos.IntEmpresa, TblTransacciones.IntIdTransaccion , TblTransacciones.StrDescripcion ,TblDocumentos.IntTransaccion ,TblDocumentos.IntDocumento,TblDocumentos.DatFecha,TblDocumentos.IntDocRef, TblTerceros.StrIdTercero , TblTerceros.StrNombre", cn);

				DataSet dtset = new DataSet("Pubs");

				sqlDocumentosAdap.FillSchema(dtset, SchemaType.Source, "Datos");
				sqlDocumentosAdap.Fill(dtset, "Datos");


				//cdm = new Cl_EjecutarSQL();
				//BindingSource lector = new BindingSource();
				int VMizq;
				int VMDer;
				int VMSup;
				int VMInf;
				VMizq = 25;// Cl_FuncionesBD'.GetEmpresaCampoInteger("IntMargenIzq");
				VMDer = 25;// Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenDer");
				VMSup = 25;// Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenSup");
				VMInf = 25;// Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenInf");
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








		//****************************************************


		public struct CamposInf
		{
			public int Izquierda;
			public int Ancho;
		}





		//****************************************************

	}
}