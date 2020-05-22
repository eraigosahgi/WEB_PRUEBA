using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;

namespace HGIWebApi
{
    public class Cl_Informes
    {
        public struct CamposInf
        {
            public string Nombre;
            public string Campo;
            public int Izq;
            public int Arr;
            public int Alto;
            public int Ancho;
            public byte Objeto;
            public byte TipoDato;
            public byte Alin;
            public byte Total;
            public string Fuente;
            public float Tamano;
            public bool Negrilla;
            public int Borde;
            public Color ColorFondo;
            public Color ColorTexto;
            public Color ColorBorde;
            public byte Rotacion;
            public string Formato;
            public bool Crece;
            public bool AjusteLinea;
            public string Script;
        }

        public CamposInf[] ACampos;
        public string StrScript;


        public void ImprimeSeccion(ref XtraReport Inf, GruposReporte PGruposReporte, NivelReporte Pnivel, byte PintNivel, Cl_VariablesGlobales.CamposInf[] VCampos, bool Psalto = false)
        {
            var Campos = new string[5];
            string Orden = "";
            bool Asc = true;
            bool Visible = true;
            Orden = Pnivel.CboOrdenC.Text;
            Asc = Pnivel.ChkAsc.Checked;
            Visible = Pnivel.ChkMuestra.Checked;

            if ((Pnivel.CboNivel.Text).Length == 0)
            {
                return;
            }

            Asc = !Asc;
            try
            {

                Campos[1] = "StrCodigo" + PintNivel;
                Campos[2] = "StrDescripcion" + PintNivel;
                Campos[3] = "StrOrden" + PintNivel;
                Campos[4] = "StrDescripcion3" + PintNivel;
            }
            catch (Exception)
            {
            }

            string POrden = "";
            try
            {
                if (PintNivel == PGruposReporte.VUltimo)
                {
                    switch (Orden)
                    {
                        case "":
                        case "Codigo":
                            {
                                POrden = "StrCodigo" + PintNivel;
                                break;
                            }

                        case "Descripcion":
                            {
                                POrden = "StrDescripcion" + PintNivel;
                                break;
                            }

                        case "Descripcion3":
                            {
                                POrden = "StrCampo3" + PintNivel;
                                break;
                            }

                        case "Fecha":
                            {
                                POrden = "StrCampo1" + PintNivel;
                                break;
                            }

                        case "Orden":
                            {
                                POrden = "StrOrden" + PintNivel;
                                break;
                            }

                        default:
                            {
                                POrden = Orden;
                                break;
                            }
                    }
                    CrearDetalle(ref Inf, "Detalle", POrden, Asc, 5, Pnivel.PbolImprime, Pnivel.ChkSp.Checked, Psalto, 1);
                }
                else
                {
                    CrearGrupo(ref Inf, "Grupo" + PintNivel, false, Visible, Campos, Orden, Asc, PintNivel, 5, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked);
                }
            }
            catch (Exception ex)
            {
                var error = ex;
            }
        }


