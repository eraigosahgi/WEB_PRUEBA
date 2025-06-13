using DevExpress.XtraReports.Native;
using HGICtrlFormatos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIData.Objetos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HGIWebApi.Views
{
	public partial class ReportDesignerWeb : System.Web.UI.Page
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
					SerializeReport clase_serialize = new SerializeReport();

					XtraReportDesigner report = new XtraReportDesigner();
					report.CreateDocument(true);

					ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(Request.Form["auth"]);
					HiddenFieldAuth.Value = Request.Form["auth"];

					Guid id_seguridad = new Guid(Request.Form["datos_formato"]);
					HiddenFieldFormato.Value = Request.Form["datos_formato"];

					string url_retorno = Request.Form["url_retorno"];
					HiddenFieldUrl.Value = Request.Form["url_retorno"];

					try
					{
						string trx_prueba = (Request.Form["trx_prueba"]);
						string doc_prueba = (Request.Form["doc_prueba"]);
					}
					catch (Exception)
					{
					}


					ASPxReportDesignerWeb.JSProperties["cpRutaRegreso"] = url_retorno;

					//Obtiene la información del formato.
					Ctrl_FormatosNet clase_formatos = new Ctrl_FormatosNet(auth);
					TblFormatosNet datos_formato = clase_formatos.Consultar(id_seguridad);

					if (datos_formato != null)
					{
						TipoFormato tipo_doc = Cl_Enumeracion.GetEnumObjectByValue<TipoFormato>(Convert.ToInt32(datos_formato.IntTipo));
						clase_serialize = new SerializeReport(tipo_doc, datos_formato);
						SerializationService.RegisterSerializer(SerializeReport.Name, clase_serialize);

						if (datos_formato.ByteFormatoWeb != null)
						{
							MemoryStream datos = new MemoryStream(datos_formato.ByteFormatoWeb);
							report.LoadLayoutFromXml(datos);
						}
					}

					report.Extensions[SerializationService.Guid] = SerializeReport.Name;
					report.DataSource = clase_serialize.GenerarColumnas(datos_formato);
					report.DataMember = clase_serialize.DataMember;
					ASPxReportDesignerWeb.OpenReport(report);
				}
			}
			catch (Exception excepcion)
			{
				Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CargarAlerta('" + excepcion.Message + "')", true);
			}
		}

		protected void ASPxReportDesignerWeb_SaveReportLayout(object sender, DevExpress.XtraReports.Web.SaveReportLayoutEventArgs e)
		{
			try
			{
				//captura los datos del diseñador
				byte[] byte_formato = e.ReportLayout;

				ModeloAutenticacion auth = JsonConvert.DeserializeObject<ModeloAutenticacion>(HiddenFieldAuth.Value);

				Guid id_seguridad = new Guid(HiddenFieldFormato.Value);

				Ctrl_FormatosNet clase_formatos = new Ctrl_FormatosNet(auth);
				TblFormatosNet datos_formato = clase_formatos.Consultar(id_seguridad);

				if (datos_formato != null)
				{
					datos_formato.ByteFormatoWeb = byte_formato;
					datos_formato = clase_formatos.Actualizar(datos_formato);

					if (datos_formato != null)
					{
						string mensaje = string.Format("El formato Número {0}-{1} ha sido actualizado correctamente.", datos_formato.IntIdFormato, datos_formato.StrNombre);

						ASPxReportDesignerWeb.JSProperties["cpTextoBtnNotificacion"] = "Salir";
						ASPxReportDesignerWeb.JSProperties["cpMensajeNotificacion"] = mensaje;
						ASPxReportDesignerWeb.JSProperties["cpTituloNotificacion"] = "Proceso éxitoso";
					}
				}
				else
					throw new ApplicationException("No se encontró el formato.");

			}
			catch (Exception excepcion)
			{
				ASPxReportDesignerWeb.JSProperties["cpTextoBtnNotificacion"] = "Aceptar";
				ASPxReportDesignerWeb.JSProperties["cpMensajeNotificacion"] = excepcion.Message;
				ASPxReportDesignerWeb.JSProperties["cpTituloNotificacion"] = "Notificación";
			}
		}


	}
}