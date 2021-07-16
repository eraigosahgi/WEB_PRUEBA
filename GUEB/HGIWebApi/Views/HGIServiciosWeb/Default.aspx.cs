using HGICtrlUtilidades;
using HGIData.ControllerAcess;
using HGIWebApi.Controllers.HGIServiciosWeb;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HGIData.ControllerAcess.Conexion_Dat;

namespace HGIWebApi.Views.HGIServiciosWeb
{
	public partial class Default : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				string codigo_cia = string.Empty;
				try
				{
					codigo_cia = Request.QueryString["cod_compania"];
				}
				catch (Exception)
				{
				}
				//Versión HGI servcios Web
				LblVersionAplicativo.Text = string.Format("Versión {0}", RecursosHGIServiciosWeb.Version_Descripcion);

				RespuestaLicenciamiento respuesta_licencia = Ctrl_ValidacionesAplicativo.Licenciamiento(codigo_cia);

				//Datos Compañía
				LblCompaniaConexion.Text = string.Format("Compañía {0} - {1}", respuesta_licencia.CompaniaCodigo, respuesta_licencia.CompaniaDescripcion);

				string edicion_app = (respuesta_licencia.DatosAdicionales != null) ? respuesta_licencia.DatosAdicionales.DescripcionEdicion : string.Empty;
				LblEdicionApp.Text = edicion_app;

				//Versión compatible HGI ERP
				LblVersionCompatibleERP.Text = string.Format("Compatible con HGI ERP versión {0}", respuesta_licencia.VersionERP);

				if (respuesta_licencia.Notificacion != null)
					LblMensajeValidacion.Text = respuesta_licencia.Notificacion.Mensaje;

			}
			catch (Exception exception)
			{
				LblMensajeValidacion.Text = exception.Message;
			}


		}
	}
}