        public void CrearGrupo(ref DevExpress.XtraReports.UI.XtraReport Inf, string PstrGrupo, bool PUltNivel, bool PVisible, string[] PCampo, string Porden, bool PAsc, byte PNivel, int PintAlto, bool PbolSaltaPagina, bool PbolRepiteEnPagina)
        {
            var Grupo = new DevExpress.XtraReports.UI.GroupHeaderBand();
            bool OrdenaCodDes = false;
            var EstiloPar = new DevExpress.XtraReports.UI.XRControlStyle();
            var EstiloImPar = new DevExpress.XtraReports.UI.XRControlStyle();
            Inf.StyleSheet.Add(EstiloPar);
            Inf.StyleSheet.Add(EstiloImPar);
            EstiloPar.Name = "EstiloPar" + PNivel;
            EstiloImPar.Name = "EstiloImPar";
            EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar;
            EstiloImPar.BackColor = Cl_VariablesGlobales.ColorIFondo;
            Grupo.StyleName = "EstiloImPar";
            Grupo.StylePriority.UseBackColor = true;
            Grupo.EvenStyleName = "EstiloImPar";
            Grupo.Visible = PVisible;
            var switchExpr = Porden;
            switch (switchExpr)
            {
                case "Codigo":
                    {
                        PCampo[0] = PCampo[1];
                        Porden = PCampo[1];
                        OrdenaCodDes = true;
                        break;
                    }

                case "Descripcion":
                    {
                        PCampo[0] = PCampo[2];
                        Porden = PCampo[2];
                        OrdenaCodDes = true;
                        break;
                    }

                case "Orden":
                    {
                        PCampo[0] = PCampo[3];
                        Porden = PCampo[3];
                        OrdenaCodDes = true;
                        break;
                    }

                default:
                    {
                        break;
                    }

                    // PCampo(0) = ""
            }

            int j;
            Grupo.Height = PintAlto;
            Grupo.Name = PstrGrupo;
            var loopTo = PCampo.Length - 1;
            for (j = 0; j <= loopTo; j++)
            {
                try
                {
                    if ((PCampo[j]).Length > 0)
                    {
                        var Campogrupo = new DevExpress.XtraReports.UI.GroupField();
                        Campogrupo.FieldName = PCampo[j];
                        Grupo.GroupFields.Add(Campogrupo);
                    }
                }
                catch (Exception)
                {
                }
            }

            Grupo.SortingSummary.Enabled = true;
            Grupo.SortingSummary.FieldName = Porden;
            if (OrdenaCodDes == true)
            {
                Grupo.SortingSummary.Function = SortingSummaryFunction.Custom;
            }
            else
            {
            }

            if (PAsc)
            {
                Grupo.SortingSummary.SortOrder = XRColumnSortOrder.Ascending;
            }
            else
            {
                Grupo.SortingSummary.SortOrder = XRColumnSortOrder.Descending;
            }

            // Grupo.Level = PNivel - 1  En la version 18, el nivel genera conflicto.
            Grupo.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail;
            Grupo.RepeatEveryPage = PbolRepiteEnPagina;
            if (PbolSaltaPagina == true)
            {
                if (PUltNivel)
                {
                    this.StrScript += "Private Sub " + Grupo.Name + "Before(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs)" + System.Environment.NewLine;
                    this.StrScript += "Valor +=1" + System.Environment.NewLine;
                    this.StrScript += "If Valor Mod 2 = 0 Then" + System.Environment.NewLine;
                    this.StrScript += "   " + Grupo.Name + ".StyleName = \"EstiloImPar\"" + System.Environment.NewLine;
                    this.StrScript += "Else" + System.Environment.NewLine;
                    this.StrScript += "   " + Grupo.Name + ".StyleName = \"EstiloPar\"" + System.Environment.NewLine;
                    this.StrScript += "End If" + System.Environment.NewLine;

                    this.StrScript += "End Sub" + System.Environment.NewLine;
                }
                else
                {
                    Grupo.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand;
                }
            }

            Inf.Bands.Add(Grupo);
            var loopTo1 = ACampos.Length - 1;
            for (j = 0; j <= loopTo1; j++)
                CrearCampoGrupo(ref Inf, ref Grupo, PNivel, ACampos[j].Nombre, ACampos[j].Campo, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);

            Grupo.Scripts.OnBeforePrint = Grupo.Name + "Before";
        }

