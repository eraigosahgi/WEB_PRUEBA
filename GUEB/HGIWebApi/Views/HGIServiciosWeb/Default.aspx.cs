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
			//Versión HGI servcios Web
			LblVersionAplicativo.Text = string.Format("Versión {0}", RecursosHGIServiciosWeb.Version_Descripcion);
		}
	}
}