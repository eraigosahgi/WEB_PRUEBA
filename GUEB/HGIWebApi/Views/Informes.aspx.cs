using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Informes;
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
				string titulo_pagina = "Informe";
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

					CondicionReporte condicion_grupo_reporte = JsonConvert.DeserializeObject<CondicionReporte>(Request.Form["grupo_reporte"]);

					Inf = new XtraReport();
					////**********************************
					this.Detail = new DetailBand();
					this.PageHeader = new PageHeaderBand();
					this.PageFooter = new PageFooterBand();
					this.xrPageInfo1 = new XRPageInfo();

					Ctrl_Empresas empresa = new Ctrl_Empresas(auth);

					TblEmpresas tblempresa = empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

					switch (condicion_grupo_reporte.InformePadre)
					{
						//Informes Documentos - Administrativo
						case "2310411":
							{
								Ctrl_IDocumentos IDocumentos = new Ctrl_IDocumentos(auth, tblempresa);
								try
								{
									Inf = IDocumentos.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Inventarios
						case "2310413":
							{
								Ctrl_IInventarios IInventarios = new Ctrl_IInventarios(auth, tblempresa);
								try
								{
									Inf = IInventarios.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Costos
						case "2310422":
							{
								Ctrl_ICostos ICostos = new Ctrl_ICostos(auth, tblempresa);
								try
								{
									Inf = ICostos.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Cartera
						case "2310412":
							{
								Ctrl_ICartera ICartera = new Ctrl_ICartera(auth, tblempresa);
								try
								{
									Inf = ICartera.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Tesorería
						case "2310415":
							{
								Ctrl_ITesoreria ITesoreria = new Ctrl_ITesoreria(auth, tblempresa);
								try
								{
									Inf = ITesoreria.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Pedidos
						case "2310414":
							{
								Ctrl_IPedidos IPedidos = new Ctrl_IPedidos(auth, tblempresa);
								try
								{
									Inf = IPedidos.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Contables
						case "2420412":
							{
								Ctrl_IContable IContable = new Ctrl_IContable(auth, tblempresa);
								try

								{
									Inf = IContable.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes Tributarios - Contabilidad
						case "2420414":
							{
								Ctrl_ITributarios ITributarios = new Ctrl_ITributarios(auth, tblempresa);
								try
								{
									Inf = ITributarios.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informes liquidación - Nómina
						case "2530421":
							{
								Ctrl_INomina IContable = new Ctrl_INomina(auth, tblempresa);
								try
								{
									Inf = IContable.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informe Planilla de Pago - Nómina
						case "2530422":
							{
								Ctrl_IPlanillaPago IContable = new Ctrl_IPlanillaPago(auth, tblempresa);
								try
								{
									Inf = IContable.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Colilla Movimiento de caja - POS
						case "2640212":
						case "2640213":

							{
								Ctrl_IMovimientoCaja IPOS = new Ctrl_IMovimientoCaja(auth, tblempresa);
								try
								{
									Inf = IPOS.GenerarInforme(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
						//Informe Puntos Tercero
						case "2310122":
						case "2640122":
							{
								Ctrl_ITerceros ITerceros = new Ctrl_ITerceros();
								try
								{
									Inf = ITerceros.ImprimirPuntosTercero(Inf, auth, condicion_grupo_reporte);
								}
								catch (Exception ex)
								{
									throw new ApplicationException(string.Format("Error dentro del proceso de generación de informes. {0}", ex.Message));
								}
								break;
							}
					}

					ASPxWebDocumentViewerWeb.OpenReport(Inf);

				}
			}
			catch (Exception ex)
			{
				Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "CargarAlerta('" + ex.Message + "')", true);
			}

		}
	}
}