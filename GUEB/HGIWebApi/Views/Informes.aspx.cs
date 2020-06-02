using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HGIWebApi.Views
{
	public partial class Informes : System.Web.UI.Page
	{
		public DevExpress.XtraReports.UI.XtraReport Inf;
		public DevExpress.XtraReports.UI.DetailBand Detail;
		public DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
		public DevExpress.XtraReports.UI.PageFooterBand PageFooter;
		public XRLabel xrLabel1;
		public XRPageInfo xrPageInfo1;
		public string StrScript;
		protected void Page_Load(object sender, EventArgs e)
		{

			try
			{
				if (!string.IsNullOrWhiteSpace(Request.Form["auth"]))
				{

					ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.Form["auth"]);

					CondicionReporte condicion_grupo_reporte = JsonConvert.DeserializeObject<CondicionReporte>(Request.Form["grupo_reporte"]);

					Inf = new DevExpress.XtraReports.UI.XtraReport();
					////**********************************
					this.Detail = new DevExpress.XtraReports.UI.DetailBand();

					this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
					this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
					this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();


					Ctrl_Empresas empresa = new Ctrl_Empresas(auth);

					TblEmpresas tblempresa = empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

					Ctrl_IDocumentos IDocumentos = new Ctrl_IDocumentos(auth, tblempresa);

					try
					{
						Inf = IDocumentos.GenerarInforme(Inf, auth, condicion_grupo_reporte);
					}
					catch (Exception ex)
					{
						throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes, ",ex));
					}

					ASPxWebDocumentViewerWeb.OpenReport(Inf);

				}

			}
			catch (Exception ex)
			{
				throw new ApplicationException(string.Format("Se ha producido un error al recibir los parametros del Informe, ", ex.Message));
			}

		}
	}
}