        private void CrearCampoGrupo(ref DevExpress.XtraReports.UI.XtraReport Inf, ref DevExpress.XtraReports.UI.GroupHeaderBand Banda, byte Pnivel, string PNombre, string PCampo, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
        {
            dynamic Campo = null;
            try
            {
                AdicionarCampo(ref Inf, 2, Pnivel, ref Campo, PCampo, PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
                Banda.Controls.Add((XRControl)Campo);
            }
            catch (Exception ex)
            {
                var error = ex;
            }
        }

        public void CrearTotal(ref DevExpress.XtraReports.UI.XtraReport Inf, string PstrTotal, int PintAlto, CamposInf[] ApCampos)
        {
            var Total = new DevExpress.XtraReports.UI.ReportFooterBand();
            int j;
            Total.Height = PintAlto;
            Total.Name = PstrTotal;
            Inf.Bands.Add(Total);
            var loopTo = ACampos.Length - 1;
            for (j = 0; j <= loopTo; j++)
                CrearCampoTotal(ref Inf, ref Total, 0, ACampos[j].Campo, ACampos[j].Nombre, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
        }

        private void CrearCampoTotal(ref DevExpress.XtraReports.UI.XtraReport Inf, ref DevExpress.XtraReports.UI.ReportFooterBand Banda, byte Pnivel, string PCampo, string PNombre, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
        {
            object Campo = null;
            AdicionarCampo(ref Inf, 4, Pnivel, ref Campo, PCampo, "T" + PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
            Banda.Controls.Add((XRControl)Campo);
        }

        public void CrearDetalle(ref DevExpress.XtraReports.UI.XtraReport Inf, string PstrDetalle, string PstrCampoOrden, bool PAsc, int PintAlto, bool PbolVisible, bool PBolEstilo, bool PbolSalto, int PColumnas)
        {
            var Detalle = new DevExpress.XtraReports.UI.DetailBand();
            var Campogrupo = new DevExpress.XtraReports.UI.GroupField();
            int j;
            try
            {
                var EstiloPar = new DevExpress.XtraReports.UI.XRControlStyle();
                Campogrupo.FieldName = PstrCampoOrden;
                if (PAsc)
                {
                    Campogrupo.SortOrder = XRColumnSortOrder.Ascending;
                }
                else
                {
                    Campogrupo.SortOrder = XRColumnSortOrder.Descending;
                }

                if (PbolSalto)
                {
                    Detalle.PageBreak = PageBreak.AfterBand;
                }

                if (PColumnas > 1)
                {
                    Detalle.MultiColumn.ColumnCount = PColumnas;
                    Detalle.MultiColumn.Mode = MultiColumnMode.UseColumnCount;
                    Detalle.MultiColumn.ColumnSpacing = 10;
                    Detalle.MultiColumn.Layout = ColumnLayout.AcrossThenDown;
                }

                if (PBolEstilo)
                {
                    Inf.StyleSheet.Add(EstiloPar);
                    EstiloPar.Name = "EstiloPar";
                    EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar;
                    Detalle.Styles.EvenStyle = EstiloPar;
                }

                Detalle.Height = PintAlto;
                Detalle.Name = "Detalle";
                if (!string.IsNullOrEmpty(PstrCampoOrden))
                {
                    Detalle.SortFields.Add(Campogrupo);
                }

                Inf.Bands.Add(Detalle);
                try
                {
                    var loopTo = ACampos.Length - 1;
                    for (j = 0; j <= loopTo; j++)
                        CrearCampoDet(ref Inf, ref Detalle, 1, ACampos[j].Nombre, ACampos[j].Campo, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorBorde, ACampos[j].ColorTexto, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
                }
                catch (Exception ex)
                {
                    var error = ex;
                    //JAFM Cl_Funciones.DesplegarError(ex);
                }

                Detalle.Visible = PbolVisible;
            }
            catch (Exception ex)
            {
                var error = ex;
                //JAFM Cl_Funciones.DesplegarError(ex);
            }
        }



        private void CrearCampoDet(ref DevExpress.XtraReports.UI.XtraReport Inf, ref DevExpress.XtraReports.UI.DetailBand Banda, byte Pnivel, string PNombre, string PCampo, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
        {
            dynamic Campo = null;
            AdicionarCampo(ref Inf, 3, Pnivel, ref Campo, PCampo, "D" + PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
            Banda.Controls.Add((XRControl)Campo);
        }




        //public void CrearEnc(string PstrEncabezado, int PintAlto, string PstrInforme, string PstrCaracteristicas, List<CamposInf> ApCampos, bool PBolDefault, bool PBolPaginacion, string PFuente, float PTamano, bool PBolLogo = true)
        public void CrearEnc(ref DevExpress.XtraReports.UI.XtraReport Inf, string PstrEncabezado, int PintAlto, string PstrInforme, string PstrCaracteristicas, CamposInf[] ApCampos, bool PBolDefault, bool PBolPaginacion, string PFuente, float PTamano, bool PBolLogo = true)
        {
            var Encabezado = new DevExpress.XtraReports.UI.PageHeaderBand();
            bool PoneLogo;
            string Nit;
            int Izq;
            int j;
            Encabezado.Height = PintAlto;
            Encabezado.Name = PstrEncabezado;
            PoneLogo = true;//JAFMCl_FuncionesBD.GetEmpresaCampoBoolean("LogoEnInformes");
            if (PBolLogo == false)
            {
                PoneLogo = false;
            }

            Izq = 0;
            if (PBolDefault)
            {
                if (PoneLogo)
                {
                    CrearCampoEnc(ref Inf, ref Encabezado, 0, "Logo", "Logo", 1, 1, 150, 78, 4, 0, 0, 0, PFuente, PTamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                    Izq = 152;
                }

                try
                {
                    //JAFM Nit = string.Format(Convert.ToInt32(Cl_FuncionesBD.GetEmpresaCampoString("StrNit")), "#,###");
                    Nit = "811021438";
                }
                catch (Exception)
                {
                    Nit = "Invalido";
                }

                //JAFM Nit += "-" + Cl_FuncionesBD.GetEmpresaCampoString("StrDv");                
                //JAFM CrearCampoEnc(Encabezado, 0, Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa"), "Empresa", Izq, 0, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                CrearCampoEnc(ref Inf, ref Encabezado, 0, "811021438", "Empresa", Izq, 0, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                CrearCampoEnc(ref Inf, ref Encabezado, 0, "Nit  " + Nit, "Nit", Izq, 20, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                CrearCampoEnc(ref Inf, ref Encabezado, 0, PstrInforme, "Informe", Izq, 40, 400, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                CrearCampoEnc(ref Inf, ref Encabezado, 0, PstrCaracteristicas, "Caracteristicas", Izq, 60, 600, 20, 0, 0, 0, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                Izq = 700;
                if (Inf.Landscape)
                {
                    if (Inf.PaperKind == System.Drawing.Printing.PaperKind.Legal)
                    {
                        Izq = 1240;
                    }
                    else
                    {
                        Izq = 950;
                    }
                }

                if (PBolPaginacion)
                {
                    CrearCampoEnc(ref Inf, ref Encabezado, 0, "Fecha", "FechaPag", Izq, 0, 100, 20, 3, 2, 1, 0, PFuente, PTamano, true, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                    CrearCampoEnc(ref Inf, ref Encabezado, 0, "Hora", "HoraPag", Izq, 20, 100, 20, 3, 3, 1, 0, PFuente, PTamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                    CrearCampoEnc(ref Inf, ref Encabezado, 0, "Pagina", "PaginaPag", Izq, 40, 100, 20, 3, 4, 1, 0, PFuente, PTamano, false, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false, false, "");
                }
            }

            Inf.Bands.Add(Encabezado);
            var loopTo = ACampos.Length - 1;
            for (j = 0; j <= loopTo; j++)
                CrearCampoEnc(ref Inf, ref Encabezado, 0, ACampos[j].Campo, ACampos[j].Nombre, ACampos[j].Izq, ACampos[j].Arr, ACampos[j].Ancho, ACampos[j].Alto, ACampos[j].Objeto, ACampos[j].TipoDato, ACampos[j].Alin, ACampos[j].Total, ACampos[j].Fuente, ACampos[j].Tamano, ACampos[j].Negrilla, ACampos[j].Borde, ACampos[j].ColorFondo, ACampos[j].ColorTexto, ACampos[j].ColorBorde, ACampos[j].Rotacion, ACampos[j].Formato, ACampos[j].Crece, ACampos[j].AjusteLinea, ACampos[j].Script);
        }

        public void LlenarArr(Cl_VariablesGlobales.CamposInf Campos, string PCampo, int Arr, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, double PTamano, bool PNegrilla, int PBorde, System.Drawing.Color PColorFondo, System.Drawing.Color PColorTexto, System.Drawing.Color PColorBorde, byte PRotacion, string PFormato, bool PCrece, string PScript = "", bool PAjusteLinea = false)
        {
            int j;
            try
            {
                if (Campos.Ancho == 0)
                {
                    return;
                }

                j = ACampos.Length;
                Array.Resize(ref ACampos, j + 1);
                ACampos[j].Campo = PCampo;
                ACampos[j].Nombre = PCampo;
                ACampos[j].Izq = Campos.Izquierda;
                ACampos[j].Arr = Arr;
                ACampos[j].Ancho = Campos.Ancho;
                ACampos[j].Alto = Alto;
                ACampos[j].Objeto = PObjeto;
                ACampos[j].TipoDato = PTipoDato;
                ACampos[j].Alin = PAlin;
                // ACampos(j).Fuente = PFuente
                // ACampos(j).Tamano = PTamano
                ACampos[j].Fuente = Cl_VariablesGlobales.FuenteInf.Name;
                ACampos[j].Tamano = Cl_VariablesGlobales.FuenteInf.Size;
                ACampos[j].Negrilla = PNegrilla;
                ACampos[j].Borde = PBorde;
                ACampos[j].ColorFondo = PColorFondo;
                ACampos[j].ColorTexto = PColorTexto;
                ACampos[j].ColorBorde = PColorBorde;
                ACampos[j].Rotacion = PRotacion;
                ACampos[j].Total = PTotal;
                ACampos[j].Formato = PFormato;
                ACampos[j].Crece = PCrece;
                ACampos[j].AjusteLinea = PAjusteLinea;
                ACampos[j].Script = PScript;
            }
            catch (Exception ex)
            {
                var error = ex;
                //JAFM Cl_Funciones.DesplegarError(ex);
            }
        }

        public void LlenarArr(Cl_VariablesGlobales.CamposInf Campos, string PCampo, string PNombre, int Arr, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, double PTamano, bool PNegrilla, int PBorde, System.Drawing.Color PColorFondo, System.Drawing.Color PColorTexto, System.Drawing.Color PColorBorde, byte PRotacion, string PFormato, bool PCrece, string PScript = "", bool PAjusteLinea = false)
        {
            int j;
            try
            {
                if (Campos.Ancho == 0)
                {
                    return;
                }

                j = ACampos.Length;
                Array.Resize(ref ACampos, j + 1);
                ACampos[j].Nombre = PNombre;
                ACampos[j].Campo = PCampo;
                ACampos[j].Izq = Campos.Izquierda;
                ACampos[j].Arr = Arr;
                ACampos[j].Ancho = Campos.Ancho;
                ACampos[j].Alto = Alto;
                ACampos[j].Objeto = PObjeto;
                ACampos[j].TipoDato = PTipoDato;
                ACampos[j].Alin = PAlin;
                // ACampos(j).Fuente = PFuente
                // ACampos(j).Tamano = PTamano

                ACampos[j].Fuente = Cl_VariablesGlobales.FuenteInf.Name;
                ACampos[j].Tamano = Cl_VariablesGlobales.FuenteInf.Size;
                ACampos[j].Negrilla = PNegrilla;
                ACampos[j].Borde = PBorde;
                ACampos[j].ColorFondo = PColorFondo;
                ACampos[j].ColorTexto = PColorTexto;
                ACampos[j].ColorBorde = PColorBorde;
                ACampos[j].Rotacion = PRotacion;
                ACampos[j].Total = PTotal;
                ACampos[j].Formato = PFormato;
                ACampos[j].Crece = PCrece;
                ACampos[j].AjusteLinea = PAjusteLinea;
                ACampos[j].Script = PScript;
            }
            catch (Exception ex)
            {
                var error = ex;
                //JAFM Cl_Funciones.DesplegarError(ex);
            }
        }


        public void SetAnchoCampo(ref Cl_VariablesGlobales.CamposInf[] Campo, int J, int Ancho)
        {
            Campo[J].Ancho = Ancho;
            if (J > 1)
            {
                Campo[J].Izquierda = Campo[J - 1].Izquierda + Campo[J - 1].Ancho;
            }
            else
            {
                Campo[J].Izquierda = 0;
            }
        }




        private void CrearCampoEnc(ref DevExpress.XtraReports.UI.XtraReport Inf, ref DevExpress.XtraReports.UI.PageHeaderBand Banda, byte Pnivel, string PCampo, string PNombre, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
        {
            //object Campo = null;
            dynamic Campo = null;
            try
            {
                PCampo = PCampo.ToUpper();
                AdicionarCampo(ref Inf, 1, Pnivel, ref Campo, PCampo, "E" + PNombre, (DataSet)Inf.DataSource, izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript);
                Banda.Controls.Add((XRControl)Campo);
            }
            catch (Exception ex)
            {
                var datos = ex;
                //jafm Cl_Funciones.DesplegarError(ex);
            }
        }

        //JAFM private void AdicionarCampo(byte PSeccion, byte PNivel, ref dynamic Campo, string PCampo, string PNombre, BindingSource Lector, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PBolNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
        private void AdicionarCampo(ref DevExpress.XtraReports.UI.XtraReport Inf, byte PSeccion, byte PNivel, ref dynamic Campo, string PCampo, string PNombre, DataSet Lector, int izq, int Arr, int Ancho, int Alto, byte PObjeto, byte PTipoDato, byte PAlin, byte PTotal, string PFuente, float PTamano, bool PBolNegrilla, int Pborde, System.Drawing.Color PColorFondo, System.Drawing.Color PcolorTexto, System.Drawing.Color PcolorBorde, byte PRotacion, string PFormato, bool PCrece, bool PAjusteLinea, string PScript)
        {

            switch (PObjeto)
            {
                case 0:
                    {
                        Campo = new DevExpress.XtraReports.UI.XRLabel();
                        Campo.BackColor = PColorFondo;
                        Campo.Text = PCampo;
                        break;
                    }

                case 1:
                    {
                        var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
                        Campo = new DevExpress.XtraReports.UI.XRLabel();
                        Campo.Name = PNombre;

                        Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Text", Lector, PCampo));
                        Campo.CanGrow = false;
                        Campo1.ProcessDuplicatesTarget = (ProcessDuplicatesTarget)ValueSuppressType.Suppress;
                        Campo.Text = PCampo;
                        break;
                    }

                // Campo.BackColor = PColorFondo

                case 2:
                    {
                        Campo = new DevExpress.XtraReports.UI.XRLine();
                        break;
                    }

                case 3:
                    {
                        Campo = new DevExpress.XtraReports.UI.XRPageInfo();
                        Campo.Text = PCampo;
                        break;
                    }

                case 4:
                    {
                        Campo = new DevExpress.XtraReports.UI.XRPictureBox();
                        var switchExpr = PCampo.ToUpper();
                        switch (switchExpr)
                        {
                            case "LOGO":
                                {
                                    //JAFM Campo.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0);
                                    break;
                                }

                            case "LOGO1":
                                {
                                    //JAFM Campo.Image = Cl_FuncionesArchivos.GetLogoEmpresa(1);
                                    break;
                                }

                            default:
                                {
                                    //JAFM Campo.Image = Cl_FuncionesArchivos.GetImagendeArchivo(PCampo);
                                    break;
                                }
                        }

                        switch (PTipoDato)
                        {
                            case 0:
                                {
                                    Campo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
                                    break;
                                }

                            default:
                                {
                                    Campo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Normal;
                                    break;
                                }
                        }

                        Campo.Text = PCampo;
                        break;
                    }

                case 5:
                    {
                        Campo = new DevExpress.XtraReports.UI.XRShape();
                        Campo.Text = PCampo;
                        break;
                    }

                case 6:
                    {
                        var Campo1 = new DevExpress.XtraReports.UI.XRBarCode();
                        Campo = new DevExpress.XtraReports.UI.XRBarCode();
                        Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Text", Lector, PCampo));
                        Campo.Text = PCampo;
                        break;
                    }

                case 7:
                    {
                        var Campo1 = new DevExpress.XtraReports.UI.CalculatedField();
                        Campo1 = new DevExpress.XtraReports.UI.CalculatedField();
                        Campo1.DisplayName = PNombre;
                        Campo1.Expression = PCampo;
                        Campo1.FieldType = DevExpress.XtraReports.UI.FieldType.Float;
                        Campo1.Name = PNombre;
                        Campo1.DisplayName = PNombre;
                        Inf.CalculatedFields.Add(Campo1);
                        Campo = new DevExpress.XtraReports.UI.XRLabel();
                        Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Text", Lector, Campo1.Name));
                        Campo.Text = PCampo;
                        break;
                    }
                // Campo.BackColor = PColorFondo
                case 8:
                    {
                        Campo = new DevExpress.XtraReports.UI.XRRichText();
                        Campo.BackColor = PColorFondo;
                        Campo.Text = PCampo;
                        break;
                    }

                case 9:
                    {
                        var Campo1 = new DevExpress.XtraReports.UI.XRCheckBox();
                        Campo = new DevExpress.XtraReports.UI.XRCheckBox();
                        Campo.BackColor = PColorFondo;
                        Campo.Text = "";
                        Campo.TextAlignment = TextAlignment.BottomLeft;
                        switch (PAlin)
                        {
                            case 0:
                                {
                                    Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near;
                                    break;
                                }

                            case 1:
                                {
                                    Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
                                    break;
                                }

                            case 2:
                                {
                                    Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Center;
                                    break;
                                }

                            case 3:
                                {
                                    Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
                                    break;
                                }
                        }
                        // Campo.GlyphAlignment = PAlin



                        Campo.Name = PNombre;
                        Campo.DataBindings.Add(new DevExpress.XtraReports.UI.XRBinding("Checked", Lector, PCampo));
                        break;
                    }

                case 10:
                    {
                        var Campo1 = new DevExpress.XtraReports.UI.XRPageBreak();
                        Campo = new DevExpress.XtraReports.UI.XRPageBreak();
                        break;
                    }


                    // Campo.BackColor = PColorFondo
                    // Campo.Text = PCampo


            }

            try
            {
                Campo.Location = new System.Drawing.Point(izq, Arr);
                Campo.Size = new System.Drawing.Size(Ancho, Alto);
            }
            catch (Exception ex)
            {
                var error = ex;
            }

            switch (PAlin)
            {
                case 0:
                    {
                        var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
                        Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
                        break;
                    }
                // Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
                case 1:
                    {
                        Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomRight;
                        break;
                    }
                // Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
                case 2:
                    {
                        Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomCenter;
                        break;
                    }
                // Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
                case 3:
                    {
                        Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomJustify;
                        break;
                    }
                    // Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify

            }

            if (PTotal > 0)
            {
                switch (PSeccion)
                {
                    case 2:
                        {
                            Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Group;
                            break;
                        }

                    case 4:
                        {
                            Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
                            break;
                        }

                    case 5:
                        {
                            Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Page;
                            break;
                        }
                }

                if (!string.IsNullOrEmpty(PFormato))
                {
                    Campo.Summary.FormatString = "{0:" + PFormato + "}";
                }
                else
                {
                    Campo.Summary.FormatString = "{0:#,#}";
                }
            }

            var Campo2 = new DevExpress.XtraReports.UI.XRLabel();
            switch (PTotal)
            {
                case 1:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Sum;
                        break;
                    }

                case 2:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg;
                        break;
                    }

                case 3:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Max;
                        break;
                    }

                case 4:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Min;
                        break;
                    }

                case 5:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Count;
                        break;
                    }

                case 6:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Percentage;
                        Campo.Summary.Running = SummaryRunning.Group;
                        break;
                    }

                case 11:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DSum;
                        break;
                    }

                case 12:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DAvg;
                        break;
                    }

                case 15:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DCount;
                        break;
                    }

                case 20:
                    {
                        Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Custom;
                        break;
                    }
            }

            if (Pborde > 0)
            {
                switch (PTipoDato)
                {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                        {
                            DevExpress.XtraPrinting.BorderSide borde;

                            // borde = CType(DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right, DevExpress.XtraPrinting.BorderSide)

                            var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
                            switch (Pborde)
                            {
                                case 1:
                                    {
                                        Campo.Borders = DevExpress.XtraPrinting.BorderSide.Left;
                                        break;
                                    }
                                case 2:
                                    {
                                        //Arriba
                                        Campo.Borders = DevExpress.XtraPrinting.BorderSide.Top;
                                        break;
                                    }
                                case 4:
                                    {
                                        //Derecha
                                        Campo.Borders = DevExpress.XtraPrinting.BorderSide.Right;
                                        break;
                                    }
                                case 14:
                                    {
                                        borde = (DevExpress.XtraPrinting.BorderSide)(DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right);
                                        Campo.Borders = borde;
                                        break;
                                    }
                                case 15:
                                    {
                                        Campo.Borders = DevExpress.XtraPrinting.BorderSide.All;
                                        break;
                                    }

                                case 28:
                                    {
                                        //Arriba y Abajo
                                        borde = (DevExpress.XtraPrinting.BorderSide)(DevExpress.XtraPrinting.BorderSide.Top | DevExpress.XtraPrinting.BorderSide.Bottom);
                                        Campo.Borders = borde;
                                        break;
                                    }

                                case 29:
                                    {
                                        borde = (DevExpress.XtraPrinting.BorderSide)(DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Top);
                                        Campo.Borders = borde;
                                        break;
                                    }

                                default:
                                    {
                                        Campo.Borders = Pborde;
                                        break;
                                    }


                                    // se quita para que no crezca en los maestros
                                    // PBolCrece = True




                            }

                            break;
                        }
                }
            }

            switch (PTipoDato)
            {
                case 1:
                    {
                        switch (PObjeto)
                        {
                            case 0:
                                {
                                    var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
                                    if (!string.IsNullOrEmpty(PFormato))
                                    {
                                    }
                                    // Campo.FormatString = "{0:" & PFormato1 & "}"
                                    // Campo.Text = String.Format(PFormato1, Campo.Text)

                                    // Convert.ToDouble(this.GetCurrentColumnValue("FieldName")).ToString("c2");
                                    else
                                    {
                                        Campo.Summary.FormatString = "{0:#,#}";
                                    }

                                    break;
                                }

                            case 1:
                            case 7:
                                {
                                    if (!string.IsNullOrEmpty(PFormato))
                                    {
                                        Campo.DataBindings[0].FormatString = "{0:" + PFormato + "}";
                                        var texto = Campo.Text;
                                        var valor = Campo.Value;
                                    }
                                    else
                                    {
                                        Campo.DataBindings[0].FormatString = "{0:#,#}";
                                    }

                                    break;
                                }

                            default:
                                {
                                    break;
                                }
                        }

                        break;
                    }

                case 2:
                    {
                        if (PObjeto == 3)
                        {
                            try
                            {
                                Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
                                Campo.Format = "{0:yyyy-MM-dd}";
                            }
                            catch (Exception ex)
                            {
                                var error = ex;
                            }
                        }
                        else if (!string.IsNullOrEmpty(PFormato))
                        {
                            Campo.DataBindings[0].FormatString = "{0:" + PFormato + "}";
                            var texto = Campo.Text;
                            var valor = Campo.Value;
                        }
                        else
                        {
                            Campo.DataBindings[0].FormatString = "{0:yy-MM-dd}";
                            var texto = Campo.Text;
                            var valor = Campo.Value;
                        }

                        break;
                    }

                case 3:
                    {
                        // Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
                        // Campo.format = "{0:hh:mm tt}"


                        if (PObjeto == 3)
                        {
                            Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
                            Campo.Format = "{0:hh:mm tt}";
                        }
                        else if (!string.IsNullOrEmpty(PFormato))
                        {
                            Campo.DataBindings[0].FormatString = "{0:" + PFormato + "}";
                            var texto = Campo.Text;
                            var valor = Campo.Value;
                        }
                        else
                        {
                            Campo.DataBindings[0].FormatString = "{0:hh:mm tt}";
                            var texto = Campo.Text;
                            var valor = Campo.Value;
                        }

                        break;
                    }

                case 4:
                    {
                        Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.NumberOfTotal;
                        Campo.Format = "Página {0} de {1}";
                        break;
                    }

                case 5:
                    {
                        var Rectangulo = new DevExpress.XtraPrinting.Shape.ShapeRectangle();
                        Rectangulo.Fillet = 10;
                        Campo.Shape = Rectangulo;
                        break;
                    }

                case 6:
                    {
                        var Rectangulo = new DevExpress.XtraPrinting.Shape.ShapeRectangle();
                        Rectangulo.Fillet = 0;
                        Campo.Shape = Rectangulo;
                        break;
                    }
            }

            if (string.IsNullOrEmpty(PFuente))
            {
                PFuente = "Arial";
            }

            if (PTamano == 0)
            {
                PTamano = 7.5F;
            }

            if (PBolNegrilla)
            {
                try
                {
                    Campo.Font = new System.Drawing.Font(PFuente, PTamano, FontStyle.Bold);
                }
                catch (Exception)
                {
                }
            }
            else
            {
                Campo.Font = new System.Drawing.Font(PFuente, PTamano);
            }

            try
            {
                Campo.Name = PNombre;
            }
            catch (Exception)
            {
            }


            // Dim Carateres() As String = {".", ",", "#"}
            // Campo.Name = Cl_FuncionesTexto.QuitaCaracteres(PNombre, Carateres)


            // Campo.CanShrink = False
            try
            {
                var Campo1 = new DevExpress.XtraReports.UI.XRLabel();
                Campo.CanShrink = false;
                Campo.CanGrow = PCrece;
                Campo.WordWrap = PAjusteLinea;
            }


            // Campo.cangrow = False
            // Campo.WordWrap = False

            // Campo.ProcessDuplicates = ValueSuppressType.Suppress
            catch (Exception ex)
            {
                var error = ex;
            }

            // Dim Campo3 As New DevExpress.XtraReports.UI.XRLabel

            try
            {
                Campo.Scripts.OnPrintOnPage = PScript;
            }
            catch (Exception)
            {
            }

        }


    }
}