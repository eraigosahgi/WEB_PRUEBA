using DevExpress.XtraReports.UI;
using HGICtrlFormatos;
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
	public partial class ReportViewer : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(Request.Form["auth"]))
				{
					ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.Form["auth"]);
					HiddenFieldAuth.Value = Request.Form["auth"];

					Guid id_seguridad = new Guid(Request.Form["id_seguridad"]);
					HiddenFieldIdSeguridad.Value = Request.Form["id_seguridad"];

					int tipo_documento = Convert.ToInt32((Request.Form["tipo_documento"]));
					HiddenFieldIdSeguridad.Value = Request.Form["tipo_documento"];


					Ctrl_FormatosNet clase_formatos = new Ctrl_FormatosNet(auth);
					XtraReport datos_formato = clase_formatos.ObtenerFormato(id_seguridad, tipo_documento);

					ASPxWebDocumentViewerWeb.OpenReport(datos_formato);
				}


			}
			catch (Exception excepcion)
			{
				Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CargarAlerta('" + excepcion.Message + "')", true);
			}
		}

	}
}