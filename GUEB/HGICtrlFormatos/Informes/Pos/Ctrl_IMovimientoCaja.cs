using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Controladores;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
    public class Ctrl_IMovimientoCaja
    {
        public Ctrl_IMovimientoCaja(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
        {
            autenticacion = modelo_auth;
            tblempresa = empresa;
        }

        public ModeloAutenticacion autenticacion;
        public TblEmpresas tblempresa;

        //AMTR private Cl_FuncionesForms FuncionesForms = new Cl_FuncionesForms(this);
        // Public Reporte1 As New XtraReport
        //AMTR public XtraReport Reporte;
        //AMTR public XtraReport ReporteW;
        public int XDestino;
        public bool SeparaDoc;
        public int IntFormato;
        public bool FormatoCargado = false;
        //AMTR public Thread trd;
        public int IntTipoFormato;
        //public GruposReporte GrupoReporte;

        public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
        {
            try
            {
                string Strsql = "";

                int Destino;

                Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
                TblFormatosNet datos_formato = ctrl_formatos.Consultar(tblempresa.IntFormatoRetiroPos);

                Destino = (datos_formato.IntDestino.HasValue) ? datos_formato.IntDestino.Value : 0;

                if (datos_formato != null)
                {
                    if (datos_formato.ByteFormatoWeb == null)
                        throw new ApplicationException(string.Format("No se encontró un diseño para el formato {0}.", tblempresa.IntFormatoRetiroPos));

                    MemoryStream formato = new MemoryStream(datos_formato.ByteFormatoWeb);

                    //asigna el diseño y datos al reporte.
                    Inf.LoadLayoutFromXml(formato);
                }
                else
                    throw new ApplicationException("No se encontró el formato solicitado.");

                Cl_Informes Informe = new Cl_Informes(Inf, autenticacion);

                Strsql = Cl_FuncionesFormatos.GetSqlRecaudos(PGrupoReporte.Texto1, auth);

                Informe.ImprimeDocumentoSinSubReporte(IntFormato, Strsql, ref Inf, false, 0, Destino, "", "1", auth);

                return Inf;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

    }
}
