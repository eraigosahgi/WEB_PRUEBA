using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class issuedCoupon
	{
		public string code { get; set; }
		public string couponTypeCode { get; set; }
		public string name { get; set; }
		public string useLimit { get; set; }
		public string numberingType { get; set; }
		public DateTime expiryDate { get; set; }
	}
}
