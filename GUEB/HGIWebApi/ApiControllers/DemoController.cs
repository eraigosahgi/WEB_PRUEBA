using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class DemoController : ApiController
	{
		private string CodigoOpcion = "";
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Demo/ConsultarPruebaReportes")]
		public HttpResponseMessage ConsultarPruebaReportes()
		{

			SqlConnection cn_config = new SqlConnection();

			cn_config.ConnectionString = @"Data Source=DESAQA-PC\SQL2014; User ID='HGI';      Password = HGI; Initial Catalog = QA; Trusted_Connection = True; MultipleActiveResultSets = True";
			cn_config.Open();



			string reporte = @"SELECT       StrIdCuenta,StrDescripcion,IntSaldoAnt,IntDebito,IntCredito
						FROM            dbo.TblConDetalleDocumentos INNER JOIN
						dbo.TblConDocumentos ON dbo.TblConDocumentos.IntEmpresa = dbo.TblConDetalleDocumentos.IntEmpresa AND dbo.TblConDocumentos.StrComprobante = dbo.TblConDetalleDocumentos.StrComprobante AND 
						dbo.TblConDocumentos.IntDocumento = dbo.TblConDetalleDocumentos.IntDocumento INNER JOIN
						dbo.TblPlanContablePCGA AS TblPlanContable ON TblPlanContable.StrIdCuenta = dbo.TblConDetalleDocumentos.StrCuentaPCGA
						WHERE        (dbo.TblConDetalleDocumentos.StrCuentaPCGA <> '0')
						and TblConDetalleDocumentos.IntEmpresa = 1 And TblConDocumentos.IntAno = 2019 And TblConDocumentos.IntPeriodo = 3";

			SqlCommand cmd_db = new SqlCommand();

			cmd_db.Connection = cn_config;
			cmd_db.CommandText = reporte;

			var datos = cmd_db.ExecuteReader();
			TblConsaldos r = new TblConsaldos();
			List<TblConsaldos> Lista_r = new List<TblConsaldos>();
			while (datos.Read())
			{

				r = new TblConsaldos();
				r.StrCodigo1 = datos.GetValue(0).ToString();
				r.StrDescripcion1 = datos.GetValue(1).ToString();
				//r.intEmpresa = Convert.ToInt32(datos.GetValue(0).ToString());
				r.SaldoAnt = Convert.ToDecimal(datos.GetValue(2).ToString());
				r.Debitos = Convert.ToDecimal(datos.GetValue(3).ToString());
				r.Creditos = Convert.ToDecimal(datos.GetValue(4).ToString());
				//r.Saldo = Convert.ToDecimal(datos.GetValue(5).ToString());
				//r.Valor = Convert.ToDecimal(datos.GetValue(5).ToString());
				
				//r.StrCodigo2 = datos.GetValue(8).ToString();
				//r.StrDescripcion2 = datos.GetValue(9).ToString();
				//r.StrCodigo3 = datos.GetValue(10).ToString();
				//r.StrDescripcion3 = datos.GetValue(11).ToString();
				//r.StrCodigo4 = datos.GetValue(12).ToString();
				//r.StrDescripcion4 = datos.GetValue(13).ToString();
				//r.StrCodigo5 = datos.GetValue(14).ToString();
				//r.StrDescripcion5 = datos.GetValue(15).ToString();

				Lista_r.Add(r);

			}




			return Request.CreateResponse(HttpStatusCode.OK, Lista_r);

		}




		public class TblConsaldos
		{

			public string StrCodigo1 { get; set; }
			public string StrDescripcion1 { get; set; }

			
			public decimal SaldoAnt { get; set; }
			public decimal Debitos { get; set; }
			public decimal Creditos { get; set; }
			public decimal Saldo { get; set; }
			//public decimal Valor { get; set; }
			
			//public string StrCodigo2 { get; set; }
			//public string StrDescripcion2 { get; set; }
			//public string StrCodigo3 { get; set; }
			//public string StrDescripcion3 { get; set; }
			//public string StrCodigo4 { get; set; }
			//public string StrDescripcion4 { get; set; }
			//public string StrCodigo5 { get; set; }
			//public string StrDescripcion5 { get; set; }


		}


	}
}
