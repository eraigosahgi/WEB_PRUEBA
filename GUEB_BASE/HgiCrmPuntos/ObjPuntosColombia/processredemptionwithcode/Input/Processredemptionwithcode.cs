using HgiCrmPuntos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class Processredemptionwithcode
	{
		public string documentNo { get; set; }
		public int code { get; set; }
		public string documentType { get; set; }
		public string partnerCode { get; set; }
		public transactionIdentifier transactionIdentifier { get; set; }
		//public List<pointsRedeemed> pointsRedeemed { get; set; }//Este no Esta en la respuesta del SOAP
		public double totalCashRedeemed { get; set; }
		public int mainPointsRedeemed { get; set; }		
		//public List<pricePlan> pricePlans { get; set; }//Este no Esta en la respuesta del SOAP
	}
}
