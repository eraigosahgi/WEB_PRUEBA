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
				string titulo_pagina = "Reporte";
				try
				{
					string url_origen = Request.UrlReferrer?.ToString() ?? string.Empty;
					titulo_pagina = (url_origen.Contains("happgi")) ? "Happgi" : "HGI ERP";
				}
				catch (Exception)
				{
				}

				Page.Title = titulo_pagina;

				if (!string.IsNullOrWhiteSpace(Request.Form["auth"]))
				{
					ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.Form["auth"]);
					HiddenFieldAuth.Value = Request.Form["auth"];

					Guid id_seguridad = new Guid(Request.Form["id_seguridad"]);
					HiddenFieldIdSeguridad.Value = Request.Form["id_seguridad"];

					int tipo_documento = Convert.ToInt32((Request.Form["tipo_documento"]));
					HiddenFieldIdSeguridad.Value = Request.Form["tipo_documento"];


					string codigo_transaccion = string.Empty;
					int numero_documento = 0;
					try
					{
						codigo_transaccion = Convert.ToString((Request.Form["codigo_transaccion"]));
						HiddenFieldCodTransaccion.Value = Request.Form["codigo_transaccion"];

						numero_documento = Convert.ToInt32((Request.Form["numero_documento"]));
						HiddenFieldNumeroDoc.Value = Request.Form["numero_documento"];
					}
					catch (Exception)
					{
						codigo_transaccion = string.Empty;
						numero_documento = 0;
					}

					Ctrl_FormatosNet clase_formatos = new Ctrl_FormatosNet(auth);
					XtraReport datos_formato = clase_formatos.ObtenerFormato(id_seguridad, tipo_documento, codigo_transaccion, numero_documento);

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