using DevExpress.XtraReports.UI;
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
			
			if (!string.IsNullOrWhiteSpace(Request.QueryString["auth"]))
			{
				ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.QueryString["auth"]);
				Inf = new DevExpress.XtraReports.UI.XtraReport();
				////**********************************
				this.Detail = new DevExpress.XtraReports.UI.DetailBand();

				this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
				this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
				this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();

				Ctrl_IDocumentos IDocumentos = new Ctrl_IDocumentos();
				Inf = IDocumentos.GenerarInforme(Inf,auth);
				ASPxWebDocumentViewerWeb.OpenReport(Inf);

			}






		}
	}
}