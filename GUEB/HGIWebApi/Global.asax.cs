using DevExpress.XtraReports.Security;
using DevExpress.XtraReports.Web;
using DevExpress.XtraReports.Web.ReportDesigner;
using DevExpress.XtraReports.Web.WebDocumentViewer.Native.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Globalization;
using System.Threading;

namespace HGIWebApi
{
	public class WebApiApplication : System.Web.HttpApplication
	{

		protected void Application_Start(object sender, EventArgs e)
		{

			try
			{
				DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = DevExpress.XtraReports.UI.DataBindingMode.Expressions;
				DevExpress.XtraReports.Web.WebDocumentViewer.Native.WebDocumentViewerBootstrapper.SessionState = System.Web.SessionState.SessionStateBehavior.Default;
				DevExpress.XtraReports.Web.QueryBuilder.Native.QueryBuilderBootstrapper.SessionState = System.Web.SessionState.SessionStateBehavior.Default;
				DevExpress.XtraReports.Web.ReportDesigner.Native.ReportDesignerBootstrapper.SessionState = System.Web.SessionState.SessionStateBehavior.Default;

				DevExpress.XtraReports.Web.WebDocumentViewer.DefaultWebDocumentViewerContainer.UseFileDocumentStorage(Server.MapPath("~/App_Data/PreviewCache"));
				

				ScriptPermissionManager.GlobalInstance = new ScriptPermissionManager(ExecutionMode.Unrestricted);

				DefaultReportDesignerContainer.EnableCustomSql();

			}
			catch (Exception exc)
			{
				throw new Exception(string.Format("Error al establecer la configuración Global.asax/DevExpress.XtraReports - {0}", exc.Message));
			}

			DevExpress.Web.ASPxWebControl.CallbackError += new EventHandler(Application_Error);

			HttpConfiguration configuration = GlobalConfiguration.Configuration;

			var jsonFormatter = configuration.Formatters.JsonFormatter;
			jsonFormatter.SerializerSettings = new JsonSerializerSettings
			{
				Formatting = Formatting.Indented,
				TypeNameHandling = TypeNameHandling.Objects,
				ReferenceLoopHandling = ReferenceLoopHandling.Serialize,
			};

			configuration.Formatters.Remove(GlobalConfiguration.Configuration.Formatters.XmlFormatter);

			GlobalConfiguration.Configure(WebApiConfig.Register);

			RegisterRoutes(RouteTable.Routes);
			DevExpress.XtraReports.Web.ASPxWebDocumentViewer.StaticInitialize();
			ASPxReportDesigner.StaticInitialize();
		}
		void RegisterRoutes(RouteCollection routes)
		{

		}
		protected void Session_Start(object sender, EventArgs e)
		{

		}

		/// <summary>
		/// Evento al empezar una solicitud web
		/// </summary>
		protected void Application_BeginRequest(object sender, EventArgs e)
		{
            CultureInfo culture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            var context = HttpContext.Current;
			var response = context.Response;

			// enable CORS
			response.AddHeader("X-Frame-Options", "ALLOW-FROM *");

			if (context.Request.HttpMethod == "OPTIONS")
			{
				response.End();
			}
		}

		protected void Application_AuthenticateRequest(object sender, EventArgs e)
		{

		}

		protected void Application_Error(object sender, EventArgs e)
		{

		}

		protected void Session_End(object sender, EventArgs e)
		{

		}

		protected void Application_End(object sender, EventArgs e)
		{

		}

		protected void Application_PreRequestHandlerExecute(Object sender, EventArgs e)
		{
		}


		public class CustomStoragesCleanerSettings : StoragesCleanerSettings
		{
			static StoragesCleanerSettings DefaultSettings = StoragesCleanerSettings.CreateDefault();
			public CustomStoragesCleanerSettings() : base(DefaultSettings.DueTime, DefaultSettings.Period, TimeSpan.FromMinutes(20))
			{
			}
		}
	}
}