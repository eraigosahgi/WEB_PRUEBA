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
            //Agrega nombre de tabla y tambien tabla con Campo para hacer el where
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
            LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

            //JAFM

            StrSql = SqlDocumentos(PGrupoReporte);
            PstrInforme = (string.IsNullOrEmpty(PGrupoReporte.Titulo_Informe) ? nombre_informe : PGrupoReporte.Titulo_Informe);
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

            if (IntExpresado > 1)
                PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;


            //PstrCaracteristicas = "Periodo " + Cl_VariablesGlobales.PeriodoActual + " de " + Cl_VariablesGlobales.AgnoActual; //JAFM
            PstrInforme = PstrInforme.ToUpper();
            PstrCaracteristicas = PstrCaracteristicas.ToUpper();

            //JAFM Informe.CrearInforme(StrSql, PstrInforme);
            Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa); //JAFM



            if (!string.IsNullOrEmpty(PGrupoReporte.Combo7))
            {
                if (PGrupoReporte.Combo7.ToString().Length > 0)
                {
                    Informe.Horizontal(true);
                }
            }

            if (!string.IsNullOrEmpty(PGrupoReporte.Combo8))
            {
                if (PGrupoReporte.Combo8.ToString().Length > 0)
                {
                    Informe.Horizontal(true);
                }
            }

            /*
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

            //JAFM
            if (!string.IsNullOrEmpty(PGrupoReporte.Combo7))
            {
                if (PGrupoReporte.Combo7.ToString().Length > 0)
                {
                    Informe.LlenarArr(VCampos[6], PGrupoReporte.Combo7, "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
                }
            }


            if (!string.IsNullOrEmpty(PGrupoReporte.Combo8))
            {
                if (PGrupoReporte.Combo8.ToString().Length > 0)
                {
                    Informe.LlenarArr(VCampos[7], PGrupoReporte.Combo8, "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
                }
            }

            //if (Len(CboColumna9.Text) > 0)
            //{
            //    Informe.LlenarArr(VCampos[8], CboColumna9.Text, "Col9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
            //}


            Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);
            Informe.StrScript += "Private Valor As Double = 0" + System.Environment.NewLine;


            byte i;
            int j;
            var loopTo = PGrupoReporte.GruposReporte.VUltimo;
            for (j = 1; j <= loopTo; j++)
            {
                i = Convert.ToByte(PGrupoReporte.GruposReporte.VUltimo - j + 1);
                LlenarCamposGrupoDocumentos(ref Inf, Informe, PGrupoReporte.GruposReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, PGrupoReporte);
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

        public string SqlDocumentos(CondicionReporte PGruponivel)
        {
            CargarComboLista(nombre_informe);

            string Strsql;
            string StrCondicion;

            QuitaRelaciones();
            SetRelaciones();
            EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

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
            //Strsql += ",Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Impuesto1" + System.Environment.NewLine;
            Strsql += ",(Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) - Sum(QryDocumentosDetalle.IntVrImpuesto2 * TblTransacciones.IntOperacionDoc)) / " + IntExpresado + " as Impuesto1" + System.Environment.NewLine;
            Strsql += ",Sum(QryDocumentosDetalle.IntVrImpuesto2 * TblTransacciones.IntOperacionDoc) / " + IntExpresado + " as Impuesto2" + System.Environment.NewLine;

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

        private void LlenarCamposGrupoDocumentos(ref DevExpress.XtraReports.UI.XtraReport Inf, Cl_Informes Informe, GruposReporte PGruposReporte, byte PintNivel, int PintArr, int PintAlto, string Pfuente, float Ptamano, Cl_VariablesGlobales.CamposInf[] VCampos, CondicionReporte PGrupoReporte)
        {

            //*****************************JAFM
            string CboColumna2 = "Valor";
            string CboColumna3 = "Dscto";
            string CboColumna4 = "Subtotal";
            string CboColumna5 = "Iva";
            string CboColumna6 = "Total";
            string CboColumna7 = (!string.IsNullOrEmpty(PGrupoReporte.Combo7) ? PGrupoReporte.Combo7 : "");
            string CboColumna8 = (!string.IsNullOrEmpty(PGrupoReporte.Combo8) ? PGrupoReporte.Combo8 : "");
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

        /// <summary>
        /// Crea la lista de Campos (filtros) para el informe Documentos.
        /// </summary>
        /// <returns></returns>
        private static List<ObjListaCampos> ListaCamposDocumento()
        {
            try
            {
                List<ObjListaCampos> Lista = new List<ObjListaCampos>();
                Lista.Add(new ObjListaCampos() { Campo = "Año", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Bodega", ruta_servicio = "TblBodegas" });
                //Lista.Add(new ObjListaCampos() { Campo = "BodegaAux", ruta_servicio = "TblBodegas" });
                //Lista.Add(new ObjListaCampos() { Campo = "Caja", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Cartera", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "CCosto", ruta_servicio = "TblCCosto" });
                Lista.Add(new ObjListaCampos() { Campo = "Ciudad", ruta_servicio = "api/Ciudades/Consultar" });
                //Lista.Add(new ObjListaCampos() { Campo = "Clase", ruta_servicio = "TblClases" });
                //Lista.Add(new ObjListaCampos() { Campo = "Dependencia", ruta_servicio = "TblDependencias" });
                Lista.Add(new ObjListaCampos() { Campo = "Dia", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "DiaSem", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "Documento", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "DocRef", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "Fecha", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Gestionado", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "Imprimir", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Inmueble", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "Mes", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Pedido", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Regimen", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Referencia", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Referencia1", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Referencia2", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Referencia3", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Sector", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "SectorDep", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Sucursal", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "SubCCosto", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Supervisor", ruta_servicio = "" });
                Lista.Add(new ObjListaCampos() { Campo = "Tercero", ruta_servicio = "api/Terceros/Consultar" });
                //Lista.Add(new ObjListaCampos() { Campo = "TerceroAux", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "TipoEvento", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "TipoTercero", ruta_servicio = "TblTiposTercero" });
                Lista.Add(new ObjListaCampos() { Campo = "Transaccion", ruta_servicio = "api/Transacciones/Consultar" });
                Lista.Add(new ObjListaCampos() { Campo = "Usuario", ruta_servicio = "api/Usuarios/Consultar" });
                //Lista.Add(new ObjListaCampos() { Campo = "Vendedor", ruta_servicio = "" });
                //Lista.Add(new ObjListaCampos() { Campo = "Zona", ruta_servicio = "" });
                //Forma.GrupoReporte.ALista(37) = Cl_VariablesGlobales.DocParametro1
                //Forma.GrupoReporte.ALista(38) = Cl_VariablesGlobales.TerParametro1
                //Forma.GrupoReporte.ALista(39) = Cl_VariablesGlobales.TerParametro2
                //Forma.GrupoReporte.ALista(40) = Cl_VariablesGlobales.TerParametro3
                //Forma.GrupoReporte.ALista(41) = Cl_VariablesGlobales.TerParametro4
                //Forma.GrupoReporte.ALista(42) = Cl_VariablesGlobales.TerParametro5
                return Lista;
            }
            catch (Exception)
            {

                throw;
            }
        }


        private static List<ObjListaCampos> ListaCamposDefectoDocumento()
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
