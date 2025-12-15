using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
	public class Processsale
	{
		public string documentNo { get; set; }
		public string documentType { get; set; }
		public transactionIdentifier transactionIdentifier { get; set; }
		public string partnerCode { get; set; }
		public List<product> products { get; set; }
		public List<paymentMethod> paymentMethods { get; set; }
		//public List<point> points { get; set; }
	}
}
